using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldHatredSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "obj_info")]
	public List<HatredData> objInfoes { get; } = new List<HatredData>();

	[ProtoMember(2, Name = "player_info")]
	public List<HatredData> playerInfoes { get; } = new List<HatredData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HatredData objInfo in objInfoes)
		{
			if (objInfo != null)
			{
				ProtoFactory.Recycle(objInfo);
			}
		}
		objInfoes.Clear();
		foreach (HatredData playerInfo in playerInfoes)
		{
			if (playerInfo != null)
			{
				ProtoFactory.Recycle(playerInfo);
			}
		}
		playerInfoes.Clear();
	}
}
