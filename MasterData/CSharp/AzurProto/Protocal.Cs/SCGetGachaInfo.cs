using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGetGachaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "gacha_pools")]
	public List<GachaPoolInfo> gachaPools { get; } = new List<GachaPoolInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GachaPoolInfo gachaPool in gachaPools)
		{
			if (gachaPool != null)
			{
				ProtoFactory.Recycle(gachaPool);
			}
		}
		gachaPools.Clear();
	}
}
