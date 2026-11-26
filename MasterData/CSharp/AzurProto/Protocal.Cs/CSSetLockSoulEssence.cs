using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetLockSoulEssence : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private bool? __pbn__lock;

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

	[ProtoMember(2, Name = "lock")]
	public bool @lock
	{
		get
		{
			return __pbn__lock == true;
		}
		set
		{
			__pbn__lock = value;
		}
	}

	[ProtoMember(3, Name = "guids")]
	public uint[] guids { get; set; }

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

	public void SetLock(bool @lock)
	{
		if (!ProtoPoolBase.CheckDefault(@lock))
		{
			this.@lock = @lock;
		}
	}

	public bool ShouldSerializeLock()
	{
		return __pbn__lock.HasValue;
	}

	public void ResetLock()
	{
		__pbn__lock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetLock();
		guids = null;
	}
}
