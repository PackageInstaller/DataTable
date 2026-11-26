using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2MemberData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__name;

	private uint? __pbn__lv;

	private uint? __pbn__rank;

	private uint? __pbn__uiStatus;

	private string __pbn__platformAccountId;

	private string __pbn__platformOnlineId;

	private uint? __pbn__platformType;

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "lv")]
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

	[ProtoMember(4, Name = "group")]
	public TeamV2MemberGroup group { get; set; }

	[ProtoMember(5, Name = "pet_duel_group")]
	public PetDuelGroupNormalInfo petDuelGroup { get; set; }

	[ProtoMember(6, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(7, Name = "ui_status")]
	public uint uiStatus
	{
		get
		{
			return __pbn__uiStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__uiStatus = value;
		}
	}

	[ProtoMember(8, Name = "wardrobe")]
	public WardrobeInfo wardrobe { get; set; }

	[ProtoMember(9, Name = "clothes")]
	public ClothesInfo clothes { get; set; }

	[ProtoMember(13, Name = "platform_account_id")]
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

	[ProtoMember(14, Name = "platform_online_id")]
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

	[ProtoMember(15, Name = "platform_type")]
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

	public void SetName(string name)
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

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetUiStatus(uint uiStatus)
	{
		if (!ProtoPoolBase.CheckDefault(uiStatus))
		{
			this.uiStatus = uiStatus;
		}
	}

	public bool ShouldSerializeUiStatus()
	{
		return __pbn__uiStatus.HasValue;
	}

	public void ResetUiStatus()
	{
		__pbn__uiStatus = null;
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
		ResetName();
		ResetLv();
		if (group != null)
		{
			ProtoFactory.Recycle(group);
			group = null;
		}
		if (petDuelGroup != null)
		{
			ProtoFactory.Recycle(petDuelGroup);
			petDuelGroup = null;
		}
		ResetRank();
		ResetUiStatus();
		if (wardrobe != null)
		{
			ProtoFactory.Recycle(wardrobe);
			wardrobe = null;
		}
		if (clothes != null)
		{
			ProtoFactory.Recycle(clothes);
			clothes = null;
		}
		ResetPlatformAccountId();
		ResetPlatformOnlineId();
		ResetPlatformType();
	}
}
