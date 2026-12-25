using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPLobby(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3) : BattleCompFormationSetup4MultiPlayer(p1, p2, p3), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private int _0024Ws;

	private List<ControllerId> _0024xs = new List<ControllerId>();

	private DateTime _0024Xs = DateTime.MinValue;

	private DateTime _0024ys = DateTime.MinValue;

	private int _0024Ys;

	private bool _0024zs;

	private Random _0024Zs;

	private IBattleCompBanPick _0024aS;

	private IBattleCompFightBase _0024AS;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024bS = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private BattleRecordPVPGradeExtraInfo _0024BS;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024aS = m_owner._0024ded();
		_0024hNA(p1: true);
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024xs.AddRange(m_controllerId2UserId.Keys);
		_0024Zs = new Random(m_compBasicCtx._0024CEC());
		_0024AS = m_owner._0024VDd();
		if (m_compController is BattleCompController battleCompController)
		{
			battleCompController.EventOnControllerConnectStatusUpdate += (ControllerId p1, bool p2) =>
			{
				if (p2)
				{
					((BattleTeamPlayer)m_compActorContainer._0024nVC(p1))?._0024BjA(0u);
				}
			};
		}
		_0024hNA(p1: false);
		return true;
	}

	private void _0024hNA(bool p1)
	{
		BattleRecord battleRecord = m_compRecord._0024YBd();
		if (p1)
		{
			if (_0024aS == null)
			{
				_0024BS = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024BS;
			}
		}
		else if (_0024aS != null)
		{
			_0024BS = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024XeC(uint p1)
	{
		if (_0024zs)
		{
			_0024zs = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024HNA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ys > 0)
		{
			_0024Ys -= (int)p1;
			if (_0024Ys <= 0)
			{
				switch (_0024xs.Count)
				{
				case 2:
					if (m_owner._0024iEC(GameInitParamType.PVPLobby_BattleMode) != 1)
					{
						foreach (ControllerId item in new List<ControllerId>(_0024xs))
						{
							_0024hnA(item);
						}
					}
					else
					{
						_0024AS._0024kAd(6026);
					}
					break;
				case 1:
				{
					ControllerId p2 = _0024xs.get_Item(0);
					_0024HNA(p2);
					break;
				}
				}
			}
		}
		if (_0024WyC())
		{
			base._0024XeC(p1);
		}
	}

	protected override void _0024xYC()
	{
		if (_0024aS == null)
		{
			if (_0024Ws == 0)
			{
				_0024Ws = 1;
				base._0024xYC();
			}
			else
			{
				if (_0024Ws != 1)
				{
					return;
				}
				_0024Ws = 2;
				BattleTeamPlayer battleTeamPlayer = null;
				foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
				{
					if (!_0024GYC(curWorkingTeam._0024CiA()))
					{
						if (curWorkingTeam._0024ciA() == BattleCamp.Attack)
						{
							battleTeamPlayer = curWorkingTeam;
							break;
						}
						battleTeamPlayer = curWorkingTeam;
					}
				}
				if (battleTeamPlayer != null)
				{
					_0024FnA(battleTeamPlayer._0024CiA());
				}
			}
		}
		else
		{
			base._0024xYC();
		}
	}

	private void _0024HNA(ControllerId p1)
	{
		_0024hnA(p1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024nVC(p1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024AjA(p1: true);
			battleTeamPlayer._0024BjA(_0024iNA());
		}
	}

	private uint _0024iNA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Zs.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024vYC(BattleTeamPlayer p1)
	{
		_0024wyC(p1._0024CiA(), 0L, out var _);
		return base._0024vYC(p1);
	}

	private void _0024INA(ControllerId p1, bool p2)
	{
		if (p2)
		{
			((BattleTeamPlayer)m_compActorContainer._0024nVC(p1))?._0024BjA(0u);
		}
	}

	public override int _0024XyC(ControllerId p1)
	{
		DateTime dateTime = _0024jNA();
		if (dateTime == DateTime.MinValue)
		{
			return 0;
		}
		if (!m_controllerIdConfirmTimes.TryGetValue(p1, out var value))
		{
			return 0;
		}
		if (value == DateTime.MinValue)
		{
			return 0;
		}
		return (int)value.Subtract(dateTime).TotalMilliseconds;
	}

	public override bool _0024JYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		if (_0024aS != null)
		{
			p4 = 8939;
			return false;
		}
		return base._0024JYC(p1, p2, p3, out p4);
	}

	public override bool _0024bzC(ControllerId p1, CharInstanceInfo p2, out int p3)
	{
		p3 = 0;
		if (!(m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer))
		{
			p3 = 1004;
			return false;
		}
		BattleActorPlayer battleActorPlayer = battleTeamPlayer._0024vIA(p2.m_charId);
		if (battleActorPlayer != null && battleActorPlayer._0024mI().SourceFrom == p2.SourceFrom)
		{
			p3 = 1011;
			return false;
		}
		return true;
	}

	public override bool _0024NYC(ControllerId p1, int p2, out int p3)
	{
		if (_0024aS != null)
		{
			p3 = 8940;
			return false;
		}
		return base._0024NYC(p1, p2, out p3);
	}

	public override bool _0024lYC(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!base._0024lYC(p1, p2, p3, out p4))
		{
			return false;
		}
		if (m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer && _0024BS != null)
		{
			_0024BS._0024nfb(battleTeamPlayer._0024uIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024wyC(ControllerId p1, long p2, out int p3)
	{
		p3 = 0;
		int num = _0024xs.IndexOf(p1);
		if (num != -1)
		{
			_0024xs.RemoveAt(num);
		}
		if (_0024WyC())
		{
			_0024gnA();
			if (_0024Xs == DateTime.MinValue && p2 != 0L)
			{
				_0024Xs = new DateTime(p2);
			}
		}
		if (_0024ys == DateTime.MinValue && p2 != 0L)
		{
			_0024ys = new DateTime(p2);
		}
		if (_0024onA(p1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024nVC(p1))?._0024AjA(p1: false);
		}
		return true;
	}

	public override bool _0024WyC()
	{
		return !_0024xs.Any();
	}

	public new long _0024AYC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024Xs != DateTime.MinValue)
			{
				return _0024Xs.Ticks - battleBase._0024pyA();
			}
			if (_0024ys != DateTime.MinValue)
			{
				return _0024ys.Ticks - battleBase._0024pyA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024xyC()
	{
		return _0024xs;
	}

	protected override bool _0024EYC(ControllerId p1, int p2)
	{
		if (_0024aS != null)
		{
			return _0024aS._0024JyC(p1, p2);
		}
		return true;
	}

	protected override bool _0024KYC(ControllerId p1, CharInstanceInfo p2)
	{
		if (_0024aS != null && !_0024aS._0024JyC(p1, p2.m_charId))
		{
			return false;
		}
		return base._0024KYC(p1, p2);
	}

	public override void _0024aYC(ControllerId p1, List<int> p2)
	{
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024LVC(p1);
		if (battleTeamPlayer == null)
		{
			DebugUtility._0024WDb("ForceFormationMembers get null team for: {0}", p1);
			return;
		}
		List<int> list = _0024tyC(p1);
		foreach (int item in p2)
		{
			if (list.IndexOf(item) >= 0)
			{
				continue;
			}
			BattleActorPose? battleActorPose = _0024jnA(p1);
			if (!battleActorPose.HasValue)
			{
				DebugUtility._0024wDb("ForceFormationMembers, failed to find pos for controllerId:{0}", p1);
				continue;
			}
			CharInstanceInfo charInstanceInfo = _0024kNA(p1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024wDb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", p1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024vMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			_0024AnA(p1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024VDb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024wgC(), battleActorPlayer._0024IJC(), battleActorPose.Value.m_location, p1);
			DebugUtility._0024VDb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override int _0024ZYC()
	{
		return m_owner._0024iEC(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public override int _0024azC()
	{
		return m_owner._0024iEC(GameInitParamType.PVPLobby_FormationCharNum);
	}

	public DateTime _0024jNA()
	{
		return _0024Xs;
	}

	public void _0024JNA(ControllerId p1, List<CharInstanceInfo> p2)
	{
		if (!_0024bS.TryGetValue(p1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024bS.Add(p1, value);
		}
		value.AddRange(p2);
	}

	private CharInstanceInfo _0024kNA(ControllerId p1, int p2)
	{
		if (!_0024bS.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == p2);
	}

	public CharInstanceInfo _0024KNA(ControllerId p1, int p2)
	{
		return _0024uMA(p1, p2);
	}
}
