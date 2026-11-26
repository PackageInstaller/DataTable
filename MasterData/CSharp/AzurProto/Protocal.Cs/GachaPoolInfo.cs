using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaPoolInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "gacha_pool")]
	public GachaPool gachaPool { get; set; }

	[ProtoMember(2, Name = "pity")]
	public List<GachaPity> pities { get; } = new List<GachaPity>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (gachaPool != null)
		{
			ProtoFactory.Recycle(gachaPool);
			gachaPool = null;
		}
		foreach (GachaPity pity in pities)
		{
			if (pity != null)
			{
				ProtoFactory.Recycle(pity);
			}
		}
		pities.Clear();
	}
}
