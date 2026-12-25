using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBattle : GamePlayerCompBattleBase, IGamePlayerCompBattle, IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase, IGamePlayerBattle
{
	private BattleResultStatInfo _0024idb;

	private IGamePlayerCompCharacter _0024Idb;

	private ClientGameSession _0024jdb;

	private IGamePlayerCompPeakArena _0024Jdb;

	public GamePlayerCompBattle(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Idb = _0024NrB()._0024aQD<IGamePlayerCompCharacter>("Character");
		_0024Jdb = _0024NrB()._0024aQD<IGamePlayerCompPeakArena>("PeakArena");
		return true;
	}

	public Dictionary<int, Grid2D> _0024qUd(BattleType p1, BattleFormationArchiveType p2, ConfigDataBattleSceneInfo p3, BattleCamp p4, out List<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		BattleTeamType p6 = _0024vQb(p1);
		IEnumerable<IStaticActor> enumerable = _0024Idb._0024SnD();
		int num = p3._0024znA(p6);
		Dictionary<int, Grid2D> dictionary = new Dictionary<int, Grid2D>(num);
		Dictionary<int, Grid2D> dictionary2 = p3._0024ZnA(p6);
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<int, Grid2D> item in dictionary2)
			{
				int charId = item.Key;
				if (!enumerable.Any((IStaticActor staticActor3) => staticActor3._0024IJC() == charId))
				{
					throw new Exception("forceFormationChar not exists charId:" + charId);
				}
				dictionary.Add(charId, item.Value);
			}
		}
		p5 = null;
		BattleFormationArchiveInfo battleFormationArchiveInfo = m_battleInfoDcBase._0024lsd(p2);
		bool flag = ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(p1);
		if (flag)
		{
			p5 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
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
				IStaticActor staticActor = m_compCharacterBase._0024snD(charId2);
				if (staticActor != null)
				{
					foreach (KeyValuePair<int, int> item2 in staticActor._0024AiC())
					{
						p5.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = charId2,
							m_skillId = item2.Value,
							m_skinId = staticActor._0024JJC(),
							m_star = staticActor._0024xgC()
						});
					}
				}
				else
				{
					p5.Add(reforceItem);
				}
			}
		}
		if (num == 0)
		{
			return dictionary;
		}
		List<int> list = new List<int>();
		ICustomizedProviderClientForBattle customizedProviderClientForBattle = _0024IIB(p1);
		if (customizedProviderClientForBattle == null || !customizedProviderClientForBattle._0024STd(p1, list))
		{
			foreach (int formationCharId in battleFormationArchiveInfo.m_formationCharIds)
			{
				if (m_compCharacterBase._0024snD(formationCharId) != null)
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
				switch (p4)
				{
				case BattleCamp.Attack:
					confActorPose = p3.GetAttackSetupPositionByIndex(num3);
					break;
				case BattleCamp.Defend:
					confActorPose = p3.GetDefendSetupPositionByIndex(num3);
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
			_0024arb(p5, dictionary.Keys.ToList());
		}
		if (num2 >= num)
		{
			return dictionary;
		}
		if (customizedProviderClientForBattle != null && !customizedProviderClientForBattle._0024tTd(p1))
		{
			return dictionary;
		}
		List<IStaticActor> list2 = new List<IStaticActor>();
		foreach (IStaticActor staticActor2 in enumerable)
		{
			if ((!flag || p5.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == staticActor2._0024IJC()) == null) && !dictionary.ContainsKey(staticActor2._0024IJC()))
			{
				list2.Add(staticActor2);
			}
		}
		list2.Sort((IStaticActor staticActor4, IStaticActor staticActor3) => staticActor3._0024AKC() - staticActor4._0024AKC());
		foreach (IStaticActor item3 in list2)
		{
			if (!dictionary.ContainsKey(item3._0024IJC()))
			{
				dictionary.Add(item3._0024IJC(), Grid2D.Null);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		return dictionary;
	}

	public BattleResultStatInfo _0024QUd()
	{
		return _0024idb;
	}

	public void _0024rUd(BattleType p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		_0024Eld(p1, p2, p3._0024Sfb());
	}

	public void _0024RUd(BattleResultStatInfo p1)
	{
		_0024idb = p1;
	}

	public void _0024sUd(ulong p1)
	{
		_0024jdb = new ClientGameSession(p1);
	}

	public IClientGameSession _0024SUd()
	{
		return _0024jdb;
	}

	public bool _0024tUd(GameSessionInitInfo p1)
	{
		bool result = _0024jdb._0024EJd(p1);
		if (p1.BattleType == BattleType.BattleType_PeakArena || p1.BattleType == BattleType.BattleType_PeakArenaPlus || p1.BattleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			_0024hIB(p1);
			return result;
		}
		if (p1.BattleType == BattleType.BattleType_PeakArenaLobby)
		{
			_0024GIB(p1);
		}
		return result;
	}

	public void _0024TUd()
	{
		_0024jdb = null;
		_0024Jdb._0024ZZd();
	}

	private string _0024FIB(BattleRecord p1)
	{
		if (!p1.m_winTeam.HasValue)
		{
			return null;
		}
		BattleCamp battleCamp = BattleCampHelper._0024gEb(p1.m_winTeam.Value);
		if (battleCamp == BattleCamp.Neutral)
		{
			return null;
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		return p1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_controllerId == controllerId)?.m_playerCtxKey;
	}

	public void _0024uUd(BattleRecord p1, BattleStatisticsInfo p2)
	{
		bool p3 = p1._0024hfb(m_compBasicCtx._0024qkD());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024qkD());
		List<int> list = new List<int>();
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				list.Add(member.m_charIntanceInfo.m_charId);
			}
		}
		BattleType p4 = _0024kKd();
		bool p5 = false;
		_0024IIB(p4)?._0024TTd(p4, p3, ref p5, list);
		string text = _0024FIB(p1);
		if (text != null)
		{
			_0024gIB(text);
		}
		_0024TUd();
		_0024YQb(p4, p5, p1, p2);
	}

	public bool _0024UUd(int p1)
	{
		BattleType p2 = _0024kKd();
		return _0024IIB(p2)?._0024uTd(p2, p1) ?? true;
	}

	private void _0024gIB(string p1)
	{
		BattleBase battleBase = _0024jdb._0024eJd();
		if ((battleBase._0024HEC() == BattleType.BattleType_PeakArena || battleBase._0024HEC() == BattleType.BattleType_PeakArenaPlus || battleBase._0024HEC() == BattleType.BattleType_PeakArenaOldWorld) && battleBase._0024Ufd()._0024OEb() && battleBase is Battle4PeakArena battle4PeakArena)
		{
			_0024Jdb._0024BaD(battle4PeakArena._0024fZA(), battle4PeakArena._0024EZA(), p1);
		}
	}

	public override bool _0024NKd(ControllerId p1)
	{
		if (_0024jdb != null)
		{
			if (m_compBasicCtx == null)
			{
				return false;
			}
			IClientGameSessionController clientGameSessionController = _0024jdb._0024Ckd(m_compBasicCtx._0024qkD());
			if (clientGameSessionController == null)
			{
				return false;
			}
			GameSessionControllerInfo gameSessionControllerInfo = clientGameSessionController._0024ekd();
			if (gameSessionControllerInfo == null || gameSessionControllerInfo.BasicInfo == null)
			{
				return false;
			}
			return gameSessionControllerInfo.BasicInfo.ControllerId == p1;
		}
		return base._0024NKd(p1);
	}

	private void _0024GIB(GameSessionInitInfo p1)
	{
		if (_0024jdb._0024eJd() == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in p1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 2 && controllerInfo.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024Jdb._0024YZd(userId, p1.BattleType, rawPeakArenaLobbyExtraInfo.SelfPlayerBox, new List<CharInstanceInfo>(), new List<CharInstanceInfo>());
				_0024Jdb._0024yZd(userId, rawPeakArenaLobbyExtraInfo.AchieveTagIds);
				_0024Jdb._0024aaD(rawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			}
		}
	}

	private void _0024hIB(GameSessionInitInfo p1)
	{
		BattleBase battleBase = _0024jdb._0024eJd();
		if (battleBase == null)
		{
			return;
		}
		foreach (GameSessionControllerInfo controllerInfo in p1.ControllerInfos)
		{
			if (controllerInfo.ExtraInfoType == 1 && controllerInfo.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo)
			{
				string userId = controllerInfo.BasicInfo.UserId;
				_0024Jdb._0024YZd(userId, p1.BattleType, rawPeakArenaExtraInfo.SelfPlayerBox, rawPeakArenaExtraInfo.PublicPlayerBox, rawPeakArenaExtraInfo.PrepareTeamBox);
				_0024Jdb._0024zZd(userId, p1.BattleType, rawPeakArenaExtraInfo.InitSelfCharIds, rawPeakArenaExtraInfo.InitPublicCharIds, rawPeakArenaExtraInfo.InitPrepareCharIds);
				_0024Jdb._0024yZd(userId, rawPeakArenaExtraInfo.AchieveTagIds);
				battleBase._0024Vfd(userId, rawPeakArenaExtraInfo.PublicPlayerBox);
				battleBase._0024XYC(rawPeakArenaExtraInfo.AllPublicPlayerBox, p1.PublicBoxPlayerCount);
			}
		}
		battleBase._0024tXA((ControllerId controllerId, BattleType battleType, List<CharInstanceInfo> list, List<CharInstanceInfo> list2) =>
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
			GameSessionControllerInfo gameSessionControllerInfo = _0024jdb._0024DJd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == controllerId);
			if (gameSessionControllerInfo == null)
			{
				_0024qrB("OnUpdatePrepareTeam, failed to find controller info: {0}", controllerId);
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
				BattleBase battleBase2 = _0024jdb._0024eJd();
				string userId2 = gameSessionControllerInfo.BasicInfo.UserId;
				_0024Jdb._0024baD(userId2, battleType, selfCharIds, publicCharIds);
				list.Clear();
				list2.Clear();
				List<CharInstanceInfo> p2 = new List<CharInstanceInfo>();
				_0024Jdb._0024jZd(userId2, list, list2, p2);
				battleBase2._0024Vfd(userId2, list2);
			}
		});
	}

	private void _0024HIB(ControllerId p1, BattleType p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		switch (p2)
		{
		case BattleType.BattleType_PeakArena:
			if (p3.Count == 0 && p4.Count == 0)
			{
				return;
			}
			break;
		case BattleType.BattleType_PeakArenaPlus:
		case BattleType.BattleType_PeakArenaOldWorld:
			if (p3.Count == 0)
			{
				return;
			}
			break;
		default:
			return;
		}
		GameSessionControllerInfo gameSessionControllerInfo = _0024jdb._0024DJd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == p1);
		if (gameSessionControllerInfo == null)
		{
			_0024qrB("OnUpdatePrepareTeam, failed to find controller info: {0}", p1);
			return;
		}
		List<int> selfCharIds = new List<int>();
		List<int> publicCharIds = new List<int>();
		p3.ForEach((CharInstanceInfo charInstanceInfo) =>
		{
			selfCharIds.Add(charInstanceInfo.m_charId);
		});
		p4.ForEach((CharInstanceInfo charInstanceInfo) =>
		{
			publicCharIds.Add(charInstanceInfo.m_charId);
		});
		BattleBase battleBase = _0024jdb._0024eJd();
		string userId = gameSessionControllerInfo.BasicInfo.UserId;
		_0024Jdb._0024baD(userId, p2, selfCharIds, publicCharIds);
		p3.Clear();
		p4.Clear();
		List<CharInstanceInfo> p5 = new List<CharInstanceInfo>();
		_0024Jdb._0024jZd(userId, p3, p4, p5);
		battleBase._0024Vfd(userId, p4);
	}

	private void _0024iIB(ControllerId p1, List<int> p2, List<CharInstanceInfo> p3)
	{
		p3.Clear();
		GameSessionControllerInfo gameSessionControllerInfo = _0024jdb._0024DJd().ControllerInfos.FirstOrDefault((GameSessionControllerInfo gameSessionControllerInfo2) => gameSessionControllerInfo2.BasicInfo.ControllerId == p1);
		if (gameSessionControllerInfo == null)
		{
			_0024qrB("OnGetBanPickCharInstanceInfos, failed to find controller info: {0}", p1);
		}
		else
		{
			string userId = gameSessionControllerInfo.BasicInfo.UserId;
			_0024Jdb._0024caD(userId, p2, p3);
		}
	}

	private ICustomizedProviderClientForBattle _0024IIB(BattleType p1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(p1);
		if (customizedProviderForBattle == null)
		{
			return null;
		}
		return customizedProviderForBattle as ICustomizedProviderClientForBattle;
	}
}
