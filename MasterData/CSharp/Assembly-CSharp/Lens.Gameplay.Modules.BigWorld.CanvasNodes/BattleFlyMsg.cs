using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("战斗信息提示，持续时间到后自动关闭")]
[Name("战斗信息提示", 0)]
public class BattleFlyMsg : ActionTask
{
	[Name("提示", 0)]
	public BBParameter<string> flyMsg;

	[Name("持续时间(毫秒)", 0)]
	public BBParameter<int> duration;

	protected override string info => $"战斗信息提示：{flyMsg.value}（{duration.value}ms）";

	protected override void OnExecute()
	{
		AzurWorld.FlymsgManager.EnqueueBattle(flyMsg.value ?? string.Empty, duration.value);
		EndAction();
	}
}
