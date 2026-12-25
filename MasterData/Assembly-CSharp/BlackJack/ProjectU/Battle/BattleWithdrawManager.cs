using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleWithdrawManager : Singleton<BattleWithdrawManager>
{
	private class WithdrawTurnInfo : ClassPoolObj
	{
		public int turnIndex;

		public List<WithdrawCmdInfo> cmdList = new List<WithdrawCmdInfo>();

		public override void OnRelease()
		{
			base.OnRelease();
			foreach (WithdrawCmdInfo cmd in cmdList)
			{
				cmd.Release();
			}
			cmdList.Clear();
		}

		public void AddCmd(int p1, EWithdrawCmdType p2)
		{
			WithdrawCmdInfo withdrawCmdInfo = null;
			foreach (WithdrawCmdInfo cmd in cmdList)
			{
				if (cmd.cmdIndex == p1)
				{
					withdrawCmdInfo = cmd;
					break;
				}
			}
			if (withdrawCmdInfo == null)
			{
				withdrawCmdInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawCmdInfo>();
				withdrawCmdInfo.cmdIndex = p1;
				cmdList.Add(withdrawCmdInfo);
			}
			withdrawCmdInfo.Add(p2);
		}

		public bool IsKeyTurn()
		{
			foreach (WithdrawCmdInfo cmd in cmdList)
			{
				if (cmd.IsKeyCmd())
				{
					return true;
				}
			}
			return false;
		}

		public WithdrawTurnInfo GetCopy()
		{
			WithdrawTurnInfo withdrawTurnInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawTurnInfo>();
			withdrawTurnInfo.turnIndex = turnIndex;
			foreach (WithdrawCmdInfo cmd in cmdList)
			{
				withdrawTurnInfo.cmdList.Add(cmd.GetCopy());
			}
			return withdrawTurnInfo;
		}
	}

	private class WithdrawCmdInfo : ClassPoolObj
	{
		public int cmdIndex;

		private byte m_flag;

		public override void OnRelease()
		{
			base.OnRelease();
			m_flag = 0;
			cmdIndex = 0;
		}

		public void Add(EWithdrawCmdType p1)
		{
			m_flag |= (byte)(1 << (int)p1);
		}

		public bool Check(EWithdrawCmdType p1)
		{
			return (m_flag & (byte)(1 << (int)p1)) > 0;
		}

		public bool IsKeyCmd()
		{
			if (!Check(EWithdrawCmdType.Stun))
			{
				return !Check(EWithdrawCmdType.ExtraAction);
			}
			return false;
		}

		public WithdrawCmdInfo GetCopy()
		{
			WithdrawCmdInfo withdrawCmdInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawCmdInfo>();
			withdrawCmdInfo.cmdIndex = cmdIndex;
			withdrawCmdInfo.m_flag = m_flag;
			return withdrawCmdInfo;
		}
	}

	public enum EWithdrawMode
	{
		CutCmdList,
		StopSkipByIndex
	}

	private List<FightCmd> m_cmdList = new List<FightCmd>();

	private BattleReplayContext m_context = new BattleReplayContext();

	private bool m_isWithdrawing;

	private int m_withdrawIndex;

	private int m_maxIndex;

	private bool m_canNextToLast;

	private BattleType m_battleType;

	private EWithdrawMode m_mode;

	private List<WithdrawTurnInfo> m_withdrawTurnInfoList = new List<WithdrawTurnInfo>();

	private bool m_needRecordCurrent;

	private bool m_isInWithChangeDrawTurn;

	private int[] m_withDrawCmdTypes = new int[8] { 0, 1, 4, 5, 6, 7, 8, 9 };

	public bool IsInWithDrawChangeTurn => m_isInWithChangeDrawTurn;

	public bool isWithdrawing => m_isWithdrawing;

	public EWithdrawMode mode => m_mode;

	public bool isCurWithdrawChanged
	{
		get
		{
			if (m_withdrawIndex == m_maxIndex && m_needRecordCurrent)
			{
				return !m_canNextToLast;
			}
			return true;
		}
	}

	public bool canWithDrawToCur
	{
		get
		{
			if (m_needRecordCurrent && m_canNextToLast)
			{
				return canNextStep;
			}
			return true;
		}
	}

	public bool canPreStep => m_withdrawIndex != 0;

	public bool canNextStep => m_withdrawIndex != m_maxIndex;

	public bool canPreTurn
	{
		get
		{
			if (TryGetPreTurnIndex(out var p))
			{
				return p != m_withdrawIndex;
			}
			return false;
		}
	}

	public bool canNextTurn
	{
		get
		{
			if (TryGetNextTurnIndex(out var p))
			{
				return p != m_withdrawIndex;
			}
			return false;
		}
	}

	public int lastFocusActorId
	{
		get
		{
			if (TryGetCurWithdrawInfo(m_withdrawIndex, out var _, out var p2))
			{
				FightCmd valueSafely = m_cmdList.GetValueSafely(p2.cmdIndex);
				if (valueSafely != null)
				{
					return valueSafely.m_actorId;
				}
			}
			return 0;
		}
	}

	public bool hasWithdrawKeyFrame
	{
		get
		{
			if (Singleton<BattleManager>.HasInstance)
			{
				BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
				if (mainBattle != null)
				{
					foreach (FightCmd fightCmd in mainBattle._0024HWA().m_fightCmdList)
					{
						if (TeamUtility.IsHostTeamType(fightCmd.m_extraInfo.m_battleTeamType) && !fightCmd.m_extraInfo.m_isForce && m_withDrawCmdTypes.Contains((int)fightCmd.m_cmdType))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	public bool isLastFrameChoose
	{
		get
		{
			if (Singleton<BattleManager>.HasInstance)
			{
				BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
				if (mainBattle != null)
				{
					BattleRecord battleRecord = mainBattle._0024HWA();
					if (battleRecord.m_fightCmdList.Count > 0 && battleRecord.m_fightCmdList.get_Item(battleRecord.m_fightCmdList.Count - 1).m_cmdType == FightCmdType.Choose)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public bool isAnyHostActorHasActionChance
	{
		get
		{
			List<BattleActorInfo> allActorByTeam = BattleActorInfoManager.Instance.GetAllActorByTeam(TeamUtility.GetHostTeam());
			for (int i = 0; i < allActorByTeam.Count; i++)
			{
				if (allActorByTeam.get_Item(i)._0024dub())
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void UnInit()
	{
		base.UnInit();
		ClearWithdrawInfo();
	}

	public bool CheckContinueSkipOnSkipReplay()
	{
		if (m_mode == EWithdrawMode.StopSkipByIndex && GetMainBattleCurCmdIndex() > m_withdrawIndex)
		{
			return false;
		}
		if (BattleLocalManager.Instance.IsReplaying)
		{
			return BattleLocalManager.Instance.needSkipPerform;
		}
		return false;
	}

	private int GetMainBattleCurCmdIndex()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			IBattleCompRebuild battleCompRebuild = Singleton<BattleManager>.Instance.mainBattle._0024zDd();
			if (battleCompRebuild != null)
			{
				return battleCompRebuild._0024Add();
			}
		}
		return -1;
	}

	public void StartWithdraw(bool p1 = true, EWithdrawMode p2 = EWithdrawMode.CutCmdList)
	{
		m_mode = p2;
		m_needRecordCurrent = p1;
		BattleReplayContext replayContext = Singleton<BattleManager>.Instance.replayContext;
		if (replayContext != null && replayContext.isReplayReport)
		{
			m_context.CopyFrom(replayContext);
		}
		else
		{
			m_context.Clear();
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle is Battle4PVEArena)
			{
				Battle4PVEArena battle4PVEArena = mainBattle as Battle4PVEArena;
				m_context.arenaBattleId = battle4PVEArena._0024aZA();
				m_context.isAutoBattle = battle4PVEArena._0024kDd();
			}
			m_context.battleRecord = mainBattle._0024HWA()._0024gid();
			m_context.battleType = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024kKd();
		}
		m_context.skipPreCutScene = true;
		m_cmdList.Clear();
		m_cmdList.AddRange(m_context.battleRecord.m_fightCmdList);
		ClearWithdrawInfo();
		for (int i = 0; i < m_cmdList.Count; i++)
		{
			FightCmd fightCmd = m_cmdList.get_Item(i);
			if (m_mode == EWithdrawMode.CutCmdList)
			{
				if (m_withDrawCmdTypes.Contains((int)fightCmd.m_cmdType) && TeamUtility.IsHostTeamType(fightCmd.m_extraInfo.m_battleTeamType) && !fightCmd.m_extraInfo.m_isForce)
				{
					AddWithDrawInfo(m_withdrawTurnInfoList, fightCmd.m_extraInfo.m_curTurn, i, EWithdrawCmdType.Normal);
				}
			}
			else
			{
				AddWithDrawInfo(m_withdrawTurnInfoList, fightCmd.m_extraInfo.m_curTurn, i, EWithdrawCmdType.Normal);
			}
		}
		if (!m_context.isReplayReport)
		{
			if (BattleCardGameHelper.IsCardGame())
			{
				m_canNextToLast = BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId;
			}
			else
			{
				m_canNextToLast = isAnyHostActorHasActionChance;
			}
		}
		else
		{
			m_canNextToLast = true;
		}
		m_isWithdrawing = true;
		if (p1 && m_canNextToLast)
		{
			AddWithDrawInfo(m_withdrawTurnInfoList, EWithdrawCmdType.Last);
		}
		m_maxIndex = GetAllKeyCmdCount() - 1;
		if (m_mode == EWithdrawMode.StopSkipByIndex)
		{
			m_withdrawIndex = GetMainBattleCurCmdIndex() - 1;
			if (m_withdrawIndex < 0)
			{
				m_withdrawIndex = 0;
			}
		}
		else
		{
			m_withdrawIndex = m_maxIndex;
		}
		if (!p1 || !m_canNextToLast || m_mode == EWithdrawMode.StopSkipByIndex)
		{
			bool flag = m_context.isReplayReport && m_mode == EWithdrawMode.StopSkipByIndex;
			WithdrawInternal(p1: true, p2: false, !flag);
		}
	}

	public int GetCurTurnIndex()
	{
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var p, out var _))
		{
			return p.turnIndex;
		}
		return 0;
	}

	public int GetMaxTurnIndex()
	{
		if (m_withdrawTurnInfoList.Count > 0)
		{
			return m_withdrawTurnInfoList.get_Item(m_withdrawTurnInfoList.Count - 1).turnIndex;
		}
		return 0;
	}

	public int GetCurCmdIndex()
	{
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var p, out var p2))
		{
			return p.cmdList.IndexOf(p2) + 1;
		}
		return 0;
	}

	public int GetMaxCmdIndex()
	{
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var p, out var _))
		{
			return p.cmdList.Count;
		}
		return 0;
	}

	private bool TryGetCurWithdrawInfo(int p1, out WithdrawTurnInfo p2, out WithdrawCmdInfo p3)
	{
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
			{
				if (cmd.IsKeyCmd())
				{
					if (p1 <= 0)
					{
						p2 = withdrawTurnInfo;
						p3 = cmd;
						return true;
					}
					p1--;
				}
			}
		}
		p2 = null;
		p3 = null;
		return false;
	}

	private int GetWithdrawIndexByCmdIndex(int p1)
	{
		int num = 0;
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
			{
				if (cmd.cmdIndex == p1)
				{
					return num;
				}
				if (cmd.IsKeyCmd())
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetAllKeyCmdCount()
	{
		int num = 0;
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
			{
				if (cmd.IsKeyCmd())
				{
					num++;
				}
			}
		}
		return num;
	}

	public void AddWithdrawInfo(EWithdrawCmdType p1)
	{
		AddWithDrawInfo(m_withdrawTurnInfoList, p1);
	}

	private void ClearWithdrawInfo()
	{
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			withdrawTurnInfo.Release();
		}
		m_withdrawTurnInfoList.Clear();
	}

	private void AddWithDrawInfo(List<WithdrawTurnInfo> p1, EWithdrawCmdType p2, int p3 = 0)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int p4 = mainBattle._0024jad();
		int p5 = mainBattle._0024HWA().m_fightCmdList.Count + p3;
		AddWithDrawInfo(p1, p4, p5, p2);
	}

	private void AddWithDrawInfo(List<WithdrawTurnInfo> p1, int p2, int p3, EWithdrawCmdType p4)
	{
		GetTurnWithdrawInfo(p1, p2).AddCmd(p3, p4);
	}

	private WithdrawTurnInfo GetTurnWithdrawInfo(List<WithdrawTurnInfo> p1, int p2)
	{
		WithdrawTurnInfo withdrawTurnInfo = null;
		foreach (WithdrawTurnInfo item in p1)
		{
			if (item.turnIndex == p2)
			{
				withdrawTurnInfo = item;
				break;
			}
		}
		if (withdrawTurnInfo == null)
		{
			withdrawTurnInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawTurnInfo>();
			withdrawTurnInfo.turnIndex = p2;
			p1.Add(withdrawTurnInfo);
		}
		return withdrawTurnInfo;
	}

	public bool PreStep(bool p1)
	{
		m_withdrawIndex--;
		if (m_withdrawIndex < 0)
		{
			m_withdrawIndex = 0;
			return false;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		WithdrawInternal(p1);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
		return true;
	}

	public bool NextStep(bool p1)
	{
		m_withdrawIndex++;
		if (m_withdrawIndex > m_maxIndex)
		{
			m_withdrawIndex = m_maxIndex;
			return false;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		WithdrawInternal(p1, p2: false, p3: false);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
		return true;
	}

	public bool TryGetTargetTurnIndex(int p1, out int p2)
	{
		p2 = 0;
		WithdrawTurnInfo withdrawTurnInfo = null;
		foreach (WithdrawTurnInfo withdrawTurnInfo2 in m_withdrawTurnInfoList)
		{
			if (withdrawTurnInfo2.turnIndex == p1)
			{
				withdrawTurnInfo = withdrawTurnInfo2;
				break;
			}
		}
		if (withdrawTurnInfo == null)
		{
			return false;
		}
		foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
		{
			if (cmd.IsKeyCmd())
			{
				p2 = GetWithdrawIndexByCmdIndex(cmd.cmdIndex);
				return true;
			}
		}
		return false;
	}

	public bool TryGetPreTurnIndex(out int p1)
	{
		p1 = m_withdrawIndex;
		WithdrawTurnInfo withdrawTurnInfo = null;
		int num = -1;
		if (TryGetCurWithdrawInfo(p1, out var p2, out var _))
		{
			num = m_withdrawTurnInfoList.IndexOf(p2);
		}
		if (num <= 0)
		{
			if (p1 <= 0)
			{
				return false;
			}
			p1 = 0;
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			if (m_withdrawTurnInfoList.get_Item(num2).IsKeyTurn())
			{
				withdrawTurnInfo = m_withdrawTurnInfoList.get_Item(num2);
				break;
			}
		}
		if (withdrawTurnInfo != null)
		{
			for (int num3 = withdrawTurnInfo.cmdList.Count - 1; num3 >= 0; num3--)
			{
				if (withdrawTurnInfo.cmdList.get_Item(num3).IsKeyCmd())
				{
					p1 = GetWithdrawIndexByCmdIndex(withdrawTurnInfo.cmdList.get_Item(num3).cmdIndex);
					break;
				}
			}
		}
		return true;
	}

	public bool TryGetNextTurnIndex(out int p1)
	{
		p1 = m_withdrawIndex;
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var p2, out var _))
		{
			int num = m_withdrawTurnInfoList.IndexOf(p2);
			WithdrawTurnInfo withdrawTurnInfo = null;
			if (num + 1 >= m_withdrawTurnInfoList.Count)
			{
				if (p1 == m_maxIndex)
				{
					return false;
				}
				p1 = m_maxIndex;
			}
			else
			{
				for (int i = num + 1; i < m_withdrawTurnInfoList.Count; i++)
				{
					if (m_withdrawTurnInfoList.get_Item(i).IsKeyTurn())
					{
						withdrawTurnInfo = m_withdrawTurnInfoList.get_Item(i);
						break;
					}
				}
				if (withdrawTurnInfo != null)
				{
					for (int j = 0; j < withdrawTurnInfo.cmdList.Count; j++)
					{
						if (withdrawTurnInfo.cmdList.get_Item(j).IsKeyCmd())
						{
							p1 = GetWithdrawIndexByCmdIndex(withdrawTurnInfo.cmdList.get_Item(j).cmdIndex);
							break;
						}
					}
				}
			}
		}
		return true;
	}

	public bool PreTurn(bool p1)
	{
		if (TryGetPreTurnIndex(out var p2))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			m_isInWithChangeDrawTurn = true;
			m_withdrawIndex = p2;
			WithdrawInternal(p1);
			m_isInWithChangeDrawTurn = false;
			ProcessAfterWithDrawTurnEnd();
			stopwatch.Stop();
			Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
			return true;
		}
		return false;
	}

	public bool NextTurn(bool p1)
	{
		if (TryGetNextTurnIndex(out var p2))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			m_isInWithChangeDrawTurn = true;
			m_withdrawIndex = p2;
			WithdrawInternal(p1, p2: false, p3: false);
			m_isInWithChangeDrawTurn = false;
			ProcessAfterWithDrawTurnEnd();
			stopwatch.Stop();
			Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
			return true;
		}
		return false;
	}

	public void FirstStep(bool p1)
	{
		m_withdrawIndex = 0;
		WithdrawInternal(p1);
	}

	public void ResetStep(bool p1)
	{
		if (m_canNextToLast)
		{
			if (m_withdrawIndex != m_maxIndex || !p1)
			{
				m_withdrawIndex = m_maxIndex;
				WithdrawInternal(p1);
			}
		}
		else
		{
			WithdrawInternal(p1, p2: true);
		}
	}

	public void WithdrawToTargetTurn(int p1, bool p2)
	{
		if (p1 > GetMaxTurnIndex() || p1 < 0)
		{
			Debug.LogError($"WithdrawToTargetTurn 目标回合非法 targetTurnIndex:{p1}");
			return;
		}
		int p3 = 0;
		if (!TryGetTargetTurnIndex(p1, out p3))
		{
			Debug.LogError($"WithdrawToTargetTurn 目标回合非法 targetTurnIndex:{p1}");
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		m_withdrawIndex = p3;
		WithdrawInternal(p2);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
	}

	private void WithdrawInternal(bool p1, bool p2 = false, bool p3 = true)
	{
		if (m_mode == EWithdrawMode.CutCmdList)
		{
			int num = 0;
			m_context.battleRecord.m_fightCmdList.Clear();
			WithdrawTurnInfo p4;
			WithdrawCmdInfo p5;
			if (p2)
			{
				num = m_cmdList.Count;
			}
			else if (TryGetCurWithdrawInfo(m_withdrawIndex, out p4, out p5))
			{
				num = ((!p5.Check(EWithdrawCmdType.Last)) ? p5.cmdIndex : m_cmdList.Count);
			}
			for (int i = 0; i < num; i++)
			{
				m_context.battleRecord.m_fightCmdList.Add(m_cmdList.get_Item(i));
			}
		}
		else if (m_mode == EWithdrawMode.StopSkipByIndex)
		{
			BattleStaticVar.needPauseAfterReplayEnd = true;
		}
		HandleWithdraw(p1, p3);
	}

	private void HandleWithdraw(bool p1, bool p2 = true)
	{
		BattleLocalManager.Instance.IsReplaying = true;
		BattleLocalManager.Instance.needSkipPerform = p1;
		if (!p2 && Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			Singleton<BattleManager>.Instance.StartNextReplay(m_mode);
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(m_context, p1);
		}
	}

	public void EndWithdraw()
	{
		if (m_isWithdrawing)
		{
			m_isWithdrawing = false;
			ProcessAfterWithDrawTurnEnd();
			BattleSceneActorManager.Instance.ClearUnusedActorPool();
			ClearWithdrawInfo();
			Singleton<EventManager>.Instance._0024bOb(EventID.Update_BattleBgm);
		}
	}

	private void ProcessAfterWithDrawTurnEnd()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.WithDrawTurnEnd);
		if (Singleton<BattleModeHandler>.HasInstance)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
		BattleSceneActorManager.Instance.ShowOrHideAllSceneBlood(p1: true);
		BattleCardGameHelper.ProcessWhenWithdrawEnd();
	}
}
