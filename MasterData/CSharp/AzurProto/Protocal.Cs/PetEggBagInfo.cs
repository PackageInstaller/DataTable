using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetEggBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "eggs")]
	public List<PetEggbaseInfo> eggs { get; } = new List<PetEggbaseInfo>();

	[ProtoMember(2, Name = "guid")]
	public uint[] guids { get; set; }

	[ProtoMember(3, Name = "add_guid")]
	public uint[] addGuids { get; set; }

	[ProtoMember(4, Name = "guarantees")]
	public List<PetEggGuaranteeInfo> guarantees { get; } = new List<PetEggGuaranteeInfo>();

	[ProtoMember(5, Name = "new_guarantees")]
	public List<PetNewGuaranteeInfo> newGuarantees { get; } = new List<PetNewGuaranteeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetEggbaseInfo egg in eggs)
		{
			if (egg != null)
			{
				ProtoFactory.Recycle(egg);
			}
		}
		eggs.Clear();
		guids = null;
		addGuids = null;
		foreach (PetEggGuaranteeInfo guarantee in guarantees)
		{
			if (guarantee != null)
			{
				ProtoFactory.Recycle(guarantee);
			}
		}
		guarantees.Clear();
		foreach (PetNewGuaranteeInfo newGuarantee in newGuarantees)
		{
			if (newGuarantee != null)
			{
				ProtoFactory.Recycle(newGuarantee);
			}
		}
		newGuarantees.Clear();
	}
}
