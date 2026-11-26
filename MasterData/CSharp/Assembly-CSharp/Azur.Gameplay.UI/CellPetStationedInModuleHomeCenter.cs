using System.Text.RegularExpressions;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellPetStationedInModuleHomeCenter : UIModule
{
	private const string ACTIVE_PET_STATE_DESIGNATED = "active_petStateDesignated";

	private const string ACTIVE_PET_STATE_REST = "active_petStateRest";

	private const string ACTIVE_PET_STATE_HUNGRY = "active_petStateHungry";

	private const string ACTIVE_SELF = "active_self";

	private const string IMG_PET = "img_pet";

	private const string ACTIVE_PET_STATE_WORK = "active_petStateWork";

	private const string MODULES_PET_FLASH_EFT = "modulesPetFlashEft";

	private const string TOGGLE_PET_FLASH_EFT = "togglePetFlashEft";

	private const string ON_CLICK_PET_MGR = "onClick_petMgr";

	private const string GO_IMGPET = "go_imgPet";

	private GameObjectBinderWrapBool m_activePetStateDesignated;

	private GameObjectBinderWrapBool m_activePetStateRest;

	private GameObjectBinderWrapBool m_activePetStateHungry;

	private GameObjectBinderWrapBool m_activeSelf;

	private LImageBinderWrap<string> m_imgPet;

	private GameObjectBinderWrapBool m_activePetStateWork;

	private LDynamicModuleBinderWrap<string> m_togglePetFlashEft;

	private LButtonBinderWrap<UnityAction> m_onClickPetMgr;

	private GameObjectBinderWrapBool m_activeImgPet;

	private const string module_pixelIcon = "module_pixelIcon";

	private RectTransform rect_modulePixelIcon;

	private ModulePixelIcon modulePixelIcon;

	private const string PET_ICON_PATH = "UI/Icon/PetPixelIcon/tex_icon_pet_{0}_{1}.png";

	private CellPetStationedInModuleHomeCenterUIData m_CellData;

	private int m_GifTimerId;

	private int m_RestTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		rect_modulePixelIcon = bind.GetComponent<RectTransform>("module_pixelIcon");
		m_activePetStateDesignated = new GameObjectBinderWrapBool("active_petStateDesignated", bind);
		m_activePetStateRest = new GameObjectBinderWrapBool("active_petStateRest", bind);
		m_activePetStateHungry = new GameObjectBinderWrapBool("active_petStateHungry", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_activeImgPet = new GameObjectBinderWrapBool("go_imgPet", bind);
		m_imgPet = new LImageBinderWrap<string>("img_pet", bind);
		m_activePetStateWork = new GameObjectBinderWrapBool("active_petStateWork", bind);
		m_togglePetFlashEft = new LDynamicModuleBinderWrap<string>("togglePetFlashEft", bind);
		m_onClickPetMgr = new LButtonBinderWrap<UnityAction>("onClick_petMgr", bind);
		modulePixelIcon = AddModule<ModulePixelIcon, GameObject>(this, rect_modulePixelIcon.gameObject);
	}

	public override void OnClose()
	{
		m_CellData = default;
		ClearTimer();
	}

	public override void Created()
	{
	}

	public new void ClearTimer()
	{
		TimerMgr.instance.Stop(m_GifTimerId);
		m_GifTimerId = 0;
		TimerMgr.instance.Stop(m_RestTimerId);
		m_RestTimerId = 0;
	}

	public void RefreshData(CellPetStationedInModuleHomeCenterData data)
	{
		m_CellData.PetGuid = data.PetGuid;
		m_CellData.PetId = data.PetId;
		PetData petData = StoreManager.GetStore<PetStore>().petDic.get_Item(data.PetGuid);
		m_CellData.IsDesignated = petData.GetIsStationLock();
		m_CellData.IsHungry = petData.GetSatietyVal() == 0 && petData.GetCanteenId() == 0;
		m_CellData.IsRest = petData.GetSatietyVal() != 0 && petData.GetWorkBuildingGuid() == 0;
		m_CellData.IsWorking = petData.IsWorking();
		m_CellData.RestTimerDeltaTime = 0;
		m_CellData.RandomRestTagAppearanceDeltaTime = 0;
		m_CellData.CurPetGifFrame = 1;
		string icon = AzurWorld.ItemMgr.getPetItem(data.PetId, petData.IsSpecialPet() != 0).icon;
		m_CellData.PetGifPixelIconIdStr = Regex.Match(icon, "[a-zA-Z]*\\d+").Value;
		m_activeImgPet.Value = false;
		modulePixelIcon.SetGuid(m_CellData.PetGuid, autoPlay: true);
		RefreshPetFlashEft(petData);
	}

	private void RefreshPetFlashEft(PetData petData)
	{
		petData?.HasFlashGene();
	}

	public void RefreshView()
	{
		m_activePetStateWork.Value = m_CellData.IsWorking;
		m_activePetStateDesignated.Value = m_CellData.IsDesignated;
		m_activePetStateHungry.Value = m_CellData.IsHungry;
		if (m_CellData.IsRest)
		{
			m_RestTimerId = TimerMgr.instance.Repeat(ShowOrHideImageRest, 1f);
			return;
		}
		TimerMgr.instance.Stop(m_RestTimerId);
		m_RestTimerId = 0;
		m_CellData.RestTimerDeltaTime = 0;
		m_CellData.RandomRestTagAppearanceDeltaTime = 0;
	}

	private void ShowOrHideImageRest(float t)
	{
		m_CellData.RestTimerDeltaTime++;
		if (m_CellData.RandomRestTagAppearanceDeltaTime == 0)
		{
			m_CellData.RestTimerDeltaTime = 0;
			m_CellData.RandomRestTagAppearanceDeltaTime = GetRandomRestTagAppearanceDeltaTime();
		}
		if (m_CellData.RestTimerDeltaTime >= m_CellData.RandomRestTagAppearanceDeltaTime)
		{
			m_CellData.RestTimerDeltaTime = 0;
			m_CellData.RandomRestTagAppearanceDeltaTime = 0;
			m_activePetStateRest.Value = !m_activePetStateRest.Value;
		}
	}

	private int GetRandomRestTagAppearanceDeltaTime()
	{
		return Random.Range(3, 5);
	}

	public void OnEventClickPetMgr()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("home_center_work_not_implemented");
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}
}
