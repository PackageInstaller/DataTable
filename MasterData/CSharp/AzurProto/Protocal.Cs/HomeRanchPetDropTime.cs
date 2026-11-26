using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeRanchPetDropTime : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dropId;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "drop_id")]
	public uint dropId
	{
		get
		{
			return __pbn__dropId.GetValueOrDefault();
		}
		set
		{
			__pbn__dropId = value;
		}
	}

	[ProtoMember(2, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDropId(uint dropId)
	{
		if (!ProtoPoolBase.CheckDefault(dropId))
		{
			this.dropId = dropId;
		}
	}

	public bool ShouldSerializeDropId()
	{
		return __pbn__dropId.HasValue;
	}

	public void ResetDropId()
	{
		__pbn__dropId = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDropId();
		ResetTime();
	}
}
