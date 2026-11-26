using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleBattleLimitTime : UIModule
{
	protected class Const
	{
		public static string goTime = "goTime";

		public static string txt_time = "txt_time";

		public static string go_battleEft = "go_battleEft";
	}

	private TimerComponent m_timer;

	private int m_battleLimitTime = -1;

	private float m_battleStartTime = -1f;

	private float m_beginTime = -1f;

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	private void InitTimer()
	{
		SetTime(0f);
		m_timer.AddTimer("ModuleBattleLimitTime", SetTime, 1f);
	}

	public override void OnOpen()
	{
		RegisterListeners();
		Refresh();
		InitTimer();
		RefreshBattleEft();
	}

	private void SetTime(float deltaTime)
	{
		if (!(m_battleStartTime < 0f) && m_battleLimitTime >= 0)
		{
			float num = (float)m_battleLimitTime - (TimeManager.globalTime - m_beginTime);
			num = ((num < 0f) ? 0f : num);
			bind.SetString(Const.txt_time, string.Format(TDWordsTable.GetValue("residual_code_modulebattlelimittime_01"), TimeUtility.SecondToString(num)));
		}
	}

	private void Refresh()
	{
		m_battleStartTime = AzurWorld.UIBattleDataMgr.battleStartTime;
		m_battleLimitTime = AzurWorld.UIBattleDataMgr.battleLimitTime;
		bind.SetBool(Const.goTime, m_battleStartTime > 0f && m_battleLimitTime > 0);
		if (m_battleStartTime > 0f && m_battleLimitTime > 0)
		{
			m_beginTime = TimeManager.globalTime;
		}
	}

	private void RefreshBattleEft()
	{
		if (TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId).WorldType.Equals(EWorldType.World))
		{
			bind.SetBool(Const.go_battleEft, val: false);
			bind.SetBool(Const.go_battleEft, val: true);
		}
	}

	private void OnStartBattleLimitTime(BaseEventArgs arg)
	{
		Refresh();
		m_beginTime = TimeManager.globalTime;
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			bind.SetBool(Const.goTime, val: false);
		}
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.StartBattleLimitTime, OnStartBattleLimitTime);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.StartBattleLimitTime, OnStartBattleLimitTime);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	public override void OnHide()
	{
		bind.SetBool(Const.go_battleEft, val: false);
	}

	public override void OnClose()
	{
		bind.SetBool(Const.goTime, val: false);
		m_battleStartTime = -1f;
		m_battleLimitTime = -1;
		AzurWorld.UIBattleDataMgr.ResetBattleLimitTime();
		RemoveListeners();
		m_timer.RemoveTimer("ModuleBattleLimitTime");
	}
}
