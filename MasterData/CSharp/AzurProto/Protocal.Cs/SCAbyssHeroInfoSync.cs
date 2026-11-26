using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssHeroInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "heros")]
	public List<HeroItemInfo> heros { get; } = new List<HeroItemInfo>();

	[ProtoMember(2, Name = "pets")]
	public List<PetbaseInfo> pets { get; } = new List<PetbaseInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HeroItemInfo hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		foreach (PetbaseInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
	}
}
