using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompPVPLobbyBanPick(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompBanPick, IBattleCompBase, IBattleBanPick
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

	private BanPickState _0024cS;

	protected int m_sequence;

	protected ControllerId m_firstHandControllerId = ControllerId.ControllerId_None;

	protected ControllerId m_secondHandControllerId = ControllerId.ControllerId_None;

	protected BattleCompFormationSetupPVPLobby m_compFormationSetup;

	protected BattleCompControllerPVPLobby m_compController;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompRecord m_compRecord;

	[CompilerGenerated]
	private Action _0024CS;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024dS;

	[CompilerGenerated]
	private Action _0024DS;

	[CompilerGenerated]
	private Action<ControllerId, int, int, long> _0024eS;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024ES;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024fS;

	[CompilerGenerated]
	private Action _0024FS;

	[CompilerGenerated]
	private Action<long, uint> _0024gS;

	[CompilerGenerated]
	private Action<ControllerId, long> _0024GS;

	[CompilerGenerated]
	private Action<ControllerId> _0024hS;

	[CompilerGenerated]
	private Action<ControllerId, List<int>, List<CharInstanceInfo>> _0024HS;

	protected readonly Dictionary<ControllerId, BanPickList> m_controllerIdBanPickInfos = new Dictionary<ControllerId, BanPickList>();

	protected uint m_playerBanPickTimeout;

	protected uint m_configBanPickTimeout;

	protected uint m_playerSetFirstActionTimeout;

	protected uint m_configSetFirstActionTimeout;

	protected uint m_playerUpdatePrepareTeamTimeout;

	protected uint m_configUpdatePrepareTeamTimeout;

	protected uint m_playerTeamInputDelayTime;

	private bool _0024iS = true;

	private long _0024IS;

	private List<BanPickInfo> _0024jS = new List<BanPickInfo>();

	private const int _0024JS = 10;

	private bool _0024kS;

	private BattleRecordBanPickExtraInfo _0024KS;

	private int _0024lS;

	private PVPLobbyBattleModeType _0024LS;

	public event Action EventOnBanPickTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024CS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024CS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnSetFirstActionTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024dS;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024dS;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024DS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024DS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024DS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024DS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, long> EventOnBanPickSequenceStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, long> action = _0024eS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, long> action = _0024eS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnBanPickSequenceEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024ES;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ES, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024ES;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ES, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnPrePick
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024fS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024fS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024FS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024FS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long, uint> EventOnSetFirstActionBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long, uint> action = _0024gS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long, uint> action = _0024gS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, long> EventOnSetFirstActionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, long> action = _0024GS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, long> action = _0024GS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnBanPickStageStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024hS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024hS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>, List<CharInstanceInfo>> EventOnGetCharInstanceInfos
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024HS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024HS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024BDC()
	{
		bool result = base._0024BDC();
		_0024LS = (PVPLobbyBattleModeType)m_owner._0024nDC(GameInitParamType.PVPLobby_BattleMode);
		_0024lS = m_owner._0024nDC(GameInitParamType.PVPLobby_BanpicGroupId);
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupPVPLobby;
		m_compController = m_owner._0024PCd() as BattleCompControllerPVPLobby;
		m_battleCompReferee = m_owner._0024UCd();
		m_compRecord = m_owner._0024vCd();
		_0024ONA();
		return result;
	}

	public override bool _0024iUC()
	{
		if (_0024cS != BanPickState.SetFirstAction)
		{
			_0024INA();
		}
		return base._0024iUC();
	}

	private void _0024INA()
	{
		BattleCamp battleCamp = m_owner._0024uCd()._0024Tad();
		DebugUtility._0024qdb("InitFirstSecondHand, first:{0}", battleCamp);
		m_firstHandControllerId = BattleTeamControllerHelper._0024Beb(battleCamp, 0);
		BanPickList value = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_firstHandControllerId, value);
		battleCamp = ((battleCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		m_secondHandControllerId = BattleTeamControllerHelper._0024Beb(battleCamp, 0);
		BanPickList value2 = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_secondHandControllerId, value2);
	}

	public void _0024ixC()
	{
		if (_0024DS != null)
		{
			_0024DS();
		}
		if (_0024cS == BanPickState.SetFirstAction)
		{
			if (_0024gS != null)
			{
				long ticks = m_compFormationSetup._0024tnA().Ticks;
				_0024gS(ticks, m_playerSetFirstActionTimeout);
			}
		}
		else
		{
			long ticks2 = m_compFormationSetup._0024tnA().Ticks;
			_0024jNA(ticks2);
		}
	}

	private void _0024jNA(long _1)
	{
		_0024cS = BanPickState.StartBanPick;
		m_sequence = 1;
		if (_0024hS != null)
		{
			_0024hS(m_firstHandControllerId);
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
		_0024nNA(sequenceByGroupId, _1);
	}

	public bool _0024IxC()
	{
		return _0024cS == BanPickState.EndBanPick;
	}

	public bool _0024jxC(ControllerId _1, int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.m_pickList.IndexOf(_1) >= 0;
	}

	public long _0024JxC()
	{
		return _0024IS;
	}

	public bool _0024BxC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		if (_0024cS != BanPickState.StartBanPick)
		{
			_1 = 8931;
			return false;
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
		if (sequenceByGroupId == null)
		{
			_1 = 8932;
			return false;
		}
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			if (_1 != m_firstHandControllerId)
			{
				_1 = 8933;
				return false;
			}
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand && _1 != m_secondHandControllerId)
		{
			_1 = 8933;
			return false;
		}
		if (_1 == 2)
		{
			if (_0024LS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
			{
				_1 = 8934;
				return false;
			}
			if (sequenceByGroupId.BanpickType != BanpickType.BanpickType_Pick)
			{
				_1 = 8934;
				return false;
			}
			if (_1.Count > sequenceByGroupId.BanpickCount)
			{
				_1 = 8935;
				return false;
			}
			_1 = 0;
			return true;
		}
		if (_1 != (int)sequenceByGroupId.BanpickType)
		{
			_1 = 8934;
			return false;
		}
		if (_1.Count != sequenceByGroupId.BanpickCount)
		{
			_1 = 8935;
			return false;
		}
		if (_0024LS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				foreach (int item in _1)
				{
					List<int> list2 = new List<int> { item };
					bool flag = false;
					foreach (ControllerId item2 in list)
					{
						if (m_compFormationSetup._0024XxC(item2, list2, out var _))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						_1 = 8936;
						return false;
					}
				}
			}
			else if (!m_compFormationSetup._0024XxC(_1, _1, out _1))
			{
				return false;
			}
			foreach (ControllerId item3 in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item3, out var value))
				{
					_1 = 1044;
					return false;
				}
				foreach (int item4 in _1)
				{
					if (value.m_pickList.IndexOf(item4) >= 0)
					{
						_1 = 8938;
						return false;
					}
					if (value.m_banList.IndexOf(item4) >= 0)
					{
						_1 = 8937;
						return false;
					}
				}
			}
		}
		else
		{
			ControllerId controllerId = _1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_compFormationSetup._0024XxC(controllerId, _1, out _1))
			{
				return false;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				_1 = 1044;
				return false;
			}
			foreach (int item5 in _1)
			{
				if (value2.m_pickList.IndexOf(item5) >= 0)
				{
					_1 = 8938;
					return false;
				}
				if (value2.m_banList.IndexOf(item5) >= 0)
				{
					_1 = 8937;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024cxC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		if (!_0024BxC(_1, _1, _1, out _1))
		{
			return false;
		}
		bool flag = false;
		_1 = 0;
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
		if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
		{
			ControllerId controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			flag = ((_0024LS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus) ? _0024JNA(controllerId, _1, out _1) : _0024kNA(_1, controllerId, _1, out _1));
		}
		else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
		{
			if (_1 == 2)
			{
				flag = true;
			}
			else
			{
				flag = _0024KNA(_1, _1, out _1);
				List<CharInstanceInfo> list = new List<CharInstanceInfo>(_1);
				m_compFormationSetup._0024TnA(_1, list);
				m_compFormationSetup._0024ZxC(_1, _1);
			}
		}
		if (_1 == 2)
		{
			if (flag && _0024fS != null)
			{
				_0024fS(_1, 2, _1);
			}
		}
		else
		{
			if (flag)
			{
				if (_0024ES != null)
				{
					_0024ES(_1, (int)sequenceByGroupId.BanpickType, _1);
				}
				BanPickInfo banPickInfo = new BanPickInfo
				{
					m_playerCtxKey = m_compFormationSetup._0024BXC(_1),
					m_banPickType = _1,
					m_round = m_sequence
				};
				banPickInfo.m_targetIds.AddRange(_1);
				_0024jS.Add(banPickInfo);
				m_sequence++;
				sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
				if (sequenceByGroupId == null)
				{
					DebugUtility._0024qdb("banpick finished, sequence id:{0}", m_sequence);
					_0024IS = _1;
					_0024mNA();
				}
				else
				{
					_0024nNA(sequenceByGroupId, _1);
				}
				_0024lNA();
			}
			_0024PNA(_1, _1, _1);
		}
		return flag;
	}

	public bool _0024CxC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		_1 = ControllerId.ControllerId_None;
		_1 = 0;
		_1 = new List<int>();
		_1 = new List<CharInstanceInfo>();
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
		if (sequenceByGroupId == null)
		{
			return false;
		}
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			_1 = m_firstHandControllerId;
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			_1 = m_secondHandControllerId;
		}
		_1 = (int)sequenceByGroupId.BanpickType;
		if (_0024LS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			ControllerId controllerId = _1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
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
				m_compFormationSetup._0024YxC(controllerId, sequenceByGroupId.BanpickCount, hashSet.ToList(), _1, _1);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024zxC(controllerId, sequenceByGroupId.BanpickCount, hashSet.ToList(), _1, _1);
			}
		}
		else
		{
			ControllerId controllerId2 = _1;
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId2 = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId2, out var value2))
			{
				return false;
			}
			List<int> list2 = value2.m_pickList.Concat(value2.m_banList).ToList();
			if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024YxC(controllerId2, sequenceByGroupId.BanpickCount, list2, _1, _1);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024zxC(controllerId2, sequenceByGroupId.BanpickCount, list2, _1, _1);
			}
		}
		return true;
	}

	public int _0024dxC()
	{
		return m_sequence;
	}

	public IEnumerable<BanPickInfo> _0024DxC(string _1)
	{
		foreach (BanPickInfo item in _0024jS)
		{
			if (item.m_playerCtxKey == _1)
			{
				yield return item;
			}
		}
	}

	public bool _0024exC(ControllerId _1, bool _1, out int _1)
	{
		if (_0024LS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			_1 = 1080;
			return false;
		}
		if (_0024cS != BanPickState.SetFirstAction)
		{
			_1 = 1080;
			return false;
		}
		if (ControllerIdHelper._0024deb(_1) != BattleCamp.Attack)
		{
			_1 = 1080;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ExC(ControllerId _1, bool _1, long _1, out int _1)
	{
		if (!_0024exC(_1, _1, out _1))
		{
			return false;
		}
		IBattleCompRule battleCompRule = m_owner._0024uCd();
		BattleCamp battleCamp = ((!_1) ? BattleCamp.Defend : BattleCamp.Attack);
		battleCompRule._0024uad(battleCamp);
		_0024INA();
		_0024cS = BanPickState.SetFirstAction;
		if (_0024GS != null)
		{
			DateTime dateTime = DateTime.Now.AddMilliseconds(m_playerUpdatePrepareTeamTimeout);
			_0024GS(m_firstHandControllerId, dateTime.Ticks);
		}
		_0024pNA(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024fxC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public bool _0024FxC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public string _0024gxC()
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024BXC(controllerId);
	}

	public bool _0024GxC()
	{
		return _0024cS > BanPickState.SetFirstAction;
	}

	public int _0024hxC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024HxC(ControllerId _1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(BattleCamp.Attack, 0);
		if (_1 == controllerId)
		{
			return _1 == m_firstHandControllerId;
		}
		return false;
	}

	public bool _0024JNA(ControllerId _1, List<int> _1, out int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			_1 = 1044;
			return false;
		}
		value.m_banList.AddRange(_1);
		_1 = 0;
		return true;
	}

	public bool _0024kNA(ControllerId _1, ControllerId _1, List<int> _1, out int _1)
	{
		foreach (int item in _1)
		{
			List<int> list = new List<int> { item };
			ControllerId key = _1;
			if (m_compFormationSetup._0024XxC(_1, list, out var _))
			{
				key = _1;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(key, out var value))
			{
				_1 = 1044;
				return false;
			}
			value.m_banList.AddRange(list);
		}
		_1 = 0;
		return true;
	}

	public bool _0024KNA(ControllerId _1, List<int> _1, out int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			_1 = 1044;
			return false;
		}
		value.m_pickList.AddRange(_1);
		_1 = 0;
		return true;
	}

	protected void _0024lNA()
	{
		m_playerBanPickTimeout = 0u;
	}

	protected bool _0024LNA()
	{
		return m_configBanPickTimeout != 0;
	}

	protected void _0024mNA()
	{
		_0024cS = BanPickState.EndBanPick;
		if (_0024FS != null)
		{
			_0024FS();
		}
	}

	protected void _0024MNA(uint _1)
	{
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024lS, m_sequence);
		if (sequenceByGroupId == null)
		{
			return;
		}
		ControllerId controllerId = ControllerId.ControllerId_None;
		if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			controllerId = m_firstHandControllerId;
		}
		else if (sequenceByGroupId.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			controllerId = m_secondHandControllerId;
		}
		if (m_compController._0024vDC(controllerId) == 0)
		{
			if (m_playerBanPickTimeout > m_configBanPickTimeout + m_playerTeamInputDelayTime && _0024CS != null)
			{
				_0024kS = true;
				_0024CS();
				_0024kS = false;
			}
			return;
		}
		uint num = 0u;
		if (_0024iS)
		{
			_0024iS = false;
			num = 10000u;
		}
		if (m_playerBanPickTimeout > m_configBanPickTimeout + num)
		{
			m_compController._0024Th(controllerId, _1);
		}
	}

	private void _0024nNA(ConfigDataPeakArenaBanpickSequence _1, long _1)
	{
		if (_1 != null && _0024eS != null)
		{
			ControllerId arg = ControllerId.ControllerId_None;
			if (_1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				arg = m_firstHandControllerId;
			}
			else if (_1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
			{
				arg = m_secondHandControllerId;
			}
			_0024eS(arg, (int)_1.BanpickType, _1.BanpickCount, _1);
		}
	}

	public override void _0024CDC(uint _1)
	{
		if (m_compFormationSetup._0024wxC() && !m_battleCompReferee._0024oad() && !_0024kS)
		{
			switch (_0024cS)
			{
			case BanPickState.SetFirstAction:
				_0024NNA(_1);
				break;
			case BanPickState.StartBanPick:
				_0024oNA(_1);
				break;
			}
		}
	}

	private void _0024NNA(uint _1)
	{
		if (m_playerSetFirstActionTimeout == 0)
		{
			return;
		}
		if (m_playerSetFirstActionTimeout > _1)
		{
			m_playerSetFirstActionTimeout -= _1;
			return;
		}
		m_playerSetFirstActionTimeout = 0u;
		if (_0024dS != null)
		{
			ControllerId arg = BattleTeamControllerHelper._0024Beb(BattleCamp.Attack, 0);
			_0024dS(arg, arg2: true);
		}
	}

	private void _0024oNA(uint _1)
	{
		m_playerBanPickTimeout += _1;
		if (_0024LNA())
		{
			_0024MNA(_1);
		}
	}

	private void _0024ONA()
	{
		_0024KS = new BattleRecordBanPickExtraInfo();
		m_compRecord._0024XAd().m_extraInfo = _0024KS;
	}

	public void _0024kxC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		if (_0024KS == null)
		{
			return;
		}
		ControllerId controllerId = m_compFormationSetup._0024iMA(_1);
		if (controllerId == ControllerId.ControllerId_None || _0024KS.m_playerCharInfos.TryGetValue(controllerId, out var value))
		{
			return;
		}
		DebugUtility._0024qdb("SaveBattleRecordPlayerStaticActors, user id:{0}", _1);
		value = new List<BanPickSimpleCharInfo>();
		foreach (CharInstanceInfo item2 in _1)
		{
			BanPickSimpleCharInfo item = BanPickSimpleCharInfo._0024wDb(item2, CharInstanceInfoType.CharInstanceInfoType_SelfBox);
			value.Add(item);
			DebugUtility._0024qdb("SaveBattleRecordPlayerStaticActors for self, char id:{0}, skill id:{1}, passive skill id:{2}", item2.m_charId, ListExtensions.ToVisualString(item2.m_selectedSkillIds), ListExtensions.ToVisualString(item2.m_selectedPassiveSkillIds));
		}
		_0024KS.m_playerCharInfos.Add(controllerId, value);
	}

	private void _0024pNA(ControllerId _1, bool _1)
	{
		if (_0024KS != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.SetFirstAction,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1 ? 1 : 0);
			_0024KS.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024PNA(ControllerId _1, int _1, List<int> _1)
	{
		if (_0024KS != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.BanPick,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1);
			banPickCmd.m_paramList.AddRange(_1);
			_0024KS.m_banPickCmdList.Add(banPickCmd);
		}
	}
}
