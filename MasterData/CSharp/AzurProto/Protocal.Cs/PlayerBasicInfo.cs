using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerBasicInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__zoneId;

	private byte[] __pbn__name;

	private uint? __pbn__sex;

	private uint? __pbn__birth;

	private uint? __pbn__lv;

	private uint? __pbn__offlinetm;

	private uint? __pbn__onlinetm;

	private bool? __pbn__isBusy;

	private byte[] __pbn__sign;

	private byte[] __pbn__account;

	private int? __pbn__regtm;

	private int? __pbn__gold;

	private int? __pbn__diamond;

	private int? __pbn__exp;

	private int? __pbn__homeLv;

	private int? __pbn__language;

	private uint? __pbn__preffixTitle;

	private uint? __pbn__suffixTitle;

	private byte[] __pbn__littleAvatar;

	private uint? __pbn__lastChangeNameTime;

	private uint? __pbn__worldTime;

	private bool? __pbn__isCreated;

	private uint? __pbn__skipGuide;

	private uint? __pbn__showCase;

	private uint? __pbn__showCaseId;

	private ulong? __pbn__teamId;

	private uint? __pbn__mapId;

	private uint? __pbn__nestStar;

	private uint? __pbn__nestGuideFinish;

	private uint? __pbn__skinId;

	private bool? __pbn__deleted;

	private bool? __pbn__isInternalAccount;

	private string __pbn__platformAccountId;

	private string __pbn__platformOnlineId;

	private uint? __pbn__platformType;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "zone_id")]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(3, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(4, Name = "sex")]
	public uint sex
	{
		get
		{
			return __pbn__sex.GetValueOrDefault();
		}
		set
		{
			__pbn__sex = value;
		}
	}

	[ProtoMember(5, Name = "birth")]
	public uint birth
	{
		get
		{
			return __pbn__birth.GetValueOrDefault();
		}
		set
		{
			__pbn__birth = value;
		}
	}

	[ProtoMember(6, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(7, Name = "offlinetm")]
	public uint offlinetm
	{
		get
		{
			return __pbn__offlinetm.GetValueOrDefault();
		}
		set
		{
			__pbn__offlinetm = value;
		}
	}

	[ProtoMember(8, Name = "onlinetm")]
	public uint onlinetm
	{
		get
		{
			return __pbn__onlinetm.GetValueOrDefault();
		}
		set
		{
			__pbn__onlinetm = value;
		}
	}

	[ProtoMember(9, Name = "is_busy")]
	public bool isBusy
	{
		get
		{
			return __pbn__isBusy == true;
		}
		set
		{
			__pbn__isBusy = value;
		}
	}

	[ProtoMember(10, Name = "wardrobe")]
	public WardrobeInfo wardrobe { get; set; }

	[ProtoMember(11, Name = "sign")]
	public byte[] sign
	{
		get
		{
			return __pbn__sign;
		}
		set
		{
			__pbn__sign = value;
		}
	}

	[ProtoMember(12, Name = "account")]
	public byte[] account
	{
		get
		{
			return __pbn__account;
		}
		set
		{
			__pbn__account = value;
		}
	}

	[ProtoMember(13, Name = "regtm")]
	public int regtm
	{
		get
		{
			return __pbn__regtm.GetValueOrDefault();
		}
		set
		{
			__pbn__regtm = value;
		}
	}

	[ProtoMember(14, Name = "gold")]
	public int gold
	{
		get
		{
			return __pbn__gold.GetValueOrDefault();
		}
		set
		{
			__pbn__gold = value;
		}
	}

	[ProtoMember(15, Name = "diamond")]
	public int diamond
	{
		get
		{
			return __pbn__diamond.GetValueOrDefault();
		}
		set
		{
			__pbn__diamond = value;
		}
	}

	[ProtoMember(16, Name = "exp")]
	public int exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(17, Name = "home_lv")]
	public int homeLv
	{
		get
		{
			return __pbn__homeLv.GetValueOrDefault();
		}
		set
		{
			__pbn__homeLv = value;
		}
	}

	[ProtoMember(18, Name = "info")]
	public SimpleShowInfo info { get; set; }

	[ProtoMember(19, Name = "detail_info")]
	public ComplexShowInfo detailInfo { get; set; }

	[ProtoMember(20, Name = "lend_info")]
	public PetlendBasicInfo lendInfo { get; set; }

	[ProtoMember(21, Name = "language")]
	public int language
	{
		get
		{
			return __pbn__language.GetValueOrDefault();
		}
		set
		{
			__pbn__language = value;
		}
	}

	[ProtoMember(22, Name = "lock_system")]
	public uint[] lockSystems { get; set; }

	[ProtoMember(23, Name = "preffix_title")]
	public uint preffixTitle
	{
		get
		{
			return __pbn__preffixTitle.GetValueOrDefault();
		}
		set
		{
			__pbn__preffixTitle = value;
		}
	}

	[ProtoMember(24, Name = "suffix_title")]
	public uint suffixTitle
	{
		get
		{
			return __pbn__suffixTitle.GetValueOrDefault();
		}
		set
		{
			__pbn__suffixTitle = value;
		}
	}

	[ProtoMember(25, Name = "little_avatar")]
	public byte[] littleAvatar
	{
		get
		{
			return __pbn__littleAvatar;
		}
		set
		{
			__pbn__littleAvatar = value;
		}
	}

	[ProtoMember(26, Name = "last_change_name_time")]
	public uint lastChangeNameTime
	{
		get
		{
			return __pbn__lastChangeNameTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastChangeNameTime = value;
		}
	}

	[ProtoMember(27, Name = "birthday")]
	public PlayerBirthdayInfo birthday { get; set; }

	[ProtoMember(28, Name = "world_time")]
	public uint worldTime
	{
		get
		{
			return __pbn__worldTime.GetValueOrDefault();
		}
		set
		{
			__pbn__worldTime = value;
		}
	}

	[ProtoMember(29, Name = "stand_plates")]
	public StandPlatesInfo standPlates { get; set; }

	[ProtoMember(30, Name = "hero_gift_info")]
	public HeroSendGiftInfo heroGiftInfo { get; set; }

	[ProtoMember(31, Name = "is_created")]
	public bool isCreated
	{
		get
		{
			return __pbn__isCreated == true;
		}
		set
		{
			__pbn__isCreated = value;
		}
	}

	[ProtoMember(32, Name = "scene_showcase")]
	public List<SceneShowcase> sceneShowcases { get; } = new List<SceneShowcase>();

	[ProtoMember(33, Name = "skip_guide")]
	public uint skipGuide
	{
		get
		{
			return __pbn__skipGuide.GetValueOrDefault();
		}
		set
		{
			__pbn__skipGuide = value;
		}
	}

	[ProtoMember(34, Name = "apparel_info")]
	public ApparelInfo apparelInfo { get; set; }

	[ProtoMember(35, Name = "show_case")]
	public uint showCase
	{
		get
		{
			return __pbn__showCase.GetValueOrDefault();
		}
		set
		{
			__pbn__showCase = value;
		}
	}

	[ProtoMember(36, Name = "show_case_id")]
	public uint showCaseId
	{
		get
		{
			return __pbn__showCaseId.GetValueOrDefault();
		}
		set
		{
			__pbn__showCaseId = value;
		}
	}

	[ProtoMember(37, Name = "team_id")]
	public ulong teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(38, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(39, Name = "nest_star")]
	public uint nestStar
	{
		get
		{
			return __pbn__nestStar.GetValueOrDefault();
		}
		set
		{
			__pbn__nestStar = value;
		}
	}

	[ProtoMember(40, Name = "nest_guide_finish")]
	public uint nestGuideFinish
	{
		get
		{
			return __pbn__nestGuideFinish.GetValueOrDefault();
		}
		set
		{
			__pbn__nestGuideFinish = value;
		}
	}

	[ProtoMember(41, Name = "clothes_info")]
	public ClothesInfo clothesInfo { get; set; }

	[ProtoMember(42, Name = "last_sex_wardrobe")]
	public WardrobeInfo lastSexWardrobe { get; set; }

	[ProtoMember(43, Name = "dungeon_unlock_list")]
	public List<DungeonUnlock> dungeonUnlockLists { get; } = new List<DungeonUnlock>();

	[ProtoMember(44, Name = "skin_id")]
	public uint skinId
	{
		get
		{
			return __pbn__skinId.GetValueOrDefault();
		}
		set
		{
			__pbn__skinId = value;
		}
	}

	[ProtoMember(45, Name = "deleted")]
	public bool deleted
	{
		get
		{
			return __pbn__deleted == true;
		}
		set
		{
			__pbn__deleted = value;
		}
	}

	[ProtoMember(46, Name = "is_internal_account")]
	public bool isInternalAccount
	{
		get
		{
			return __pbn__isInternalAccount == true;
		}
		set
		{
			__pbn__isInternalAccount = value;
		}
	}

	[ProtoMember(47, Name = "active_door_scene")]
	[Obsolete]
	public List<ActiveDoorScene> activeDoorScenes { get; } = new List<ActiveDoorScene>();

	[ProtoMember(52, Name = "platform_account_id")]
	[DefaultValue("")]
	public string platformAccountId
	{
		get
		{
			return __pbn__platformAccountId ?? "";
		}
		set
		{
			__pbn__platformAccountId = value;
		}
	}

	[ProtoMember(53, Name = "platform_online_id")]
	[DefaultValue("")]
	public string platformOnlineId
	{
		get
		{
			return __pbn__platformOnlineId ?? "";
		}
		set
		{
			__pbn__platformOnlineId = value;
		}
	}

	[ProtoMember(54, Name = "platform_type")]
	public uint platformType
	{
		get
		{
			return __pbn__platformType.GetValueOrDefault();
		}
		set
		{
			__pbn__platformType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetSex(uint sex)
	{
		if (!ProtoPoolBase.CheckDefault(sex))
		{
			this.sex = sex;
		}
	}

	public bool ShouldSerializeSex()
	{
		return __pbn__sex.HasValue;
	}

	public void ResetSex()
	{
		__pbn__sex = null;
	}

	public void SetBirth(uint birth)
	{
		if (!ProtoPoolBase.CheckDefault(birth))
		{
			this.birth = birth;
		}
	}

	public bool ShouldSerializeBirth()
	{
		return __pbn__birth.HasValue;
	}

	public void ResetBirth()
	{
		__pbn__birth = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetOfflinetm(uint offlinetm)
	{
		if (!ProtoPoolBase.CheckDefault(offlinetm))
		{
			this.offlinetm = offlinetm;
		}
	}

	public bool ShouldSerializeOfflinetm()
	{
		return __pbn__offlinetm.HasValue;
	}

	public void ResetOfflinetm()
	{
		__pbn__offlinetm = null;
	}

	public void SetOnlinetm(uint onlinetm)
	{
		if (!ProtoPoolBase.CheckDefault(onlinetm))
		{
			this.onlinetm = onlinetm;
		}
	}

	public bool ShouldSerializeOnlinetm()
	{
		return __pbn__onlinetm.HasValue;
	}

	public void ResetOnlinetm()
	{
		__pbn__onlinetm = null;
	}

	public void SetIsBusy(bool isBusy)
	{
		if (!ProtoPoolBase.CheckDefault(isBusy))
		{
			this.isBusy = isBusy;
		}
	}

	public bool ShouldSerializeIsBusy()
	{
		return __pbn__isBusy.HasValue;
	}

	public void ResetIsBusy()
	{
		__pbn__isBusy = null;
	}

	public void SetSign(byte[] sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign != null;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public void SetAccount(byte[] account)
	{
		if (!ProtoPoolBase.CheckDefault(account))
		{
			this.account = account;
		}
	}

	public bool ShouldSerializeAccount()
	{
		return __pbn__account != null;
	}

	public void ResetAccount()
	{
		__pbn__account = null;
	}

	public void SetRegtm(int regtm)
	{
		if (!ProtoPoolBase.CheckDefault(regtm))
		{
			this.regtm = regtm;
		}
	}

	public bool ShouldSerializeRegtm()
	{
		return __pbn__regtm.HasValue;
	}

	public void ResetRegtm()
	{
		__pbn__regtm = null;
	}

	public void SetGold(int gold)
	{
		if (!ProtoPoolBase.CheckDefault(gold))
		{
			this.gold = gold;
		}
	}

	public bool ShouldSerializeGold()
	{
		return __pbn__gold.HasValue;
	}

	public void ResetGold()
	{
		__pbn__gold = null;
	}

	public void SetDiamond(int diamond)
	{
		if (!ProtoPoolBase.CheckDefault(diamond))
		{
			this.diamond = diamond;
		}
	}

	public bool ShouldSerializeDiamond()
	{
		return __pbn__diamond.HasValue;
	}

	public void ResetDiamond()
	{
		__pbn__diamond = null;
	}

	public void SetExp(int exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetHomeLv(int homeLv)
	{
		if (!ProtoPoolBase.CheckDefault(homeLv))
		{
			this.homeLv = homeLv;
		}
	}

	public bool ShouldSerializeHomeLv()
	{
		return __pbn__homeLv.HasValue;
	}

	public void ResetHomeLv()
	{
		__pbn__homeLv = null;
	}

	public void SetLanguage(int language)
	{
		if (!ProtoPoolBase.CheckDefault(language))
		{
			this.language = language;
		}
	}

	public bool ShouldSerializeLanguage()
	{
		return __pbn__language.HasValue;
	}

	public void ResetLanguage()
	{
		__pbn__language = null;
	}

	public void SetPreffixTitle(uint preffixTitle)
	{
		if (!ProtoPoolBase.CheckDefault(preffixTitle))
		{
			this.preffixTitle = preffixTitle;
		}
	}

	public bool ShouldSerializePreffixTitle()
	{
		return __pbn__preffixTitle.HasValue;
	}

	public void ResetPreffixTitle()
	{
		__pbn__preffixTitle = null;
	}

	public void SetSuffixTitle(uint suffixTitle)
	{
		if (!ProtoPoolBase.CheckDefault(suffixTitle))
		{
			this.suffixTitle = suffixTitle;
		}
	}

	public bool ShouldSerializeSuffixTitle()
	{
		return __pbn__suffixTitle.HasValue;
	}

	public void ResetSuffixTitle()
	{
		__pbn__suffixTitle = null;
	}

	public void SetLittleAvatar(byte[] littleAvatar)
	{
		if (!ProtoPoolBase.CheckDefault(littleAvatar))
		{
			this.littleAvatar = littleAvatar;
		}
	}

	public bool ShouldSerializeLittleAvatar()
	{
		return __pbn__littleAvatar != null;
	}

	public void ResetLittleAvatar()
	{
		__pbn__littleAvatar = null;
	}

	public void SetLastChangeNameTime(uint lastChangeNameTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastChangeNameTime))
		{
			this.lastChangeNameTime = lastChangeNameTime;
		}
	}

	public bool ShouldSerializeLastChangeNameTime()
	{
		return __pbn__lastChangeNameTime.HasValue;
	}

	public void ResetLastChangeNameTime()
	{
		__pbn__lastChangeNameTime = null;
	}

	public void SetWorldTime(uint worldTime)
	{
		if (!ProtoPoolBase.CheckDefault(worldTime))
		{
			this.worldTime = worldTime;
		}
	}

	public bool ShouldSerializeWorldTime()
	{
		return __pbn__worldTime.HasValue;
	}

	public void ResetWorldTime()
	{
		__pbn__worldTime = null;
	}

	public void SetIsCreated(bool isCreated)
	{
		if (!ProtoPoolBase.CheckDefault(isCreated))
		{
			this.isCreated = isCreated;
		}
	}

	public bool ShouldSerializeIsCreated()
	{
		return __pbn__isCreated.HasValue;
	}

	public void ResetIsCreated()
	{
		__pbn__isCreated = null;
	}

	public void SetSkipGuide(uint skipGuide)
	{
		if (!ProtoPoolBase.CheckDefault(skipGuide))
		{
			this.skipGuide = skipGuide;
		}
	}

	public bool ShouldSerializeSkipGuide()
	{
		return __pbn__skipGuide.HasValue;
	}

	public void ResetSkipGuide()
	{
		__pbn__skipGuide = null;
	}

	public void SetShowCase(uint showCase)
	{
		if (!ProtoPoolBase.CheckDefault(showCase))
		{
			this.showCase = showCase;
		}
	}

	public bool ShouldSerializeShowCase()
	{
		return __pbn__showCase.HasValue;
	}

	public void ResetShowCase()
	{
		__pbn__showCase = null;
	}

	public void SetShowCaseId(uint showCaseId)
	{
		if (!ProtoPoolBase.CheckDefault(showCaseId))
		{
			this.showCaseId = showCaseId;
		}
	}

	public bool ShouldSerializeShowCaseId()
	{
		return __pbn__showCaseId.HasValue;
	}

	public void ResetShowCaseId()
	{
		__pbn__showCaseId = null;
	}

	public void SetTeamId(ulong teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetNestStar(uint nestStar)
	{
		if (!ProtoPoolBase.CheckDefault(nestStar))
		{
			this.nestStar = nestStar;
		}
	}

	public bool ShouldSerializeNestStar()
	{
		return __pbn__nestStar.HasValue;
	}

	public void ResetNestStar()
	{
		__pbn__nestStar = null;
	}

	public void SetNestGuideFinish(uint nestGuideFinish)
	{
		if (!ProtoPoolBase.CheckDefault(nestGuideFinish))
		{
			this.nestGuideFinish = nestGuideFinish;
		}
	}

	public bool ShouldSerializeNestGuideFinish()
	{
		return __pbn__nestGuideFinish.HasValue;
	}

	public void ResetNestGuideFinish()
	{
		__pbn__nestGuideFinish = null;
	}

	public void SetSkinId(uint skinId)
	{
		if (!ProtoPoolBase.CheckDefault(skinId))
		{
			this.skinId = skinId;
		}
	}

	public bool ShouldSerializeSkinId()
	{
		return __pbn__skinId.HasValue;
	}

	public void ResetSkinId()
	{
		__pbn__skinId = null;
	}

	public void SetDeleted(bool deleted)
	{
		if (!ProtoPoolBase.CheckDefault(deleted))
		{
			this.deleted = deleted;
		}
	}

	public bool ShouldSerializeDeleted()
	{
		return __pbn__deleted.HasValue;
	}

	public void ResetDeleted()
	{
		__pbn__deleted = null;
	}

	public void SetIsInternalAccount(bool isInternalAccount)
	{
		if (!ProtoPoolBase.CheckDefault(isInternalAccount))
		{
			this.isInternalAccount = isInternalAccount;
		}
	}

	public bool ShouldSerializeIsInternalAccount()
	{
		return __pbn__isInternalAccount.HasValue;
	}

	public void ResetIsInternalAccount()
	{
		__pbn__isInternalAccount = null;
	}

	public void SetPlatformAccountId(string platformAccountId)
	{
		if (!ProtoPoolBase.CheckDefault(platformAccountId))
		{
			this.platformAccountId = platformAccountId;
		}
	}

	public bool ShouldSerializePlatformAccountId()
	{
		return __pbn__platformAccountId != null;
	}

	public void ResetPlatformAccountId()
	{
		__pbn__platformAccountId = null;
	}

	public void SetPlatformOnlineId(string platformOnlineId)
	{
		if (!ProtoPoolBase.CheckDefault(platformOnlineId))
		{
			this.platformOnlineId = platformOnlineId;
		}
	}

	public bool ShouldSerializePlatformOnlineId()
	{
		return __pbn__platformOnlineId != null;
	}

	public void ResetPlatformOnlineId()
	{
		__pbn__platformOnlineId = null;
	}

	public void SetPlatformType(uint platformType)
	{
		if (!ProtoPoolBase.CheckDefault(platformType))
		{
			this.platformType = platformType;
		}
	}

	public bool ShouldSerializePlatformType()
	{
		return __pbn__platformType.HasValue;
	}

	public void ResetPlatformType()
	{
		__pbn__platformType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetZoneId();
		ResetName();
		ResetSex();
		ResetBirth();
		ResetLv();
		ResetOfflinetm();
		ResetOnlinetm();
		ResetIsBusy();
		if (wardrobe != null)
		{
			ProtoFactory.Recycle(wardrobe);
			wardrobe = null;
		}
		ResetSign();
		ResetAccount();
		ResetRegtm();
		ResetGold();
		ResetDiamond();
		ResetExp();
		ResetHomeLv();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
		if (detailInfo != null)
		{
			ProtoFactory.Recycle(detailInfo);
			detailInfo = null;
		}
		if (lendInfo != null)
		{
			ProtoFactory.Recycle(lendInfo);
			lendInfo = null;
		}
		ResetLanguage();
		lockSystems = null;
		ResetPreffixTitle();
		ResetSuffixTitle();
		ResetLittleAvatar();
		ResetLastChangeNameTime();
		if (birthday != null)
		{
			ProtoFactory.Recycle(birthday);
			birthday = null;
		}
		ResetWorldTime();
		if (standPlates != null)
		{
			ProtoFactory.Recycle(standPlates);
			standPlates = null;
		}
		if (heroGiftInfo != null)
		{
			ProtoFactory.Recycle(heroGiftInfo);
			heroGiftInfo = null;
		}
		ResetIsCreated();
		foreach (SceneShowcase sceneShowcase in sceneShowcases)
		{
			if (sceneShowcase != null)
			{
				ProtoFactory.Recycle(sceneShowcase);
			}
		}
		sceneShowcases.Clear();
		ResetSkipGuide();
		if (apparelInfo != null)
		{
			ProtoFactory.Recycle(apparelInfo);
			apparelInfo = null;
		}
		ResetShowCase();
		ResetShowCaseId();
		ResetTeamId();
		ResetMapId();
		ResetNestStar();
		ResetNestGuideFinish();
		if (clothesInfo != null)
		{
			ProtoFactory.Recycle(clothesInfo);
			clothesInfo = null;
		}
		if (lastSexWardrobe != null)
		{
			ProtoFactory.Recycle(lastSexWardrobe);
			lastSexWardrobe = null;
		}
		foreach (DungeonUnlock dungeonUnlockList in dungeonUnlockLists)
		{
			if (dungeonUnlockList != null)
			{
				ProtoFactory.Recycle(dungeonUnlockList);
			}
		}
		dungeonUnlockLists.Clear();
		ResetSkinId();
		ResetDeleted();
		ResetIsInternalAccount();
		foreach (ActiveDoorScene activeDoorScene in activeDoorScenes)
		{
			if (activeDoorScene != null)
			{
				ProtoFactory.Recycle(activeDoorScene);
			}
		}
		activeDoorScenes.Clear();
		ResetPlatformAccountId();
		ResetPlatformOnlineId();
		ResetPlatformType();
	}
}
