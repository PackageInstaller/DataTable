using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBattle : GamePlayerCompBattleBase, IGamePlayerCompBattle, IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase, IGamePlayerBattle
{
	private BattleResultStatInfo _0024KCb;

	private IGamePlayerCompCharacter _0024lCb;

	private ClientGameSession _0024LCb;

	private IGamePlayerCompPeakArena _0024mCb;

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
		_0024lCb = _0024fQB()._0024ypD<IGamePlayerCompCharacter>("Character");
		_0024mCb = _0024fQB()._0024ypD<IGamePlayerCompPeakArena>("PeakArena");
		return true;
	}

	public Dictionary<int, Grid2D> _0024oTd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		BattleTeamType battleTeamType = _0024Nqb(_1);
		IEnumerable<IStaticActor> enumerable = _0024lCb._0024QmD();
		int num = _1._0024jnA(battleTeamType);
		Dictionary<int, Grid2D> dictionary = new Dictionary<int, Grid2D>(num);
		Dictionary<int, Grid2D> dictionary2 = _1._0024JnA(battleTeamType);
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<int, Grid2D> item in dictionary2)
			{
				int charId = item.Key;
				if (!enumerable.Any((IStaticActor staticActor3) => staticActor3._0024MIC() == charId))
				{
					throw new Exception("forceFormationChar not exists charId:" + charId);
				}
				dictionary.Add(charId, item.Value);
			}
		}
		_1 = null;
		BattleFormationArchiveInfo battleFormationArchiveInfo = m_battleInfoDcBase._0024jrd(_1);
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
				IStaticActor staticActor = m_compCharacterBase._0024qmD(charId2);
				if (staticActor != null)
				{
					foreach (KeyValuePair<int, int> item2 in staticActor._0024EhC())
					{
						_1.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = charId2,
							m_skillId = item2.Value,
							m_skinId = staticActor._0024NIC(),
							m_star = staticActor._0024BFC()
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
		ICustomizedProviderClientForBattle customizedProviderClientForBattle = _0024aiB(_1);
		if (customizedProviderClientForBattle == null || !customizedProviderClientForBattle._0024QSd(_1, list))
		{
			foreach (int formationCharId in battleFormationArchiveInfo.m_formationCharIds)
			{
				if (m_compCharacterBase._0024qmD(formationCharId) != null)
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
			_0024Sqb(_1, dictionary.Keys.ToList());
		}
		if (num2 >= num)
		{
			return dictionary;
		}
		if (customizedProviderClientForBattle != null && !customizedProviderClientForBattle._0024rSd(_1))
		{
			return dictionary;
		}
		List<IStaticActor> list2 = new List<IStaticActor>();
		foreach (IStaticActor staticActor2 in enumerable)
		{
			if ((!flag || _1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == staticActor2._0024MIC()) == null) && !dictionary.ContainsKey(staticActor2._0024MIC()))
			{
				list2.Add(staticActor2);
			}
		}
		list2.Sort((IStaticActor staticActor4, IStaticActor staticActor3) => staticActor3._0024dJC() - staticActor4._0024dJC());
		foreach (IStaticActor item3 in list2)
		{
			if (!dictionary.ContainsKey(item3._0024MIC()))
			{
				dictionary.Add(item3._0024MIC(), Grid2D.Null);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		return dictionary;
	}

	public BattleResultStatInfo _0024OTd()
	{
		return _0024KCb;
	}

	public void _0024pTd(BattleType _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Ckd(_1, _1, _1._0024MEb());
	}

	public void _0024PTd(BattleResultStatInfo _1)
	{
		_0024KCb = _1;
	}

	public void _0024qTd(ulong _1)
	{
		_0024LCb = new ClientGameSession(_1);
	}

	public IClientGameSession _0024QTd()
	{
		return _0024LCb;
	}

	public bool _0024rTd(GameSessionInitInfo _1)
	{
		bool result = _0024LCb._0024CId(_1);
		if (_1.BattleType == BattleType.BattleType_PeakArena || _1.BattleType == BattleType.BattleType_PeakArenaPlus || _1.BattleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			_0024YHB(_1);
			return result;
		}
		if (_1.BattleType == BattleType.BattleType_PeakArenaLobby)
		{
			_0024yHB(_1);
		}
		return result;
	}

	public void _0024RTd()
	{
		_0024LCb = null;
		_0024mCb._0024XYd();
	}

	private string _0024xHB(BattleRecord _1)
	{
		if (!_1.m_winTeam.HasValue)
		{
			return null;
		}
		BattleCamp battleCamp = BattleCampHelper._0024Aeb(_1.m_winTeam.Value);
		if (battleCamp == BattleCamp.Neutral)
		{
			return null;
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(battleCamp, 0);
		return _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_controllerId == controllerId)?.m_playerCtxKey;
	}

	public void _0024sTd(BattleRecord _1, BattleStatisticsInfo _1)
	{
		bool flag = _1._0024bEb(m_compBasicCtx._0024ojD());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024ojD());
		List<int> list = new List<int>();
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				list.Add(member.m_charIntanceInfo.m_charId);
			}
		}
		BattleType battleType = _0024iJd();
		bool _2 = false;
		_0024aiB(battleType)?._0024RSd(battleType, flag, ref _2, list);
		string text = _0024xHB(_1);
		if (text != null)
		{
			_0024XHB(text);
		}
		_0024RTd();
		_0024rqb(battleType, _2, _1, _1);
	}

	public bool _0024STd(int _1)
	{
		BattleType battleType = _0024iJd();
		return _0024aiB(battleType)?._0024sSd(battleType, _1) ?? true;
	}

	private void _0024XHB(string _1)
	{
		BattleBase battleBase = _0024LCb._0024cId();
		if ((battleBase._0024MDC() == BattleType.BattleType_PeakArena || battleBase._0024MDC() == BattleType.BattleType_PeakArenaPlus || battleBase._0024MDC() == BattleType.BattleType_PeakArenaOldWorld) && battleBase._0024Sed()._0024jeb() && battleBase is Battle4PeakArena battle4PeakArena)
		{
			_0024mCb._0024ZYd(battle4PeakArena._0024AzA(), battle4PeakArena._0024azA(), _1);
		}
	}

	public override bool _0024LJd(ControllerId _1)
	{
		if (_0024LCb != null)
		{
			if (m_compBasicCtx == null)
			{
				return false;
			}
			IClientGameSessionController clientGameSessionController = _0024LCb._0024Ajd(m_compBasicCtx._0024ojD());
			if (clientGameSessionController == null)
			{
				return false;
			}
			GameSessionControllerInfo gameSessionControllerInfo = clientGameSessionController._0024cjd();
			if (gameSessionControllerInfo == null || gameSessionControllerInfo.BasicInfo == null)
			{
				return false;
			}
			return gameSessionControllerInfo.BasicInfo.ControllerId == _1;
		}
		return base._0024LJd(_1);
	}

	private void _0024yHB(GameSessionInitInfo _1)
	{
		if (_0024LCb._0024cId() == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in _1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 2 && controllerInfo.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024mCb._0024WYd(userId, _1.BattleType, rawPeakArenaLobbyExtraInfo.SelfPlayerBox, new List<CharInstanceInfo>(), new List<CharInstanceInfo>());
				_0024mCb._0024wYd(userId, rawPeakArenaLobbyExtraInfo.AchieveTagIds);
				_0024mCb._0024yYd(rawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			}
		}
	}

	private void _0024YHB(GameSessionInitInfo _1)
	{
		BattleBase battleBase = _0024LCb._0024cId();
		if (battleBase == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in _1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 1 && controllerInfo.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024mCb._0024WYd(userId, _1.BattleType, rawPeakArenaExtraInfo.SelfPlayerBox, rawPeakArenaExtraInfo.PublicPlayerBox, rawPeakArenaExtraInfo.PrepareTeamBox);
				_0024mCb._0024xYd(userId, _1.BattleType, rawPeakArenaExtraInfo.InitSelfCharIds, rawPeakArenaExtraInfo.InitPublicCharIds, rawPeakArenaExtraInfo.InitPrepareCharIds);
				_0024mCb._0024wYd(userId, rawPeakArenaExtraInfo.AchieveTagIds);
				battleBase._0024Ted(userId, rawPeakArenaExtraInfo.PublicPlayerBox);
				battleBase._0024xXC(rawPeakArenaExtraInfo.AllPublicPlayerBox, _1.PublicBoxPlayerCount);
			}
		}
		battleBase._0024zxA((ControllerId controllerId, BattleType battleType, List<CharInstanceInfo> list, List<CharInstanceInfo> list2) =>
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
			GameSessionControllerInfo gameSessionControllerInfo = _0024LCb._0024BId().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == controllerId);
			if (gameSessionControllerInfo == null)
			{
				_0024HQB("OnUpdatePrepareTeam, failed to find controller info: {0}", controllerId);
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
				BattleBase battleBase2 = _0024LCb._0024cId();
				string userId2 = gameSessionControllerInfo.BasicInfo.UserId;
				_0024mCb._0024zYd(userId2, battleType, selfCharIds, publicCharIds);
				list.Clear();
				list2.Clear();
				List<CharInstanceInfo> list3 = new List<CharInstanceInfo>();
				_0024mCb._0024hYd(userId2, list, list2, list3);
				battleBase2._0024Ted(userId2, list2);
			}
		});
	}

	private void _0024zHB(ControllerId _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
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
		GameSessionControllerInfo gameSessionControllerInfo = _0024LCb._0024BId().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == _1);
		if (gameSessionControllerInfo == null)
		{
			_0024HQB("OnUpdatePrepareTeam, failed to find controller info: {0}", _1);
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
		BattleBase battleBase = _0024LCb._0024cId();
		string userId = gameSessionControllerInfo.BasicInfo.UserId;
		_0024mCb._0024zYd(userId, _1, selfCharIds, publicCharIds);
		_1.Clear();
		_1.Clear();
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		_0024mCb._0024hYd(userId, _1, _1, list);
		battleBase._0024Ted(userId, _1);
	}

	private void _0024ZHB(ControllerId _1, List<int> _1, List<CharInstanceInfo> _1)
	{
		_1.Clear();
		GameSessionControllerInfo gameSessionControllerInfo = _0024LCb._0024BId().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == _1);
		if (gameSessionControllerInfo == null)
		{
			_0024HQB("OnGetBanPickCharInstanceInfos, failed to find controller info: {0}", _1);
		}
		else
		{
			string userId = gameSessionControllerInfo.BasicInfo.UserId;
			_0024mCb._0024azd(userId, _1, _1);
		}
	}

	private ICustomizedProviderClientForBattle _0024aiB(BattleType _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(_1);
		if (customizedProviderForBattle == null)
		{
			return null;
		}
		return customizedProviderForBattle as ICustomizedProviderClientForBattle;
	}
}
