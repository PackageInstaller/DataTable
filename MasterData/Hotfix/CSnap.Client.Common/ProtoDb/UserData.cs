using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserData : IMessage<UserData>, IMessage, IEquatable<UserData>, IDeepCloneable<UserData>
{
	private static readonly MessageParser<UserData> _parser = new MessageParser<UserData>(() => new UserData());

	private UnknownFieldSet _unknownFields;

	public const int BaseFieldNumber = 1;

	private UserBase base_;

	public const int ItemFieldNumber = 2;

	private UserItem item_;

	public const int UserParamFieldNumber = 3;

	private UserParam userParam_;

	public const int UserMailFieldNumber = 4;

	private UserMail userMail_;

	public const int DecorationFieldNumber = 5;

	private UserDecoration decoration_;

	public const int UserRoleFieldNumber = 6;

	private UserRole userRole_;

	public const int UserTroopsFieldNumber = 7;

	private UserTroops userTroops_;

	public const int UserSettingFieldNumber = 8;

	private UserSetting userSetting_;

	public const int UserShopsFieldNumber = 9;

	private UserShops userShops_;

	public const int UserTreasureChestFieldNumber = 10;

	private TreasureChest userTreasureChest_;

	public const int UserMissionFieldNumber = 12;

	private UserMission userMission_;

	public const int UserSkinFieldNumber = 13;

	private UserSkin userSkin_;

	public const int UserFriendFieldNumber = 14;

	private UserFriend userFriend_;

	public const int SignRewardListFieldNumber = 15;

	private SignRewardList signRewardList_;

	public const int UserTowerFieldNumber = 16;

	private UserTowers userTower_;

	public const int UserAchievementListFieldNumber = 17;

	private AchievementList userAchievementList_;

	public const int UserDropFieldNumber = 18;

	private UserDrop userDrop_;

	public const int UserAccumulationDataFieldNumber = 19;

	private UserAccumulationData userAccumulationData_;

	public const int UserActivityBaseFieldNumber = 20;

	private UserActivityBase userActivityBase_;

	public const int UserActivityTaskFieldNumber = 21;

	private UserActivityTask userActivityTask_;

	public const int UserFunctionsFieldNumber = 22;

	private UserFunctions userFunctions_;

	public const int UserActivityRanksFieldNumber = 23;

	private UserActivityRanks userActivityRanks_;

	public const int UserActivityOnlineRewardFieldNumber = 24;

	private UserActivityOnlineReward userActivityOnlineReward_;

	public const int UserLotteryTablesFieldNumber = 25;

	private UserLotteryTableInfo userLotteryTables_;

	public const int UserActivityBpFieldNumber = 26;

	private UserBpActivities userActivityBp_;

	public const int UserInfinitePoiInfoFieldNumber = 27;

	private UserInfinitePoiInfo userInfinitePoiInfo_;

	public const int UserActivitySignFieldNumber = 28;

	private UserSignActivities userActivitySign_;

	public const int UserChatFieldNumber = 29;

	private UserChat userChat_;

	public const int UserAvatarDecorationFieldNumber = 30;

	private UserAvatarDecoration userAvatarDecoration_;

	public const int UserAllBattleSeasonInfoFieldNumber = 31;

	private UserAllBattleSeasonInfo userAllBattleSeasonInfo_;

	public const int UserMediaSubscribeMapFieldNumber = 32;

	private UserMediaSubscribeMap userMediaSubscribeMap_;

	public const int UserSettlementsFieldNumber = 33;

	private UserSettlements userSettlements_;

	public const int UserMatchFieldNumber = 34;

	private UserMatch userMatch_;

	public const int UserRechargeRebateFieldNumber = 35;

	private UserRechargeRebateInfo userRechargeRebate_;

	public const int UserWeekMonthCardFieldNumber = 36;

	private UserWeekMonthCardInfo userWeekMonthCard_;

	public const int UserGachaBoxFieldNumber = 37;

	private UserGachaBox userGachaBox_;

	public const int UserActivityGrowthFundFieldNumber = 38;

	private UserActivityGrowthFundInfo userActivityGrowthFund_;

	public const int UserItemOutputInfoFieldNumber = 39;

	private UserItemOutputInfo userItemOutputInfo_;

	public const int UserPopUpPackageFieldNumber = 40;

	private UserPopUpPackage userPopUpPackage_;

	public const int UserSocialFissionInfoFieldNumber = 42;

	private UserActivitySocialFissionInfo userSocialFissionInfo_;

	public const int UserOpenServerCelebrationFieldNumber = 43;

	private UserActivityOpenServerCelebration userOpenServerCelebration_;

	public const int UserBuffsFieldNumber = 44;

	private UserBuffs userBuffs_;

	public const int UserBdUnlockInfoFieldNumber = 45;

	private UserBdUnlockInfo userBdUnlockInfo_;

	public const int UserActivityBattleLimitDropFieldNumber = 46;

	private UserActivityBattleLimitExtraDropInfo userActivityBattleLimitDrop_;

	public const int UserSurvivalInfoFieldNumber = 47;

	private UserSurvivalInfo userSurvivalInfo_;

	public const int UserReputationFieldNumber = 48;

	private UserReputation userReputation_;

	[DebuggerNonUserCode]
	public static MessageParser<UserData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBase Base
	{
		get
		{
			return base_;
		}
		set
		{
			base_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserItem Item
	{
		get
		{
			return item_;
		}
		set
		{
			item_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserParam UserParam
	{
		get
		{
			return userParam_;
		}
		set
		{
			userParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMail UserMail
	{
		get
		{
			return userMail_;
		}
		set
		{
			userMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserDecoration Decoration
	{
		get
		{
			return decoration_;
		}
		set
		{
			decoration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserRole UserRole
	{
		get
		{
			return userRole_;
		}
		set
		{
			userRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroops UserTroops
	{
		get
		{
			return userTroops_;
		}
		set
		{
			userTroops_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSetting UserSetting
	{
		get
		{
			return userSetting_;
		}
		set
		{
			userSetting_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserShops UserShops
	{
		get
		{
			return userShops_;
		}
		set
		{
			userShops_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TreasureChest UserTreasureChest
	{
		get
		{
			return userTreasureChest_;
		}
		set
		{
			userTreasureChest_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMission UserMission
	{
		get
		{
			return userMission_;
		}
		set
		{
			userMission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSkin UserSkin
	{
		get
		{
			return userSkin_;
		}
		set
		{
			userSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserFriend UserFriend
	{
		get
		{
			return userFriend_;
		}
		set
		{
			userFriend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SignRewardList SignRewardList
	{
		get
		{
			return signRewardList_;
		}
		set
		{
			signRewardList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTowers UserTower
	{
		get
		{
			return userTower_;
		}
		set
		{
			userTower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AchievementList UserAchievementList
	{
		get
		{
			return userAchievementList_;
		}
		set
		{
			userAchievementList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserDrop UserDrop
	{
		get
		{
			return userDrop_;
		}
		set
		{
			userDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserAccumulationData UserAccumulationData
	{
		get
		{
			return userAccumulationData_;
		}
		set
		{
			userAccumulationData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityBase UserActivityBase
	{
		get
		{
			return userActivityBase_;
		}
		set
		{
			userActivityBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityTask UserActivityTask
	{
		get
		{
			return userActivityTask_;
		}
		set
		{
			userActivityTask_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserFunctions UserFunctions
	{
		get
		{
			return userFunctions_;
		}
		set
		{
			userFunctions_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityRanks UserActivityRanks
	{
		get
		{
			return userActivityRanks_;
		}
		set
		{
			userActivityRanks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityOnlineReward UserActivityOnlineReward
	{
		get
		{
			return userActivityOnlineReward_;
		}
		set
		{
			userActivityOnlineReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserLotteryTableInfo UserLotteryTables
	{
		get
		{
			return userLotteryTables_;
		}
		set
		{
			userLotteryTables_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBpActivities UserActivityBp
	{
		get
		{
			return userActivityBp_;
		}
		set
		{
			userActivityBp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiInfo UserInfinitePoiInfo
	{
		get
		{
			return userInfinitePoiInfo_;
		}
		set
		{
			userInfinitePoiInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSignActivities UserActivitySign
	{
		get
		{
			return userActivitySign_;
		}
		set
		{
			userActivitySign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserChat UserChat
	{
		get
		{
			return userChat_;
		}
		set
		{
			userChat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserAvatarDecoration UserAvatarDecoration
	{
		get
		{
			return userAvatarDecoration_;
		}
		set
		{
			userAvatarDecoration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserAllBattleSeasonInfo UserAllBattleSeasonInfo
	{
		get
		{
			return userAllBattleSeasonInfo_;
		}
		set
		{
			userAllBattleSeasonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMediaSubscribeMap UserMediaSubscribeMap
	{
		get
		{
			return userMediaSubscribeMap_;
		}
		set
		{
			userMediaSubscribeMap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSettlements UserSettlements
	{
		get
		{
			return userSettlements_;
		}
		set
		{
			userSettlements_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMatch UserMatch
	{
		get
		{
			return userMatch_;
		}
		set
		{
			userMatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserRechargeRebateInfo UserRechargeRebate
	{
		get
		{
			return userRechargeRebate_;
		}
		set
		{
			userRechargeRebate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserWeekMonthCardInfo UserWeekMonthCard
	{
		get
		{
			return userWeekMonthCard_;
		}
		set
		{
			userWeekMonthCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserGachaBox UserGachaBox
	{
		get
		{
			return userGachaBox_;
		}
		set
		{
			userGachaBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityGrowthFundInfo UserActivityGrowthFund
	{
		get
		{
			return userActivityGrowthFund_;
		}
		set
		{
			userActivityGrowthFund_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserItemOutputInfo UserItemOutputInfo
	{
		get
		{
			return userItemOutputInfo_;
		}
		set
		{
			userItemOutputInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserPopUpPackage UserPopUpPackage
	{
		get
		{
			return userPopUpPackage_;
		}
		set
		{
			userPopUpPackage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivitySocialFissionInfo UserSocialFissionInfo
	{
		get
		{
			return userSocialFissionInfo_;
		}
		set
		{
			userSocialFissionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityOpenServerCelebration UserOpenServerCelebration
	{
		get
		{
			return userOpenServerCelebration_;
		}
		set
		{
			userOpenServerCelebration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBuffs UserBuffs
	{
		get
		{
			return userBuffs_;
		}
		set
		{
			userBuffs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBdUnlockInfo UserBdUnlockInfo
	{
		get
		{
			return userBdUnlockInfo_;
		}
		set
		{
			userBdUnlockInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityBattleLimitExtraDropInfo UserActivityBattleLimitDrop
	{
		get
		{
			return userActivityBattleLimitDrop_;
		}
		set
		{
			userActivityBattleLimitDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSurvivalInfo UserSurvivalInfo
	{
		get
		{
			return userSurvivalInfo_;
		}
		set
		{
			userSurvivalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserReputation UserReputation
	{
		get
		{
			return userReputation_;
		}
		set
		{
			userReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserData()
	{
	}

	[DebuggerNonUserCode]
	public UserData(UserData other)
		: this()
	{
		base_ = ((other.base_ != null) ? other.base_.Clone() : null);
		item_ = ((other.item_ != null) ? other.item_.Clone() : null);
		userParam_ = ((other.userParam_ != null) ? other.userParam_.Clone() : null);
		userMail_ = ((other.userMail_ != null) ? other.userMail_.Clone() : null);
		decoration_ = ((other.decoration_ != null) ? other.decoration_.Clone() : null);
		userRole_ = ((other.userRole_ != null) ? other.userRole_.Clone() : null);
		userTroops_ = ((other.userTroops_ != null) ? other.userTroops_.Clone() : null);
		userSetting_ = ((other.userSetting_ != null) ? other.userSetting_.Clone() : null);
		userShops_ = ((other.userShops_ != null) ? other.userShops_.Clone() : null);
		userTreasureChest_ = ((other.userTreasureChest_ != null) ? other.userTreasureChest_.Clone() : null);
		userMission_ = ((other.userMission_ != null) ? other.userMission_.Clone() : null);
		userSkin_ = ((other.userSkin_ != null) ? other.userSkin_.Clone() : null);
		userFriend_ = ((other.userFriend_ != null) ? other.userFriend_.Clone() : null);
		signRewardList_ = ((other.signRewardList_ != null) ? other.signRewardList_.Clone() : null);
		userTower_ = ((other.userTower_ != null) ? other.userTower_.Clone() : null);
		userAchievementList_ = ((other.userAchievementList_ != null) ? other.userAchievementList_.Clone() : null);
		userDrop_ = ((other.userDrop_ != null) ? other.userDrop_.Clone() : null);
		userAccumulationData_ = ((other.userAccumulationData_ != null) ? other.userAccumulationData_.Clone() : null);
		userActivityBase_ = ((other.userActivityBase_ != null) ? other.userActivityBase_.Clone() : null);
		userActivityTask_ = ((other.userActivityTask_ != null) ? other.userActivityTask_.Clone() : null);
		userFunctions_ = ((other.userFunctions_ != null) ? other.userFunctions_.Clone() : null);
		userActivityRanks_ = ((other.userActivityRanks_ != null) ? other.userActivityRanks_.Clone() : null);
		userActivityOnlineReward_ = ((other.userActivityOnlineReward_ != null) ? other.userActivityOnlineReward_.Clone() : null);
		userLotteryTables_ = ((other.userLotteryTables_ != null) ? other.userLotteryTables_.Clone() : null);
		userActivityBp_ = ((other.userActivityBp_ != null) ? other.userActivityBp_.Clone() : null);
		userInfinitePoiInfo_ = ((other.userInfinitePoiInfo_ != null) ? other.userInfinitePoiInfo_.Clone() : null);
		userActivitySign_ = ((other.userActivitySign_ != null) ? other.userActivitySign_.Clone() : null);
		userChat_ = ((other.userChat_ != null) ? other.userChat_.Clone() : null);
		userAvatarDecoration_ = ((other.userAvatarDecoration_ != null) ? other.userAvatarDecoration_.Clone() : null);
		userAllBattleSeasonInfo_ = ((other.userAllBattleSeasonInfo_ != null) ? other.userAllBattleSeasonInfo_.Clone() : null);
		userMediaSubscribeMap_ = ((other.userMediaSubscribeMap_ != null) ? other.userMediaSubscribeMap_.Clone() : null);
		userSettlements_ = ((other.userSettlements_ != null) ? other.userSettlements_.Clone() : null);
		userMatch_ = ((other.userMatch_ != null) ? other.userMatch_.Clone() : null);
		userRechargeRebate_ = ((other.userRechargeRebate_ != null) ? other.userRechargeRebate_.Clone() : null);
		userWeekMonthCard_ = ((other.userWeekMonthCard_ != null) ? other.userWeekMonthCard_.Clone() : null);
		userGachaBox_ = ((other.userGachaBox_ != null) ? other.userGachaBox_.Clone() : null);
		userActivityGrowthFund_ = ((other.userActivityGrowthFund_ != null) ? other.userActivityGrowthFund_.Clone() : null);
		userItemOutputInfo_ = ((other.userItemOutputInfo_ != null) ? other.userItemOutputInfo_.Clone() : null);
		userPopUpPackage_ = ((other.userPopUpPackage_ != null) ? other.userPopUpPackage_.Clone() : null);
		userSocialFissionInfo_ = ((other.userSocialFissionInfo_ != null) ? other.userSocialFissionInfo_.Clone() : null);
		userOpenServerCelebration_ = ((other.userOpenServerCelebration_ != null) ? other.userOpenServerCelebration_.Clone() : null);
		userBuffs_ = ((other.userBuffs_ != null) ? other.userBuffs_.Clone() : null);
		userBdUnlockInfo_ = ((other.userBdUnlockInfo_ != null) ? other.userBdUnlockInfo_.Clone() : null);
		userActivityBattleLimitDrop_ = ((other.userActivityBattleLimitDrop_ != null) ? other.userActivityBattleLimitDrop_.Clone() : null);
		userSurvivalInfo_ = ((other.userSurvivalInfo_ != null) ? other.userSurvivalInfo_.Clone() : null);
		userReputation_ = ((other.userReputation_ != null) ? other.userReputation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserData Clone()
	{
		return new UserData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserData);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Base, other.Base))
		{
			return false;
		}
		if (!object.Equals(Item, other.Item))
		{
			return false;
		}
		if (!object.Equals(UserParam, other.UserParam))
		{
			return false;
		}
		if (!object.Equals(UserMail, other.UserMail))
		{
			return false;
		}
		if (!object.Equals(Decoration, other.Decoration))
		{
			return false;
		}
		if (!object.Equals(UserRole, other.UserRole))
		{
			return false;
		}
		if (!object.Equals(UserTroops, other.UserTroops))
		{
			return false;
		}
		if (!object.Equals(UserSetting, other.UserSetting))
		{
			return false;
		}
		if (!object.Equals(UserShops, other.UserShops))
		{
			return false;
		}
		if (!object.Equals(UserTreasureChest, other.UserTreasureChest))
		{
			return false;
		}
		if (!object.Equals(UserMission, other.UserMission))
		{
			return false;
		}
		if (!object.Equals(UserSkin, other.UserSkin))
		{
			return false;
		}
		if (!object.Equals(UserFriend, other.UserFriend))
		{
			return false;
		}
		if (!object.Equals(SignRewardList, other.SignRewardList))
		{
			return false;
		}
		if (!object.Equals(UserTower, other.UserTower))
		{
			return false;
		}
		if (!object.Equals(UserAchievementList, other.UserAchievementList))
		{
			return false;
		}
		if (!object.Equals(UserDrop, other.UserDrop))
		{
			return false;
		}
		if (!object.Equals(UserAccumulationData, other.UserAccumulationData))
		{
			return false;
		}
		if (!object.Equals(UserActivityBase, other.UserActivityBase))
		{
			return false;
		}
		if (!object.Equals(UserActivityTask, other.UserActivityTask))
		{
			return false;
		}
		if (!object.Equals(UserFunctions, other.UserFunctions))
		{
			return false;
		}
		if (!object.Equals(UserActivityRanks, other.UserActivityRanks))
		{
			return false;
		}
		if (!object.Equals(UserActivityOnlineReward, other.UserActivityOnlineReward))
		{
			return false;
		}
		if (!object.Equals(UserLotteryTables, other.UserLotteryTables))
		{
			return false;
		}
		if (!object.Equals(UserActivityBp, other.UserActivityBp))
		{
			return false;
		}
		if (!object.Equals(UserInfinitePoiInfo, other.UserInfinitePoiInfo))
		{
			return false;
		}
		if (!object.Equals(UserActivitySign, other.UserActivitySign))
		{
			return false;
		}
		if (!object.Equals(UserChat, other.UserChat))
		{
			return false;
		}
		if (!object.Equals(UserAvatarDecoration, other.UserAvatarDecoration))
		{
			return false;
		}
		if (!object.Equals(UserAllBattleSeasonInfo, other.UserAllBattleSeasonInfo))
		{
			return false;
		}
		if (!object.Equals(UserMediaSubscribeMap, other.UserMediaSubscribeMap))
		{
			return false;
		}
		if (!object.Equals(UserSettlements, other.UserSettlements))
		{
			return false;
		}
		if (!object.Equals(UserMatch, other.UserMatch))
		{
			return false;
		}
		if (!object.Equals(UserRechargeRebate, other.UserRechargeRebate))
		{
			return false;
		}
		if (!object.Equals(UserWeekMonthCard, other.UserWeekMonthCard))
		{
			return false;
		}
		if (!object.Equals(UserGachaBox, other.UserGachaBox))
		{
			return false;
		}
		if (!object.Equals(UserActivityGrowthFund, other.UserActivityGrowthFund))
		{
			return false;
		}
		if (!object.Equals(UserItemOutputInfo, other.UserItemOutputInfo))
		{
			return false;
		}
		if (!object.Equals(UserPopUpPackage, other.UserPopUpPackage))
		{
			return false;
		}
		if (!object.Equals(UserSocialFissionInfo, other.UserSocialFissionInfo))
		{
			return false;
		}
		if (!object.Equals(UserOpenServerCelebration, other.UserOpenServerCelebration))
		{
			return false;
		}
		if (!object.Equals(UserBuffs, other.UserBuffs))
		{
			return false;
		}
		if (!object.Equals(UserBdUnlockInfo, other.UserBdUnlockInfo))
		{
			return false;
		}
		if (!object.Equals(UserActivityBattleLimitDrop, other.UserActivityBattleLimitDrop))
		{
			return false;
		}
		if (!object.Equals(UserSurvivalInfo, other.UserSurvivalInfo))
		{
			return false;
		}
		if (!object.Equals(UserReputation, other.UserReputation))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (base_ != null)
		{
			num ^= Base.GetHashCode();
		}
		if (item_ != null)
		{
			num ^= Item.GetHashCode();
		}
		if (userParam_ != null)
		{
			num ^= UserParam.GetHashCode();
		}
		if (userMail_ != null)
		{
			num ^= UserMail.GetHashCode();
		}
		if (decoration_ != null)
		{
			num ^= Decoration.GetHashCode();
		}
		if (userRole_ != null)
		{
			num ^= UserRole.GetHashCode();
		}
		if (userTroops_ != null)
		{
			num ^= UserTroops.GetHashCode();
		}
		if (userSetting_ != null)
		{
			num ^= UserSetting.GetHashCode();
		}
		if (userShops_ != null)
		{
			num ^= UserShops.GetHashCode();
		}
		if (userTreasureChest_ != null)
		{
			num ^= UserTreasureChest.GetHashCode();
		}
		if (userMission_ != null)
		{
			num ^= UserMission.GetHashCode();
		}
		if (userSkin_ != null)
		{
			num ^= UserSkin.GetHashCode();
		}
		if (userFriend_ != null)
		{
			num ^= UserFriend.GetHashCode();
		}
		if (signRewardList_ != null)
		{
			num ^= SignRewardList.GetHashCode();
		}
		if (userTower_ != null)
		{
			num ^= UserTower.GetHashCode();
		}
		if (userAchievementList_ != null)
		{
			num ^= UserAchievementList.GetHashCode();
		}
		if (userDrop_ != null)
		{
			num ^= UserDrop.GetHashCode();
		}
		if (userAccumulationData_ != null)
		{
			num ^= UserAccumulationData.GetHashCode();
		}
		if (userActivityBase_ != null)
		{
			num ^= UserActivityBase.GetHashCode();
		}
		if (userActivityTask_ != null)
		{
			num ^= UserActivityTask.GetHashCode();
		}
		if (userFunctions_ != null)
		{
			num ^= UserFunctions.GetHashCode();
		}
		if (userActivityRanks_ != null)
		{
			num ^= UserActivityRanks.GetHashCode();
		}
		if (userActivityOnlineReward_ != null)
		{
			num ^= UserActivityOnlineReward.GetHashCode();
		}
		if (userLotteryTables_ != null)
		{
			num ^= UserLotteryTables.GetHashCode();
		}
		if (userActivityBp_ != null)
		{
			num ^= UserActivityBp.GetHashCode();
		}
		if (userInfinitePoiInfo_ != null)
		{
			num ^= UserInfinitePoiInfo.GetHashCode();
		}
		if (userActivitySign_ != null)
		{
			num ^= UserActivitySign.GetHashCode();
		}
		if (userChat_ != null)
		{
			num ^= UserChat.GetHashCode();
		}
		if (userAvatarDecoration_ != null)
		{
			num ^= UserAvatarDecoration.GetHashCode();
		}
		if (userAllBattleSeasonInfo_ != null)
		{
			num ^= UserAllBattleSeasonInfo.GetHashCode();
		}
		if (userMediaSubscribeMap_ != null)
		{
			num ^= UserMediaSubscribeMap.GetHashCode();
		}
		if (userSettlements_ != null)
		{
			num ^= UserSettlements.GetHashCode();
		}
		if (userMatch_ != null)
		{
			num ^= UserMatch.GetHashCode();
		}
		if (userRechargeRebate_ != null)
		{
			num ^= UserRechargeRebate.GetHashCode();
		}
		if (userWeekMonthCard_ != null)
		{
			num ^= UserWeekMonthCard.GetHashCode();
		}
		if (userGachaBox_ != null)
		{
			num ^= UserGachaBox.GetHashCode();
		}
		if (userActivityGrowthFund_ != null)
		{
			num ^= UserActivityGrowthFund.GetHashCode();
		}
		if (userItemOutputInfo_ != null)
		{
			num ^= UserItemOutputInfo.GetHashCode();
		}
		if (userPopUpPackage_ != null)
		{
			num ^= UserPopUpPackage.GetHashCode();
		}
		if (userSocialFissionInfo_ != null)
		{
			num ^= UserSocialFissionInfo.GetHashCode();
		}
		if (userOpenServerCelebration_ != null)
		{
			num ^= UserOpenServerCelebration.GetHashCode();
		}
		if (userBuffs_ != null)
		{
			num ^= UserBuffs.GetHashCode();
		}
		if (userBdUnlockInfo_ != null)
		{
			num ^= UserBdUnlockInfo.GetHashCode();
		}
		if (userActivityBattleLimitDrop_ != null)
		{
			num ^= UserActivityBattleLimitDrop.GetHashCode();
		}
		if (userSurvivalInfo_ != null)
		{
			num ^= UserSurvivalInfo.GetHashCode();
		}
		if (userReputation_ != null)
		{
			num ^= UserReputation.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (base_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Base);
		}
		if (item_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Item);
		}
		if (userParam_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(UserParam);
		}
		if (userMail_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(UserMail);
		}
		if (decoration_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(Decoration);
		}
		if (userRole_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(UserRole);
		}
		if (userTroops_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(UserTroops);
		}
		if (userSetting_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(UserSetting);
		}
		if (userShops_ != null)
		{
			output.WriteRawTag(74);
			output.WriteMessage(UserShops);
		}
		if (userTreasureChest_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(UserTreasureChest);
		}
		if (userMission_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(UserMission);
		}
		if (userSkin_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(UserSkin);
		}
		if (userFriend_ != null)
		{
			output.WriteRawTag(114);
			output.WriteMessage(UserFriend);
		}
		if (signRewardList_ != null)
		{
			output.WriteRawTag(122);
			output.WriteMessage(SignRewardList);
		}
		if (userTower_ != null)
		{
			output.WriteRawTag(130, 1);
			output.WriteMessage(UserTower);
		}
		if (userAchievementList_ != null)
		{
			output.WriteRawTag(138, 1);
			output.WriteMessage(UserAchievementList);
		}
		if (userDrop_ != null)
		{
			output.WriteRawTag(146, 1);
			output.WriteMessage(UserDrop);
		}
		if (userAccumulationData_ != null)
		{
			output.WriteRawTag(154, 1);
			output.WriteMessage(UserAccumulationData);
		}
		if (userActivityBase_ != null)
		{
			output.WriteRawTag(162, 1);
			output.WriteMessage(UserActivityBase);
		}
		if (userActivityTask_ != null)
		{
			output.WriteRawTag(170, 1);
			output.WriteMessage(UserActivityTask);
		}
		if (userFunctions_ != null)
		{
			output.WriteRawTag(178, 1);
			output.WriteMessage(UserFunctions);
		}
		if (userActivityRanks_ != null)
		{
			output.WriteRawTag(186, 1);
			output.WriteMessage(UserActivityRanks);
		}
		if (userActivityOnlineReward_ != null)
		{
			output.WriteRawTag(194, 1);
			output.WriteMessage(UserActivityOnlineReward);
		}
		if (userLotteryTables_ != null)
		{
			output.WriteRawTag(202, 1);
			output.WriteMessage(UserLotteryTables);
		}
		if (userActivityBp_ != null)
		{
			output.WriteRawTag(210, 1);
			output.WriteMessage(UserActivityBp);
		}
		if (userInfinitePoiInfo_ != null)
		{
			output.WriteRawTag(218, 1);
			output.WriteMessage(UserInfinitePoiInfo);
		}
		if (userActivitySign_ != null)
		{
			output.WriteRawTag(226, 1);
			output.WriteMessage(UserActivitySign);
		}
		if (userChat_ != null)
		{
			output.WriteRawTag(234, 1);
			output.WriteMessage(UserChat);
		}
		if (userAvatarDecoration_ != null)
		{
			output.WriteRawTag(242, 1);
			output.WriteMessage(UserAvatarDecoration);
		}
		if (userAllBattleSeasonInfo_ != null)
		{
			output.WriteRawTag(250, 1);
			output.WriteMessage(UserAllBattleSeasonInfo);
		}
		if (userMediaSubscribeMap_ != null)
		{
			output.WriteRawTag(130, 2);
			output.WriteMessage(UserMediaSubscribeMap);
		}
		if (userSettlements_ != null)
		{
			output.WriteRawTag(138, 2);
			output.WriteMessage(UserSettlements);
		}
		if (userMatch_ != null)
		{
			output.WriteRawTag(146, 2);
			output.WriteMessage(UserMatch);
		}
		if (userRechargeRebate_ != null)
		{
			output.WriteRawTag(154, 2);
			output.WriteMessage(UserRechargeRebate);
		}
		if (userWeekMonthCard_ != null)
		{
			output.WriteRawTag(162, 2);
			output.WriteMessage(UserWeekMonthCard);
		}
		if (userGachaBox_ != null)
		{
			output.WriteRawTag(170, 2);
			output.WriteMessage(UserGachaBox);
		}
		if (userActivityGrowthFund_ != null)
		{
			output.WriteRawTag(178, 2);
			output.WriteMessage(UserActivityGrowthFund);
		}
		if (userItemOutputInfo_ != null)
		{
			output.WriteRawTag(186, 2);
			output.WriteMessage(UserItemOutputInfo);
		}
		if (userPopUpPackage_ != null)
		{
			output.WriteRawTag(194, 2);
			output.WriteMessage(UserPopUpPackage);
		}
		if (userSocialFissionInfo_ != null)
		{
			output.WriteRawTag(210, 2);
			output.WriteMessage(UserSocialFissionInfo);
		}
		if (userOpenServerCelebration_ != null)
		{
			output.WriteRawTag(218, 2);
			output.WriteMessage(UserOpenServerCelebration);
		}
		if (userBuffs_ != null)
		{
			output.WriteRawTag(226, 2);
			output.WriteMessage(UserBuffs);
		}
		if (userBdUnlockInfo_ != null)
		{
			output.WriteRawTag(234, 2);
			output.WriteMessage(UserBdUnlockInfo);
		}
		if (userActivityBattleLimitDrop_ != null)
		{
			output.WriteRawTag(242, 2);
			output.WriteMessage(UserActivityBattleLimitDrop);
		}
		if (userSurvivalInfo_ != null)
		{
			output.WriteRawTag(250, 2);
			output.WriteMessage(UserSurvivalInfo);
		}
		if (userReputation_ != null)
		{
			output.WriteRawTag(130, 3);
			output.WriteMessage(UserReputation);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (base_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Base);
		}
		if (item_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Item);
		}
		if (userParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserParam);
		}
		if (userMail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserMail);
		}
		if (decoration_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Decoration);
		}
		if (userRole_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserRole);
		}
		if (userTroops_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserTroops);
		}
		if (userSetting_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSetting);
		}
		if (userShops_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserShops);
		}
		if (userTreasureChest_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserTreasureChest);
		}
		if (userMission_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserMission);
		}
		if (userSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSkin);
		}
		if (userFriend_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserFriend);
		}
		if (signRewardList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SignRewardList);
		}
		if (userTower_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserTower);
		}
		if (userAchievementList_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserAchievementList);
		}
		if (userDrop_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserDrop);
		}
		if (userAccumulationData_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserAccumulationData);
		}
		if (userActivityBase_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityBase);
		}
		if (userActivityTask_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityTask);
		}
		if (userFunctions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserFunctions);
		}
		if (userActivityRanks_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityRanks);
		}
		if (userActivityOnlineReward_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityOnlineReward);
		}
		if (userLotteryTables_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserLotteryTables);
		}
		if (userActivityBp_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityBp);
		}
		if (userInfinitePoiInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserInfinitePoiInfo);
		}
		if (userActivitySign_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivitySign);
		}
		if (userChat_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserChat);
		}
		if (userAvatarDecoration_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserAvatarDecoration);
		}
		if (userAllBattleSeasonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserAllBattleSeasonInfo);
		}
		if (userMediaSubscribeMap_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserMediaSubscribeMap);
		}
		if (userSettlements_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserSettlements);
		}
		if (userMatch_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserMatch);
		}
		if (userRechargeRebate_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserRechargeRebate);
		}
		if (userWeekMonthCard_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserWeekMonthCard);
		}
		if (userGachaBox_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserGachaBox);
		}
		if (userActivityGrowthFund_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityGrowthFund);
		}
		if (userItemOutputInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserItemOutputInfo);
		}
		if (userPopUpPackage_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserPopUpPackage);
		}
		if (userSocialFissionInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserSocialFissionInfo);
		}
		if (userOpenServerCelebration_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserOpenServerCelebration);
		}
		if (userBuffs_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserBuffs);
		}
		if (userBdUnlockInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserBdUnlockInfo);
		}
		if (userActivityBattleLimitDrop_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserActivityBattleLimitDrop);
		}
		if (userSurvivalInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserSurvivalInfo);
		}
		if (userReputation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(UserReputation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.base_ != null)
		{
			if (base_ == null)
			{
				Base = new UserBase();
			}
			Base.MergeFrom(other.Base);
		}
		if (other.item_ != null)
		{
			if (item_ == null)
			{
				Item = new UserItem();
			}
			Item.MergeFrom(other.Item);
		}
		if (other.userParam_ != null)
		{
			if (userParam_ == null)
			{
				UserParam = new UserParam();
			}
			UserParam.MergeFrom(other.UserParam);
		}
		if (other.userMail_ != null)
		{
			if (userMail_ == null)
			{
				UserMail = new UserMail();
			}
			UserMail.MergeFrom(other.UserMail);
		}
		if (other.decoration_ != null)
		{
			if (decoration_ == null)
			{
				Decoration = new UserDecoration();
			}
			Decoration.MergeFrom(other.Decoration);
		}
		if (other.userRole_ != null)
		{
			if (userRole_ == null)
			{
				UserRole = new UserRole();
			}
			UserRole.MergeFrom(other.UserRole);
		}
		if (other.userTroops_ != null)
		{
			if (userTroops_ == null)
			{
				UserTroops = new UserTroops();
			}
			UserTroops.MergeFrom(other.UserTroops);
		}
		if (other.userSetting_ != null)
		{
			if (userSetting_ == null)
			{
				UserSetting = new UserSetting();
			}
			UserSetting.MergeFrom(other.UserSetting);
		}
		if (other.userShops_ != null)
		{
			if (userShops_ == null)
			{
				UserShops = new UserShops();
			}
			UserShops.MergeFrom(other.UserShops);
		}
		if (other.userTreasureChest_ != null)
		{
			if (userTreasureChest_ == null)
			{
				UserTreasureChest = new TreasureChest();
			}
			UserTreasureChest.MergeFrom(other.UserTreasureChest);
		}
		if (other.userMission_ != null)
		{
			if (userMission_ == null)
			{
				UserMission = new UserMission();
			}
			UserMission.MergeFrom(other.UserMission);
		}
		if (other.userSkin_ != null)
		{
			if (userSkin_ == null)
			{
				UserSkin = new UserSkin();
			}
			UserSkin.MergeFrom(other.UserSkin);
		}
		if (other.userFriend_ != null)
		{
			if (userFriend_ == null)
			{
				UserFriend = new UserFriend();
			}
			UserFriend.MergeFrom(other.UserFriend);
		}
		if (other.signRewardList_ != null)
		{
			if (signRewardList_ == null)
			{
				SignRewardList = new SignRewardList();
			}
			SignRewardList.MergeFrom(other.SignRewardList);
		}
		if (other.userTower_ != null)
		{
			if (userTower_ == null)
			{
				UserTower = new UserTowers();
			}
			UserTower.MergeFrom(other.UserTower);
		}
		if (other.userAchievementList_ != null)
		{
			if (userAchievementList_ == null)
			{
				UserAchievementList = new AchievementList();
			}
			UserAchievementList.MergeFrom(other.UserAchievementList);
		}
		if (other.userDrop_ != null)
		{
			if (userDrop_ == null)
			{
				UserDrop = new UserDrop();
			}
			UserDrop.MergeFrom(other.UserDrop);
		}
		if (other.userAccumulationData_ != null)
		{
			if (userAccumulationData_ == null)
			{
				UserAccumulationData = new UserAccumulationData();
			}
			UserAccumulationData.MergeFrom(other.UserAccumulationData);
		}
		if (other.userActivityBase_ != null)
		{
			if (userActivityBase_ == null)
			{
				UserActivityBase = new UserActivityBase();
			}
			UserActivityBase.MergeFrom(other.UserActivityBase);
		}
		if (other.userActivityTask_ != null)
		{
			if (userActivityTask_ == null)
			{
				UserActivityTask = new UserActivityTask();
			}
			UserActivityTask.MergeFrom(other.UserActivityTask);
		}
		if (other.userFunctions_ != null)
		{
			if (userFunctions_ == null)
			{
				UserFunctions = new UserFunctions();
			}
			UserFunctions.MergeFrom(other.UserFunctions);
		}
		if (other.userActivityRanks_ != null)
		{
			if (userActivityRanks_ == null)
			{
				UserActivityRanks = new UserActivityRanks();
			}
			UserActivityRanks.MergeFrom(other.UserActivityRanks);
		}
		if (other.userActivityOnlineReward_ != null)
		{
			if (userActivityOnlineReward_ == null)
			{
				UserActivityOnlineReward = new UserActivityOnlineReward();
			}
			UserActivityOnlineReward.MergeFrom(other.UserActivityOnlineReward);
		}
		if (other.userLotteryTables_ != null)
		{
			if (userLotteryTables_ == null)
			{
				UserLotteryTables = new UserLotteryTableInfo();
			}
			UserLotteryTables.MergeFrom(other.UserLotteryTables);
		}
		if (other.userActivityBp_ != null)
		{
			if (userActivityBp_ == null)
			{
				UserActivityBp = new UserBpActivities();
			}
			UserActivityBp.MergeFrom(other.UserActivityBp);
		}
		if (other.userInfinitePoiInfo_ != null)
		{
			if (userInfinitePoiInfo_ == null)
			{
				UserInfinitePoiInfo = new UserInfinitePoiInfo();
			}
			UserInfinitePoiInfo.MergeFrom(other.UserInfinitePoiInfo);
		}
		if (other.userActivitySign_ != null)
		{
			if (userActivitySign_ == null)
			{
				UserActivitySign = new UserSignActivities();
			}
			UserActivitySign.MergeFrom(other.UserActivitySign);
		}
		if (other.userChat_ != null)
		{
			if (userChat_ == null)
			{
				UserChat = new UserChat();
			}
			UserChat.MergeFrom(other.UserChat);
		}
		if (other.userAvatarDecoration_ != null)
		{
			if (userAvatarDecoration_ == null)
			{
				UserAvatarDecoration = new UserAvatarDecoration();
			}
			UserAvatarDecoration.MergeFrom(other.UserAvatarDecoration);
		}
		if (other.userAllBattleSeasonInfo_ != null)
		{
			if (userAllBattleSeasonInfo_ == null)
			{
				UserAllBattleSeasonInfo = new UserAllBattleSeasonInfo();
			}
			UserAllBattleSeasonInfo.MergeFrom(other.UserAllBattleSeasonInfo);
		}
		if (other.userMediaSubscribeMap_ != null)
		{
			if (userMediaSubscribeMap_ == null)
			{
				UserMediaSubscribeMap = new UserMediaSubscribeMap();
			}
			UserMediaSubscribeMap.MergeFrom(other.UserMediaSubscribeMap);
		}
		if (other.userSettlements_ != null)
		{
			if (userSettlements_ == null)
			{
				UserSettlements = new UserSettlements();
			}
			UserSettlements.MergeFrom(other.UserSettlements);
		}
		if (other.userMatch_ != null)
		{
			if (userMatch_ == null)
			{
				UserMatch = new UserMatch();
			}
			UserMatch.MergeFrom(other.UserMatch);
		}
		if (other.userRechargeRebate_ != null)
		{
			if (userRechargeRebate_ == null)
			{
				UserRechargeRebate = new UserRechargeRebateInfo();
			}
			UserRechargeRebate.MergeFrom(other.UserRechargeRebate);
		}
		if (other.userWeekMonthCard_ != null)
		{
			if (userWeekMonthCard_ == null)
			{
				UserWeekMonthCard = new UserWeekMonthCardInfo();
			}
			UserWeekMonthCard.MergeFrom(other.UserWeekMonthCard);
		}
		if (other.userGachaBox_ != null)
		{
			if (userGachaBox_ == null)
			{
				UserGachaBox = new UserGachaBox();
			}
			UserGachaBox.MergeFrom(other.UserGachaBox);
		}
		if (other.userActivityGrowthFund_ != null)
		{
			if (userActivityGrowthFund_ == null)
			{
				UserActivityGrowthFund = new UserActivityGrowthFundInfo();
			}
			UserActivityGrowthFund.MergeFrom(other.UserActivityGrowthFund);
		}
		if (other.userItemOutputInfo_ != null)
		{
			if (userItemOutputInfo_ == null)
			{
				UserItemOutputInfo = new UserItemOutputInfo();
			}
			UserItemOutputInfo.MergeFrom(other.UserItemOutputInfo);
		}
		if (other.userPopUpPackage_ != null)
		{
			if (userPopUpPackage_ == null)
			{
				UserPopUpPackage = new UserPopUpPackage();
			}
			UserPopUpPackage.MergeFrom(other.UserPopUpPackage);
		}
		if (other.userSocialFissionInfo_ != null)
		{
			if (userSocialFissionInfo_ == null)
			{
				UserSocialFissionInfo = new UserActivitySocialFissionInfo();
			}
			UserSocialFissionInfo.MergeFrom(other.UserSocialFissionInfo);
		}
		if (other.userOpenServerCelebration_ != null)
		{
			if (userOpenServerCelebration_ == null)
			{
				UserOpenServerCelebration = new UserActivityOpenServerCelebration();
			}
			UserOpenServerCelebration.MergeFrom(other.UserOpenServerCelebration);
		}
		if (other.userBuffs_ != null)
		{
			if (userBuffs_ == null)
			{
				UserBuffs = new UserBuffs();
			}
			UserBuffs.MergeFrom(other.UserBuffs);
		}
		if (other.userBdUnlockInfo_ != null)
		{
			if (userBdUnlockInfo_ == null)
			{
				UserBdUnlockInfo = new UserBdUnlockInfo();
			}
			UserBdUnlockInfo.MergeFrom(other.UserBdUnlockInfo);
		}
		if (other.userActivityBattleLimitDrop_ != null)
		{
			if (userActivityBattleLimitDrop_ == null)
			{
				UserActivityBattleLimitDrop = new UserActivityBattleLimitExtraDropInfo();
			}
			UserActivityBattleLimitDrop.MergeFrom(other.UserActivityBattleLimitDrop);
		}
		if (other.userSurvivalInfo_ != null)
		{
			if (userSurvivalInfo_ == null)
			{
				UserSurvivalInfo = new UserSurvivalInfo();
			}
			UserSurvivalInfo.MergeFrom(other.UserSurvivalInfo);
		}
		if (other.userReputation_ != null)
		{
			if (userReputation_ == null)
			{
				UserReputation = new UserReputation();
			}
			UserReputation.MergeFrom(other.UserReputation);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				if (base_ == null)
				{
					Base = new UserBase();
				}
				input.ReadMessage(Base);
				break;
			case 18u:
				if (item_ == null)
				{
					Item = new UserItem();
				}
				input.ReadMessage(Item);
				break;
			case 26u:
				if (userParam_ == null)
				{
					UserParam = new UserParam();
				}
				input.ReadMessage(UserParam);
				break;
			case 34u:
				if (userMail_ == null)
				{
					UserMail = new UserMail();
				}
				input.ReadMessage(UserMail);
				break;
			case 42u:
				if (decoration_ == null)
				{
					Decoration = new UserDecoration();
				}
				input.ReadMessage(Decoration);
				break;
			case 50u:
				if (userRole_ == null)
				{
					UserRole = new UserRole();
				}
				input.ReadMessage(UserRole);
				break;
			case 58u:
				if (userTroops_ == null)
				{
					UserTroops = new UserTroops();
				}
				input.ReadMessage(UserTroops);
				break;
			case 66u:
				if (userSetting_ == null)
				{
					UserSetting = new UserSetting();
				}
				input.ReadMessage(UserSetting);
				break;
			case 74u:
				if (userShops_ == null)
				{
					UserShops = new UserShops();
				}
				input.ReadMessage(UserShops);
				break;
			case 82u:
				if (userTreasureChest_ == null)
				{
					UserTreasureChest = new TreasureChest();
				}
				input.ReadMessage(UserTreasureChest);
				break;
			case 98u:
				if (userMission_ == null)
				{
					UserMission = new UserMission();
				}
				input.ReadMessage(UserMission);
				break;
			case 106u:
				if (userSkin_ == null)
				{
					UserSkin = new UserSkin();
				}
				input.ReadMessage(UserSkin);
				break;
			case 114u:
				if (userFriend_ == null)
				{
					UserFriend = new UserFriend();
				}
				input.ReadMessage(UserFriend);
				break;
			case 122u:
				if (signRewardList_ == null)
				{
					SignRewardList = new SignRewardList();
				}
				input.ReadMessage(SignRewardList);
				break;
			case 130u:
				if (userTower_ == null)
				{
					UserTower = new UserTowers();
				}
				input.ReadMessage(UserTower);
				break;
			case 138u:
				if (userAchievementList_ == null)
				{
					UserAchievementList = new AchievementList();
				}
				input.ReadMessage(UserAchievementList);
				break;
			case 146u:
				if (userDrop_ == null)
				{
					UserDrop = new UserDrop();
				}
				input.ReadMessage(UserDrop);
				break;
			case 154u:
				if (userAccumulationData_ == null)
				{
					UserAccumulationData = new UserAccumulationData();
				}
				input.ReadMessage(UserAccumulationData);
				break;
			case 162u:
				if (userActivityBase_ == null)
				{
					UserActivityBase = new UserActivityBase();
				}
				input.ReadMessage(UserActivityBase);
				break;
			case 170u:
				if (userActivityTask_ == null)
				{
					UserActivityTask = new UserActivityTask();
				}
				input.ReadMessage(UserActivityTask);
				break;
			case 178u:
				if (userFunctions_ == null)
				{
					UserFunctions = new UserFunctions();
				}
				input.ReadMessage(UserFunctions);
				break;
			case 186u:
				if (userActivityRanks_ == null)
				{
					UserActivityRanks = new UserActivityRanks();
				}
				input.ReadMessage(UserActivityRanks);
				break;
			case 194u:
				if (userActivityOnlineReward_ == null)
				{
					UserActivityOnlineReward = new UserActivityOnlineReward();
				}
				input.ReadMessage(UserActivityOnlineReward);
				break;
			case 202u:
				if (userLotteryTables_ == null)
				{
					UserLotteryTables = new UserLotteryTableInfo();
				}
				input.ReadMessage(UserLotteryTables);
				break;
			case 210u:
				if (userActivityBp_ == null)
				{
					UserActivityBp = new UserBpActivities();
				}
				input.ReadMessage(UserActivityBp);
				break;
			case 218u:
				if (userInfinitePoiInfo_ == null)
				{
					UserInfinitePoiInfo = new UserInfinitePoiInfo();
				}
				input.ReadMessage(UserInfinitePoiInfo);
				break;
			case 226u:
				if (userActivitySign_ == null)
				{
					UserActivitySign = new UserSignActivities();
				}
				input.ReadMessage(UserActivitySign);
				break;
			case 234u:
				if (userChat_ == null)
				{
					UserChat = new UserChat();
				}
				input.ReadMessage(UserChat);
				break;
			case 242u:
				if (userAvatarDecoration_ == null)
				{
					UserAvatarDecoration = new UserAvatarDecoration();
				}
				input.ReadMessage(UserAvatarDecoration);
				break;
			case 250u:
				if (userAllBattleSeasonInfo_ == null)
				{
					UserAllBattleSeasonInfo = new UserAllBattleSeasonInfo();
				}
				input.ReadMessage(UserAllBattleSeasonInfo);
				break;
			case 258u:
				if (userMediaSubscribeMap_ == null)
				{
					UserMediaSubscribeMap = new UserMediaSubscribeMap();
				}
				input.ReadMessage(UserMediaSubscribeMap);
				break;
			case 266u:
				if (userSettlements_ == null)
				{
					UserSettlements = new UserSettlements();
				}
				input.ReadMessage(UserSettlements);
				break;
			case 274u:
				if (userMatch_ == null)
				{
					UserMatch = new UserMatch();
				}
				input.ReadMessage(UserMatch);
				break;
			case 282u:
				if (userRechargeRebate_ == null)
				{
					UserRechargeRebate = new UserRechargeRebateInfo();
				}
				input.ReadMessage(UserRechargeRebate);
				break;
			case 290u:
				if (userWeekMonthCard_ == null)
				{
					UserWeekMonthCard = new UserWeekMonthCardInfo();
				}
				input.ReadMessage(UserWeekMonthCard);
				break;
			case 298u:
				if (userGachaBox_ == null)
				{
					UserGachaBox = new UserGachaBox();
				}
				input.ReadMessage(UserGachaBox);
				break;
			case 306u:
				if (userActivityGrowthFund_ == null)
				{
					UserActivityGrowthFund = new UserActivityGrowthFundInfo();
				}
				input.ReadMessage(UserActivityGrowthFund);
				break;
			case 314u:
				if (userItemOutputInfo_ == null)
				{
					UserItemOutputInfo = new UserItemOutputInfo();
				}
				input.ReadMessage(UserItemOutputInfo);
				break;
			case 322u:
				if (userPopUpPackage_ == null)
				{
					UserPopUpPackage = new UserPopUpPackage();
				}
				input.ReadMessage(UserPopUpPackage);
				break;
			case 338u:
				if (userSocialFissionInfo_ == null)
				{
					UserSocialFissionInfo = new UserActivitySocialFissionInfo();
				}
				input.ReadMessage(UserSocialFissionInfo);
				break;
			case 346u:
				if (userOpenServerCelebration_ == null)
				{
					UserOpenServerCelebration = new UserActivityOpenServerCelebration();
				}
				input.ReadMessage(UserOpenServerCelebration);
				break;
			case 354u:
				if (userBuffs_ == null)
				{
					UserBuffs = new UserBuffs();
				}
				input.ReadMessage(UserBuffs);
				break;
			case 362u:
				if (userBdUnlockInfo_ == null)
				{
					UserBdUnlockInfo = new UserBdUnlockInfo();
				}
				input.ReadMessage(UserBdUnlockInfo);
				break;
			case 370u:
				if (userActivityBattleLimitDrop_ == null)
				{
					UserActivityBattleLimitDrop = new UserActivityBattleLimitExtraDropInfo();
				}
				input.ReadMessage(UserActivityBattleLimitDrop);
				break;
			case 378u:
				if (userSurvivalInfo_ == null)
				{
					UserSurvivalInfo = new UserSurvivalInfo();
				}
				input.ReadMessage(UserSurvivalInfo);
				break;
			case 386u:
				if (userReputation_ == null)
				{
					UserReputation = new UserReputation();
				}
				input.ReadMessage(UserReputation);
				break;
			}
		}
	}
}
