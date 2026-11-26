using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ModParser : IServerParser
{
	private ModStore mStore => StoreManager.GetStore<ModStore>();

	public void SyncPlayerPresetWardrobeInfos(int errCode, PresetWardrobeInfo wInfo)
	{
		mStore.SyncPlayerPresetWardrobeInfos(errCode, wInfo);
	}

	public void SyncPlayerPresetClothesInfos(int errCode, PresetClothesInfo cInfo)
	{
		mStore.SyncPlayerPresetClothesInfos(errCode, cInfo);
	}

	public void Dispose()
	{
	}
}
