using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SimpleShowInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "achievement")]
	public uint[] achievements { get; set; }

	[ProtoMember(2, Name = "hero")]
	public List<SimpleHeroShowInfo> heroes { get; } = new List<SimpleHeroShowInfo>();

	[ProtoMember(3, Name = "pet")]
	public List<SimplePetShowInfo> pets { get; } = new List<SimplePetShowInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		achievements = null;
		foreach (SimpleHeroShowInfo hero in heroes)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heroes.Clear();
		foreach (SimplePetShowInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
	}
}
