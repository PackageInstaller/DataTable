using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPeakArena(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetup4MultiPlayer(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024rs = new List<ControllerId>();

	private DateTime _0024Rs = DateTime.MinValue;

	private DateTime _0024ss = DateTime.MinValue;

	private int _0024Ss;

	private bool _0024ts;

	private Random _0024Ts;

	private IBattleCompBanPick _0024us;

	private IBattleCompFightBase _0024Us;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024vs = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024Vs = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private readonly List<CharInstanceInfo> _0024ws = new List<CharInstanceInfo>();

	private int _0024Ws;

	private BattleRecordPVPGradeExtraInfo _0024xs;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024us = m_owner._0024zyC();
		_0024RnA(_1: true);
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024rs.AddRange(m_controllerId2UserId.Keys);
		_0024Ts = new Random(m_compBasicCtx._0024Lzc());
		_0024Us = m_owner._0024RyC();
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
		_0024RnA(_1: false);
		return true;
	}

	private void _0024RnA(bool _1)
	{
		BattleRecord battleRecord = m_compRecord._0024VwC();
		if (_1)
		{
			if (_0024us == null)
			{
				_0024xs = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024xs;
			}
		}
		else if (_0024us != null)
		{
			_0024xs = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024Gzc(uint _1)
	{
		if (_0024ts)
		{
			_0024ts = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024snA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ss > 0)
		{
			_0024Ss -= (int)_1;
			if (_0024Ss <= 0)
			{
				switch (_0024rs.Count)
				{
				case 2:
					if (m_owner is Battle4PeakArena battle4PeakArena)
					{
						int num = battle4PeakArena._0024QZC();
						if (m_owner._0024Qzc()._0024feb() || m_owner._0024Qzc()._0024Feb())
						{
							if (num._0024Ieb())
							{
								_0024Us._0024hvC(6026);
								break;
							}
							foreach (ControllerId item in new List<ControllerId>(_0024rs))
							{
								_0024MMA(item);
							}
						}
						else if (battle4PeakArena._0024QZC()._0024Heb())
						{
							foreach (ControllerId item2 in new List<ControllerId>(_0024rs))
							{
								_0024MMA(item2);
							}
						}
						else
						{
							_0024Us._0024hvC(6026);
						}
					}
					else
					{
						_0024Us._0024hvC(6026);
					}
					break;
				case 1:
				{
					ControllerId controllerId = _0024rs.get_Item(0);
					_0024snA(controllerId);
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

	private void _0024snA(ControllerId _1)
	{
		_0024MMA(_1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024kqC(_1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024pIA(_1: true);
			battleTeamPlayer._0024qIA(_0024SnA());
		}
	}

	private uint _0024SnA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Ts.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024stC(BattleTeamPlayer _1)
	{
		_0024tSC(_1._0024rHA(), 0L, out var _);
		return base._0024stC(_1);
	}

	private void _0024tnA(ControllerId _1, bool _1)
	{
		if (_1)
		{
			((BattleTeamPlayer)m_compActorContainer._0024kqC(_1))?._0024qIA(0u);
		}
	}

	public override int _0024USC(ControllerId _1)
	{
		DateTime dateTime = _0024unA();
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
		if (_0024us != null)
		{
			_1 = 8939;
			return false;
		}
		if (_1._0024pFb())
		{
			BattleGrid battleGrid = m_compMap._0024fZc(_1);
			if (battleGrid != null && (!(battleGrid._0024jH() is BattleActorPlayer battleActorPlayer) || !battleActorPlayer._0024Nj()) && _0024TnA(_1) >= _0024Ws)
			{
				_1 = 8975;
				return false;
			}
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

	private int _0024TnA(ControllerId _1)
	{
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		if (battleTeamPlayer == null)
		{
			return 0;
		}
		int num = 0;
		foreach (BattleActorBase item in battleTeamPlayer._0024MHA())
		{
			if (item is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024Nj())
			{
				num++;
			}
		}
		return num;
	}

	public override bool _0024KtC(ControllerId _1, int _1, out int _1)
	{
		if (_0024us != null)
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
		if (m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer && _0024xs != null)
		{
			_0024xs._0024FEb(battleTeamPlayer._0024IIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024tSC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024rs.IndexOf(_1);
		if (num != -1)
		{
			_0024rs.RemoveAt(num);
		}
		if (_0024TSC())
		{
			_0024LMA();
			if (_0024Rs == DateTime.MinValue && _1 != 0L)
			{
				_0024Rs = new DateTime(_1);
			}
		}
		if (_0024ss == DateTime.MinValue && _1 != 0L)
		{
			_0024ss = new DateTime(_1);
		}
		if (_0024TMA(_1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024kqC(_1))?._0024pIA(_1: false);
		}
		return true;
	}

	public override bool _0024TSC()
	{
		return !_0024rs.Any();
	}

	public new long _0024XSC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024Rs != DateTime.MinValue)
			{
				return _0024Rs.Ticks - battleBase._0024TXA();
			}
			if (_0024ss != DateTime.MinValue)
			{
				return _0024ss.Ticks - battleBase._0024TXA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024uSC()
	{
		return _0024rs;
	}

	protected override bool _0024BtC(ControllerId _1, int _1)
	{
		if (_0024us != null)
		{
			return _0024us._0024GSC(_1, _1);
		}
		return true;
	}

	protected override bool _0024HtC(ControllerId _1, CharInstanceInfo _1)
	{
		if (_0024us != null && !_0024us._0024GSC(_1, _1.m_charId))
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
			CharInstanceInfo charInstanceInfo = _0024vnA(_1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024pdb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", _1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024AMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			bool flag = _0024wnA(_1, item);
			battleActorPlayer._0024oj(flag);
			_0024gMA(_1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024Odb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024EbC(), battleActorPlayer._0024QeC(), battleActorPose.Value.m_location, _1);
			DebugUtility._0024Odb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override void _0024UtC(List<CharInstanceInfo> _1, int _1)
	{
		if (_0024ws.Count <= 0)
		{
			_0024ws.AddRange(_1);
			_0024Ws = _1;
		}
	}

	public override List<CharInstanceInfo> _0024vtC()
	{
		return _0024ws;
	}

	public override CharInstanceInfo _0024VtC(int _1)
	{
		return _0024ws.Find((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public override int _0024wtC()
	{
		return _0024Ws;
	}

	public DateTime _0024unA()
	{
		return _0024Rs;
	}

	public void _0024UnA(ControllerId _1, List<CharInstanceInfo> _1)
	{
		if (!_0024vs.TryGetValue(_1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024vs.Add(_1, value);
		}
		value.AddRange(_1);
	}

	private CharInstanceInfo _0024vnA(ControllerId _1, int _1)
	{
		if (!_0024vs.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1);
	}

	public void _0024VnA(string _1, List<CharInstanceInfo> _1)
	{
		ControllerId controllerId = _0024DMA(_1);
		if (controllerId != ControllerId.ControllerId_None)
		{
			_0024Vs.set_Item(controllerId, _1);
		}
	}

	public bool _0024wnA(ControllerId _1, int _1)
	{
		if (!_0024Vs.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == _1) != null;
	}

	public CharInstanceInfo _0024WnA(ControllerId _1, int _1)
	{
		return _0024ZmA(_1, _1);
	}

	public CharInstanceInfo _0024xnA(ControllerId _1, int _1)
	{
		return null;
	}

	public void _0024XnA(ControllerId _1, List<int> _1)
	{
	}
}
