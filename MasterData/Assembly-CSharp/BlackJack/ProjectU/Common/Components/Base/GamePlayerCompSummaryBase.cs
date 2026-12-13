using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSummaryBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSummaryBase, IGamePlayerComp, IGamePlayerSummaryBase, IGameEventPipeListener
{
	private BusinessCard _0024Upb = new BusinessCard();

	private IGamePlayerCompEventPipeBase _0024vpb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompFriendBase m_compFriendBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSelfBuildSectBase;

	protected ISummaryDataContainerBase m_summaryDCBase;

	protected IBusinessCardDataContainerBase m_businessCardDCBase;

	protected IUserSimpleInfoDataContainerBase m_userSimpleInfoDCBase;

	protected IGamePlayerContextEnv m_env;

	private static readonly HashSet<GameEventIdDefine> _0024Vpb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.PlayerLevelUp,
		GameEventIdDefine.HeadIconUpdate,
		GameEventIdDefine.CharSkinChange,
		GameEventIdDefine.ChangeName,
		GameEventIdDefine.PlayerLogin,
		GameEventIdDefine.PlayerLogout,
		GameEventIdDefine.ReceiveFriendLikes,
		GameEventIdDefine.CharacterBattlePowerUp,
		GameEventIdDefine.CompleteMission,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.BusinessCardSet,
		GameEventIdDefine.PlayerRecharge,
		GameEventIdDefine.QuitGuild,
		GameEventIdDefine.KickOutGuild,
		GameEventIdDefine.GuildDisband,
		GameEventIdDefine.PeakArenaFlagSet,
		GameEventIdDefine.PeakArenaFlagClear,
		GameEventIdDefine.PeakArenaInfoUpdate,
		GameEventIdDefine.PeakArenaIndexUpdate,
		GameEventIdDefine.EquipBadge,
		GameEventIdDefine.TrophyAdd,
		GameEventIdDefine.AddBadge,
		GameEventIdDefine.SetCharacterShowSwitch,
		GameEventIdDefine.SBSectPlaqueStyleChange
	};

	public Action<UserSummary, bool> EventOnUserSummaryUpdate;

	public override string GetName()
	{
		return "Summary";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_env = _0024fQB()._0024zpD();
		m_summaryDCBase = _0024fQB()._0024fqd();
		m_businessCardDCBase = _0024fQB()._0024Fqd();
		m_userSimpleInfoDCBase = _0024fQB()._0024gqd();
		_0024vpb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFriendBase = _0024fQB()._0024ypD<IGamePlayerCompFriendBase>("Friend");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024fQB()._0024ypD<IGamePlayerCompRiftBase>("Rift");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compSelfBuildSectBase = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Pjc();
		_0024nNe();
		_0024NNe();
		_0024vpb._0024PsD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Vpb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024qjc(_1.m_eventId))
		{
			return;
		}
		bool flag = false;
		bool arg = false;
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
			if (!(_1 is GameEventDefault { m_p1: var p4 }))
			{
				return;
			}
			m_summaryDCBase._0024vZe(p4);
			m_userSimpleInfoDCBase._0024FaE(p4);
			flag = true;
			break;
		case GameEventIdDefine.HeadIconUpdate:
		{
			if (!(_1 is ObjectGameEvent objectGameEvent2))
			{
				return;
			}
			long num = objectGameEvent2._0024Bhb<long>(0);
			long num2 = objectGameEvent2._0024Bhb<long>(1);
			m_summaryDCBase._0024VZe(num);
			m_summaryDCBase._0024wZe(num2);
			flag = true;
			break;
		}
		case GameEventIdDefine.ChangeName:
			if (!(_1 is ObjectGameEvent objectGameEvent))
			{
				return;
			}
			_0024LNe(objectGameEvent);
			flag = true;
			break;
		case GameEventIdDefine.PlayerLogout:
			m_summaryDCBase._0024WZe(m_compBasicCtxBase._0024TID());
			flag = true;
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			_0024Mjc(_1 as GameEventDefault);
			flag = true;
			break;
		case GameEventIdDefine.CompleteMission:
			_0024njc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024Njc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BusinessCardSet:
			_0024Ojc();
			break;
		case GameEventIdDefine.CharSkinChange:
			if (_1 is GameEventDefault { m_p1: var p5, m_p2: var p6 })
			{
				_0024ojc(p5, p6);
			}
			break;
		case GameEventIdDefine.PlayerRecharge:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024mNe(gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.QuitGuild:
		case GameEventIdDefine.GuildDisband:
		case GameEventIdDefine.KickOutGuild:
			m_summaryDCBase._0024XZe(null);
			flag = true;
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p3 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024aaE(p3);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p2 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024AaE(p2);
			break;
		}
		case GameEventIdDefine.PeakArenaInfoUpdate:
		{
			PeakArenaInfo peakArenaInfo = (_1 as ObjectGameEvent)._0024Bhb<PeakArenaInfo>(0);
			_0024mjc(peakArenaInfo);
			break;
		}
		case GameEventIdDefine.PeakArenaIndexUpdate:
		{
			int p = (_1 as GameEventDefault).m_p1;
			_0024pjc(p);
			break;
		}
		case GameEventIdDefine.EquipBadge:
			_0024Qjc();
			break;
		case GameEventIdDefine.TrophyAdd:
			_0024Rjc();
			break;
		case GameEventIdDefine.AddBadge:
		{
			if (!(_1 is GameEventDefault gameEventDefault))
			{
				return;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gameEventDefault.m_p1);
			if (configDataItemInfo == null || configDataItemInfo.FunType != ItemFunType.ItemFunType_AddBadge)
			{
				return;
			}
			_0024rjc();
			break;
		}
		case GameEventIdDefine.SetCharacterShowSwitch:
			_0024sjc();
			flag = true;
			arg = true;
			break;
		case GameEventIdDefine.SBSectPlaqueStyleChange:
			_0024Sjc();
			flag = true;
			arg = true;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case GameEventIdDefine.PlayerLogin:
		case GameEventIdDefine.ReceiveFriendLikes:
			break;
		}
		if (flag && EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_0024gyD(), arg);
		}
	}

	private void _0024mjc(PeakArenaInfo _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		PeakArenaInfo peakArenaInfo = null;
		foreach (PeakArenaInfo peakArenaInfo2 in playerBusinessCardInfo.PeakArenaInfos)
		{
			if (_1.SeasonId == peakArenaInfo2.SeasonId)
			{
				peakArenaInfo = peakArenaInfo2;
			}
		}
		if (peakArenaInfo != null)
		{
			playerBusinessCardInfo.PeakArenaInfos.Remove(peakArenaInfo);
		}
		playerBusinessCardInfo.PeakArenaInfos.Add(_1);
		m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
	}

	protected virtual void _0024LNe(ObjectGameEvent _1)
	{
		string text = _1._0024Bhb<string>(0);
		m_summaryDCBase._0024UZe(text);
		m_userSimpleInfoDCBase._0024gaE(text);
	}

	protected void _0024Mjc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int battlePower = m_compCharacterBase._0024gMD();
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		playerBusinessCardInfo.BattlePower = battlePower;
		List<IStaticActor> list = m_compCharacterBase._0024IMD(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item2 in list)
		{
			CharSimplestInfo item = item2._0024NLD();
			playerBusinessCardInfo.Characters.Add(item);
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item3 in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item3.Value.CharId == p)
			{
				IStaticActor staticActor = m_compCharacterBase._0024qmD(p);
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item3.Key, staticActor._0024NLD());
			}
		}
		m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
		int num = m_compCharacterBase._0024HMD();
		if (num != m_summaryDCBase._0024baE().ChampionCharId)
		{
			m_summaryDCBase._0024YZe(num);
		}
		int num2 = m_compCharacterBase._0024gMD();
		m_summaryDCBase._0024zZe(num2);
		int num3 = m_compCharacterBase._0024FMD(p);
		m_summaryDCBase._0024CaE(p, num3);
	}

	protected void _0024njc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p);
		if (configDataMissionInfo == null)
		{
			_0024HQB("Invalid MissionId={0}", p);
		}
		else if (MissionHelper._0024Rjb(configDataMissionInfo.MissionType))
		{
			PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
			playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024RXD();
			m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
		}
	}

	protected void _0024Njc(EnumableGameEvent _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		int num = m_compRiftBase._0024tWD();
		int num2 = m_compRiftBase._0024sWD();
		bool flag = false;
		if (playerBusinessCardInfo.RiftAchievementCount != num)
		{
			playerBusinessCardInfo.RiftAchievementCount = num;
			flag = true;
		}
		if (playerBusinessCardInfo.RiftStars != num2)
		{
			playerBusinessCardInfo.RiftStars = num2;
			flag = true;
		}
		if (flag)
		{
			m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
		}
	}

	private void _0024ojc(int _1, int _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		foreach (CharSimplestInfo character in playerBusinessCardInfo.Characters)
		{
			if (character.CharId == _1)
			{
				character.SkinId = _1;
				m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
			}
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item.Value.CharId == _1)
			{
				playerBusinessCardInfo.DisplayCharacterDic.get_Item(item.Key).SkinId = _1;
				m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
			}
		}
	}

	private void _0024Ojc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024IuD();
		playerBusinessCardInfo.DisplayCharacterDic.Clear();
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item in playerBusinessCardInfo.CardInfoSet.DisplayCharacterIdDic)
		{
			playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, new CharSimplestInfo());
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item.Value);
			if (staticActor != null)
			{
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, staticActor._0024NLD());
			}
		}
		m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
	}

	protected virtual void _0024mNe(int _1)
	{
	}

	public BusinessCard _0024FyD()
	{
		_0024Upb.Summary = _0024gyD();
		_0024Upb.CardInfo = _0024GyD();
		return _0024Upb;
	}

	public UserSummary _0024gyD()
	{
		return m_summaryDCBase._0024baE();
	}

	public PlayerBusinessCardInfo _0024GyD()
	{
		return m_businessCardDCBase._0024pZe();
	}

	public void _0024hyD(string _1)
	{
		m_summaryDCBase._0024XZe(_1);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_0024gyD(), arg2: false);
		}
	}

	public void _0024HyD(List<int> _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in _1)
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024omD(item);
			if (characterInfo != null)
			{
				dictionary.Add(item, characterInfo.BattlePower);
			}
		}
		m_summaryDCBase._0024caE(dictionary);
	}

	public void _0024MNe(int _1)
	{
		m_summaryDCBase._0024daE(_1);
	}

	public int _0024iyD()
	{
		return m_summaryDCBase._0024DaE();
	}

	public void _0024IyD(IList<KeyValuePair<int, DateTime>> _1)
	{
		m_businessCardDCBase._0024qZe(_1);
	}

	public void _0024jyD(IDictionary<Rarity, int> _1)
	{
		m_businessCardDCBase._0024sZe(_1);
	}

	public void _0024JyD(BusinessCard _1)
	{
		m_businessCardDCBase._0024PZe(_1.CardInfo);
		m_summaryDCBase._0024jfD(_1.Summary);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_1.Summary, arg2: false);
		}
	}

	public void _0024pjc(int _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		playerBusinessCardInfo.SelectedPeakArenaIndex = _1;
		m_businessCardDCBase._0024PZe(playerBusinessCardInfo);
	}

	protected void _0024Pjc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024pZe();
		playerBusinessCardInfo.RiftStars = m_compRiftBase._0024sWD();
		playerBusinessCardInfo.RiftAchievementCount = m_compRiftBase._0024tWD();
		playerBusinessCardInfo.BattlePower = m_compCharacterBase._0024gMD();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024IuD();
		playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024RXD();
		playerBusinessCardInfo.PeakArenaInfos.Clear();
		foreach (PeakArenaInfo item2 in m_compPeakArenaBase._0024fae())
		{
			playerBusinessCardInfo.PeakArenaInfos.Add(item2);
		}
		playerBusinessCardInfo.SelectedPeakArenaIndex = m_compPeakArenaBase._0024gae();
		List<IStaticActor> list = m_compCharacterBase._0024IMD(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item3 in list)
		{
			CharSimplestInfo item = item3._0024NLD();
			playerBusinessCardInfo.Characters.Add(item);
		}
		playerBusinessCardInfo.DisplayCharacterDic.Clear();
		if (playerBusinessCardInfo.CardInfoSet.DisplayCharacterIdDic.Count == 0)
		{
			int num = 0;
			foreach (BusinessCardDisPlayCharacterSite value in Enum.GetValues(typeof(BusinessCardDisPlayCharacterSite)))
			{
				if (num < list.Count)
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(value, list.get_Item(num)._0024NLD());
				}
				else
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(value, new CharSimplestInfo());
				}
				num++;
			}
		}
		else
		{
			foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item4 in playerBusinessCardInfo.CardInfoSet.DisplayCharacterIdDic)
			{
				IStaticActor staticActor = m_compCharacterBase._0024qmD(item4.Value);
				if (staticActor != null)
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, staticActor._0024NLD());
				}
				else
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, new CharSimplestInfo());
				}
			}
		}
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount = m_compBasicCtxBase._0024YjD().ToDictionary((KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Value);
		playerBusinessCardInfo.EquipBadges.Clear();
		playerBusinessCardInfo.EquipBadges.AddRange(m_compBasicCtxBase._0024zjD());
		playerBusinessCardInfo.UnlockBadgeCount = m_compBasicCtxBase._0024QjD().Count;
	}

	protected virtual void _0024nNe()
	{
		UserSummary userSummary = m_summaryDCBase._0024baE();
		if (userSummary == null)
		{
			userSummary = new UserSummary();
		}
		m_compBasicCtxBase._0024pjD();
		DateTime logoutTime = m_compBasicCtxBase._0024TID();
		string text = m_compBasicCtxBase._0024ojD();
		int level = m_compBasicCtxBase._0024uiD();
		string name = m_compBasicCtxBase._0024tiD();
		long headIcon = m_compBasicCtxBase._0024wiD();
		int championCharId = m_compCharacterBase._0024HMD();
		int allCharBattlePower = m_compCharacterBase._0024gMD();
		int sBSectPlaqueStyleId = m_compSelfBuildSectBase._0024iDe();
		long battleShowIcon = m_compBasicCtxBase._0024XiD();
		userSummary.UserId = text;
		userSummary.Name = name;
		userSummary.AllCharBattlePower = allCharBattlePower;
		userSummary.ChampionCharId = championCharId;
		userSummary.HeadIcon = headIcon;
		userSummary.BattleShowIcon = battleShowIcon;
		userSummary.Level = level;
		userSummary.LogoutTime = logoutTime;
		userSummary.Online = true;
		userSummary.CurrChannelId = m_env.GetCurrChannelIdFromUserId(text);
		userSummary.GuildName = m_env.GetGuildName();
		userSummary.PeakArenaFlag.Clear();
		userSummary.PeakArenaFlag.SetBits(m_compBasicCtxBase._0024ljD().ToList());
		userSummary.SBSectPlaqueStyleId = sBSectPlaqueStyleId;
		userSummary.FriendAidCharInfos.Clear();
		foreach (int item in m_compFriendBase._0024wuD())
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024omD(item);
			if (characterInfo != null)
			{
				userSummary.FriendAidCharInfos.Add(item, characterInfo.BattlePower);
			}
		}
		if (userSummary._0024Sib())
		{
			int num = userSummary._0024tib();
			userSummary.PeakArenaPlayOffRank = m_compPeakArenaBase._0024Eae(num)?.PlayOffRank ?? 0;
		}
		if (m_compBasicCtxBase._0024SjD() == 0)
		{
			userSummary.EquipTitleId = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultNameplate);
		}
		else
		{
			userSummary.EquipTitleId = m_compBasicCtxBase._0024SjD();
		}
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			userSummary.CharacterShowSwitchState.set_Item(value, m_compBasicCtxBase._0024yjD(value));
		}
		m_summaryDCBase._0024BaE(userSummary);
	}

	protected virtual void _0024NNe()
	{
	}

	private bool _0024qjc(GameEventIdDefine _1)
	{
		return _0024Vpb.Contains(_1);
	}

	private void _0024Qjc()
	{
		IList<KeyValuePair<int, DateTime>> list = m_compBasicCtxBase._0024zjD();
		m_businessCardDCBase._0024qZe(list);
	}

	private void _0024rjc()
	{
		int count = m_compBasicCtxBase._0024QjD().Count;
		m_businessCardDCBase._0024QZe(count);
	}

	private void _0024Rjc()
	{
		IDictionary<Rarity, int> dictionary = m_compBasicCtxBase._0024YjD();
		m_businessCardDCBase._0024sZe(dictionary);
	}

	private void _0024sjc()
	{
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			bool flag = m_compBasicCtxBase._0024yjD(value);
			m_summaryDCBase._0024eaE(value, flag);
		}
	}

	private void _0024Sjc()
	{
		int num = m_compSelfBuildSectBase._0024iDe();
		m_summaryDCBase._0024ZZe(num);
	}
}
