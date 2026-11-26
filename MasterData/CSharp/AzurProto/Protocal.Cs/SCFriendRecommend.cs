using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFriendRecommend : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "player_infos")]
	public List<PlayerBasicInfo> playerInfos { get; } = new List<PlayerBasicInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerBasicInfo playerInfo in playerInfos)
		{
			if (playerInfo != null)
			{
				ProtoFactory.Recycle(playerInfo);
			}
		}
		playerInfos.Clear();
	}
}
