using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class UnlockVal : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__unlockId;

	private uint? __pbn__unlock_val;

	[ProtoMember(1, Name = "unlock_id")]
	public uint unlockId
	{
		get
		{
			return __pbn__unlockId.GetValueOrDefault();
		}
		set
		{
			__pbn__unlockId = value;
		}
	}

	[ProtoMember(2)]
	public uint unlock_val
	{
		get
		{
			return __pbn__unlock_val.GetValueOrDefault();
		}
		set
		{
			__pbn__unlock_val = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnlockId(uint unlockId)
	{
		if (!ProtoPoolBase.CheckDefault(unlockId))
		{
			this.unlockId = unlockId;
		}
	}

	public bool ShouldSerializeUnlockId()
	{
		return __pbn__unlockId.HasValue;
	}

	public void ResetUnlockId()
	{
		__pbn__unlockId = null;
	}

	public void SetUnlock_val(uint unlock_val)
	{
		if (!ProtoPoolBase.CheckDefault(unlock_val))
		{
			this.unlock_val = unlock_val;
		}
	}

	public bool ShouldSerializeUnlock_val()
	{
		return __pbn__unlock_val.HasValue;
	}

	public void ResetUnlock_val()
	{
		__pbn__unlock_val = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnlockId();
		ResetUnlock_val();
	}
}
