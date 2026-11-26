using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 发送 UI Event 事件", 0)]
[Category("世界/玩法")]
[Description("通用玩法，发送 UI Event")]
public class Playable2UIEvent : EventAdapter<EPlayable2UIEvent>
{
}
