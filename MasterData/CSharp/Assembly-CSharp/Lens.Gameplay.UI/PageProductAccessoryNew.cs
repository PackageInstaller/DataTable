using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageProductAccessoryNew")]
public class PageProductAccessoryNew : Page, ICheckable, IEscSystem, IUISystem
{
	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected const string MODULE_PRODUCT_ACCESSORY_DETAIL_TRANS = "moduleProductAccessoryDetail_trans";

	protected const string MODULE_PRODUCT_ACCESSORY_LIST_TRANS = "moduleProductAccessoryList_trans";

	protected const string MODULE_PRODUCT_QUEUE_TRANS = "moduleProductQueue_trans";

	protected const string MODULE_STATION_INFO_TRANS = "moduleStationInfo_trans";

	protected const string RIGHT_ANIM = "right_anim";

	protected RectTransform m_moduleProductAccessoryDetailTrans;

	protected RectTransform m_moduleProductAccessoryListTrans;

	protected RectTransform m_moduleProductQueueTrans;

	protected RectTransform m_moduleStationInfoTrans;

	protected Animation m_rightAnim;

	private int m_previewAlphaTimerCounter;

	private static readonly Color PreviewTxtColor = new Color(251f / 255f, 1f, 184f / 255f, 1f);

	private ModuleProductAccessoryDetail m_moduleProductDetail;

	private ModuleProductAccessoryList m_moduleProductList;

	private ModuleProductQueue m_moduleProductQueue;

	private ModuleStationInfo m_moduleStationInfo;

	protected TimerComponent m_timer;

	private int m_buildingId;

	private int m_buildingGuid;

	private int m_jumpDungeonOptionId;

	private int m_JumpDifficulty;

	private const string NAV_AREA_PRODUCT_LIST = "AreaProductList";

