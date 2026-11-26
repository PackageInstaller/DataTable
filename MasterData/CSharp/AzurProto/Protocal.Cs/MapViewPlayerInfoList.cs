using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapViewPlayerInfoList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "players")]
	public List<MapViewOtherPlayerInfo> players { get; } = new List<MapViewOtherPlayerInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MapViewOtherPlayerInfo player in players)
		{
			if (player != null)
			{
				ProtoFactory.Recycle(player);
			}
		}
		players.Clear();
	}
}
