using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelAllPetAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<KiboDuelPetAttrInfo> infos { get; } = new List<KiboDuelPetAttrInfo>();

	[ProtoMember(2, Name = "hero_info")]
	public KiboDuelHeroAttrInfo heroInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelPetAttrInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		if (heroInfo != null)
		{
			ProtoFactory.Recycle(heroInfo);
			heroInfo = null;
		}
	}
}
