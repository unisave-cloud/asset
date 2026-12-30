using System;
using System.Globalization;
using LightJson;
using Unisave.Serialization;
using Unisave.Serialization.Context;
using UnityEngine;

namespace Unisave
{
    // Framework 0.12.0 writes invariant strings but parses them using the
    // current culture. Keep the wire format and the game's culture intact.
    internal sealed class InvariantDecimalSerializer : ITypeSerializer
    {
        private static bool registered;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Register()
        {
            if (registered)
                return;

            Serializer.SetSerializer<decimal>(new InvariantDecimalSerializer());
            registered = true;
        }

        public JsonValue ToJson(
            object subject, Type typeScope, SerializationContext context
        )
        {
            return ((decimal)subject).ToString(CultureInfo.InvariantCulture);
        }

        public object FromJson(
            JsonValue json, Type deserializationType, DeserializationContext context
        )
        {
            return decimal.Parse(json.AsString, CultureInfo.InvariantCulture);
        }
    }
}
