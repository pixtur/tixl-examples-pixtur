using T3.Core.DataTypes;
using T3.Core.Operator;
using T3.Core.Operator.Attributes;
using T3.Core.Operator.Slots;
using System.Runtime.InteropServices;

namespace pixtur.ExamplesByPixtur{
    [Guid("dad57fdc-4043-4983-99eb-0ecd0b0ad4f7")]
    internal sealed class PlaygroundArchive2026 :Instance<PlaygroundArchive2026>    {
        [Output(Guid = "28f613c7-5ff8-4ef8-8515-0bf28e6a7b5a")]
        public readonly Slot<Command> Output = new Slot<Command>();


    }
}

