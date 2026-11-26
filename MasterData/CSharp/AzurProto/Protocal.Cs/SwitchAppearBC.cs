using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SwitchAppearBC : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "player_info")]
	public MapViewOtherPlayerInfo playerInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (playerInfo != null)
		{
			ProtoFactory.Recycle(playerInfo);
			playerInfo = null;
		}
	}
}
