using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EscBackgroundSlotInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slotId;

	private uint? __pbn__backgroundId;

	[ProtoMember(1, Name = "slot_id")]
	public uint slotId
	{
		get
		{
			return __pbn__slotId.GetValueOrDefault();
		}
		set
		{
			__pbn__slotId = value;
		}
	}

	[ProtoMember(2, Name = "background_id")]
	public uint backgroundId
	{
		get
		{
			return __pbn__backgroundId.GetValueOrDefault();
		}
		set
		{
			__pbn__backgroundId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlotId(uint slotId)
	{
		if (!ProtoPoolBase.CheckDefault(slotId))
		{
			this.slotId = slotId;
		}
	}

	public bool ShouldSerializeSlotId()
	{
		return __pbn__slotId.HasValue;
	}

	public void ResetSlotId()
	{
		__pbn__slotId = null;
	}

	public void SetBackgroundId(uint backgroundId)
	{
		if (!ProtoPoolBase.CheckDefault(backgroundId))
		{
			this.backgroundId = backgroundId;
		}
	}

	public bool ShouldSerializeBackgroundId()
	{
		return __pbn__backgroundId.HasValue;
	}

	public void ResetBackgroundId()
	{
		__pbn__backgroundId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlotId();
		ResetBackgroundId();
	}
}
