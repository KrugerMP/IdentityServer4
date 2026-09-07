// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using System.Collections.Generic;
using System.Text.Json;

namespace IdentityServer.IntegrationTests
{
    internal static class JsonElementTestExtensions
    {
        public static T ToObject<T>(this JsonElement element)
        {
            return JsonSerializer.Deserialize<T>(element.GetRawText());
        }

        public static T ToObject<T>(this JsonElement? element)
        {
            return element.HasValue
                ? element.Value.ToObject<T>()
                : default;
        }
    }
}
