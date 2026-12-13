using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSummaryBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSummaryBase, IGamePlayerComp, IGamePlayerSummaryBase, IGameEventPipeListener
{
	private BusinessCard _0024uMb = new BusinessCard();

	private IGamePlayerCompEventPipeBase _0024UMb;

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

	private static readonly HashSet<GameEventIdDefine> _0024vMb = new HashSet<GameEventIdDefine>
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
		m_env = _0024kPB()._0024jkD();
		m_summaryDCBase = _0024kPB()._0024cLd();
		m_businessCardDCBase = _0024kPB()._0024CLd();
		m_userSimpleInfoDCBase = _0024kPB()._0024dLd();
		_0024UMb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFriendBase = _0024kPB()._0024ikD<IGamePlayerCompFriendBase>("Friend");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024kPB()._0024ikD<IGamePlayerCompRiftBase>("Rift");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compSelfBuildSectBase = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024qGc();
		_0024bHe();
		_0024BHe();
		_0024UMb._0024ZMD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024vMb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024QGc(_1.m_eventId))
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
			m_summaryDCBase._0024bTe(p4);
			m_userSimpleInfoDCBase._0024LTe(p4);
			flag = true;
			break;
		case GameEventIdDefine.HeadIconUpdate:
		{
			if (!(_1 is ObjectGameEvent objectGameEvent2))
			{
				return;
			}
			long num = objectGameEvent2._0024zGb<long>(0);
			long num2 = objectGameEvent2._0024zGb<long>(1);
			m_summaryDCBase._0024BTe(num);
			m_summaryDCBase._0024cTe(num2);
			flag = true;
			break;
		}
		case GameEventIdDefine.ChangeName:
			if (!(_1 is ObjectGameEvent objectGameEvent))
			{
				return;
			}
			_0024Zhe(objectGameEvent);
			flag = true;
			break;
		case GameEventIdDefine.PlayerLogout:
			m_summaryDCBase._0024CTe(m_compBasicCtxBase._0024vDD());
			flag = true;
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			_0024nGc(_1 as GameEventDefault);
			flag = true;
			break;
		case GameEventIdDefine.CompleteMission:
			_0024NGc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024oGc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BusinessCardSet:
			_0024pGc();
			break;
		case GameEventIdDefine.CharSkinChange:
			if (_1 is GameEventDefault { m_p1: var p5, m_p2: var p6 })
			{
				_0024OGc(p5, p6);
			}
			break;
		case GameEventIdDefine.PlayerRecharge:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024aHe(gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.QuitGuild:
		case GameEventIdDefine.GuildDisband:
		case GameEventIdDefine.KickOutGuild:
			m_summaryDCBase._0024DTe(null);
			flag = true;
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p3 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024gTe(p3);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p2 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_summaryDCBase._0024GTe(p2);
			break;
		}
		case GameEventIdDefine.PeakArenaInfoUpdate:
		{
			PeakArenaInfo peakArenaInfo = (_1 as ObjectGameEvent)._0024zGb<PeakArenaInfo>(0);
			_0024MGc(peakArenaInfo);
			break;
		}
		case GameEventIdDefine.PeakArenaIndexUpdate:
		{
			int p = (_1 as GameEventDefault).m_p1;
			_0024PGc(p);
			break;
		}
		case GameEventIdDefine.EquipBadge:
			_0024rGc();
			break;
		case GameEventIdDefine.TrophyAdd:
			_0024sGc();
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
			_0024RGc();
			break;
		}
		case GameEventIdDefine.SetCharacterShowSwitch:
			_0024SGc();
			flag = true;
			arg = true;
			break;
		case GameEventIdDefine.SBSectPlaqueStyleChange:
			_0024tGc();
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
			EventOnUserSummaryUpdate(_0024OSD(), arg);
		}
	}

	private void _0024MGc(PeakArenaInfo _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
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
		m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
	}

	protected virtual void _0024Zhe(ObjectGameEvent _1)
	{
		string text = _1._0024zGb<string>(0);
		m_summaryDCBase._0024ATe(text);
		m_userSimpleInfoDCBase._0024mTe(text);
	}

	protected void _0024nGc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int battlePower = m_compCharacterBase._0024qhD();
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		playerBusinessCardInfo.BattlePower = battlePower;
		List<IStaticActor> list = m_compCharacterBase._0024ShD(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item2 in list)
		{
			CharSimplestInfo item = item2._0024pGD();
			playerBusinessCardInfo.Characters.Add(item);
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item3 in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item3.Value.CharId == p)
			{
				IStaticActor staticActor = m_compCharacterBase._0024ahD(p);
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item3.Key, staticActor._0024pGD());
			}
		}
		m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
		int num = m_compCharacterBase._0024RhD();
		if (num != m_summaryDCBase._0024hTe().ChampionCharId)
		{
			m_summaryDCBase._0024ETe(num);
		}
		int num2 = m_compCharacterBase._0024qhD();
		m_summaryDCBase._0024fTe(num2);
		int num3 = m_compCharacterBase._0024PhD(p);
		m_summaryDCBase._0024ITe(p, num3);
	}

	protected void _0024NGc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p);
		if (configDataMissionInfo == null)
		{
			_0024MPB("Invalid MissionId={0}", p);
		}
		else if (MissionHelper._0024ojb(configDataMissionInfo.MissionType))
		{
			PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
			playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024aSD();
			m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
		}
	}

	protected void _0024oGc(EnumableGameEvent _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		int num = m_compRiftBase._0024BRD();
		int num2 = m_compRiftBase._0024ARD();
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
			m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
		}
	}

	private void _0024OGc(int _1, int _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		foreach (CharSimplestInfo character in playerBusinessCardInfo.Characters)
		{
			if (character.CharId == _1)
			{
				character.SkinId = _1;
				m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
			}
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>(playerBusinessCardInfo.DisplayCharacterDic))
		{
			if (item.Value.CharId == _1)
			{
				playerBusinessCardInfo.DisplayCharacterDic.get_Item(item.Key).SkinId = _1;
				m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
			}
		}
	}

	private void _0024pGc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024SOD();
		playerBusinessCardInfo.DisplayCharacterDic.Clear();
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item in playerBusinessCardInfo.CardInfoSet.DisplayCharacterIdDic)
		{
			playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, new CharSimplestInfo());
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item.Value);
			if (staticActor != null)
			{
				playerBusinessCardInfo.DisplayCharacterDic.set_Item(item.Key, staticActor._0024pGD());
			}
		}
		m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
	}

	protected virtual void _0024aHe(int _1)
	{
	}

	public BusinessCard _0024oSD()
	{
		_0024uMb.Summary = _0024OSD();
		_0024uMb.CardInfo = _0024pSD();
		return _0024uMb;
	}

	public UserSummary _0024OSD()
	{
		return m_summaryDCBase._0024hTe();
	}

	public PlayerBusinessCardInfo _0024pSD()
	{
		return m_businessCardDCBase._0024vte();
	}

	public void _0024PSD(string _1)
	{
		m_summaryDCBase._0024DTe(_1);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_0024OSD(), arg2: false);
		}
	}

	public void _0024qSD(List<int> _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in _1)
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024yGD(item);
			if (characterInfo != null)
			{
				dictionary.Add(item, characterInfo.BattlePower);
			}
		}
		m_summaryDCBase._0024iTe(dictionary);
	}

	public void _0024AHe(int _1)
	{
		m_summaryDCBase._0024jTe(_1);
	}

	public int _0024QSD()
	{
		return m_summaryDCBase._0024JTe();
	}

	public void _0024rSD(IList<KeyValuePair<int, DateTime>> _1)
	{
		m_businessCardDCBase._0024wte(_1);
	}

	public void _0024RSD(IDictionary<Rarity, int> _1)
	{
		m_businessCardDCBase._0024yte(_1);
	}

	public void _0024sSD(BusinessCard _1)
	{
		m_businessCardDCBase._0024Vte(_1.CardInfo);
		m_summaryDCBase._0024LaD(_1.Summary);
		if (EventOnUserSummaryUpdate != null)
		{
			EventOnUserSummaryUpdate(_1.Summary, arg2: false);
		}
	}

	public void _0024PGc(int _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		playerBusinessCardInfo.SelectedPeakArenaIndex = _1;
		m_businessCardDCBase._0024Vte(playerBusinessCardInfo);
	}

	protected void _0024qGc()
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = m_businessCardDCBase._0024vte();
		playerBusinessCardInfo.RiftStars = m_compRiftBase._0024ARD();
		playerBusinessCardInfo.RiftAchievementCount = m_compRiftBase._0024BRD();
		playerBusinessCardInfo.BattlePower = m_compCharacterBase._0024qhD();
		playerBusinessCardInfo.CardInfoSet = m_compFriendBase._0024SOD();
		playerBusinessCardInfo.MissionAchievementCount = m_compMissionBase._0024aSD();
		playerBusinessCardInfo.PeakArenaInfos.Clear();
		foreach (PeakArenaInfo item2 in m_compPeakArenaBase._0024NUD())
		{
			playerBusinessCardInfo.PeakArenaInfos.Add(item2);
		}
		playerBusinessCardInfo.SelectedPeakArenaIndex = m_compPeakArenaBase._0024OUD();
		List<IStaticActor> list = m_compCharacterBase._0024ShD(5);
		playerBusinessCardInfo.Characters.Clear();
		foreach (IStaticActor item3 in list)
		{
			CharSimplestInfo item = item3._0024pGD();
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
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(value, list.get_Item(num)._0024pGD());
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
				IStaticActor staticActor = m_compCharacterBase._0024ahD(item4.Value);
				if (staticActor != null)
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, staticActor._0024pGD());
				}
				else
				{
					playerBusinessCardInfo.DisplayCharacterDic.set_Item(item4.Key, new CharSimplestInfo());
				}
			}
		}
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount = m_compBasicCtxBase._0024aED().ToDictionary((KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Value);
		playerBusinessCardInfo.EquipBadges.Clear();
		playerBusinessCardInfo.EquipBadges.AddRange(m_compBasicCtxBase._0024AED());
		playerBusinessCardInfo.UnlockBadgeCount = m_compBasicCtxBase._0024seD().Count;
	}

	protected virtual void _0024bHe()
	{
		UserSummary userSummary = m_summaryDCBase._0024hTe();
		if (userSummary == null)
		{
			userSummary = new UserSummary();
		}
		m_compBasicCtxBase._0024QeD();
		DateTime logoutTime = m_compBasicCtxBase._0024vDD();
		string text = m_compBasicCtxBase._0024PeD();
		int level = m_compBasicCtxBase._0024VdD();
		string name = m_compBasicCtxBase._0024UdD();
		long headIcon = m_compBasicCtxBase._0024XdD();
		int championCharId = m_compCharacterBase._0024RhD();
		int allCharBattlePower = m_compCharacterBase._0024qhD();
		int sBSectPlaqueStyleId = m_compSelfBuildSectBase._0024kyD();
		long battleShowIcon = m_compBasicCtxBase._0024zdD();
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
		userSummary.PeakArenaFlag.SetBits(m_compBasicCtxBase._0024MeD().ToList());
		userSummary.SBSectPlaqueStyleId = sBSectPlaqueStyleId;
		userSummary.FriendAidCharInfos.Clear();
		foreach (int item in m_compFriendBase._0024gpD())
		{
			CharacterInfo characterInfo = m_compCharacterBase._0024yGD(item);
			if (characterInfo != null)
			{
				userSummary.FriendAidCharInfos.Add(item, characterInfo.BattlePower);
			}
		}
		if (userSummary._0024qib())
		{
			int num = userSummary._0024Qib();
			userSummary.PeakArenaPlayOffRank = m_compPeakArenaBase._0024nUD(num)?.PlayOffRank ?? 0;
		}
		if (m_compBasicCtxBase._0024ueD() == 0)
		{
			userSummary.EquipTitleId = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultNameplate);
		}
		else
		{
			userSummary.EquipTitleId = m_compBasicCtxBase._0024ueD();
		}
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			userSummary.CharacterShowSwitchState.set_Item(value, m_compBasicCtxBase._0024ZeD(value));
		}
		m_summaryDCBase._0024HTe(userSummary);
	}

	protected virtual void _0024BHe()
	{
	}

	private bool _0024QGc(GameEventIdDefine _1)
	{
		return _0024vMb.Contains(_1);
	}

	private void _0024rGc()
	{
		IList<KeyValuePair<int, DateTime>> list = m_compBasicCtxBase._0024AED();
		m_businessCardDCBase._0024wte(list);
	}

	private void _0024RGc()
	{
		int count = m_compBasicCtxBase._0024seD().Count;
		m_businessCardDCBase._0024Wte(count);
	}

	private void _0024sGc()
	{
		IDictionary<Rarity, int> dictionary = m_compBasicCtxBase._0024aED();
		m_businessCardDCBase._0024yte(dictionary);
	}

	private void _0024SGc()
	{
		foreach (CharacterShowSwitchType value in Enum.GetValues(typeof(CharacterShowSwitchType)))
		{
			bool flag = m_compBasicCtxBase._0024ZeD(value);
			m_summaryDCBase._0024kTe(value, flag);
		}
	}

	private void _0024tGc()
	{
		int num = m_compSelfBuildSectBase._0024kyD();
		m_summaryDCBase._0024FTe(num);
	}
}
