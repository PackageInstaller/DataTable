using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导展示战斗结束BattleTips", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ShowBattleResult : Flow_Guide_Action_UIBase
{
	[Header("TipConfig表格Id")]
	public EGameResultPendState eGameResultPendState;

	public override string name => $"展示战斗结束tipId:{eGameResultPendState}";

	public override void Invoke()
	{
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.GameResultHideUI, value: true);
		Signals.Get<GameResultSignals>().Dispatch(eGameResultPendState);
		Signals.Get<DialogueCloseUI>().Dispatch();
	}
}
