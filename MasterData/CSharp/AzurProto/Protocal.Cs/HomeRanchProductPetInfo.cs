using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeRanchProductPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slot;

	private ulong? __pbn__petGuid;

	[ProtoMember(1, Name = "slot")]
	public uint slot
	{
		get
		{
			return __pbn__slot.GetValueOrDefault();
		}
		set
		{
			__pbn__slot = value;
		}
	}

	[ProtoMember(2, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	[ProtoMember(3, Name = "drop_times")]
	public List<HomeRanchPetDropTime> dropTimes { get; } = new List<HomeRanchPetDropTime>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlot(uint slot)
	{
		if (!ProtoPoolBase.CheckDefault(slot))
		{
			this.slot = slot;
		}
	}

	public bool ShouldSerializeSlot()
	{
		return __pbn__slot.HasValue;
	}

	public void ResetSlot()
	{
		__pbn__slot = null;
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlot();
		ResetPetGuid();
		foreach (HomeRanchPetDropTime dropTime in dropTimes)
		{
			if (dropTime != null)
			{
				ProtoFactory.Recycle(dropTime);
			}
		}
		dropTimes.Clear();
	}
}
