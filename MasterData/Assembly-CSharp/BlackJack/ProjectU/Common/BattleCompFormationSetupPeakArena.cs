using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPeakArena(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3) : BattleCompFormationSetup4MultiPlayer(p1, p2, p3), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024fS = new List<ControllerId>();

	private DateTime _0024FS = DateTime.MinValue;

	private DateTime _0024gS = DateTime.MinValue;

	private int _0024GS;

	private bool _0024hS;

	private Random _0024HS;

	private IBattleCompBanPick _0024iS;

	private IBattleCompFightBase _0024IS;

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024jS = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private Dictionary<ControllerId, List<CharInstanceInfo>> _0024JS = new Dictionary<ControllerId, List<CharInstanceInfo>>();

	private readonly List<CharInstanceInfo> _0024kS = new List<CharInstanceInfo>();

	private int _0024KS;

	private BattleRecordPVPGradeExtraInfo _0024lS;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024iS = m_owner._0024ded();
		_0024mNA(p1: true);
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024fS.AddRange(m_controllerId2UserId.Keys);
		_0024HS = new Random(m_compBasicCtx._0024CEC());
		_0024IS = m_owner._0024VDd();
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
		_0024mNA(p1: false);
		return true;
	}

	private void _0024mNA(bool p1)
	{
		BattleRecord battleRecord = m_compRecord._0024YBd();
		if (p1)
		{
			if (_0024iS == null)
			{
				_0024lS = new BattleRecordPVPGradeExtraInfo();
				battleRecord.m_extraInfo = _0024lS;
			}
		}
		else if (_0024iS != null)
		{
			_0024lS = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
		}
	}

	public override void _0024XeC(uint p1)
	{
		if (_0024hS)
		{
			_0024hS = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024MNA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024GS > 0)
		{
			_0024GS -= (int)p1;
			if (_0024GS <= 0)
			{
				switch (_0024fS.Count)
				{
				case 2:
					if (m_owner is Battle4PeakArena battle4PeakArena)
					{
						int p3 = battle4PeakArena._0024Ufd();
						if (m_owner._0024HEC()._0024mEb() || m_owner._0024HEC()._0024MEb())
						{
							if (p3._0024PEb())
							{
								_0024IS._0024kAd(6026);
								break;
							}
							foreach (ControllerId item in new List<ControllerId>(_0024fS))
							{
								_0024hnA(item);
							}
						}
						else if (battle4PeakArena._0024Ufd()._0024OEb())
						{
							foreach (ControllerId item2 in new List<ControllerId>(_0024fS))
							{
								_0024hnA(item2);
							}
						}
						else
						{
							_0024IS._0024kAd(6026);
						}
					}
					else
					{
						_0024IS._0024kAd(6026);
					}
					break;
				case 1:
				{
					ControllerId p2 = _0024fS.get_Item(0);
					_0024MNA(p2);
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

	private void _0024MNA(ControllerId p1)
	{
		_0024hnA(p1);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024nVC(p1);
		if (battleTeamPlayer != null)
		{
			battleTeamPlayer._0024AjA(p1: true);
			battleTeamPlayer._0024BjA(_0024nNA());
		}
	}

	private uint _0024nNA()
	{
		List<int> peakArenaRobotPrepareTime = ConfigDataLoader.Instance.GetPeakArenaRobotPrepareTime();
		if (peakArenaRobotPrepareTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024HS.Next(peakArenaRobotPrepareTime.get_Item(0), peakArenaRobotPrepareTime.get_Item(1)) * 1000);
	}

	protected override bool _0024vYC(BattleTeamPlayer p1)
	{
		_0024wyC(p1._0024CiA(), 0L, out var _);
		return base._0024vYC(p1);
	}

	private void _0024NNA(ControllerId p1, bool p2)
	{
		if (p2)
		{
			((BattleTeamPlayer)m_compActorContainer._0024nVC(p1))?._0024BjA(0u);
		}
	}

	public override int _0024XyC(ControllerId p1)
	{
		DateTime dateTime = _0024ONA();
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
		if (_0024iS != null)
		{
			p4 = 8939;
			return false;
		}
		if (p2._0024Xgb())
		{
			BattleGrid battleGrid = m_compMap._0024wEC(p3);
			if (battleGrid != null && (!(battleGrid._0024JH() is BattleActorPlayer battleActorPlayer) || !battleActorPlayer._0024Nj()) && _0024oNA(p1) >= _0024KS)
			{
				p4 = 8975;
				return false;
			}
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

	private int _0024oNA(ControllerId p1)
	{
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		if (battleTeamPlayer == null)
		{
			return 0;
		}
		int num = 0;
		foreach (BattleActorBase item in battleTeamPlayer._0024yHA())
		{
			if (item is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024Nj())
			{
				num++;
			}
		}
		return num;
	}

	public override bool _0024NYC(ControllerId p1, int p2, out int p3)
	{
		if (_0024iS != null)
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
		if (m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer && _0024lS != null)
		{
			_0024lS._0024nfb(battleTeamPlayer._0024uIA()).Adjustment++;
		}
		return true;
	}

	public new bool _0024wyC(ControllerId p1, long p2, out int p3)
	{
		p3 = 0;
		int num = _0024fS.IndexOf(p1);
		if (num != -1)
		{
			_0024fS.RemoveAt(num);
		}
		if (_0024WyC())
		{
			_0024gnA();
			if (_0024FS == DateTime.MinValue && p2 != 0L)
			{
				_0024FS = new DateTime(p2);
			}
		}
		if (_0024gS == DateTime.MinValue && p2 != 0L)
		{
			_0024gS = new DateTime(p2);
		}
		if (_0024onA(p1))
		{
			((BattleTeamPlayer)m_compActorContainer._0024nVC(p1))?._0024AjA(p1: false);
		}
		return true;
	}

	public override bool _0024WyC()
	{
		return !_0024fS.Any();
	}

	public new long _0024AYC()
	{
		if (m_owner is BattleBase battleBase)
		{
			if (_0024FS != DateTime.MinValue)
			{
				return _0024FS.Ticks - battleBase._0024pyA();
			}
			if (_0024gS != DateTime.MinValue)
			{
				return _0024gS.Ticks - battleBase._0024pyA();
			}
		}
		return 0L;
	}

	public new List<ControllerId> _0024xyC()
	{
		return _0024fS;
	}

	protected override bool _0024EYC(ControllerId p1, int p2)
	{
		if (_0024iS != null)
		{
			return _0024iS._0024JyC(p1, p2);
		}
		return true;
	}

	protected override bool _0024KYC(ControllerId p1, CharInstanceInfo p2)
	{
		if (_0024iS != null && !_0024iS._0024JyC(p1, p2.m_charId))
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
			CharInstanceInfo charInstanceInfo = _0024PNA(p1, item);
			if (charInstanceInfo == null)
			{
				DebugUtility._0024wDb("ForceFormationMembers, failed to find instance info for controllerId:{0}, charId:{1}", p1, item);
				continue;
			}
			BattleActorPlayer battleActorPlayer = _0024vMA(battleTeamPlayer, charInstanceInfo, battleActorPose.Value);
			bool p3 = _0024QNA(p1, item);
			battleActorPlayer._0024oj(p3);
			_0024AnA(p1, battleActorPlayer, battleActorPose.Value.m_location);
			DebugUtility._0024VDb("ForceFormationMembers, add formation actor id:{0}, char id:{1}, pos:{2} controller:{3}", battleActorPlayer._0024wgC(), battleActorPlayer._0024IJC(), battleActorPose.Value.m_location, p1);
			DebugUtility._0024VDb("charInstanceInfo skill id:{0}, passive skill id:{1}", ListExtensions.ToVisualString(charInstanceInfo.m_selectedSkillIds), ListExtensions.ToVisualString(charInstanceInfo.m_selectedPassiveSkillIds));
		}
	}

	public override void _0024XYC(List<CharInstanceInfo> p1, int p2)
	{
		if (_0024kS.Count <= 0)
		{
			_0024kS.AddRange(p1);
			_0024KS = p2;
		}
	}

	public override List<CharInstanceInfo> _0024yYC()
	{
		return _0024kS;
	}

	public override CharInstanceInfo _0024YYC(int p1)
	{
		return _0024kS.Find((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == p1);
	}

	public override int _0024zYC()
	{
		return _0024KS;
	}

	public DateTime _0024ONA()
	{
		return _0024FS;
	}

	public void _0024pNA(ControllerId p1, List<CharInstanceInfo> p2)
	{
		if (!_0024jS.TryGetValue(p1, out var value))
		{
			value = new List<CharInstanceInfo>();
			_0024jS.Add(p1, value);
		}
		value.AddRange(p2);
	}

	private CharInstanceInfo _0024PNA(ControllerId p1, int p2)
	{
		if (!_0024jS.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == p2);
	}

	public void _0024qNA(string p1, List<CharInstanceInfo> p2)
	{
		ControllerId controllerId = _0024yMA(p1);
		if (controllerId != ControllerId.ControllerId_None)
		{
			_0024JS.set_Item(controllerId, p2);
		}
	}

	public bool _0024QNA(ControllerId p1, int p2)
	{
		if (!_0024JS.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.FirstOrDefault((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == p2) != null;
	}

	public CharInstanceInfo _0024rNA(ControllerId p1, int p2)
	{
		return _0024uMA(p1, p2);
	}

	public CharInstanceInfo _0024RNA(ControllerId p1, int p2)
	{
		return null;
	}

	public void _0024sNA(ControllerId p1, List<int> p2)
	{
	}
}
