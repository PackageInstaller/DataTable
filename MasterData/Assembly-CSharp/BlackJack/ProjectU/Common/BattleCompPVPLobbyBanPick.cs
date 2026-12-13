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

	private BanPickState _0024ys;

	protected int m_sequence;

	protected ControllerId m_firstHandControllerId = ControllerId.ControllerId_None;

	protected ControllerId m_secondHandControllerId = ControllerId.ControllerId_None;

	protected BattleCompFormationSetupPVPLobby m_compFormationSetup;

	protected BattleCompControllerPVPLobby m_compController;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompRecord m_compRecord;

	[CompilerGenerated]
	private Action _0024Ys;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024zs;

	[CompilerGenerated]
	private Action _0024Zs;

	[CompilerGenerated]
	private Action<ControllerId, int, int, long> _0024aS;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024AS;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024bS;

	[CompilerGenerated]
	private Action _0024BS;

	[CompilerGenerated]
	private Action<long, uint> _0024cS;

	[CompilerGenerated]
	private Action<ControllerId, long> _0024CS;

	[CompilerGenerated]
	private Action<ControllerId> _0024dS;

	[CompilerGenerated]
	private Action<ControllerId, List<int>, List<CharInstanceInfo>> _0024DS;

	protected readonly Dictionary<ControllerId, BanPickList> m_controllerIdBanPickInfos = new Dictionary<ControllerId, BanPickList>();

	protected uint m_playerBanPickTimeout;

	protected uint m_configBanPickTimeout;

	protected uint m_playerSetFirstActionTimeout;

	protected uint m_configSetFirstActionTimeout;

	protected uint m_playerUpdatePrepareTeamTimeout;

	protected uint m_configUpdatePrepareTeamTimeout;

	protected uint m_playerTeamInputDelayTime;

	private bool _0024eS = true;

	private long _0024ES;

	private List<BanPickInfo> _0024fS = new List<BanPickInfo>();

	private const int _0024FS = 10;

	private bool _0024gS;

	private BattleRecordBanPickExtraInfo _0024GS;

	private int _0024hS;

	private PVPLobbyBattleModeType _0024HS;

	public event Action EventOnBanPickTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Ys;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ys, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Ys;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ys, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnSetFirstActionTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024zs;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024zs;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Zs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Zs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, long> EventOnBanPickSequenceStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, long> action = _0024aS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, long> action = _0024aS;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnBanPickSequenceEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024AS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024AS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024AS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024AS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnPrePick
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024bS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024bS;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024BS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024BS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024BS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024BS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long, uint> EventOnSetFirstActionBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long, uint> action = _0024cS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long, uint> action = _0024cS;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, long> EventOnSetFirstActionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, long> action = _0024CS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, long> action = _0024CS;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnBanPickStageStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024dS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024dS;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>, List<CharInstanceInfo>> EventOnGetCharInstanceInfos
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024DS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024DS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024DS;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024DS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024Fzc()
	{
		bool result = base._0024Fzc();
		_0024HS = (PVPLobbyBattleModeType)m_owner._0024rzc(GameInitParamType.PVPLobby_BattleMode);
		_0024hS = m_owner._0024rzc(GameInitParamType.PVPLobby_BanpicGroupId);
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupPVPLobby;
		m_compController = m_owner._0024NyC() as BattleCompControllerPVPLobby;
		m_battleCompReferee = m_owner._0024SyC();
		m_compRecord = m_owner._0024tyC();
		_0024kNA();
		return result;
	}

	public override bool _0024FqC()
	{
		if (_0024ys != BanPickState.SetFirstAction)
		{
			_0024eNA();
		}
		return base._0024FqC();
	}

	private void _0024eNA()
	{
		BattleCamp battleCamp = m_owner._0024syC()._0024RVC();
		DebugUtility._0024Odb("InitFirstSecondHand, first:{0}", battleCamp);
		m_firstHandControllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		BanPickList value = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_firstHandControllerId, value);
		battleCamp = ((battleCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		m_secondHandControllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		BanPickList value2 = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_secondHandControllerId, value2);
	}

	public void _0024FSC()
	{
		if (_0024Zs != null)
		{
			_0024Zs();
		}
		if (_0024ys == BanPickState.SetFirstAction)
		{
			if (_0024cS != null)
			{
				long ticks = m_compFormationSetup._0024OnA().Ticks;
				_0024cS(ticks, m_playerSetFirstActionTimeout);
			}
		}
		else
		{
			long ticks2 = m_compFormationSetup._0024OnA().Ticks;
			_0024ENA(ticks2);
		}
	}

	private void _0024ENA(long _1)
	{
		_0024ys = BanPickState.StartBanPick;
		m_sequence = 1;
		if (_0024dS != null)
		{
			_0024dS(m_firstHandControllerId);
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
		_0024INA(sequenceByGroupId, _1);
	}

	public bool _0024gSC()
	{
		return _0024ys == BanPickState.EndBanPick;
	}

	public bool _0024GSC(ControllerId _1, int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.m_pickList.IndexOf(_1) >= 0;
	}

	public long _0024hSC()
	{
		return _0024ES;
	}

	public bool _0024zsC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		if (_0024ys != BanPickState.StartBanPick)
		{
			_1 = 8931;
			return false;
		}
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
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
			if (_0024HS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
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
		if (_0024HS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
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
						if (m_compFormationSetup._0024vSC(item2, list2, out var _))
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
			else if (!m_compFormationSetup._0024vSC(_1, _1, out _1))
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
			if (!m_compFormationSetup._0024vSC(controllerId, _1, out _1))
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

	public bool _0024ZsC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		if (!_0024zsC(_1, _1, _1, out _1))
		{
			return false;
		}
		bool flag = false;
		_1 = 0;
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
		if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
		{
			ControllerId controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			flag = ((_0024HS != PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus) ? _0024fNA(controllerId, _1, out _1) : _0024FNA(_1, controllerId, _1, out _1));
		}
		else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Pick)
		{
			if (_1 == 2)
			{
				flag = true;
			}
			else
			{
				flag = _0024gNA(_1, _1, out _1);
				List<CharInstanceInfo> list = new List<CharInstanceInfo>(_1);
				m_compFormationSetup._0024pnA(_1, list);
				m_compFormationSetup._0024xSC(_1, _1);
			}
		}
		if (_1 == 2)
		{
			if (flag && _0024bS != null)
			{
				_0024bS(_1, 2, _1);
			}
		}
		else
		{
			if (flag)
			{
				if (_0024AS != null)
				{
					_0024AS(_1, (int)sequenceByGroupId.BanpickType, _1);
				}
				BanPickInfo banPickInfo = new BanPickInfo
				{
					m_playerCtxKey = m_compFormationSetup._0024zSC(_1),
					m_banPickType = _1,
					m_round = m_sequence
				};
				banPickInfo.m_targetIds.AddRange(_1);
				_0024fS.Add(banPickInfo);
				m_sequence++;
				sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
				if (sequenceByGroupId == null)
				{
					DebugUtility._0024Odb("banpick finished, sequence id:{0}", m_sequence);
					_0024ES = _1;
					_0024HNA();
				}
				else
				{
					_0024INA(sequenceByGroupId, _1);
				}
				_0024GNA();
			}
			_0024lNA(_1, _1, _1);
		}
		return flag;
	}

	public bool _0024aSC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		_1 = ControllerId.ControllerId_None;
		_1 = 0;
		_1 = new List<int>();
		_1 = new List<CharInstanceInfo>();
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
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
		if (_0024HS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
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
				m_compFormationSetup._0024wSC(controllerId, sequenceByGroupId.BanpickCount, hashSet.ToList(), _1, _1);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024WSC(controllerId, sequenceByGroupId.BanpickCount, hashSet.ToList(), _1, _1);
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
				m_compFormationSetup._0024wSC(controllerId2, sequenceByGroupId.BanpickCount, list2, _1, _1);
			}
			else if (sequenceByGroupId.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024WSC(controllerId2, sequenceByGroupId.BanpickCount, list2, _1, _1);
			}
		}
		return true;
	}

	public int _0024ASC()
	{
		return m_sequence;
	}

	public IEnumerable<BanPickInfo> _0024bSC(string _1)
	{
		foreach (BanPickInfo item in _0024fS)
		{
			if (item.m_playerCtxKey == _1)
			{
				yield return item;
			}
		}
	}

	public bool _0024BSC(ControllerId _1, bool _1, out int _1)
	{
		if (_0024HS == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			_1 = 1080;
			return false;
		}
		if (_0024ys != BanPickState.SetFirstAction)
		{
			_1 = 1080;
			return false;
		}
		if (ControllerIdHelper._0024Beb(_1) != BattleCamp.Attack)
		{
			_1 = 1080;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cSC(ControllerId _1, bool _1, long _1, out int _1)
	{
		if (!_0024BSC(_1, _1, out _1))
		{
			return false;
		}
		IBattleCompRule battleCompRule = m_owner._0024syC();
		BattleCamp battleCamp = ((!_1) ? BattleCamp.Defend : BattleCamp.Attack);
		battleCompRule._0024sVC(battleCamp);
		_0024eNA();
		_0024ys = BanPickState.SetFirstAction;
		if (_0024CS != null)
		{
			DateTime dateTime = DateTime.Now.AddMilliseconds(m_playerUpdatePrepareTeamTimeout);
			_0024CS(m_firstHandControllerId, dateTime.Ticks);
		}
		_0024KNA(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024CSC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public string _0024DSC()
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024zSC(controllerId);
	}

	public bool _0024eSC()
	{
		return _0024ys > BanPickState.SetFirstAction;
	}

	public int _0024ESC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024fSC(ControllerId _1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
		if (_1 == controllerId)
		{
			return _1 == m_firstHandControllerId;
		}
		return false;
	}

	public bool _0024fNA(ControllerId _1, List<int> _1, out int _1)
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

	public bool _0024FNA(ControllerId _1, ControllerId _1, List<int> _1, out int _1)
	{
		foreach (int item in _1)
		{
			List<int> list = new List<int> { item };
			ControllerId key = _1;
			if (m_compFormationSetup._0024vSC(_1, list, out var _))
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

	public bool _0024gNA(ControllerId _1, List<int> _1, out int _1)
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

	protected void _0024GNA()
	{
		m_playerBanPickTimeout = 0u;
	}

	protected bool _0024hNA()
	{
		return m_configBanPickTimeout != 0;
	}

	protected void _0024HNA()
	{
		_0024ys = BanPickState.EndBanPick;
		if (_0024BS != null)
		{
			_0024BS();
		}
	}

	protected void _0024iNA(uint _1)
	{
		ConfigDataPeakArenaBanpickSequence sequenceByGroupId = ConfigDataPeakArenaBanpickSequence.GetSequenceByGroupId(_0024hS, m_sequence);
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
		if (m_compController._0024zzc(controllerId) == 0)
		{
			if (m_playerBanPickTimeout > m_configBanPickTimeout + m_playerTeamInputDelayTime && _0024Ys != null)
			{
				_0024gS = true;
				_0024Ys();
				_0024gS = false;
			}
			return;
		}
		uint num = 0u;
		if (_0024eS)
		{
			_0024eS = false;
			num = 10000u;
		}
		if (m_playerBanPickTimeout > m_configBanPickTimeout + num)
		{
			m_compController._0024th(controllerId, _1);
		}
	}

	private void _0024INA(ConfigDataPeakArenaBanpickSequence _1, long _1)
	{
		if (_1 != null && _0024aS != null)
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
			_0024aS(arg, (int)_1.BanpickType, _1.BanpickCount, _1);
		}
	}

	public override void _0024Gzc(uint _1)
	{
		if (m_compFormationSetup._0024TSC() && !m_battleCompReferee._0024mVC() && !_0024gS)
		{
			switch (_0024ys)
			{
			case BanPickState.SetFirstAction:
				_0024jNA(_1);
				break;
			case BanPickState.StartBanPick:
				_0024JNA(_1);
				break;
			}
		}
	}

	private void _0024jNA(uint _1)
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
		if (_0024zs != null)
		{
			ControllerId arg = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
			_0024zs(arg, arg2: true);
		}
	}

	private void _0024JNA(uint _1)
	{
		m_playerBanPickTimeout += _1;
		if (_0024hNA())
		{
			_0024iNA(_1);
		}
	}

	private void _0024kNA()
	{
		_0024GS = new BattleRecordBanPickExtraInfo();
		m_compRecord._0024VwC().m_extraInfo = _0024GS;
	}

	public void _0024HSC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		if (_0024GS == null)
		{
			return;
		}
		ControllerId controllerId = m_compFormationSetup._0024DMA(_1);
		if (controllerId == ControllerId.ControllerId_None || _0024GS.m_playerCharInfos.TryGetValue(controllerId, out var value))
		{
			return;
		}
		DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors, user id:{0}", _1);
		value = new List<BanPickSimpleCharInfo>();
		foreach (CharInstanceInfo item2 in _1)
		{
			BanPickSimpleCharInfo item = BanPickSimpleCharInfo._0024UDb(item2, CharInstanceInfoType.CharInstanceInfoType_SelfBox);
			value.Add(item);
			DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors for self, char id:{0}, skill id:{1}, passive skill id:{2}", item2.m_charId, ListExtensions.ToVisualString(item2.m_selectedSkillIds), ListExtensions.ToVisualString(item2.m_selectedPassiveSkillIds));
		}
		_0024GS.m_playerCharInfos.Add(controllerId, value);
	}

	private void _0024KNA(ControllerId _1, bool _1)
	{
		if (_0024GS != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.SetFirstAction,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1 ? 1 : 0);
			_0024GS.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024lNA(ControllerId _1, int _1, List<int> _1)
	{
		if (_0024GS != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.BanPick,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1);
			banPickCmd.m_paramList.AddRange(_1);
			_0024GS.m_banPickCmdList.Add(banPickCmd);
		}
	}
}
