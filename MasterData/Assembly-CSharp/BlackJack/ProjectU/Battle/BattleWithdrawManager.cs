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

		public void AddCmd(int _1, EWithdrawCmdType _1)
		{
			WithdrawCmdInfo withdrawCmdInfo = null;
			foreach (WithdrawCmdInfo cmd in cmdList)
			{
				if (cmd.cmdIndex == _1)
				{
					withdrawCmdInfo = cmd;
					break;
				}
			}
			if (withdrawCmdInfo == null)
			{
				withdrawCmdInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawCmdInfo>();
				withdrawCmdInfo.cmdIndex = _1;
				cmdList.Add(withdrawCmdInfo);
			}
			withdrawCmdInfo.Add(_1);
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

		public void Add(EWithdrawCmdType _1)
		{
			m_flag |= (byte)(1 << (int)_1);
		}

		public bool Check(EWithdrawCmdType _1)
		{
			return (m_flag & (byte)(1 << (int)_1)) > 0;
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
			if (TryGetPreTurnIndex(out var ))
			{
				return  != m_withdrawIndex;
			}
			return false;
		}
	}

	public bool canNextTurn
	{
		get
		{
			if (TryGetNextTurnIndex(out var ))
			{
				return  != m_withdrawIndex;
			}
			return false;
		}
	}

	public int lastFocusActorId
	{
		get
		{
			if (TryGetCurWithdrawInfo(m_withdrawIndex, out var _, out var _2))
			{
				FightCmd valueSafely = m_cmdList.GetValueSafely(_2.cmdIndex);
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
					foreach (FightCmd fightCmd in mainBattle._0024NwA().m_fightCmdList)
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
					BattleRecord battleRecord = mainBattle._0024NwA();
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
				if (allActorByTeam.get_Item(i)._0024Vtb())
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
			IBattleCompRebuild battleCompRebuild = Singleton<BattleManager>.Instance.mainBattle._0024xCd();
			if (battleCompRebuild != null)
			{
				return battleCompRebuild._0024ZBd();
			}
		}
		return -1;
	}

	public void StartWithdraw(bool _1 = true, EWithdrawMode _1 = EWithdrawMode.CutCmdList)
	{
		m_mode = _1;
		m_needRecordCurrent = _1;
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
				m_context.arenaBattleId = battle4PVEArena._0024VYA();
				m_context.isAutoBattle = battle4PVEArena._0024iCd();
			}
			m_context.battleRecord = mainBattle._0024NwA()._0024ehd();
			m_context.battleType = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024iJd();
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
		if (_1 && m_canNextToLast)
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
		if (!_1 || !m_canNextToLast || m_mode == EWithdrawMode.StopSkipByIndex)
		{
			bool flag = m_context.isReplayReport && m_mode == EWithdrawMode.StopSkipByIndex;
			WithdrawInternal(_1: true, _1: false, !flag);
		}
	}

	public int GetCurTurnIndex()
	{
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var , out var _))
		{
			return .turnIndex;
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
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var , out var _2))
		{
			return .cmdList.IndexOf(_2) + 1;
		}
		return 0;
	}

	public int GetMaxCmdIndex()
	{
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var , out var _))
		{
			return .cmdList.Count;
		}
		return 0;
	}

	private bool TryGetCurWithdrawInfo(int _1, out WithdrawTurnInfo _1, out WithdrawCmdInfo _1)
	{
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
			{
				if (cmd.IsKeyCmd())
				{
					if (_1 <= 0)
					{
						_1 = withdrawTurnInfo;
						_1 = cmd;
						return true;
					}
					_1--;
				}
			}
		}
		_1 = null;
		_1 = null;
		return false;
	}

	private int GetWithdrawIndexByCmdIndex(int _1)
	{
		int num = 0;
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			foreach (WithdrawCmdInfo cmd in withdrawTurnInfo.cmdList)
			{
				if (cmd.cmdIndex == _1)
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

	public void AddWithdrawInfo(EWithdrawCmdType _1)
	{
		AddWithDrawInfo(m_withdrawTurnInfoList, _1);
	}

	private void ClearWithdrawInfo()
	{
		foreach (WithdrawTurnInfo withdrawTurnInfo in m_withdrawTurnInfoList)
		{
			withdrawTurnInfo.Release();
		}
		m_withdrawTurnInfoList.Clear();
	}

	private void AddWithDrawInfo(List<WithdrawTurnInfo> _1, EWithdrawCmdType _1, int _1 = 0)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int num = mainBattle._0024izC();
		int num2 = mainBattle._0024NwA().m_fightCmdList.Count + _1;
		AddWithDrawInfo(_1, num, num2, _1);
	}

	private void AddWithDrawInfo(List<WithdrawTurnInfo> _1, int _1, int _1, EWithdrawCmdType _1)
	{
		GetTurnWithdrawInfo(_1, _1).AddCmd(_1, _1);
	}

	private WithdrawTurnInfo GetTurnWithdrawInfo(List<WithdrawTurnInfo> _1, int _1)
	{
		WithdrawTurnInfo withdrawTurnInfo = null;
		foreach (WithdrawTurnInfo item in _1)
		{
			if (item.turnIndex == _1)
			{
				withdrawTurnInfo = item;
				break;
			}
		}
		if (withdrawTurnInfo == null)
		{
			withdrawTurnInfo = Singleton<ClassPoolManager>.Instance.Fetch<WithdrawTurnInfo>();
			withdrawTurnInfo.turnIndex = _1;
			_1.Add(withdrawTurnInfo);
		}
		return withdrawTurnInfo;
	}

	public bool PreStep(bool _1)
	{
		m_withdrawIndex--;
		if (m_withdrawIndex < 0)
		{
			m_withdrawIndex = 0;
			return false;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		WithdrawInternal(_1);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
		return true;
	}

	public bool NextStep(bool _1)
	{
		m_withdrawIndex++;
		if (m_withdrawIndex > m_maxIndex)
		{
			m_withdrawIndex = m_maxIndex;
			return false;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		WithdrawInternal(_1, false, false);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
		return true;
	}

	public bool TryGetTargetTurnIndex(int _1, out int _1)
	{
		_1 = 0;
		WithdrawTurnInfo withdrawTurnInfo = null;
		foreach (WithdrawTurnInfo withdrawTurnInfo2 in m_withdrawTurnInfoList)
		{
			if (withdrawTurnInfo2.turnIndex == _1)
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
				_1 = GetWithdrawIndexByCmdIndex(cmd.cmdIndex);
				return true;
			}
		}
		return false;
	}

	public bool TryGetPreTurnIndex(out int _1)
	{
		_1 = m_withdrawIndex;
		WithdrawTurnInfo withdrawTurnInfo = null;
		int num = -1;
		if (TryGetCurWithdrawInfo(_1, out var _2, out var _))
		{
			num = m_withdrawTurnInfoList.IndexOf(_2);
		}
		if (num <= 0)
		{
			if (_1 <= 0)
			{
				return false;
			}
			_1 = 0;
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
					_1 = GetWithdrawIndexByCmdIndex(withdrawTurnInfo.cmdList.get_Item(num3).cmdIndex);
					break;
				}
			}
		}
		return true;
	}

	public bool TryGetNextTurnIndex(out int _1)
	{
		_1 = m_withdrawIndex;
		if (TryGetCurWithdrawInfo(m_withdrawIndex, out var _2, out var _))
		{
			int num = m_withdrawTurnInfoList.IndexOf(_2);
			WithdrawTurnInfo withdrawTurnInfo = null;
			if (num + 1 >= m_withdrawTurnInfoList.Count)
			{
				if (_1 == m_maxIndex)
				{
					return false;
				}
				_1 = m_maxIndex;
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
							_1 = GetWithdrawIndexByCmdIndex(withdrawTurnInfo.cmdList.get_Item(j).cmdIndex);
							break;
						}
					}
				}
			}
		}
		return true;
	}

	public bool PreTurn(bool _1)
	{
		if (TryGetPreTurnIndex(out var _2))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			m_isInWithChangeDrawTurn = true;
			m_withdrawIndex = _2;
			WithdrawInternal(_1);
			m_isInWithChangeDrawTurn = false;
			ProcessAfterWithDrawTurnEnd();
			stopwatch.Stop();
			Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
			return true;
		}
		return false;
	}

	public bool NextTurn(bool _1)
	{
		if (TryGetNextTurnIndex(out var _2))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			m_isInWithChangeDrawTurn = true;
			m_withdrawIndex = _2;
			WithdrawInternal(_1, false, false);
			m_isInWithChangeDrawTurn = false;
			ProcessAfterWithDrawTurnEnd();
			stopwatch.Stop();
			Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
			return true;
		}
		return false;
	}

	public void FirstStep(bool _1)
	{
		m_withdrawIndex = 0;
		WithdrawInternal(_1);
	}

	public void ResetStep(bool _1)
	{
		if (m_canNextToLast)
		{
			if (m_withdrawIndex != m_maxIndex || !_1)
			{
				m_withdrawIndex = m_maxIndex;
				WithdrawInternal(_1);
			}
		}
		else
		{
			WithdrawInternal(_1, _1: true);
		}
	}

	public void WithdrawToTargetTurn(int _1, bool _1)
	{
		if (_1 > GetMaxTurnIndex() || _1 < 0)
		{
			Debug.LogError($"WithdrawToTargetTurn 目标回合非法 targetTurnIndex:{_1}");
			return;
		}
		int _2 = 0;
		if (!TryGetTargetTurnIndex(_1, out _2))
		{
			Debug.LogError($"WithdrawToTargetTurn 目标回合非法 targetTurnIndex:{_1}");
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		m_isInWithChangeDrawTurn = true;
		m_withdrawIndex = _2;
		WithdrawInternal(_1);
		m_isInWithChangeDrawTurn = false;
		ProcessAfterWithDrawTurnEnd();
		stopwatch.Stop();
		Debug.Log($"本次悔棋耗时: {stopwatch.ElapsedMilliseconds}毫秒");
	}

	private void WithdrawInternal(bool _1, bool _1 = false, bool _1 = true)
	{
		if (m_mode == EWithdrawMode.CutCmdList)
		{
			int num = 0;
			m_context.battleRecord.m_fightCmdList.Clear();
			WithdrawTurnInfo _2;
			WithdrawCmdInfo _3;
			if (_1)
			{
				num = m_cmdList.Count;
			}
			else if (TryGetCurWithdrawInfo(m_withdrawIndex, out _2, out _3))
			{
				num = ((!_3.Check(EWithdrawCmdType.Last)) ? _3.cmdIndex : m_cmdList.Count);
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
		HandleWithdraw(_1, _1);
	}

	private void HandleWithdraw(bool _1, bool _1 = true)
	{
		BattleLocalManager.Instance.IsReplaying = true;
		BattleLocalManager.Instance.needSkipPerform = _1;
		if (!_1 && Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			Singleton<BattleManager>.Instance.StartNextReplay(m_mode);
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(m_context, _1);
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
			Singleton<EventManager>.Instance._0024vNb(EventID.Update_BattleBgm);
		}
	}

	private void ProcessAfterWithDrawTurnEnd()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.WithDrawTurnEnd);
		if (Singleton<BattleModeHandler>.HasInstance)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
		BattleSceneActorManager.Instance.ShowOrHideAllSceneBlood(_1: true);
		BattleCardGameHelper.ProcessWhenWithdrawEnd();
	}
}
