/*
 * Copyright 2026-present Coinbase Global, Inc.
 *
 *  Licensed under the Apache License, Version 2.0 (the "License");
 *  you may not use this file except in compliance with the License.
 *  You may obtain a copy of the License at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 *  Unless required by applicable law or agreed to in writing, software
 *  distributed under the License is distributed on an "AS IS" BASIS,
 *  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *  See the License for the specific language governing permissions and
 *  limitations under the License.
 */

using CoinbaseSdk.Tools.Generator.Processing;
using Xunit;
using YamlDotNet.RepresentationModel;

namespace CoinbaseSdk.Tools.Generator.Tests;

public class OpenApiSchemaCodegenTests
{
  [Theory]
  [InlineData(null)]
  [InlineData("double")]
  [InlineData("float")]
  public void ToClrType_Number_MapsToNullableDouble(string? format)
  {
    var root = new YamlMappingNode();
    var schema = new YamlMappingNode
    {
      { new YamlScalarNode("type"), new YamlScalarNode("number") }
    };
    if (format != null)
    {
      schema.Add(new YamlScalarNode("format"), new YamlScalarNode(format));
    }

    var clrType = OpenApiSchemaCodegen.ToClrType(
      root,
      schema,
      new SharedTransforms(new GeneratorConfiguration()),
      out var needsModelNs,
      out var needsEnumNs);

    Assert.Equal("double?", clrType);
    Assert.False(needsModelNs);
    Assert.False(needsEnumNs);
  }
}
