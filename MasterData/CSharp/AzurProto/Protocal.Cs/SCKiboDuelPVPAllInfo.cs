using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelPVPAllInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "player_info")]
	public List<KiboDuelPVPPlayerInfo> playerInfoes { get; } = new List<KiboDuelPVPPlayerInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelPVPPlayerInfo playerInfo in playerInfoes)
		{
			if (playerInfo != null)
			{
				ProtoFactory.Recycle(playerInfo);
			}
		}
		playerInfoes.Clear();
	}
}
