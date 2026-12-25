using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSummaryBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompSummaryBase, IGamePlayerComp, IGamePlayerSummaryBase, IGameEventPipeListener
{
	private BusinessCard _0024sPb = new BusinessCard();

	private IGamePlayerCompEventPipeBase _0024SPb;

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

	private static readonly HashSet<GameEventIdDefine> _0024tPb = new HashSet<GameEventIdDefine>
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
		m_env = _0024NrB()._0024bQD();
		m_summaryDCBase = _0024NrB()._0024hrd();
		m_businessCardDCBase = _0024NrB()._0024Hrd();
		m_userSimpleInfoDCBase = _0024NrB()._0024ird();
		_0024SPb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFriendBase = _0024NrB()._0024aQD<IGamePlayerCompFriendBase>("Friend");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024NrB()._0024aQD<IGamePlayerCompRiftBase>("Rift");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compSelfBuildSectBase = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024Dkc();
		_0024cpe();
		_0024Cpe();
		_0024SPb._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024tPb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024ekc(p1.m_eventId))
		{
			return;
		}
		bool flag = false;
		bool arg = false;
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
			if (!(p1 is GameEventDefault { m_p1: var p7 }))
			{
				return;
			}
			m_summaryDCBase._0024kbE(p7);
			m_userSimpleInfoDCBase._0024UbE(p7);
			flag = true;
			break;
		case GameEventIdDefine.HeadIconUpdate:
		{
			if (!(p1 is ObjectGameEvent objectGameEvent))
			{
				return;
			}
			long p10 = objectGameEvent._0024HHb<long>(0);
			long p11 = objectGameEvent._0024HHb<long>(1);
			m_summaryDCBase._0024KbE(p10);
			m_summaryDCBase._0024lbE(p11);
			flag = true;
			break;
		}
		case GameEventIdDefine.ChangeName:
			if (!(p1 is ObjectGameEvent p2))
			{
				return;
			}
			_0024Ape(p2);
			flag = true;
			break;
		case GameEventIdDefine.PlayerLogout:
			m_summaryDCBase._0024LbE(m_compBasicCtxBase._0024VJD());
			flag = true;
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			_0024Akc(p1 as GameEventDefault);
			flag = true;
			break;
		case GameEventIdDefine.CompleteMission:
			_0024bkc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024Bkc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BusinessCardSet:
			_0024Ckc();
			break;
		case GameEventIdDefine.CharSkinChange:
			if (p1 is GameEventDefault { m_p1: var p8, m_p2: var p9 })
			{
				_0024ckc(p8, p9);
			}
			break;
		case GameEventIdDefine.PlayerRecharge:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024bpe(gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.QuitGuild:
		case GameEventIdDefine.GuildDisband:
		case GameEventIdDefine.KickOutGuild:
			m_summaryDCBase._0024MbE(null);
			flag = true;
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p6 = (PeakArenaFlag)(p1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024pbE(p6);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p5 = (PeakArenaFlag)(p1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024PbE(p5);
			break;
		}
		case GameEventIdDefine.PeakArenaInfoUpdate:
		{
			PeakArenaInfo p4 = (p1 as ObjectGameEvent)._0024HHb<PeakArenaInfo>(0);
			_0024akc(p4);
			break;
		}
		case GameEventIdDefine.PeakArenaIndexUpdate:
		{
			int p3 = (p1 as GameEventDefault).m_p1;
			_0024dkc(p3);
			break;
		}
		case GameEventIdDefine.EquipBadge:
			_0024Ekc();
			break;
		case GameEventIdDefine.TrophyAdd:
			_0024Fkc();
			break;
		case GameEventIdDefine.AddBadge:
		{
			if (!(p1 is GameEventDefault gameEventDefault))
			{
				return;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gameEventDefault.m_p1);
			if (configDataItemInfo == null || configDataItemInfo.FunType != ItemFunType.ItemFunType_AddBadge)
			{
				return;
			}
			_0024fkc();
			break;
		}
		case GameEventIdDefine.SetCharacterShowSwitch:
			_0024gkc();
			flag = true;
			arg = true;
			break;
		case GameEventIdDefine.SBSectPlaqueStyleChange:
			_0024Gkc();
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
			EventOnUserSummaryUpdate(_0024izD(), arg);
		}
	}

	private void _0024akc(PeakArenaInfo p1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		PeakArenaInfo peakArenaInfo = null;
		foreach (PeakArenaInfo peakArenaInfo2 in playerBusinessCardInfo.PeakArenaInfos)
		{
			if (p1.SeasonId == peakArenaInfo2.SeasonId)
			{
				peakArenaInfo = peakArenaInfo2;
			}
		}
		if (peakArenaInfo != null)
		{
			playerBusinessCardInfo.PeakArenaInfos.Remove(peakArenaInfo);
		}
		playerBusinessCardInfo.PeakArenaInfos.Add(p1);
		m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
	}

	protected virtual void _0024Ape(ObjectGameEvent p1)
	{
		string p2 = p1._0024HHb<string>(0);
		m_summaryDCBase._0024JbE(p2);
		m_userSimpleInfoDCBase._0024vbE(p2);
	}

	protected void _0024Akc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int battlePower = m_compCharacterBase._0024iND();
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		playerBusinessCardInfo.BattlePower = battlePower;
		List<IStaticActor> list = m_compCharacterBase._0024KND(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item2 in list)
		{
			CharSimplestInfo item = item2._0024PMD();
			playerBusinessCardInfo.Characters.Add(item);
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item3 in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item3.Value.CharId == p2)
			{
				IStaticActor staticActor = m_compCharacterBase._0024snD(p2);
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item3.Key, staticActor._0024PMD());
			}
		}
		m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
		int num = m_compCharacterBase._0024JND();
		if (num != m_summaryDCBase._0024qbE().ChampionCharId)
		{
			m_summaryDCBase._0024NbE(num);
		}
		int p3 = m_compCharacterBase._0024iND();
		m_summaryDCBase._0024obE(p3);
		int p4 = m_compCharacterBase._0024HND(p2);
		m_summaryDCBase._0024RbE(p2, p4);
	}

	protected void _0024bkc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2);
		if (configDataMissionInfo == null)
		{
			_0024qrB("Invalid MissionId={0}", p2);
		}
		else if (MissionHelper._0024XJb(configDataMissionInfo.MissionType))
		{
			PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
			playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024TYD();
			m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
		}
	}

	protected void _0024Bkc(EnumableGameEvent p1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		int num = m_compRiftBase._0024vXD();
		int num2 = m_compRiftBase._0024uXD();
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
			m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
		}
	}

	private void _0024ckc(int p1, int p2)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		foreach (CharSimplestInfo character in playerBusinessCardInfo.Characters)
		{
			if (character.CharId == p1)
			{
				character.SkinId = p2;
				m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
			}
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item.Value.CharId == p1)
			{
				playerBusinessCardInfo.DisplayCharacterDic.get_Item(item.Key).SkinId = p2;
				m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
			}
		}
	}

	private void _0024Ckc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024KvD();
		playerBusinessCardInfo.DisplayCharacterDic.Clear();
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item in playerBusinessCardInfo.CardInfoSet.DisplayCharacterIdDic)
		{
			playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, new CharSimplestInfo());
			IStaticActor staticActor = m_compCharacterBase._0024snD(item.Value);
			if (staticActor != null)
			{
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, staticActor._0024PMD());
			}
		}
		m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
	}

	protected virtual void _0024bpe(int p1)
	{
	}

	public BusinessCard _0024HzD()
	{
		_0024sPb.Summary = _0024izD();
		_0024sPb.CardInfo = _0024IzD();
		return _0024sPb;
	}

	public UserSummary _0024izD()
	{
		return m_summaryDCBase._0024qbE();
	}

	public PlayerBusinessCardInfo _0024IzD()
	{
		return m_businessCardDCBase._0024ebE();
	}

	public void _0024jzD(string p1)
	{
		m_summaryDCBase._0024MbE(p1);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_0024izD(), arg2: false);
		}
	}

	public void _0024JzD(List<int> p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in p1)
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024qnD(item);
			if (characterInfo != null)
			{
				dictionary.Add(item, characterInfo.BattlePower);
			}
		}
		m_summaryDCBase._0024rbE(dictionary);
	}

	public void _0024Bpe(int p1)
	{
		m_summaryDCBase._0024sbE(p1);
	}

	public int _0024kzD()
	{
		return m_summaryDCBase._0024SbE();
	}

	public void _0024KzD(IList<KeyValuePair<int, DateTime>> p1)
	{
		m_businessCardDCBase._0024fbE(p1);
	}

	public void _0024lzD(IDictionary<Rarity, int> p1)
	{
		m_businessCardDCBase._0024hbE(p1);
	}

	public void _0024LzD(BusinessCard p1)
	{
		m_businessCardDCBase._0024EbE(p1.CardInfo);
		m_summaryDCBase._0024lgD(p1.Summary);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(p1.Summary, arg2: false);
		}
	}

	public void _0024dkc(int p1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		playerBusinessCardInfo.SelectedPeakArenaIndex = p1;
		m_businessCardDCBase._0024EbE(playerBusinessCardInfo);
	}

	protected void _0024Dkc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024ebE();
		playerBusinessCardInfo.RiftStars = m_compRiftBase._0024uXD();
		playerBusinessCardInfo.RiftAchievementCount = m_compRiftBase._0024vXD();
		playerBusinessCardInfo.BattlePower = m_compCharacterBase._0024iND();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024KvD();
		playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024TYD();
		playerBusinessCardInfo.PeakArenaInfos.Clear();
		foreach (PeakArenaInfo item2 in m_compPeakArenaBase._0024hbe())
		{
			playerBusinessCardInfo.PeakArenaInfos.Add(item2);
		}
		playerBusinessCardInfo.SelectedPeakArenaIndex = m_compPeakArenaBase._0024ibe();
		List<IStaticActor> list = m_compCharacterBase._0024KND(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item3 in list)
		{
			CharSimplestInfo item = item3._0024PMD();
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
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(value, list.get_Item(num)._0024PMD());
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
				IStaticActor staticActor = m_compCharacterBase._0024snD(item4.Value);
				if (staticActor != null)
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, staticActor._0024PMD());
				}
				else
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, new CharSimplestInfo());
				}
			}
		}
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount = m_compBasicCtxBase._0024AKD().ToDictionary((KeyValuePair<Rarity, int> p1) => p1.Key, (KeyValuePair<Rarity, int> p1) => p1.Value);
		playerBusinessCardInfo.EquipBadges.Clear();
		playerBusinessCardInfo.EquipBadges.AddRange(m_compBasicCtxBase._0024bKD());
		playerBusinessCardInfo.UnlockBadgeCount = m_compBasicCtxBase._0024SkD().Count;
	}

	protected virtual void _0024cpe()
	{
		UserSummary userSummary = m_summaryDCBase._0024qbE();
		if (userSummary == null)
		{
			userSummary = new UserSummary();
		}
		m_compBasicCtxBase._0024rkD();
		DateTime logoutTime = m_compBasicCtxBase._0024VJD();
		string text = m_compBasicCtxBase._0024qkD();
		int level = m_compBasicCtxBase._0024wjD();
		string name = m_compBasicCtxBase._0024vjD();
		long headIcon = m_compBasicCtxBase._0024yjD();
		int championCharId = m_compCharacterBase._0024JND();
		int allCharBattlePower = m_compCharacterBase._0024iND();
		int sBSectPlaqueStyleId = m_compSelfBuildSectBase._0024QEe();
		long battleShowIcon = m_compBasicCtxBase._0024ZjD();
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
		userSummary.PeakArenaFlag.SetBits(m_compBasicCtxBase._0024nkD().ToList());
		userSummary.SBSectPlaqueStyleId = sBSectPlaqueStyleId;
		userSummary.FriendAidCharInfos.Clear();
		foreach (int item in m_compFriendBase._0024yvD())
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024qnD(item);
			if (characterInfo != null)
			{
				userSummary.FriendAidCharInfos.Add(item, characterInfo.BattlePower);
			}
		}
		if (userSummary._0024YIb())
		{
			int p = userSummary._0024zIb();
			userSummary.PeakArenaPlayOffRank = m_compPeakArenaBase._0024Gbe(p)?.PlayOffRank ?? 0;
		}
		if (m_compBasicCtxBase._0024UkD() == 0)
		{
			userSummary.EquipTitleId = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultNameplate);
		}
		else
		{
			userSummary.EquipTitleId = m_compBasicCtxBase._0024UkD();
		}
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			userSummary.CharacterShowSwitchState.set_Item(value, m_compBasicCtxBase._0024aKD(value));
		}
		m_summaryDCBase._0024QbE(userSummary);
	}

	protected virtual void _0024Cpe()
	{
	}

	private bool _0024ekc(GameEventIdDefine p1)
	{
		return _0024tPb.Contains(p1);
	}

	private void _0024Ekc()
	{
		IList<KeyValuePair<int, DateTime>> p = m_compBasicCtxBase._0024bKD();
		m_businessCardDCBase._0024fbE(p);
	}

	private void _0024fkc()
	{
		int count = m_compBasicCtxBase._0024SkD().Count;
		m_businessCardDCBase._0024FbE(count);
	}

	private void _0024Fkc()
	{
		IDictionary<Rarity, int> p = m_compBasicCtxBase._0024AKD();
		m_businessCardDCBase._0024hbE(p);
	}

	private void _0024gkc()
	{
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			bool p2 = m_compBasicCtxBase._0024aKD(value);
			m_summaryDCBase._0024tbE(value, p2);
		}
	}

	private void _0024Gkc()
	{
		int p = m_compSelfBuildSectBase._0024QEe();
		m_summaryDCBase._0024ObE(p);
	}
}
