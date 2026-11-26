using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public class ModuleHomeDorm : UIModule
{
	public LButton homeDormitoryBtn { get; private set; }

	public LButton styleBtn { get; private set; }

	public LTextMeshProUGUI styleBtnText { get; private set; }

	public override void Created()
	{
		InitBind();
		InitInteract();
		InitEvents();
	}

	public override void OnPreOpen()
	{
		RefreshView();
	}

	public override void OnShow()
	{
		base.OnShow();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshShortcut(isActive: true);
		RefreshShortcutIcons();
	}

	public override void OnHide()
	{
		base.OnHide();
		RefreshShortcut(isActive: false);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		DisposeInteract();
		DisposeBind();
		DisposeEvents();
	}

	private void InitBind()
	{
		homeDormitoryBtn = bind.GetComponent<LButton>("homeDormitoryBtn");
		styleBtn = bind.GetComponent<LButton>("styleBtn");
		homeDormitoryBtn.onClick.AddListener(OnClickHomeDormitoryBtn);
		styleBtn.onClick.AddListener(OnClickStyleBtn);
		styleBtnText = bind.GetComponent<LTextMeshProUGUI>("styleBtnText");
	}

	private void DisposeBind()
	{
		homeDormitoryBtn.onClick.RemoveAllListeners();
		styleBtn.onClick.RemoveAllListeners();
		homeDormitoryBtn = null;
		styleBtn = null;
		styleBtnText = null;
	}

	private void RefreshView()
	{
		HomeDormHeroBackGroundData homeDormHeroBackGroundData = StoreManager.GetStore<HomeDormStore>().homeDormHeroBackGroundData;
		int num = AzurWorld.HomeDormMgr.OnGetCurRoleId();
		ulong guid = AzurWorld.heroMgr.GetHeroByConfigId(num).guid;
		styleBtn.gameObject.TrySetActive(homeDormHeroBackGroundData.GetIsHeroHasExclusiveDormScene(num));
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(num);
		if (styleBtn.gameObject.activeSelf)
		{
			uint heroDormSceneItemId = homeDormHeroBackGroundData.GetHeroDormSceneItemId(guid);
			string dormSceneNameByItemId = data.GetDormSceneNameByItemId(heroDormSceneItemId);
			styleBtnText.text = dormSceneNameByItemId;
		}
	}

	private void InitInteract()
	{
	}

	private void DisposeInteract()
	{
	}

	private void OnClickHomeDormitoryBtn()
	{
		PageHomeDormitoryUIOptions pageHomeDormitoryUIOptions = ClassManager.Get<PageHomeDormitoryUIOptions>();
		pageHomeDormitoryUIOptions.BuildingGuid = AzurWorld.HomeDormMgr.preVisitBuildGuid;
		pageHomeDormitoryUIOptions.SelectHomeDormIndex = 1;
		UIManager.Open("pageHomeDormitory", pageHomeDormitoryUIOptions);
	}

	private void OnClickStyleBtn()
	{
		int num = AzurWorld.HomeDormMgr.OnGetCurRoleId();
		ulong guid = AzurWorld.heroMgr.GetHeroByConfigId(num).guid;
		PageHomeDormitoryStyleSwitchUIOptions pageHomeDormitoryStyleSwitchUIOptions = ClassManager.Get<PageHomeDormitoryStyleSwitchUIOptions>();
		pageHomeDormitoryStyleSwitchUIOptions.buildGuid = AzurWorld.HomeDormMgr.preVisitBuildGuid;
		pageHomeDormitoryStyleSwitchUIOptions.heroGuid = guid;
		pageHomeDormitoryStyleSwitchUIOptions.heroId = num;
		UIManager.Open("PageHomeDormitoryStyleSwitch", pageHomeDormitoryStyleSwitchUIOptions);
	}

	private void InitEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormHeroChange, OnHomeDormHeroChange);
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
	}

	private void DisposeEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormHeroChange, OnHomeDormHeroChange);
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
	}

	private void OnHomeDormHeroChange(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		RefreshView();
	}

	private void OnHomeDormHeroBackGroundChange(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		RefreshView();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshShortcut(isActive: true);
		RefreshShortcutIcons();
	}

	private void RefreshShortcut(bool isActive)
	{
		ShortcutGuidePcManager.SetShortcutActive(36, isActive: false);
		ShortcutGuidePcManager.SetShortcutActive(221, isActive: false);
		if (isActive)
		{
			if (!InputManager.IsEnableGamePad)
			{
				ShortcutGuidePcManager.SetShortcutActive(36, isActive: true);
			}
			else
			{
				ShortcutGuidePcManager.SetShortcutActive(221, isActive: true);
			}
		}
	}

	private void RefreshShortcutIcons()
	{
		if (inputActionBinding == null || !InputManager.IsEnableGamePad)
		{
			return;
		}
		UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionBinding.FindAreaByName("Default");
		if (bindAreaConfig != null)
		{
			Page parentPage = GetParentPage();
			if (parentPage != null && parentPage.isOnTop)
			{
				bindAreaConfig.Init();
			}
			bindAreaConfig.InitIconBindConfigs();
		}
	}
}
