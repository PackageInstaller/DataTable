using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerServerData
{
	public readonly PlayerInfoData playerInfoData = new PlayerInfoData();

	public readonly PlayerAttrData playerAttrData = new PlayerAttrData();

	public readonly PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();

	public readonly PlayerMapInfo playerMapInfo = new PlayerMapInfo();

	public uint PlayerId => playerInfoData.id;

	public void SyncPlayerAttrInfo(PlayerAttrInfo playerAttrInfo)
	{
		playerAttrData.Populate(playerAttrInfo);
	}

	public void SyncPlayerInfo(PlayerBasicInfo basicInfo)
	{
		playerInfoData.Populate(basicInfo);
	}

	public void SyncPlayerWardrobeInfo(PlayerBasicInfo basicInfo)
	{
		if (basicInfo != null || basicInfo.wardrobe != null)
		{
			playerWardrobeData.Populate(basicInfo.wardrobe);
			playerWardrobeData.PopulateDecorate(basicInfo.clothesInfo);
		}
	}

	public void SyncPlayerMap(WorldMapPlayer playerData)
	{
		playerMapInfo.Populate(playerData);
	}

	public void Clear()
	{
		playerInfoData.Clear();
		playerMapInfo.Clear();
		playerWardrobeData.Clear();
		playerAttrData.Clear();
	}
}
