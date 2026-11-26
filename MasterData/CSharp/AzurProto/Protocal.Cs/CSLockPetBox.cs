using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSLockPetBox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__boxId;

	private uint? __pbn__lockOperate;

	[ProtoMember(1, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	[ProtoMember(2, Name = "lock_operate")]
	public uint lockOperate
	{
		get
		{
			return __pbn__lockOperate.GetValueOrDefault();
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

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public void SetLockOperate(uint lockOperate)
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
		ResetBoxId();
		ResetLockOperate();
	}
}
