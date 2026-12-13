using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPLobby(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetup4MultiPlayer(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private int _0024Ms;

	private List<ControllerId> _0024ns = new List<ControllerId>();

	private DateTime _0024Ns = DateTime.MinValue;

	private DateTime _0024os = DateTime.MinValue;

	private int _0024Os;

	private bool _0024ps;

	private Random _0024Ps;

	private IBattleCompBanPick _0024qs;

	private IBattleCompFightBase _0024Qs;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024rs = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private BattleRecordPVPGradeExtraInfo _0024Rs;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024qs = m_owner._0024bdd();
		_0024rnA(_1: true);
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024ns.AddRange(m_controllerId2UserId.Keys);
		_0024Ps = new Random(m_compBasicCtx._0024HDC());
		_0024Qs = m_owner._0024TCd();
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
		_0024rnA(_1: false);
		return true;
	}

	private void _0024rnA(bool _1)
	{
		BattleRecord battleRecord = m_compRecord._0024XAd();
		if (_1)
		{
			if (_0024qs == null)
			{
				_0024Rs = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024Rs;
			}
		}
		else if (_0024qs != null)
		{
			_0024Rs = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024CDC(uint _1)
	{
		if (_0024ps)
		{
			_0024ps = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024RnA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Os > 0)
		{
			_0024Os -= (int)_1;
			if (_0024Os <= 0)
			{
				switch (_0024ns.Count)
				{
				case 2:
					if (m_owner._0024nDC(GameInitParamType.PVPLobby_BattleMode) != 1)
					{
						foreach (ControllerId item in new List<ControllerId>(_0024ns))
						{
							_0024rMA(item);
						}
					}
					else
					{
						_0024Qs._0024jZC(6026);
					}
					break;
				case 1:
				{
					ControllerId controllerId = _0024ns.get_Item(0);
					_0024RnA(controllerId);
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

	protected override void _0024WXC()
	{
		if (_0024qs == null)
		{
			if (_0024Ms == 0)
			{
				_0024Ms = 1;
				base._0024WXC();
			}
			else
			{
				if (_0024Ms != 1)
				{
					return;
				}
				_0024Ms = 2;
				BattleTeamPlayer battleTeamPlayer = null;
				foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
				{
					if (!_0024gXC(curWorkingTeam._0024oHA()))
					{
						if (curWorkingTeam._0024NHA() == BattleCamp.Attack)
						{
							battleTeamPlayer = curWorkingTeam;
							break;
						}
						battleTeamPlayer = curWorkingTeam;
					}
				}
				if (battleTeamPlayer != null)
				{
					_0024PMA(battleTeamPlayer._0024oHA());
				}
			}
		}
		else
		{
			base._0024WXC();
		}
	}

	private void _0024RnA(ControllerId _1)
	{
		_0024rMA(_1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024MUC(_1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024lIA(_1: true);
			battleTeamPlayer._0024mIA(_0024snA());
		}
	}

	private uint _0024snA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Ps.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024UXC(BattleTeamPlayer _1)
	{
		_0024VxC(_1._0024oHA(), 0L, out var _);
		return base._0024UXC(_1);
	}

	private void _0024SnA(ControllerId _1, bool _1)
	{
		if (_1)
		{
			((BattleTeamPlayer)m_compActorContainer._0024MUC(_1))?._0024mIA(0u);
		}
	}

	public override int _0024xxC(ControllerId _1)
	{
		DateTime dateTime = _0024tnA();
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
		if (_0024qs != null)
		{
			_1 = 8939;
			return false;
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

	public override bool _0024nXC(ControllerId _1, int _1, out int _1)
	{
		if (_0024qs != null)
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
		if (m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer && _0024Rs != null)
		{
			_0024Rs._0024hEb(battleTeamPlayer._0024EIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024VxC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024ns.IndexOf(_1);
		if (num != -1)
		{
			_0024ns.RemoveAt(num);
		}
		if (_0024wxC())
		{
			_0024qMA();
			if (_0024Ns == DateTime.MinValue && _1 != 0L)
			{
				_0024Ns = new DateTime(_1);
			}
		}
		if (_0024os == DateTime.MinValue && _1 != 0L)
		{
			_0024os = new DateTime(_1);
		}
		if (_0024yMA(_1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024MUC(_1))?._0024lIA(_1: false);
		}
		return true;
	}

	public override bool _0024wxC()
	{
		return !_0024ns.Any();
	}

	public new long _0024aXC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024Ns != DateTime.MinValue)
			{
				return _0024Ns.Ticks - battleBase._0024vXA();
			}
			if (_0024os != DateTime.MinValue)
			{
				return _0024os.Ticks - battleBase._0024vXA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024WxC()
	{
		return _0024ns;
	}

	protected override bool _0024eXC(ControllerId _1, int _1)
	{
		if (_0024qs != null)
		{
			return _0024qs._0024jxC(_1, _1);
		}
		return true;
	}

	protected override bool _0024kXC(ControllerId _1, CharInstanceInfo _1)
	{
		if (_0024qs != null && !_0024qs._0024jxC(_1, _1.m_charId))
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
			CharInstanceInfo charInstanceInfo = _0024unA(_1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024Qdb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", _1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024fMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			_0024KMA(_1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024qdb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024AFC(), battleActorPlayer._0024MIC(), battleActorPose.Value.m_location, _1);
			DebugUtility._0024qdb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override int _0024zXC()
	{
		return m_owner._0024nDC(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public override int _0024ZXC()
	{
		return m_owner._0024nDC(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public DateTime _0024tnA()
	{
		return _0024Ns;
	}

	public void _0024TnA(ControllerId _1, List<CharInstanceInfo> _1)
	{
		if (!_0024rs.TryGetValue(_1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024rs.Add(_1, value);
		}
		value.AddRange(_1);
	}

	private CharInstanceInfo _0024unA(ControllerId _1, int _1)
	{
		if (!_0024rs.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public CharInstanceInfo _0024UnA(ControllerId _1, int _1)
	{
		return _0024eMA(_1, _1);
	}
}
