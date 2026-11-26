using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerBan : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__zoneid;

	private uint? __pbn__bantime;

	[ProtoMember(1, Name = "zoneid")]
	public uint zoneid
	{
		get
		{
			return __pbn__zoneid.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneid = value;
		}
	}

	[ProtoMember(2, Name = "bantime")]
	public uint bantime
	{
		get
		{
			return __pbn__bantime.GetValueOrDefault();
		}
		set
		{
			__pbn__bantime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetZoneid(uint zoneid)
	{
		if (!ProtoPoolBase.CheckDefault(zoneid))
		{
			this.zoneid = zoneid;
		}
	}

	public bool ShouldSerializeZoneid()
	{
		return __pbn__zoneid.HasValue;
	}

	public void ResetZoneid()
	{
		__pbn__zoneid = null;
	}

	public void SetBantime(uint bantime)
	{
		if (!ProtoPoolBase.CheckDefault(bantime))
		{
			this.bantime = bantime;
		}
	}

	public bool ShouldSerializeBantime()
	{
		return __pbn__bantime.HasValue;
	}

	public void ResetBantime()
	{
		__pbn__bantime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetZoneid();
		ResetBantime();
	}
}
