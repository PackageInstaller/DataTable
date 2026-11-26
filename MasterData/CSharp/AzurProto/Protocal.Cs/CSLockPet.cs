using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSLockPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private bool? __pbn__lockOperate;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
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

	[ProtoMember(2, Name = "lock_operate")]
	public bool lockOperate
	{
		get
		{
			return __pbn__lockOperate == true;
		}
		set
		{
			__pbn__lockOperate = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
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

	public void SetLockOperate(bool lockOperate)
	{
		if (!ProtoPoolBase.CheckDefault(lockOperate))
		{
			this.lockOperate = lockOperate;
		}
	}

	public bool ShouldSerializeLockOperate()
	{
		return __pbn__lockOperate.HasValue;
	}

	public void ResetLockOperate()
	{
		__pbn__lockOperate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetLockOperate();
	}
}
