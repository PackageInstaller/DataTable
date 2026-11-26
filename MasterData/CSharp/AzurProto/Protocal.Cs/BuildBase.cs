using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BuildBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__homeId;

	private ulong? __pbn__upgradeTime;

	private ulong? __pbn__putTime;

	private bool? __pbn__needDirty;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "id")]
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

	[ProtoMember(3, Name = "home_id")]
	public uint homeId
	{
		get
		{
			return __pbn__homeId.GetValueOrDefault();
		}
		set
		{
			__pbn__homeId = value;
		}
	}

	[ProtoMember(4, Name = "upgrade_time")]
	public ulong upgradeTime
	{
		get
		{
			return __pbn__upgradeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__upgradeTime = value;
		}
	}

	[ProtoMember(5, Name = "put_time")]
	public ulong putTime
	{
		get
		{
			return __pbn__putTime.GetValueOrDefault();
		}
		set
		{
			__pbn__putTime = value;
		}
	}

	[ProtoMember(6, Name = "need_dirty")]
	public bool needDirty
	{
		get
		{
			return __pbn__needDirty == true;
		}
		set
		{
			__pbn__needDirty = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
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

	public void SetHomeId(uint homeId)
	{
		if (!ProtoPoolBase.CheckDefault(homeId))
		{
			this.homeId = homeId;
		}
	}

	public bool ShouldSerializeHomeId()
	{
		return __pbn__homeId.HasValue;
	}

	public void ResetHomeId()
	{
		__pbn__homeId = null;
	}

	public void SetUpgradeTime(ulong upgradeTime)
	{
		if (!ProtoPoolBase.CheckDefault(upgradeTime))
		{
			this.upgradeTime = upgradeTime;
		}
	}

	public bool ShouldSerializeUpgradeTime()
	{
		return __pbn__upgradeTime.HasValue;
	}

	public void ResetUpgradeTime()
	{
		__pbn__upgradeTime = null;
	}

	public void SetPutTime(ulong putTime)
	{
		if (!ProtoPoolBase.CheckDefault(putTime))
		{
			this.putTime = putTime;
		}
	}

	public bool ShouldSerializePutTime()
	{
		return __pbn__putTime.HasValue;
	}

	public void ResetPutTime()
	{
		__pbn__putTime = null;
	}

	public void SetNeedDirty(bool needDirty)
	{
		if (!ProtoPoolBase.CheckDefault(needDirty))
		{
			this.needDirty = needDirty;
		}
	}

	public bool ShouldSerializeNeedDirty()
	{
		return __pbn__needDirty.HasValue;
	}

	public void ResetNeedDirty()
	{
		__pbn__needDirty = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetId();
		ResetHomeId();
		ResetUpgradeTime();
		ResetPutTime();
		ResetNeedDirty();
	}
}
