using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI.HomeCrop;

public class CropSeedPriorityChooseModule : UIModule
{
	private enum Status
	{
		Off,
		On
	}

	private LButton m_selectBtn;

	private LImage m_selectedImg;

	private Status m_status;

	public override void Created()
	{
		InitBindComponents();
		InitChangeStatusFeature();
	}

	public override void OnPreOpen()
	{
		RefreshStatusBtnView();
	}

	public override void OnClose()
	{
		DisposeChangeStatusFeature();
		DisposeBindComponents();
	}

	private void InitBindComponents()
	{
		m_selectBtn = bind.GetComponent<LButton>("selectBtn");
		m_selectedImg = bind.GetComponent<LImage>("selectedImg");
	}

	private void DisposeBindComponents()
	{
		m_selectBtn = null;
		m_selectedImg = null;
	}

	private void InitChangeStatusFeature()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		m_status = (store.cropModule.GetIsHomeCropSettingOn(HomeStoreModule_Crop.EHomeCorpSetting.CHOOSE_MORE_STARS_SEED_TO_PLANT) ? Status.On : Status.Off);
		m_selectBtn.onClick.AddListener(OnClickSelectBtn);
		store.RegisterEvent(EHomeStoreEvent.HomeCropSettingRefresh, OnHomeCropSettingRefresh);
	}

	private void DisposeChangeStatusFeature()
	{
		m_selectBtn.onClick.RemoveAllListeners();
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeCropSettingRefresh, OnHomeCropSettingRefresh);
	}

	private void OnHomeCropSettingRefresh(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		Status status = (StoreManager.GetStore<HomeStore>().cropModule.GetIsHomeCropSettingOn(HomeStoreModule_Crop.EHomeCorpSetting.CHOOSE_MORE_STARS_SEED_TO_PLANT) ? Status.On : Status.Off);
		if (status != m_status)
		{
			m_status = status;
			RefreshStatusBtnView();
		}
	}

	private void OnClickSelectBtn()
	{
		m_status = 1 - m_status;
		AzurWorld.HomeMgr.CropModule.PlayAutoPlantHighStarSeedAudio();
		AzurWorld.HomeMgr.CropModule.ReqSetHomeCropOptionSettingStatus(HomeStoreModule_Crop.EHomeCorpSetting.CHOOSE_MORE_STARS_SEED_TO_PLANT, m_status == Status.On);
		RefreshStatusBtnView();
	}

	private void RefreshStatusBtnView()
	{
		m_selectedImg.SetActive(m_status == Status.On);
	}
}
