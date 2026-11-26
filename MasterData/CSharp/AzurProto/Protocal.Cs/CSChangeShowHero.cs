using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeShowHero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "hero")]
	public List<ShowHeroInfo> heroes { get; } = new List<ShowHeroInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShowHeroInfo hero in heroes)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heroes.Clear();
	}
}
