using T3.Core.DataTypes;
using T3.Core.DataTypes;
using T3.Core.Operator;
using T3.Core.Operator.Attributes;
using T3.Core.Operator.Slots;
using System.Runtime.InteropServices;

namespace Examples.DemosByStill.ashborn.sdfScenes.sdfScenes{
    [Guid("034f6054-4b70-4d6f-afb2-f24bd9b3f0dc")]
    internal sealed class ab_Mountains1 : Instance<ab_Mountains1>
    {
        [Output(Guid = "a74afc62-d1b0-4ad9-bb5f-48cc9fd7194e")]
        public readonly Slot<ShaderGraphNode> Result = new Slot<ShaderGraphNode>();

        [Output(Guid = "00894818-2cd6-488d-8bf1-d07a7291f64e")]
        public readonly Slot<Command> Output = new Slot<Command>();


    }
}

