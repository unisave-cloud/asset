using System.Collections;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Unisave;
using Unisave.Serialization;

namespace UnisaveFixture.Tests.Unit
{
    [TestFixture]
    public class ClientOperationTest
    {
        [TestCase("cs-CZ")]
        [TestCase("de-DE")]
        [TestCase("en-US")]
        public void DecimalWireFormatIsInvariant(string culture)
        {
            var original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture);
                var json = Serializer.ToJson<decimal>(4.25m);
                Assert.AreEqual("4.25", json.AsString);
                Assert.AreEqual(4.25m, Serializer.FromJson<decimal>(json));
                Assert.AreEqual(-0.15m, Serializer.FromJson<decimal>("-0.15"));
                Assert.AreEqual(culture, CultureInfo.CurrentCulture.Name);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }

        [Test]
        public void CancellationFinishesCoroutineAndCancelsAwaiters()
        {
            var source = new TaskCompletionSource<int>();
            var operation = new UnisaveOperation<int>(null, source.Task);
            var task = operation.Async();
            int successes = 0;
            int cancellations = 0;
            operation.Then(_ => successes++).Catch(error => {
                if (error is TaskCanceledException)
                    cancellations++;
            });
            source.SetCanceled();

            Assert.IsTrue(operation.IsDone);
            Assert.IsFalse(((IEnumerator)operation).MoveNext());
            Assert.IsTrue(task.IsCanceled);
            Assert.IsTrue(operation.Async().IsCanceled);
            Assert.AreEqual(0, successes);
            Assert.AreEqual(1, cancellations);
        }

        [Test]
        public void AlreadyCanceledVoidOperationAcceptsLateCatch()
        {
            var task = Task.FromCanceled(new CancellationToken(true));
            var operation = new UnisaveOperation(null, task);
            bool canceled = false;
            operation.Catch(error => canceled = error is TaskCanceledException);
            Assert.IsTrue(canceled);
            Assert.IsTrue(operation.Async().IsCanceled);
            Assert.IsFalse(((IEnumerator)operation).MoveNext());
        }
    }
}
