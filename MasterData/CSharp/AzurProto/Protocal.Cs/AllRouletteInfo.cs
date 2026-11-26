using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllRouletteInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "roulettes")]
	public List<RouletteInfo> roulettes { get; } = new List<RouletteInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RouletteInfo roulette in roulettes)
		{
			if (roulette != null)
			{
				ProtoFactory.Recycle(roulette);
			}
		}
		roulettes.Clear();
	}
}
