using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__useSlot;

	[ProtoMember(1, Name = "use_slot")]
	public uint useSlot
	{
		get
		{
			return __pbn__useSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__useSlot = value;
		}
	}

	[ProtoMember(2, Name = "groups")]
	public List<PetDuelGroupInfo> groups { get; } = new List<PetDuelGroupInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUseSlot(uint useSlot)
	{
		if (!ProtoPoolBase.CheckDefault(useSlot))
		{
			this.useSlot = useSlot;
		}
	}

	public bool ShouldSerializeUseSlot()
	{
		return __pbn__useSlot.HasValue;
	}

	public void ResetUseSlot()
	{
		__pbn__useSlot = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUseSlot();
		foreach (PetDuelGroupInfo group in groups)
		{
			if (group != null)
			{
				ProtoFactory.Recycle(group);
			}
		}
		groups.Clear();
	}
}
