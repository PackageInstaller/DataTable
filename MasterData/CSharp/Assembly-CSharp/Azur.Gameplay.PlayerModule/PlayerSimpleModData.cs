using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerSimpleModData : IStoreData<WardrobeInfo>
{
	public List<PlayerModPartInfo> parts = new List<PlayerModPartInfo>();

	public uint sex;

	public uint height;

	public List<PlayerModAvatarPair> avatars = new List<PlayerModAvatarPair>();

	public uint complexion;

	public void Populate(WardrobeInfo data)
	{
		if (data.parts != null)
		{
			parts.Clear();
			foreach (PartInfo part in data.parts)
			{
				PlayerModPartInfo playerModPartInfo = new PlayerModPartInfo();
				playerModPartInfo.Populate(part);
				parts.Add(playerModPartInfo);
			}
		}
		if (data.ShouldSerializeSex())
		{
			sex = data.sex;
		}
		if (data.ShouldSerializeHeight())
		{
			height = data.height;
		}
		if (data.avatars != null)
		{
			avatars.Clear();
			foreach (AvatarPair avatar in data.avatars)
			{
				PlayerModAvatarPair playerModAvatarPair = new PlayerModAvatarPair();
				playerModAvatarPair.Populate(avatar);
				avatars.Add(playerModAvatarPair);
			}
		}
		if (data.ShouldSerializeComplexion())
		{
			complexion = data.complexion;
		}
	}

	public void Clear()
	{
		parts.Clear();
		sex = 0u;
		height = 0u;
		avatars.Clear();
		complexion = 0u;
	}
}
