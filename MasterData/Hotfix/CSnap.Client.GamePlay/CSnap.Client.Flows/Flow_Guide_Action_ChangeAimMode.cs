using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导变更玩家瞄准类型", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ChangeAimMode : Flow_Guide_Action_UIBase
{
	public GameSettingManager.HelpAimModeEnum aimMode;

	public override void Invoke()
	{
		Signals.Get<AimModeChangeSignal>().Dispatch(aimMode, arg2: true);
	}
}
