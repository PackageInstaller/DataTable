using Azur.Gameplay.Core.Event;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_Crop : HomeStoreModuleBase
{
	public enum EHomeCorpSetting
	{
		None = 0,
		AUTO_HARVEST_SEED_TO_PLANT = 2,
		CHOOSE_MORE_STARS_SEED_TO_PLANT = 4
	}

	public uint homeCropSetting { get; private set; }

	public override void OnInit()
	{
		InitHomeCropSettingFeature();
	}

	public override void OnClear()
	{
		ClearHomeCropSettingFeature();
	}

	private void InitHomeCropSettingFeature()
	{
		homeCropSetting = 0u;
	}

	private void ClearHomeCropSettingFeature()
	{
		homeCropSetting = 0u;
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		if (data.homeLevelNewBase != null)
		{
			uint optionSetting = data.homeLevelNewBase.optionSetting;
			if (homeCropSetting != optionSetting)
			{
				homeCropSetting = optionSetting;
				EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeCropSettingRefresh);
			}
		}
	}

	public bool GetIsHomeCropSettingOn(EHomeCorpSetting eHomeCorpSetting)
	{
		return (homeCropSetting & (uint)eHomeCorpSetting) != 0;
	}
}
