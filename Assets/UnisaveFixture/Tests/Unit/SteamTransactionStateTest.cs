using LightJson;
using NUnit.Framework;
using Unisave.Serialization;
using Unisave.Serialization.Context;
using UnisaveFixture.Backend.SteamMicrotransactions;

namespace UnisaveFixture.Tests.Unit
{
    [TestFixture]
    public class SteamTransactionStateTest
    {
        [TestCase("authorized", true)]
        [TestCase("auhorized", true)]
        [TestCase("initiated", false)]
        [TestCase("completed", false)]
        [TestCase(null, false)]
        public void ReadsHistoricalStatesWithoutChangingThem(string state, bool authorized)
        {
            var json = new JsonObject().Add("state", state);
            var order = Serializer.FromJson<SteamTransactionEntity>(
                json, DeserializationContext.ServerStorageToServer
            );
            Assert.AreEqual(authorized, SteamTransactionEntity.IsAuthorizedState(order.state));
            Assert.AreEqual(state, order.state);
        }

        [Test]
        public void NewAuthorizationsUseTheDocumentedState()
        {
            var order = new SteamTransactionEntity {
                state = SteamTransactionEntity.AuthorizedState
            };
            var json = Serializer.ToJson(order, SerializationContext.ServerToServerStorage);
            Assert.AreEqual("authorized", json["state"].AsString);
            Assert.IsFalse(json.AsJsonObject.ContainsKey("State"));
        }
    }
}
