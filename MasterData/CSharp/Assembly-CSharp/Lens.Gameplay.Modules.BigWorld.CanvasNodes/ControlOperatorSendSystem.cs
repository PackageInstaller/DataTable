using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("控制玩家的位置同步")]
[Name("控制玩家的位置同步", 0)]
public class ControlOperatorSendSystem : ActionTask
{
	public enum EEControlType
	{
		[Name("开启", 0)]
		Open,
		[Name("关闭", 0)]
		Close
	}

	public EEControlType controlType;

	protected override string info => "控制玩家的位置同步";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
		e.boolArg = controlType == EEControlType.Open;
		ExternalManager.DispatchEvent(EExternalEventType.ControlOperatorSendSystem, e);
		ClassManager.Free(e);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
