using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBattle : GamePlayerCompBattleBase, IGamePlayerCompBattle, IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase, IGamePlayerBattle
{
	private BattleResultStatInfo _0024pAb;

	private IGamePlayerCompCharacter _0024PAb;

	private ClientGameSession _0024qAb;

	private IGamePlayerCompPeakArena _0024QAb;

	public GamePlayerCompBattle(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024PAb = _0024kPB()._0024ikD<IGamePlayerCompCharacter>("Character");
		_0024QAb = _0024kPB()._0024ikD<IGamePlayerCompPeakArena>("PeakArena");
		return true;
	}

	public Dictionary<int, Grid2D> _0024kpd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		BattleTeamType battleTeamType = _0024kqb(_1);
		IEnumerable<IStaticActor> enumerable = _0024PAb._0024AhD();
		int num = _1._0024EnA(battleTeamType);
		Dictionary<int, Grid2D> dictionary = new Dictionary<int, Grid2D>(num);
		Dictionary<int, Grid2D> dictionary2 = _1._0024fnA(battleTeamType);
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<int, Grid2D> item in dictionary2)
			{
				int charId = item.Key;
				if (!enumerable.Any((IStaticActor staticActor3) => staticActor3._0024QeC() == charId))
				{
					throw new Exception("forceFormationChar not exists charId:" + charId);
				}
				dictionary.Add(charId, item.Value);
			}
		}
		_1 = null;
		BattleFormationArchiveInfo battleFormationArchiveInfo = m_battleInfoDcBase._0024fMd(_1);
		bool flag = ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_1);
		if (flag)
		{
			_1 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in battleFormationArchiveInfo.m_reforceItems)
			{
				if (dictionary.ContainsKey(reforceItem.m_charId))
				{
					continue;
				}
				int charId2 = reforceItem.m_charId;
				if (battleFormationArchiveInfo.m_formationCharIds.Contains(charId2))
				{
					continue;
				}
				IStaticActor staticActor = m_compCharacterBase._0024ahD(charId2);
				if (staticActor != null)
				{
					foreach (KeyValuePair<int, int> item2 in staticActor._0024jCC())
					{
						_1.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = charId2,
							m_skillId = item2.Value,
							m_skinId = staticActor._0024ReC(),
							m_star = staticActor._0024FbC()
						});
					}
				}
				else
				{
					_1.Add(reforceItem);
				}
			}
		}
		if (num == 0)
		{
			return dictionary;
		}
		List<int> list = new List<int>();
		ICustomizedProviderClientForBattle customizedProviderClientForBattle = _0024OhB(_1);
		if (customizedProviderClientForBattle == null || !customizedProviderClientForBattle._0024Mod(_1, list))
		{
			foreach (int formationCharId in battleFormationArchiveInfo.m_formationCharIds)
			{
				if (m_compCharacterBase._0024ahD(formationCharId) != null)
				{
					list.Add(formationCharId);
				}
				else
				{
					list.Add(0);
				}
			}
		}
		int num2 = 0;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			int num4 = list.get_Item(num3);
			if (num4 != 0)
			{
				ConfActorPose confActorPose = null;
				switch (_1)
				{
				case BattleCamp.Attack:
					confActorPose = _1.GetAttackSetupPositionByIndex(num3);
					break;
				case BattleCamp.Defend:
					confActorPose = _1.GetDefendSetupPositionByIndex(num3);
					break;
				}
				if (confActorPose == null)
				{
					break;
				}
				if (!dictionary.ContainsKey(num4))
				{
					dictionary.Add(num4, new Grid2D(confActorPose.X, confActorPose.Y));
					num2++;
				}
				if (num2 >= num)
				{
					break;
				}
			}
		}
		if (flag)
		{
			_0024pqb(_1, dictionary.Keys.ToList());
		}
		if (num2 >= num)
		{
			return dictionary;
		}
		if (customizedProviderClientForBattle != null && !customizedProviderClientForBattle._0024nod(_1))
		{
			return dictionary;
		}
		List<IStaticActor> list2 = new List<IStaticActor>();
		foreach (IStaticActor staticActor2 in enumerable)
		{
			if ((!flag || _1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == staticActor2._0024QeC()) == null) && !dictionary.ContainsKey(staticActor2._0024QeC()))
			{
				list2.Add(staticActor2);
			}
		}
		list2.Sort((IStaticActor staticActor4, IStaticActor staticActor3) => staticActor3._0024GfC() - staticActor4._0024GfC());
		foreach (IStaticActor item3 in list2)
		{
			if (!dictionary.ContainsKey(item3._0024QeC()))
			{
				dictionary.Add(item3._0024QeC(), Grid2D.Null);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		return dictionary;
	}

	public BattleResultStatInfo _0024Kpd()
	{
		return _0024pAb;
	}

	public void _0024lpd(BattleType _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024aFd(_1, _1, _1._0024lEb());
	}

	public void _0024Lpd(BattleResultStatInfo _1)
	{
		_0024pAb = _1;
	}

	public void _0024mpd(ulong _1)
	{
		_0024qAb = new ClientGameSession(_1);
	}

	public IClientGameSession _0024Mpd()
	{
		return _0024qAb;
	}

	public bool _0024npd(GameSessionInitInfo _1)
	{
		bool result = _0024qAb._0024Aed(_1);
		if (_1.BattleType == BattleType.BattleType_PeakArena || _1.BattleType == BattleType.BattleType_PeakArenaPlus || _1.BattleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			_0024nhB(_1);
			return result;
		}
		if (_1.BattleType == BattleType.BattleType_PeakArenaLobby)
		{
			_0024MhB(_1);
		}
		return result;
	}

	public void _0024Npd()
	{
		_0024qAb = null;
		_0024QAb._0024Nud();
	}

	private string _0024LhB(BattleRecord _1)
	{
		if (!_1.m_winTeam.HasValue)
		{
			return null;
		}
		BattleCamp battleCamp = BattleCampHelper._0024zDb(_1.m_winTeam.Value);
		if (battleCamp == BattleCamp.Neutral)
		{
			return null;
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		return _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_controllerId == controllerId)?.m_playerCtxKey;
	}

	public void _0024opd(BattleRecord _1, BattleStatisticsInfo _1)
	{
		bool flag = _1._0024Zeb(m_compBasicCtx._0024PeD());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024PeD());
		List<int> list = new List<int>();
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				list.Add(member.m_charIntanceInfo.m_charId);
			}
		}
		BattleType battleType = _0024gfd();
		bool _2 = false;
		_0024OhB(battleType)?._0024Nod(battleType, flag, ref _2, list);
		string text = _0024LhB(_1);
		if (text != null)
		{
			_0024mhB(text);
		}
		_0024Npd();
		_0024Nqb(battleType, _2, _1, _1);
	}

	public bool _0024Opd(int _1)
	{
		BattleType battleType = _0024gfd();
		return _0024OhB(battleType)?._0024ood(battleType, _1) ?? true;
	}

	private void _0024mhB(string _1)
	{
		BattleBase battleBase = _0024qAb._0024aed();
		if ((battleBase._0024Qzc() == BattleType.BattleType_PeakArena || battleBase._0024Qzc() == BattleType.BattleType_PeakArenaPlus || battleBase._0024Qzc() == BattleType.BattleType_PeakArenaOldWorld) && battleBase._0024QZC()._0024Heb() && battleBase is Battle4PeakArena battle4PeakArena)
		{
			_0024QAb._0024Pud(battle4PeakArena._0024zYA(), battle4PeakArena._0024YYA(), _1);
		}
	}

	public override bool _0024Jfd(ControllerId _1)
	{
		if (_0024qAb != null)
		{
			if (m_compBasicCtx == null)
			{
				return false;
			}
			IClientGameSessionController clientGameSessionController = _0024qAb._0024Yed(m_compBasicCtx._0024PeD());
			if (clientGameSessionController == null)
			{
				return false;
			}
			GameSessionControllerInfo gameSessionControllerInfo = clientGameSessionController._0024aEd();
			if (gameSessionControllerInfo == null || gameSessionControllerInfo.BasicInfo == null)
			{
				return false;
			}
			return gameSessionControllerInfo.BasicInfo.ControllerId == _1;
		}
		return base._0024Jfd(_1);
	}

	private void _0024MhB(GameSessionInitInfo _1)
	{
		if (_0024qAb._0024aed() == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in _1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 2 && controllerInfo.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024QAb._0024Mud(userId, _1.BattleType, rawPeakArenaLobbyExtraInfo.SelfPlayerBox, new List<CharInstanceInfo>(), new List<CharInstanceInfo>());
				_0024QAb._0024mud(userId, rawPeakArenaLobbyExtraInfo.AchieveTagIds);
				_0024QAb._0024oud(rawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			}
		}
	}

	private void _0024nhB(GameSessionInitInfo _1)
	{
		BattleBase battleBase = _0024qAb._0024aed();
		if (battleBase == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in _1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 1 && controllerInfo.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024QAb._0024Mud(userId, _1.BattleType, rawPeakArenaExtraInfo.SelfPlayerBox, rawPeakArenaExtraInfo.PublicPlayerBox, rawPeakArenaExtraInfo.PrepareTeamBox);
				_0024QAb._0024nud(userId, _1.BattleType, rawPeakArenaExtraInfo.InitSelfCharIds, rawPeakArenaExtraInfo.InitPublicCharIds, rawPeakArenaExtraInfo.InitPrepareCharIds);
				_0024QAb._0024mud(userId, rawPeakArenaExtraInfo.AchieveTagIds);
				battleBase._0024RZC(userId, rawPeakArenaExtraInfo.PublicPlayerBox);
				battleBase._0024UtC(rawPeakArenaExtraInfo.AllPublicPlayerBox, _1.PublicBoxPlayerCount);
			}
		}
		battleBase._0024XxA((ControllerId controllerId, BattleType battleType, List<CharInstanceInfo> list, List<CharInstanceInfo> list2) =>
		{
			switch (battleType)
			{
			case BattleType.BattleType_PeakArena:
				if (list.Count == 0 && list2.Count == 0)
				{
					return;
				}
				break;
			case BattleType.BattleType_PeakArenaPlus:
			case BattleType.BattleType_PeakArenaOldWorld:
				if (list.Count == 0)
				{
					return;
				}
				break;
			default:
				return;
			}
			GameSessionControllerInfo gameSessionControllerInfo = _0024qAb._0024ZDd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == controllerId);
			if (gameSessionControllerInfo == null)
			{
				_0024MPB("OnUpdatePrepareTeam, failed to find controller info: {0}", controllerId);
			}
			else
			{
				List<int> selfCharIds = new List<int>();
				List<int> publicCharIds = new List<int>();
				list.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					selfCharIds.Add(charInstanceInfo.m_charId);
				});
				list2.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					publicCharIds.Add(charInstanceInfo.m_charId);
				});
				BattleBase battleBase2 = _0024qAb._0024aed();
				string userId2 = gameSessionControllerInfo.BasicInfo.UserId;
				_0024QAb._0024pud(userId2, battleType, selfCharIds, publicCharIds);
				list.Clear();
				list2.Clear();
				List<CharInstanceInfo> list3 = new List<CharInstanceInfo>();
				_0024QAb._0024xTd(userId2, list, list2, list3);
				battleBase2._0024RZC(userId2, list2);
			}
		});
	}

	private void _0024NhB(ControllerId _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_PeakArena:
			if (_1.Count == 0 && _1.Count == 0)
			{
				return;
			}
			break;
		case BattleType.BattleType_PeakArenaPlus:
		case BattleType.BattleType_PeakArenaOldWorld:
			if (_1.Count == 0)
			{
				return;
			}
			break;
		default:
			return;
		}
		GameSessionControllerInfo gameSessionControllerInfo = _0024qAb._0024ZDd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == _1);
		if (gameSessionControllerInfo == null)
		{
			_0024MPB("OnUpdatePrepareTeam, failed to find controller info: {0}", _1);
			return;
		}
		List<int> selfCharIds = new List<int>();
		List<int> publicCharIds = new List<int>();
		_1.ForEach((CharInstanceInfo charInstanceInfo) =>
		{
			selfCharIds.Add(charInstanceInfo.m_charId);
		});
		_1.ForEach((CharInstanceInfo charInstanceInfo) =>
		{
			publicCharIds.Add(charInstanceInfo.m_charId);
		});
		BattleBase battleBase = _0024qAb._0024aed();
		string userId = gameSessionControllerInfo.BasicInfo.UserId;
		_0024QAb._0024pud(userId, _1, selfCharIds, publicCharIds);
		_1.Clear();
		_1.Clear();
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		_0024QAb._0024xTd(userId, _1, _1, list);
		battleBase._0024RZC(userId, _1);
	}

	private void _0024ohB(ControllerId _1, List<int> _1, List<CharInstanceInfo> _1)
	{
		_1.Clear();
		GameSessionControllerInfo gameSessionControllerInfo = _0024qAb._0024ZDd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == _1);
		if (gameSessionControllerInfo == null)
		{
			_0024MPB("OnGetBanPickCharInstanceInfos, failed to find controller info: {0}", _1);
		}
		else
		{
			string userId = gameSessionControllerInfo.BasicInfo.UserId;
			_0024QAb._0024qud(userId, _1, _1);
		}
	}

	private ICustomizedProviderClientForBattle _0024OhB(BattleType _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(_1);
		if (customizedProviderForBattle == null)
		{
			return null;
		}
		return customizedProviderForBattle as ICustomizedProviderClientForBattle;
	}
}
