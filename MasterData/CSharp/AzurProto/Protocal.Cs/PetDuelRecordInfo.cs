using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelRecordInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__star;

	private ulong? __pbn__successTime;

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

	[ProtoMember(2, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(3, Name = "success_time")]
	public ulong successTime
	{
		get
		{
			return __pbn__successTime.GetValueOrDefault();
		}
		set
		{
			__pbn__successTime = value;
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

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetSuccessTime(ulong successTime)
	{
		if (!ProtoPoolBase.CheckDefault(successTime))
		{
			this.successTime = successTime;
		}
	}

	public bool ShouldSerializeSuccessTime()
	{
		return __pbn__successTime.HasValue;
	}

	public void ResetSuccessTime()
	{
		__pbn__successTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetStar();
		ResetSuccessTime();
	}
}
