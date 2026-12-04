#define LOG_PUBLISH
using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导显隐跳过战斗按钮(新手才必定隐藏)", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SetJumpBattle : Flow_Guide_Action_UIBase
{
	[Header("显示或隐藏")]
	public bool show;

	public override string name
	{
		get
		{
			if (!show)
			{
				return "引导隐藏跳过战斗按钮";
			}
			return "引导显示跳过战斗按钮";
		}
	}

	public override void Invoke()
	{
		if (MonoSingleton<GuideManager>.Instance.NoviceOrVeteran == eNoviceOrVeteran.Novice)
		{
			CSnapLogInstance.Publish("[引导][Guide][Flow_Guide_Action_SetJumpBattle] 玩家选择新手，所以按钮必须隐藏");
			Signals.Get<GuideSetActiveJumpBattleButtonSignal>().Dispatch(arg1: false);
			return;
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideJumpBattlePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideJumpBattlePanelController");
		}
		CSnapLogInstance.Publish($"[引导][Guide][Flow_Guide_Action_SetJumpBattle] 选择按钮显隐:{show}");
		Signals.Get<GuideSetActiveJumpBattleButtonSignal>().Dispatch(show);
	}
}