	private const string NAV_AREA_PRODUCT_QUEUE = "AreaProductQueue";

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleProductAccessoryDetailTrans = bind.GetComponent<RectTransform>("moduleProductAccessoryDetail_trans");
		m_moduleProductAccessoryListTrans = bind.GetComponent<RectTransform>("moduleProductAccessoryList_trans");
		m_moduleProductQueueTrans = bind.GetComponent<RectTransform>("moduleProductQueue_trans");
		m_moduleStationInfoTrans = bind.GetComponent<RectTransform>("moduleStationInfo_trans");
		m_rightAnim = bind.GetComponent<Animation>("right_anim");
	}

	public override void Created()
	{
		m_moduleProductDetail = AddModule<ModuleProductAccessoryDetail, GameObject>(this, m_moduleProductAccessoryDetailTrans.gameObject);
		m_moduleProductList = AddModule<ModuleProductAccessoryList, GameObject>(this, m_moduleProductAccessoryListTrans.gameObject);
		m_moduleProductQueue = AddModule<ModuleProductQueue, GameObject>(this, m_moduleProductQueueTrans.gameObject);
		m_moduleStationInfo = AddModule<ModuleStationInfo, GameObject>(this, m_moduleStationInfoTrans.gameObject);
		m_timer = AddComponent<TimerComponent>();
		m_moduleStationInfo.OnRefreshPreviewPetGuidFunc = OnEvent_RefreshPreviewPetGuid;
		m_moduleProductQueue.SetQueueEmptyCallback(OnEvent_ProductQueueEmpty);
	}

	private void OnHomeHubSync(EHomeStoreEvent id, VarList args)
	{
		RefreshUI();
	}

	public override void OnPreOpen()
	{
		RegisterEvents();
		RefreshData();
		HandleJump(options);
		RefreshUI();
	}

	public override void OnShow()
	{
		base.OnShow();
		NewOrResetTimer("Key_ShowSelectAreaTimer", (float _) =>
		{
			if (m_moduleProductList.navigationBinding != null && UIPageAreaStateMachine.instance.IsCurrentArea(name, "AreaProductList"))
			{
				m_moduleProductList.navigationBinding.ResetCurrentArea();
			}
		}, 0.01f);
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(8))
		{
			return false;
		}
		return true;
	}

	private void HandleJump(UIOptions options)
	{
		if (!(options is LuaUIOptions { table: not null } luaUIOptions))
		{
			return;
		}
		LuaTable luaTable = luaUIOptions.table.Get<LuaTable>("jumpParams");
		if (luaTable != null && luaTable.Length >= 1)
		{
			TDAccessoryProduct data = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData(luaTable.Get<int>(1));
			if (data != null)
			{
				m_jumpDungeonOptionId = data.dungeonOptionId;
				m_JumpDifficulty = data.difficulty;
			}
			luaTable.Dispose();
		}
	}

	private void RegisterEvents()
	{
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeHubSync);
	}

	private void UnRegisterEvents()
	{
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeHubSync);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		UnRegisterEvents();
	}

	private void RefreshData()
	{
		if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("buildingId"))
			{
				m_buildingId = luaUIOptions.table.Get<int>("buildingId");
			}
			if (luaUIOptions.table.ContainsKey("buildingGuid"))
			{
				m_buildingGuid = luaUIOptions.table.Get<int>("buildingGuid");
			}
		}
	}

	private void RefreshUI()
	{
		m_moduleStationInfo.SetAttributionProduct(isProduct: true);
		m_moduleStationInfo.InitBuilding((uint)m_buildingGuid, previewPet: true);
		m_moduleProductQueue.InitModule((uint)m_buildingGuid);
		m_moduleProductDetail.SetModuleData(m_buildingGuid, m_buildingId);
		m_moduleProductList.InitModule(OnSelectDungeonOption, m_jumpDungeonOptionId, m_JumpDifficulty);
		m_previewAlphaTimerCounter = 0;
		NewOrResetTimer("Key_PreviewAlphaTimer", OnPreviewAlphaTimer, 0.1f, -1);
	}

	private void OnEvent_RefreshPreviewPetGuid(ulong previewPetGuid)
	{
		m_moduleProductDetail.RefreshPreviewPetGuid(m_buildingGuid, previewPetGuid);
	}

	private ulong GetPreviewPetGuid()
	{
		return m_moduleStationInfo.IsPreviewPet();
	}

	private void OnPreviewAlphaTimer(float deltaTime)
	{
		m_previewAlphaTimerCounter += 2;
		float num = (float)(m_previewAlphaTimerCounter % 60) / 30f;
		if (num > 1f)
		{
			num = 2f - num;
		}
		if (GetPreviewPetGuid() != 0L)
		{
			Color previewTxtColor = new Color(PreviewTxtColor.r, PreviewTxtColor.g, PreviewTxtColor.b, num);
			m_moduleStationInfo.SetPreviewPetIconColor(new Color(1f, 1f, 1f, num));
			m_moduleProductDetail.SetPreviewTxtColor(previewTxtColor);
		}
		else
		{
			m_moduleStationInfo.SetPreviewPetIconColor(Color.white);
			m_moduleProductDetail.SetPreviewTxtColor(Color.white);
		}
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnSelectDungeonOption(int dungeonOptionId, int difficulty)
	{
		if (bind == null || m_timer == null)
		{
			return;
		}
		m_rightAnim.Stop();
		m_rightAnim.Play("anim_ProductAccessoryNew_Selection");
		m_timer.RemoveTimer("Timer_ProductAccessoryNew_Selection");
		m_timer.AddTimerOnce("Timer_ProductAccessoryNew_Selection", (float delta) =>
		{
			if (bind != null)
			{
				m_moduleProductDetail.SetDungeonOption(dungeonOptionId, difficulty);
			}
		}, 0.08f);
	}

	private void OnEvent_ProductQueueEmpty()
	{
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "AreaProductQueue"))
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaProductList", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: true, popTargetArea: false);
		}
	}
}
