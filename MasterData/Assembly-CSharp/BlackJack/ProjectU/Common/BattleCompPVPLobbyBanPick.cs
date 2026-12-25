using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompPVPLobbyBanPick(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompBanPick, IBattleCompBase, IBattleBanPick
{
	private enum BanPickState
	{
		None,
		SetFirstAction,
		StartBanPick,
		EndBanPick
	}

	protected class BanPickList
	{
		public List<int> m_banList = new List<int>();

		public List<int> m_pickList = new List<int>();
	}

	private BanPickState _0024mS;

	protected int m_sequence;

	protected ControllerId m_firstHandControllerId = ControllerId.ControllerId_None;

	protected ControllerId m_secondHandControllerId = ControllerId.ControllerId_None;

	protected BattleCompFormationSetupPVPLobby m_compFormationSetup;

	protected BattleCompControllerPVPLobby m_compController;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompRecord m_compRecord;

	[CompilerGenerated]
	private Action _0024MS;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024nS;

	[CompilerGenerated]
	private Action _0024NS;

	[CompilerGenerated]
	private Action<ControllerId, int, int, long> _0024oS;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024OS;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024pS;

	[CompilerGenerated]
	private Action _0024PS;

	[CompilerGenerated]
	private Action<long, uint> _0024qS;

	[CompilerGenerated]
	private Action<ControllerId, long> _0024QS;

	[CompilerGenerated]
	private Action<ControllerId> _0024rS;

	[CompilerGenerated]
	private Action<ControllerId, List<int>, List<CharInstanceInfo>> _0024RS;

	protected readonly Dictionary<ControllerId, BanPickList> m_controllerIdBanPickInfos = new Dictionary<ControllerId, BanPickList>();

	protected uint m_playerBanPickTimeout;

	protected uint m_configBanPickTimeout;

	protected uint m_playerSetFirstActionTimeout;

	protected uint m_configSetFirstActionTimeout;

	protected uint m_playerUpdatePrepareTeamTimeout;

	protected uint m_configUpdatePrepareTeamTimeout;

	protected uint m_playerTeamInputDelayTime;

	private bool _0024sS = true;

	private long _0024SS;

	private List<BanPickInfo> _0024tS = new List<BanPickInfo>();

	private const int _0024TS = 10;

	private bool _0024uS;

	private BattleRecordBanPickExtraInfo _0024US;

	private int _0024vS;

	private PVPLobbyBattleModeType _0024VS;

	public event Action EventOnBanPickTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024MS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024MS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnSetFirstActionTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024nS;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024nS;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024NS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024NS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, long> EventOnBanPickSequenceStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, long> action = _0024oS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, long> action = _0024oS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnBanPickSequenceEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024OS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024OS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnPrePick
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024pS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024pS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024PS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024PS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long, uint> EventOnSetFirstActionBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long, uint> action = _0024qS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long, uint> action = _0024qS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, long> EventOnSetFirstActionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, long> action = _0024QS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, long> action = _0024QS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnBanPickStageStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024rS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024rS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>, List<CharInstanceInfo>> EventOnGetCharInstanceInfos
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024RS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024RS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024WeC()
	{
		bool result = base._0024WeC();
		_0024VS = (PVPLobbyBattleModeType)m_owner._0024iEC(GameInitParamType.PVPLobby_BattleMode);
		_0024vS = m_owner._0024iEC(GameInitParamType.PVPLobby_BanpicGroupId);
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupPVPLobby;
		m_compController = m_owner._0024RDd() as BattleCompControllerPVPLobby;
		m_battleCompReferee = m_owner._0024WDd();
		m_compRecord = m_owner._0024xDd();
		_0024EoA();
		return result;
	}

	public override bool _0024IVC()
	{
		if (_0024mS != BanPickState.SetFirstAction)
		{
			_0024YNA();
		}
		return base._0024IVC();
	}

	private void _0024YNA()
	{
		BattleCamp battleCamp = m_owner._0024wDd()._0024Ubd();
		DebugUtility._0024VDb("InitFirstSecondHand, first:{0}", battleCamp);
		m_firstHandControllerId = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		BanPickList value = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_firstHandControllerId, value);
		battleCamp = ((battleCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		m_secondHandControllerId = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		BanPickList value2 = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_secondHandControllerId, value2);
	}

	public void _0024IyC()
	{
		if (_0024NS != null)
		{
			_0024NS();
		}
		if (_0024mS == BanPickState.SetFirstAction)
		{
			if (_0024qS != null)
			{
				long ticks = m_compFormationSetup._0024jNA().Ticks;
				_0024qS(ticks, m_playerSetFirstActionTimeout);
			}
		}
		else
		{
			long ticks2 = m_compFormationSetup._0024jNA().Ticks;
			_0024zNA(ticks2);
		}
	}

	private void _0024zNA(long p1)
	{
		_0024mS = BanPickState.StartBanPick;
		m_sequence = 1;
		if (_0024rS != null)
		{
			_0024rS(m_firstHandControllerId);
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
		_0024doA(sequenceByGroupId, p1);
	}

	public bool _0024jyC()
	{
		return _0024mS == BanPickState.EndBanPick;
	}

	public bool _0024JyC(ControllerId p1, int p2)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.m_pickList.IndexOf(p2) >= 0;
	}

	public long _0024kyC()
	{
		return _0024SS;
	}

	public bool _0024cyC(ControllerId p1, int p2, List<int> p3, out int p4)
	{
		if (_0024mS != BanPickState.StartBanPick)
		{
			p4 = 8931;
			return false;
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
		if (sequenceByGroupId == null)
		{
			p4 = 8932;
			return false;
		}
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			if (p1 != m_firstHandControllerId)
			{
				p4 = 8933;
				return false;
			}
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand && p1 != m_secondHandControllerId)
		{
			p4 = 8933;
			return false;
		}
		if (p2 == 2)
		{
			if (_0024VS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
			{
				p4 = 8934;
				return false;
			}
			if (sequenceByGroupId.BanpickType != BanpickType.BanpickType_Pick)
			{
				p4 = 8934;
				return false;
			}
			if (p3.Count > sequenceByGroupId.BanpickCount)
			{
				p4 = 8935;
				return false;
			}
			p4 = 0;
			return true;
		}
		if (p2 != (int)sequenceByGroupId.BanpickType)
		{
			p4 = 8934;
			return false;
		}
		if (p3.Count != sequenceByGroupId.BanpickCount)
		{
			p4 = 8935;
			return false;
		}
		if (_0024VS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				foreach (int item in p3)
				{
					List<int> p5 = new List<int> { item };
					bool flag = false;
					foreach (ControllerId item2 in list)
					{
						if (m_compFormationSetup._0024yyC(item2, p5, out var _))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						p4 = 8936;
						return false;
					}
				}
			}
			else if (!m_compFormationSetup._0024yyC(p1, p3, out p4))
			{
				return false;
			}
			foreach (ControllerId item3 in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item3, out var value))
				{
					p4 = 1044;
					return false;
				}
				foreach (int item4 in p3)
				{
					if (value.m_pickList.IndexOf(item4) >= 0)
					{
						p4 = 8938;
						return false;
					}
					if (value.m_banList.IndexOf(item4) >= 0)
					{
						p4 = 8937;
						return false;
					}
				}
			}
		}
		else
		{
			ControllerId controllerId = p1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_compFormationSetup._0024yyC(controllerId, p3, out p4))
			{
				return false;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				p4 = 1044;
				return false;
			}
			foreach (int item5 in p3)
			{
				if (value2.m_pickList.IndexOf(item5) >= 0)
				{
					p4 = 8938;
					return false;
				}
				if (value2.m_banList.IndexOf(item5) >= 0)
				{
					p4 = 8937;
					return false;
				}
			}
		}
		p4 = 0;
		return true;
	}

	public bool _0024CyC(ControllerId p1, int p2, List<int> p3, long p4, out int p5, ref List<CharInstanceInfo> p6)
	{
		if (!_0024cyC(p1, p2, p3, out p5))
		{
			return false;
		}
		bool flag = false;
		p5 = 0;
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
		if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
		{
			ControllerId controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			flag = ((_0024VS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus) ? _0024ZNA(controllerId, p3, out p5) : _0024aoA(p1, controllerId, p3, out p5));
		}
		else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
		{
			if (p2 == 2)
			{
				flag = true;
			}
			else
			{
				flag = _0024AoA(p1, p3, out p5);
				List<CharInstanceInfo> p7 = new List<CharInstanceInfo>(p6);
				m_compFormationSetup._0024JNA(p1, p7);
				m_compFormationSetup._0024aYC(p1, p3);
			}
		}
		if (p2 == 2)
		{
			if (flag && _0024pS != null)
			{
				_0024pS(p1, 2, p3);
			}
		}
		else
		{
			if (flag)
			{
				if (_0024OS != null)
				{
					_0024OS(p1, (int)sequenceByGroupId.BanpickType, p3);
				}
				BanPickInfo banPickInfo = new BanPickInfo
				{
					m_playerCtxKey = m_compFormationSetup._0024cYC(p1),
					m_banPickType = p2,
					m_round = m_sequence
				};
				banPickInfo.m_targetIds.AddRange(p3);
				_0024tS.Add(banPickInfo);
				m_sequence++;
				sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
				if (sequenceByGroupId == null)
				{
					DebugUtility._0024VDb("banpick finished, sequence id:{0}", m_sequence);
					_0024SS = p4;
					_0024coA();
				}
				else
				{
					_0024doA(sequenceByGroupId, p4);
				}
				_0024boA();
			}
			_0024FoA(p1, p2, p3);
		}
		return flag;
	}

	public bool _0024dyC(out ControllerId p1, out int p2, out List<int> p3, out List<CharInstanceInfo> p4)
	{
		p1 = ControllerId.ControllerId_None;
		p2 = 0;
		p3 = new List<int>();
		p4 = new List<CharInstanceInfo>();
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
		if (sequenceByGroupId == null)
		{
			return false;
		}
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			p1 = m_firstHandControllerId;
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			p1 = m_secondHandControllerId;
		}
		p2 = (int)sequenceByGroupId.BanpickType;
		if (_0024VS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			ControllerId p5 = p1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				p5 = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ControllerId item in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item, out var value))
				{
					return false;
				}
				foreach (int item2 in value.m_pickList.Concat(value.m_banList).ToList())
				{
					hashSet.Add(item2);
				}
			}
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024zyC(p5, sequenceByGroupId.BanpickCount, hashSet.ToList(), p3, p4);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024ZyC(p5, sequenceByGroupId.BanpickCount, hashSet.ToList(), p3, p4);
			}
		}
		else
		{
			ControllerId controllerId = p1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				return false;
			}
			List<int> p6 = value2.m_pickList.Concat(value2.m_banList).ToList();
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024zyC(controllerId, sequenceByGroupId.BanpickCount, p6, p3, p4);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024ZyC(controllerId, sequenceByGroupId.BanpickCount, p6, p3, p4);
			}
		}
		return true;
	}

	public int _0024DyC()
	{
		return m_sequence;
	}

	public IEnumerable<BanPickInfo> _0024eyC(string p1)
	{
		foreach (BanPickInfo item in _0024tS)
		{
			if (item.m_playerCtxKey == p1)
			{
				yield return item;
			}
		}
	}

	public bool _0024EyC(ControllerId p1, bool p2, out int p3)
	{
		if (_0024VS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			p3 = 1080;
			return false;
		}
		if (_0024mS != BanPickState.SetFirstAction)
		{
			p3 = 1080;
			return false;
		}
		if (ControllerIdHelper._0024IEb(p1) != BattleCamp.Attack)
		{
			p3 = 1080;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024fyC(ControllerId p1, bool p2, long p3, out int p4)
	{
		if (!_0024EyC(p1, p2, out p4))
		{
			return false;
		}
		IBattleCompRule battleCompRule = m_owner._0024wDd();
		BattleCamp p5 = ((!p2) ? BattleCamp.Defend : BattleCamp.Attack);
		battleCompRule._0024vbd(p5);
		_0024YNA();
		_0024mS = BanPickState.SetFirstAction;
		if (_0024QS != null)
		{
			DateTime dateTime = DateTime.Now.AddMilliseconds(m_playerUpdatePrepareTeamTimeout);
			_0024QS(m_firstHandControllerId, dateTime.Ticks);
		}
		_0024foA(p1, p2);
		p4 = 0;
		return true;
	}

	public bool _0024FyC(ControllerId p1, List<int> p2, out int p3)
	{
		p3 = 1081;
		return false;
	}

	public bool _0024gyC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		p4 = 1081;
		return false;
	}

	public string _0024GyC()
	{
		ControllerId p = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024cYC(p);
	}

	public bool _0024hyC()
	{
		return _0024mS > BanPickState.SetFirstAction;
	}

	public int _0024HyC(ControllerId p1)
	{
		return 0;
	}

	public bool _0024iyC(ControllerId p1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
		if (p1 == controllerId)
		{
			return p1 == m_firstHandControllerId;
		}
		return false;
	}

	public bool _0024ZNA(ControllerId p1, List<int> p2, out int p3)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			p3 = 1044;
			return false;
		}
		value.m_banList.AddRange(p2);
		p3 = 0;
		return true;
	}

	public bool _0024aoA(ControllerId p1, ControllerId p2, List<int> p3, out int p4)
	{
		foreach (int item in p3)
		{
			List<int> list = new List<int> { item };
			ControllerId key = p1;
			if (m_compFormationSetup._0024yyC(p2, list, out var _))
			{
				key = p2;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(key, out var value))
			{
				p4 = 1044;
				return false;
			}
			value.m_banList.AddRange(list);
		}
		p4 = 0;
		return true;
	}

	public bool _0024AoA(ControllerId p1, List<int> p2, out int p3)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			p3 = 1044;
			return false;
		}
		value.m_pickList.AddRange(p2);
		p3 = 0;
		return true;
	}

	protected void _0024boA()
	{
		m_playerBanPickTimeout = 0u;
	}

	protected bool _0024BoA()
	{
		return m_configBanPickTimeout != 0;
	}

	protected void _0024coA()
	{
		_0024mS = BanPickState.EndBanPick;
		if (_0024PS != null)
		{
			_0024PS();
		}
	}

	protected void _0024CoA(uint p1)
	{
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024vS, m_sequence);
		if (sequenceByGroupId == null)
		{
			return;
		}
		ControllerId p2 = ControllerId.ControllerId_None;
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			p2 = m_firstHandControllerId;
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			p2 = m_secondHandControllerId;
		}
		if (m_compController._0024qEC(p2) == 0)
		{
			if (m_playerBanPickTimeout > m_configBanPickTimeout + m_playerTeamInputDelayTime && _0024MS != null)
			{
				_0024uS = true;
				_0024MS();
				_0024uS = false;
			}
			return;
		}
		uint num = 0u;
		if (_0024sS)
		{
			_0024sS = false;
			num = 10000u;
		}
		if (m_playerBanPickTimeout > m_configBanPickTimeout + num)
		{
			m_compController._0024Th(p2, p1);
		}
	}

	private void _0024doA(ConfigDataPeakArenaBanpickSequence p1, long p2)
	{
		if (p1 != null && _0024oS != null)
		{
			ControllerId arg = ControllerId.ControllerId_None;
			if (p1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				arg = m_firstHandControllerId;
			}
			else if (p1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
			{
				arg = m_secondHandControllerId;
			}
			_0024oS(arg, (int)p1.BanpickType, p1.BanpickCount, p2);
		}
	}

	public override void _0024XeC(uint p1)
	{
		if (m_compFormationSetup._0024WyC() && !m_battleCompReferee._0024pbd() && !_0024uS)
		{
			switch (_0024mS)
			{
			case BanPickState.SetFirstAction:
				_0024DoA(p1);
				break;
			case BanPickState.StartBanPick:
				_0024eoA(p1);
				break;
			}
		}
	}

	private void _0024DoA(uint p1)
	{
		if (m_playerSetFirstActionTimeout == 0)
		{
			return;
		}
		if (m_playerSetFirstActionTimeout > p1)
		{
			m_playerSetFirstActionTimeout -= p1;
			return;
		}
		m_playerSetFirstActionTimeout = 0u;
		if (_0024nS != null)
		{
			ControllerId arg = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
			_0024nS(arg, arg2: true);
		}
	}

	private void _0024eoA(uint p1)
	{
		m_playerBanPickTimeout += p1;
		if (_0024BoA())
		{
			_0024CoA(p1);
		}
	}

	private void _0024EoA()
	{
		_0024US = new BattleRecordBanPickExtraInfo();
		m_compRecord._0024YBd().m_extraInfo = _0024US;
	}

	public void _0024KyC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		if (_0024US == null)
		{
			return;
		}
		ControllerId controllerId = m_compFormationSetup._0024yMA(p1);
		if (controllerId == ControllerId.ControllerId_None || _0024US.m_playerCharInfos.TryGetValue(controllerId, out var value))
		{
			return;
		}
		DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors, user id:{0}", p1);
		value = new List<BanPickSimpleCharInfo>();
		foreach (CharInstanceInfo item2 in p2)
		{
			BanPickSimpleCharInfo item = BanPickSimpleCharInfo._0024BEb(item2, CharInstanceInfoType.CharInstanceInfoType_SelfBox);
			value.Add(item);
			DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors for self, char id:{0}, skill id:{1}, passive skill id:{2}", item2.m_charId, ListExtensions.ToVisualString(item2.m_selectedSkillIds), ListExtensions.ToVisualString(item2.m_selectedPassiveSkillIds));
		}
		_0024US.m_playerCharInfos.Add(controllerId, value);
	}

	private void _0024foA(ControllerId p1, bool p2)
	{
		if (_0024US != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.SetFirstAction,
				m_controllerId = p1
			};
			banPickCmd.m_paramList.Add(p2 ? 1 : 0);
			_0024US.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024FoA(ControllerId p1, int p2, List<int> p3)
	{
		if (_0024US != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.BanPick,
				m_controllerId = p1
			};
			banPickCmd.m_paramList.Add(p2);
			banPickCmd.m_paramList.AddRange(p3);
			_0024US.m_banPickCmdList.Add(banPickCmd);
		}
	}
}
