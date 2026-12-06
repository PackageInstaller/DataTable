using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_CombatRank : UIController<CombatRankModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	private void Update()
	{
		if (Model.Context == null)
		{
			return;
		}
		GameData_CombatRank nowRanData = Model.Context.GetNowRanData();
		if (nowRanData == null)
		{
			return;
		}
		int value = Model.Context.GetValue();
		if (Model.CurrentRank != value)
		{
			if (value == 5 && Model.CurrentPoint < nowRanData.pointMax && Model.Context.NowRankPoint_int >= nowRanData.pointMax)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Switch>()?.Invoke(EnumCombatRank.S, EnumCombatRank.S, nowRanData.desc, max: true);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Switch>()?.Invoke((EnumCombatRank)Model.CurrentRank, (EnumCombatRank)value, nowRanData.desc, max: false);
			}
		}
		else if (value == 5)
		{
			if (Model.CurrentPoint < nowRanData.pointMax && Model.Context.NowRankPoint_int >= nowRanData.pointMax)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Switch>()?.Invoke(EnumCombatRank.S, EnumCombatRank.S, nowRanData.desc, max: true);
			}
			else if (Model.CurrentPoint >= nowRanData.pointMax && Model.Context.NowRankPoint_int < nowRanData.pointMax)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Switch>()?.Invoke(EnumCombatRank.S, EnumCombatRank.S, nowRanData.desc, max: false);
			}
		}
		if (Model.CurrentPoint == 0 && Model.Context.NowRankPoint_int > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Activate>()?.Invoke(enable: true);
		}
		else if (Model.CurrentPoint > 0 && Model.Context.NowRankPoint_int <= 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_Activate>()?.Invoke(enable: false);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_SetProgress>()?.Invoke((EnumCombatRank)value, Model.Context.NowRankPoint_int - nowRanData.pointMin, nowRanData.pointMax - nowRanData.pointMin);
		Model.CurrentPoint = Model.Context.NowRankPoint_int;
		Model.CurrentRank = value;
	}

	public void InitData()
	{
		Model.RefreshDungeonContext();
	}
}
