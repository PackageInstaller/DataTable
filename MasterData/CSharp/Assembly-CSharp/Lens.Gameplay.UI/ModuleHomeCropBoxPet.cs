using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHomeCropBoxPet : UIModule
{
	protected const string TOGGLE_EMPTY = "toggle_empty";

	protected const string SAIETY_CUR_SCORE = "saietyCurScore";

	protected const string SAIETY_MAX_SCORE = "saietyMaxScore";

	protected const string ONCLICK_ADD_PET = "onclick_addPet";

	protected const string ON_CLICK_CHANGE = "onClickChange";

	protected LToggleBinderWrapBool m_toggleEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_saietyCurScore;

	protected LTextMeshProUGUIBinderWrap<string> m_saietyMaxScore;

	protected LButtonBinderWrap<UnityAction> m_onclickAddPet;

	protected LButtonBinderWrap<UnityAction> m_onClickChange;

	protected const string LIST_CROP_FRAME_TEXTURE = "list_cropFrameTexture";

	protected const string MODULE_PET_PIXEL_ICON = "modulePetPixelIcon";

	protected LList m_listCropFrameTexture;

	protected RectTransform m_modulePetPixelIcon;

	private static readonly Dictionary<EHomeLaborType, int[]> Labor2FrameTexture = new Dictionary<EHomeLaborType, int[]>
	{
		{
			EHomeLaborType.PLANT,
			new int[2] { 0, 19 }
		},
		{
			EHomeLaborType.WATER,
			new int[2] { 20, 21 }
		},
		{
			EHomeLaborType.HARVEST,
			new int[2] { 22, 23 }
		}
	};

	private const int PetSize = 4;

	private ModulePixelIcon m_modulePetPixelIconNode;

	private TableComponent<ModuleFrameTextureCSharp> m_moduleFrameTextureTable;

	private int m_buildingGuid;

	private HomeBuildData m_buildingData;

	private HomeBuildAutoData m_autoData;

	private EHomeLaborType m_labor;

	private EHomeLaborId m_laborType;

	private ulong m_petGuid;

	private int m_frameIndex;

	private bool m_isEmpty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listCropFrameTexture = bind.GetComponent<LList>("list_cropFrameTexture");
		m_modulePetPixelIcon = bind.GetComponent<RectTransform>("modulePetPixelIcon");
		m_toggleEmpty = new LToggleBinderWrapBool("toggle_empty", bind);
		m_saietyCurScore = new LTextMeshProUGUIBinderWrap<string>("saietyCurScore", bind);
		m_saietyMaxScore = new LTextMeshProUGUIBinderWrap<string>("saietyMaxScore", bind);
		m_onclickAddPet = new LButtonBinderWrap<UnityAction>("onclick_addPet", bind);
		m_onClickChange = new LButtonBinderWrap<UnityAction>("onClickChange", bind);
	}

	public override void Created()
	{
		m_modulePetPixelIconNode = AddModule<ModulePixelIcon, GameObject>(this, m_modulePetPixelIcon.gameObject);
		m_moduleFrameTextureTable = AddComponent<TableComponent<ModuleFrameTextureCSharp>>();
		m_listCropFrameTexture.onAddHandler = OnSetFrameTexture;
		m_onclickAddPet.Add = OnClick_AddPet;
		m_onClickChange.Add = OnClick_Change;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSatiety, OnEvent_RefreshSatiety);
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeSatietyRefresh, OnEvent_HomeStoreSync);
	}

	public override void OnClose()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSatiety, OnEvent_RefreshSatiety);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeSatietyRefresh, OnEvent_HomeStoreSync);
		m_onclickAddPet.Remove = OnClick_AddPet;
		m_onClickChange.Remove = OnClick_Change;
		m_moduleFrameTextureTable.Clear();
		base.OnClose();
	}

	private void OnClick_AddPet()
	{
		JumpPageStation();
	}

	private void OnClick_Change()
	{
		JumpPageStation();
	}

	private void OnEvent_HomeBuildSync(EHomeStoreEvent homeStoreEvent, VarList varList)
	{
		RefreshView();
	}

	private void OnEvent_HomeStoreSync(EHomeStoreEvent homeStoreEvent, VarList varList = null)
	{
		RefreshView();
	}

	private void OnEvent_RefreshSatiety(EPetStoreEvent id, VarList args)
	{
		RefreshView();
	}

	private void OnSetFrameTexture(GameObject obj, int index, bool flag)
	{
		if (m_labor > (EHomeLaborType)0 && Labor2FrameTexture.TryGetValue(m_labor, out var value))
		{
			int frameId = ((m_frameIndex < value.Length) ? value[m_frameIndex] : 0);
			m_moduleFrameTextureTable.Spawn(obj, index).SetFrameId(frameId);
		}
	}

	private void RefreshView()
	{
		if (m_buildingGuid > 0)
		{
			m_petGuid = m_autoData.GetPetGuid((HomeLaborType)m_labor);
			PetData petItem = AzurWorld.petMgr.GetPetItem(m_petGuid);
			if (petItem != null)
			{
				m_modulePetPixelIconNode.SetGuid(m_petGuid, autoPlay: true);
				uint satietyVal = petItem.GetSatietyVal();
				int maxSatietyVal = petItem.GetMaxSatietyVal();
				m_saietyCurScore.Value = satietyVal.ToString();
				m_saietyMaxScore.Value = $"/{maxSatietyVal}";
				m_toggleEmpty.Value = false;
				m_frameIndex = 1;
			}
			else
			{
				m_toggleEmpty.Value = true;
				m_frameIndex = 0;
			}
			m_listCropFrameTexture.ReloadData(isReload: true);
			bool flag = petItem == null;
			if (flag != m_isEmpty)
			{
				m_isEmpty = flag;
				RefreshNavigation();
			}
		}
	}

	private void JumpPageStation()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < 4; i++)
		{
			int num = i + 1;
			luaTable.Set(num, num);
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("capacityId", (int)m_labor);
		luaOptions.table.Set("selectGuid", m_petGuid);
		luaOptions.table.Set("buildGuid", m_buildingGuid);
		luaOptions.table.Set("needLaborType", (int)m_laborType);
		luaOptions.table.Set("petSize", luaTable);
		luaOptions.table.Set<string, Action<ulong, bool, uint, ulong>>("callback", ChoosePet);
		luaOptions.table.Set("stationType", 3);
		UIManager.Open("pageStation", luaOptions);
	}

	private void ChoosePet(ulong petGuid, bool isOutHomeHub, uint capacityId, ulong replacePetGuid)
	{
		replacePetGuid = ((replacePetGuid != 0) ? replacePetGuid : 0);
		m_autoData.Req_ChoosePet(petGuid, capacityId, null, isOutHomeHub, replacePetGuid);
	}

	public void SetHomeCropPet(int buildingGuid, EHomeLaborType labor, EHomeLaborId laborType)
	{
		m_labor = labor;
		m_laborType = laborType;
		m_buildingGuid = buildingGuid;
		m_buildingData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid);
		m_autoData = m_buildingData.auto;
		RefreshView();
	}

	private void RefreshNavigation()
	{
		if (GetParentPage() is PageHomeCropPet pageHomeCropPet)
		{
			pageHomeCropPet.navigationBinding.ResetCurrentArea();
		}
	}
}
