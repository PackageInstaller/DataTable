using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2WorldInvite : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__id;

	private long? __pbn__expireTime;

	[ProtoMember(1, Name = "id")]
	public long id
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

	[ProtoMember(2, Name = "expire_time")]
	public long expireTime
	{
		get
		{
			return __pbn__expireTime.GetValueOrDefault();
		}
		set
		{
			__pbn__expireTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(long id)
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

	public void SetExpireTime(long expireTime)
	{
		if (!ProtoPoolBase.CheckDefault(expireTime))
		{
			this.expireTime = expireTime;
		}
	}

	public bool ShouldSerializeExpireTime()
	{
		return __pbn__expireTime.HasValue;
	}

	public void ResetExpireTime()
	{
		__pbn__expireTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetExpireTime();
	}
}
