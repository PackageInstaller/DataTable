using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPLobby(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetup4MultiPlayer(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private int _0024Is;

	private List<ControllerId> _0024js = new List<ControllerId>();

	private DateTime _0024Js = DateTime.MinValue;

	private DateTime _0024ks = DateTime.MinValue;

	private int _0024Ks;

	private bool _0024ls;

	private Random _0024Ls;

	private IBattleCompBanPick _0024ms;

	private IBattleCompFightBase _0024Ms;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024ns = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private BattleRecordPVPGradeExtraInfo _0024Ns;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024ms = m_owner._0024zyC();
		_0024MnA(_1: true);
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024js.AddRange(m_controllerId2UserId.Keys);
		_0024Ls = new Random(m_compBasicCtx._0024Lzc());
		_0024Ms = m_owner._0024RyC();
		if (m_compController is BattleCompController battleCompController)
		{
			battleCompController.EventOnControllerConnectStatusUpdate += (ControllerId controllerId, bool flag) =>
			{
				if (flag)
				{
					((BattleTeamPlayer)m_compActorContainer._0024kqC(controllerId))?._0024qIA(0u);
				}
			};
		}
		_0024MnA(_1: false);
		return true;
	}

	private void _0024MnA(bool _1)
	{
		BattleRecord battleRecord = m_compRecord._0024VwC();
		if (_1)
		{
			if (_0024ms == null)
			{
				_0024Ns = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024Ns;
			}
		}
		else if (_0024ms != null)
		{
			_0024Ns = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024Gzc(uint _1)
	{
		if (_0024ls)
		{
			_0024ls = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024nnA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ks > 0)
		{
			_0024Ks -= (int)_1;
			if (_0024Ks <= 0)
			{
				switch (_0024js.Count)
				{
				case 2:
					if (m_owner._0024rzc(GameInitParamType.PVPLobby_BattleMode) != 1)
					{
						foreach (ControllerId item in new List<ControllerId>(_0024js))
						{
							_0024MMA(item);
						}
					}
					else
					{
						_0024Ms._0024hvC(6026);
					}
					break;
				case 1:
				{
					ControllerId controllerId = _0024js.get_Item(0);
					_0024nnA(controllerId);
					break;
				}
				}
			}
		}
		if (_0024TSC())
		{
			base._0024Gzc(_1);
		}
	}

	protected override void _0024utC()
	{
		if (_0024ms == null)
		{
			if (_0024Is == 0)
			{
				_0024Is = 1;
				base._0024utC();
			}
			else
			{
				if (_0024Is != 1)
				{
					return;
				}
				_0024Is = 2;
				BattleTeamPlayer battleTeamPlayer = null;
				foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
				{
					if (!_0024DtC(curWorkingTeam._0024rHA()))
					{
						if (curWorkingTeam._0024QHA() == BattleCamp.Attack)
						{
							battleTeamPlayer = curWorkingTeam;
							break;
						}
						battleTeamPlayer = curWorkingTeam;
					}
				}
				if (battleTeamPlayer != null)
				{
					_0024lMA(battleTeamPlayer._0024rHA());
				}
			}
		}
		else
		{
			base._0024utC();
		}
	}

	private void _0024nnA(ControllerId _1)
	{
		_0024MMA(_1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024kqC(_1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024pIA(_1: true);
			battleTeamPlayer._0024qIA(_0024NnA());
		}
	}

	private uint _0024NnA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Ls.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024stC(BattleTeamPlayer _1)
	{
		_0024tSC(_1._0024rHA(), 0L, out var _);
		return base._0024stC(_1);
	}

	private void _0024onA(ControllerId _1, bool _1)
	{
		if (_1)
		{
			((BattleTeamPlayer)m_compActorContainer._0024kqC(_1))?._0024qIA(0u);
		}
	}

	public override int _0024USC(ControllerId _1)
	{
		DateTime dateTime = _0024OnA();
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

	public override bool _0024GtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (_0024ms != null)
		{
			_1 = 8939;
			return false;
		}
		return base._0024GtC(_1, _1, _1, out _1);
	}

	public override bool _0024ytC(ControllerId _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		BattleActorPlayer battleActorPlayer = battleTeamPlayer._0024JIA(_1.m_charId);
		if (battleActorPlayer != null && battleActorPlayer._0024mI().SourceFrom == _1.SourceFrom)
		{
			_1 = 1011;
			return false;
		}
		return true;
	}

	public override bool _0024KtC(ControllerId _1, int _1, out int _1)
	{
		if (_0024ms != null)
		{
			_1 = 8940;
			return false;
		}
		return base._0024KtC(_1, _1, out _1);
	}

	public override bool _0024itC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!base._0024itC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer && _0024Ns != null)
		{
			_0024Ns._0024FEb(battleTeamPlayer._0024IIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024tSC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024js.IndexOf(_1);
		if (num != -1)
		{
			_0024js.RemoveAt(num);
		}
		if (_0024TSC())
		{
			_0024LMA();
			if (_0024Js == DateTime.MinValue && _1 != 0L)
			{
				_0024Js = new DateTime(_1);
			}
		}
		if (_0024ks == DateTime.MinValue && _1 != 0L)
		{
			_0024ks = new DateTime(_1);
		}
		if (_0024TMA(_1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024kqC(_1))?._0024pIA(_1: false);
		}
		return true;
	}

	public override bool _0024TSC()
	{
		return !_0024js.Any();
	}

	public new long _0024XSC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024Js != DateTime.MinValue)
			{
				return _0024Js.Ticks - battleBase._0024TXA();
			}
			if (_0024ks != DateTime.MinValue)
			{
				return _0024ks.Ticks - battleBase._0024TXA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024uSC()
	{
		return _0024js;
	}

	protected override bool _0024BtC(ControllerId _1, int _1)
	{
		if (_0024ms != null)
		{
			return _0024ms._0024GSC(_1, _1);
		}
		return true;
	}

	protected override bool _0024HtC(ControllerId _1, CharInstanceInfo _1)
	{
		if (_0024ms != null && !_0024ms._0024GSC(_1, _1.m_charId))
		{
			return false;
		}
		return base._0024HtC(_1, _1);
	}

	public override void _0024xSC(ControllerId _1, List<int> _1)
	{
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024IqC(_1);
		if (battleTeamPlayer == null)
		{
			DebugUtility._0024Pdb("ForceFormationMembers get null team for: {0}", _1);
			return;
		}
		List<int> list = _0024qSC(_1);
		foreach (int item in _1)
		{
			if (list.IndexOf(item) >= 0)
			{
				continue;
			}
			BattleActorPose? battleActorPose = _0024OMA(_1);
			if (!battleActorPose.HasValue)
			{
				DebugUtility._0024pdb("ForceFormationMembers, failed to find pos for controllerId:{0}", _1);
				continue;
			}
			CharInstanceInfo charInstanceInfo = _0024PnA(_1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024pdb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", _1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024AMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			_0024gMA(_1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024Odb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024EbC(), battleActorPlayer._0024QeC(), battleActorPose.Value.m_location, _1);
			DebugUtility._0024Odb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override int _0024WtC()
	{
		return m_owner._0024rzc(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public override int _0024xtC()
	{
		return m_owner._0024rzc(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public DateTime _0024OnA()
	{
		return _0024Js;
	}

	public void _0024pnA(ControllerId _1, List<CharInstanceInfo> _1)
	{
		if (!_0024ns.TryGetValue(_1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024ns.Add(_1, value);
		}
		value.AddRange(_1);
	}

	private CharInstanceInfo _0024PnA(ControllerId _1, int _1)
	{
		if (!_0024ns.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public CharInstanceInfo _0024qnA(ControllerId _1, int _1)
	{
		return _0024ZmA(_1, _1);
	}
}
