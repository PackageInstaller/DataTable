using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("信息提示")]
[Name("信息提示", 0)]
public class CommonFlyMsg : ActionTask
{
	[Name("提示", 0)]
	public BBParameter<string> flyMsg;

	protected override string info => "信息提示：" + flyMsg.value;

	protected override void OnExecute()
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", flyMsg.value);
		EndAction();
	}
}
