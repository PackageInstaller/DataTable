using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPeakArena(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetup4MultiPlayer(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024vs = new List<ControllerId>();

	private DateTime _0024Vs = DateTime.MinValue;

	private DateTime _0024ws = DateTime.MinValue;

	private int _0024Ws;

	private bool _0024xs;

	private Random _0024Xs;

	private IBattleCompBanPick _0024ys;

	private IBattleCompFightBase _0024Ys;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024zs = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024Zs = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private readonly List<CharInstanceInfo> _0024aS = new List<CharInstanceInfo>();

	private int _0024AS;

	private BattleRecordPVPGradeExtraInfo _0024bS;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024ys = m_owner._0024bdd();
		_0024wnA(_1: true);
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024vs.AddRange(m_controllerId2UserId.Keys);
		_0024Xs = new Random(m_compBasicCtx._0024HDC());
		_0024Ys = m_owner._0024TCd();
		if (m_compController is BattleCompController battleCompController)
		{
			battleCompController.EventOnControllerConnectStatusUpdate += (ControllerId controllerId, bool flag) =>
			{
				if (flag)
				{
					((BattleTeamPlayer)m_compActorContainer._0024MUC(controllerId))?._0024mIA(0u);
				}
			};
		}
		_0024wnA(_1: false);
		return true;
	}

	private void _0024wnA(bool _1)
	{
		BattleRecord battleRecord = m_compRecord._0024XAd();
		if (_1)
		{
			if (_0024ys == null)
			{
				_0024bS = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024bS;
			}
		}
		else if (_0024ys != null)
		{
			_0024bS = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024CDC(uint _1)
	{
		if (_0024xs)
		{
			_0024xs = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024WnA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ws > 0)
		{
			_0024Ws -= (int)_1;
			if (_0024Ws <= 0)
			{
				switch (_0024vs.Count)
				{
				case 2:
					if (m_owner is Battle4PeakArena battle4PeakArena)
					{
						int num = battle4PeakArena._0024Sed();
						if (m_owner._0024MDC()._0024Geb() || m_owner._0024MDC()._0024heb())
						{
							if (num._0024keb())
							{
								_0024Ys._0024jZC(6026);
								break;
							}
							foreach (ControllerId item in new List<ControllerId>(_0024vs))
							{
								_0024rMA(item);
							}
						}
						else if (battle4PeakArena._0024Sed()._0024jeb())
						{
							foreach (ControllerId item2 in new List<ControllerId>(_0024vs))
							{
								_0024rMA(item2);
							}
						}
						else
						{
							_0024Ys._0024jZC(6026);
						}
					}
					else
					{
						_0024Ys._0024jZC(6026);
					}
					break;
				case 1:
				{
					ControllerId controllerId = _0024vs.get_Item(0);
					_0024WnA(controllerId);
					break;
				}
				}
			}
		}
		if (_0024wxC())
		{
			base._0024CDC(_1);
		}
	}

	private void _0024WnA(ControllerId _1)
	{
		_0024rMA(_1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024MUC(_1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024lIA(_1: true);
			battleTeamPlayer._0024mIA(_0024xnA());
		}
	}

	private uint _0024xnA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Xs.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024UXC(BattleTeamPlayer _1)
	{
		_0024VxC(_1._0024oHA(), 0L, out var _);
		return base._0024UXC(_1);
	}

	private void _0024XnA(ControllerId _1, bool _1)
	{
		if (_1)
		{
			((BattleTeamPlayer)m_compActorContainer._0024MUC(_1))?._0024mIA(0u);
		}
	}

	public override int _0024xxC(ControllerId _1)
	{
		DateTime dateTime = _0024YnA();
		if (dateTime == DateTime.MinValue)
		{
			return 0;
		}
		if (!m_controllerIdConfirmTimes.TryGetValue(_1, out var value))
		{
			return 0;
		}
		if (value == DateTime.MinValue)
		{
			return 0;
		}
		return (int)value.Subtract(dateTime).TotalMilliseconds;
	}

	public override bool _0024jXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (_0024ys != null)
		{
			_1 = 8939;
			return false;
		}
		if (_1._0024RFb())
		{
			BattleGrid battleGrid = m_compMap._0024AeC(_1);
			if (battleGrid != null && (!(battleGrid._0024JH() is BattleActorPlayer battleActorPlayer) || !battleActorPlayer._0024Nj()) && _0024ynA(_1) >= _0024AS)
			{
				_1 = 8975;
				return false;
			}
		}
		return base._0024jXC(_1, _1, _1, out _1);
	}

	public override bool _0024AyC(ControllerId _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		BattleActorPlayer battleActorPlayer = battleTeamPlayer._0024FIA(_1.m_charId);
		if (battleActorPlayer != null && battleActorPlayer._0024mI().SourceFrom == _1.SourceFrom)
		{
			_1 = 1011;
			return false;
		}
		return true;
	}

	private int _0024ynA(ControllerId _1)
	{
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		if (battleTeamPlayer == null)
		{
			return 0;
		}
		int num = 0;
		foreach (BattleActorBase item in battleTeamPlayer._0024JHA())
		{
			if (item is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024Nj())
			{
				num++;
			}
		}
		return num;
	}

	public override bool _0024nXC(ControllerId _1, int _1, out int _1)
	{
		if (_0024ys != null)
		{
			_1 = 8940;
			return false;
		}
		return base._0024nXC(_1, _1, out _1);
	}

	public override bool _0024KXC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!base._0024KXC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer && _0024bS != null)
		{
			_0024bS._0024hEb(battleTeamPlayer._0024EIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024VxC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024vs.IndexOf(_1);
		if (num != -1)
		{
			_0024vs.RemoveAt(num);
		}
		if (_0024wxC())
		{
			_0024qMA();
			if (_0024Vs == DateTime.MinValue && _1 != 0L)
			{
				_0024Vs = new DateTime(_1);
			}
		}
		if (_0024ws == DateTime.MinValue && _1 != 0L)
		{
			_0024ws = new DateTime(_1);
		}
		if (_0024yMA(_1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024MUC(_1))?._0024lIA(_1: false);
		}
		return true;
	}

	public override bool _0024wxC()
	{
		return !_0024vs.Any();
	}

	public new long _0024aXC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024Vs != DateTime.MinValue)
			{
				return _0024Vs.Ticks - battleBase._0024vXA();
			}
			if (_0024ws != DateTime.MinValue)
			{
				return _0024ws.Ticks - battleBase._0024vXA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024WxC()
	{
		return _0024vs;
	}

	protected override bool _0024eXC(ControllerId _1, int _1)
	{
		if (_0024ys != null)
		{
			return _0024ys._0024jxC(_1, _1);
		}
		return true;
	}

	protected override bool _0024kXC(ControllerId _1, CharInstanceInfo _1)
	{
		if (_0024ys != null && !_0024ys._0024jxC(_1, _1.m_charId))
		{
			return false;
		}
		return base._0024kXC(_1, _1);
	}

	public override void _0024ZxC(ControllerId _1, List<int> _1)
	{
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024lUC(_1);
		if (battleTeamPlayer == null)
		{
			DebugUtility._0024rdb("ForceFormationMembers get null team for: {0}", _1);
			return;
		}
		List<int> list = _0024SxC(_1);
		foreach (int item in _1)
		{
			if (list.IndexOf(item) >= 0)
			{
				continue;
			}
			BattleActorPose? battleActorPose = _0024tMA(_1);
			if (!battleActorPose.HasValue)
			{
				DebugUtility._0024Qdb("ForceFormationMembers, failed to find pos for controllerId:{0}", _1);
				continue;
			}
			CharInstanceInfo charInstanceInfo = _0024ZnA(_1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024Qdb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", _1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024fMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			bool flag = _0024ANA(_1, item);
			battleActorPlayer._0024oj(flag);
			_0024KMA(_1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024qdb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024AFC(), battleActorPlayer._0024MIC(), battleActorPose.Value.m_location, _1);
			DebugUtility._0024qdb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override void _0024xXC(List<CharInstanceInfo> _1, int _1)
	{
		if (_0024aS.Count <= 0)
		{
			_0024aS.AddRange(_1);
			_0024AS = _1;
		}
	}

	public override List<CharInstanceInfo> _0024XXC()
	{
		return _0024aS;
	}

	public override CharInstanceInfo _0024yXC(int _1)
	{
		return _0024aS.Find((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public override int _0024YXC()
	{
		return _0024AS;
	}

	public DateTime _0024YnA()
	{
		return _0024Vs;
	}

	public void _0024znA(ControllerId _1, List<CharInstanceInfo> _1)
	{
		if (!_0024zs.TryGetValue(_1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024zs.Add(_1, value);
		}
		value.AddRange(_1);
	}

	private CharInstanceInfo _0024ZnA(ControllerId _1, int _1)
	{
		if (!_0024zs.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public void _0024aNA(string _1, List<CharInstanceInfo> _1)
	{
		ControllerId controllerId = _0024iMA(_1);
		if (controllerId != ControllerId.ControllerId_None)
		{
			_0024Zs.set_Item(controllerId, _1);
		}
	}

	public bool _0024ANA(ControllerId _1, int _1)
	{
		if (!_0024Zs.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1) != null;
	}

	public CharInstanceInfo _0024bNA(ControllerId _1, int _1)
	{
		return _0024eMA(_1, _1);
	}

	public CharInstanceInfo _0024BNA(ControllerId _1, int _1)
	{
		return null;
	}

	public void _0024cNA(ControllerId _1, List<int> _1)
	{
	}
}
