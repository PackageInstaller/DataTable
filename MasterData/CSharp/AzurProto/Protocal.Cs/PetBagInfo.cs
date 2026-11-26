using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pets")]
	public List<PetbaseInfo> pets { get; } = new List<PetbaseInfo>();

	[ProtoMember(2, Name = "guid")]
	public ulong[] guids { get; set; }

	[ProtoMember(3, Name = "add_guid")]
	public ulong[] addGuids { get; set; }

	[ProtoMember(4, Name = "mutation_info")]
	public List<PetMutationInfo> mutationInfoes { get; } = new List<PetMutationInfo>();

	[ProtoMember(5, Name = "fight_info")]
	public List<FObjInfo> fightInfoes { get; } = new List<FObjInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetbaseInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
		guids = null;
		addGuids = null;
		foreach (PetMutationInfo mutationInfo in mutationInfoes)
		{
			if (mutationInfo != null)
			{
				ProtoFactory.Recycle(mutationInfo);
			}
		}
		mutationInfoes.Clear();
		foreach (FObjInfo fightInfo in fightInfoes)
		{
			if (fightInfo != null)
			{
				ProtoFactory.Recycle(fightInfo);
			}
		}
		fightInfoes.Clear();
	}
}
