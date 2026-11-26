using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTrialDatas : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "trial_heros")]
	public List<HeroItemInfo> trialHeros { get; } = new List<HeroItemInfo>();

	[ProtoMember(2, Name = "trial_pets")]
	public List<PetbaseInfo> trialPets { get; } = new List<PetbaseInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HeroItemInfo trialHero in trialHeros)
		{
			if (trialHero != null)
			{
				ProtoFactory.Recycle(trialHero);
			}
		}
		trialHeros.Clear();
		foreach (PetbaseInfo trialPet in trialPets)
		{
			if (trialPet != null)
			{
				ProtoFactory.Recycle(trialPet);
			}
		}
		trialPets.Clear();
	}
}
