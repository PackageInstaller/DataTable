using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyWorldState
{
	public enum EWorldState
	{
		NotStart,
		Active,
		End
	}

	private EWorldState m_WorldState;

	private bool m_IsSelfHaveBomb;

	private uint m_HaveBombPlayerUID;

	private long m_BombPauseEndTime;

	private long m_BombCanTransferTime;

	private long m_BombExplodeTime;

	private int m_BombExplodeStage;

	private EntityHandle m_HaveBombHero;

	private float m_BombFinalTime;

	private float m_BombLastFinalTime;

	private PopperPartyMgr m_Mgr;

	private PopperPartyState m_OldState;

	private PopperPartyState m_CurState;

	private int m_StartTime;

	private int m_EndTime;

	public bool IsInPopperParty => m_WorldState == EWorldState.Active;

	public bool IsSelfHaveBomb()
	{
		return m_IsSelfHaveBomb;
	}

	public void Init(PopperPartyMgr mgr)
	{
		m_Mgr = mgr;
	}

	public void Dispose()
	{
		OnQuit();
	}

	public long GetBombCanTransferTime()
	{
		return m_BombCanTransferTime;
	}

	public long GetBombPaseEndTime()
	{
		return m_BombPauseEndTime;
	}

	public long GetBombExplodeTime()
	{
		return m_BombExplodeTime;
	}

	public void RefreshBombState(PopperPartyBompInfo info)
	{
		m_BombExplodeTime = info.endTime;
		m_BombPauseEndTime = info.pauseTime;
		m_BombCanTransferTime = info.cooldown;
		bool flag = m_HaveBombPlayerUID == info.playerId;
		if (!flag)
		{
			m_BombExplodeStage = 0;
			m_Mgr?.OnHaveBombPlayerChangeClear();
		}
		m_HaveBombPlayerUID = info.playerId;
		bool isSelfHaveBomb = AzurWorld.playerMgr?.myPlayerId == info.playerId;
		m_IsSelfHaveBomb = isSelfHaveBomb;
		if (!((m_HaveBombPlayerUID == 0) | flag))
		{
			m_Mgr?.OnHaveBombPlayerChangeSet(m_HaveBombPlayerUID);
			RefreshBombExplodeStage();
		}
	}

	public void OnUpdate(float dt)
	{
		if (IsInPopperParty && m_BombExplodeTime > 0)
		{
			RefreshBombExplodeStage();
		}
	}

	private void RefreshBombExplodeStage()
	{
		double num = (double)(m_BombExplodeTime - (long)TimeUtility.NowMillisecond) / 1000.0;
		if (num < (double)m_BombFinalTime)
		{
			OnBombExplodeStageChange(3);
		}
		else if (num < (double)m_BombLastFinalTime)
		{
			OnBombExplodeStageChange(2);
		}
		else
		{
			OnBombExplodeStageChange(1);
		}
	}

	private void OnBombExplodeStageChange(int stage)
	{
		if (m_BombExplodeStage != stage)
		{
			m_BombExplodeStage = stage;
			m_Mgr.OnBombExplodeStageChange(stage);
		}
	}

	public void OnQuit()
	{
		m_WorldState = EWorldState.NotStart;
		m_IsSelfHaveBomb = false;
		m_HaveBombPlayerUID = 0u;
		m_BombCanTransferTime = 0L;
		m_BombExplodeTime = 0L;
		m_BombExplodeStage = 0;
	}

	public void OnStateInfoSync(PopperPartyStateInfo info)
	{
		if (info != null)
		{
			OnStateChange(info.state);
			m_StartTime = (int)info.stateStartTime;
			m_EndTime = (int)info.stateEndTime;
		}
	}

	private void OnStateChange(PopperPartyState newState)
	{
		m_OldState = m_CurState;
		m_CurState = newState;
		OnStateLeave(newState);
		OnStateEnter(newState);
	}

	private void OnStateLeave(PopperPartyState newState)
	{
	}

	private void OnStateEnter(PopperPartyState newState)
	{
	}
}
