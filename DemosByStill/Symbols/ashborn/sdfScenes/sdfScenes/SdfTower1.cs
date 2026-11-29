using T3.Core.DataTypes;
using T3.Core.DataTypes;
using T3.Core.Operator;
using T3.Core.Operator.Attributes;
using T3.Core.Operator.Slots;
using System.Runtime.InteropServices;

namespace Examples.DemosByStill.ashborn.sdfScenes.sdfScenes{
    [Guid("9f2a4317-7624-4d62-8887-9ee8797a9e8f")]
    internal sealed class SdfTower1 : Instance<SdfTower1>
    {
        [Output(Guid = "f8f908be-3bd6-4763-9b11-fed6a16eccdb")]
        public readonly Slot<ShaderGraphNode> Result = new Slot<ShaderGraphNode>();

        [Output(Guid = "e60eda24-e8a8-4212-88ca-2c217bbc6855")]
        public readonly Slot<Command> Output = new Slot<Command>();


    }
}

