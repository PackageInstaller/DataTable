using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Common;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellHomeCenterCropItem : UIModule
{
	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_WORK = "active_work";

	private const string IMG_PRODUCT_ICON = "img_productIcon";

	private const string TXT_INDEX = "txt_index";

	private const string IMG_BUILDING = "img_building";

	private const string RL_PET = "rl_pet";

	private const string TEXT_WORK_STATUS = "text_workStatus";

	private const string ON_CLICK_BUILDING_ICON = "onClick_buildingIcon";

	private const string TXT_BUILDING_NAME = "txt_buildingName";

	private const string STATUS_ICON_SHOW = "statusIconShow";

	private const string STATUS_ICON = "statusIcon";

	private const string BUILD_FRAME_TEXTURE = "buildFrameTexture";

	private const string TOGGLE_FULL_STATUS = "toggleFullStatus";

	private GameObjectBinderWrapBool m_activeSelect;

	private LToggleBinderWrapBool m_activeWork;

	private LImageBinderWrap<string> m_imgProductIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	private LImageBinderWrap<string> m_imgBuilding;

	private LListBinderModuleWrap<CellHomeCenterCropPetSlotItem> m_rlPet;

	private LTextMeshProUGUIBinderWrap<string> m_textWorkStatus;

	private LButtonBinderWrap<UnityAction> m_onClickBuildingIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuildingName;

	private GameObjectBinderWrapBool m_statusIconShow;

	private LImageBinderWrap<string> m_statusIcon;

	private UIBindingBinderWrap<ModuleFrameTexture> m_buildFrameTexture;

	private LToggleBinderWrapBool m_toggleFullStatus;

	private CellHomeCenterCropItemData m_UIData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeWork = new LToggleBinderWrapBool("active_work", bind);
		m_imgProductIcon = new LImageBinderWrap<string>("img_productIcon", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_imgBuilding = new LImageBinderWrap<string>("img_building", bind);
		m_rlPet = new LListBinderModuleWrap<CellHomeCenterCropPetSlotItem>("rl_pet", bind, this);
		m_textWorkStatus = new LTextMeshProUGUIBinderWrap<string>("text_workStatus", bind);
		m_onClickBuildingIcon = new LButtonBinderWrap<UnityAction>("onClick_buildingIcon", bind);
		m_txtBuildingName = new LTextMeshProUGUIBinderWrap<string>("txt_buildingName", bind);
		m_statusIconShow = new GameObjectBinderWrapBool("statusIconShow", bind);
		m_statusIcon = new LImageBinderWrap<string>("statusIcon", bind);
		m_buildFrameTexture = new UIBindingBinderWrap<ModuleFrameTexture>("buildFrameTexture", bind, this);
		m_toggleFullStatus = new LToggleBinderWrapBool("toggleFullStatus", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rlPet.Dispose();
		m_buildFrameTexture.Dispose();
	}

	public override void Created()
	{
		m_rlPet.SetOnAddAction(OnPetAdd);
		m_onClickBuildingIcon.Add = OnClickBuilding;
	}

	private void OnClickBuilding()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("buildingGuid", m_UIData.Guid);
		luaOptions.Set("buildType", 16);
		UIManager.Open("pageHomeCropPet", luaOptions);
	}

	private void OnPetAdd(GameObject arg0, int idx, bool arg2, CellHomeCenterCropPetSlotItem cell)
	{
		cell.RefreshView(m_UIData.Guid, idx);
	}

	public override void OnClose()
	{
	}

	public void RefreshView(int guid, int index)
	{
		m_UIData.Guid = (uint)guid;
		m_UIData.Index = index;
		m_txtIndex.Value = StringTool.Format("NO.{0}", m_UIData.Index + 1);
		HomeBuildData buildData = HomeUtil.GetBuildData(m_UIData.Guid);
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
		m_txtBuildingName.Value = data.name.value;
		m_buildFrameTexture.Value.SetFrameId(data.frameTexture);
		m_imgBuilding.Value = "";
		m_rlPet.Count = 3;
		List<CommonItem> rewards = buildData.auto.rewards;
		if (rewards.Count > 0)
		{
			m_activeWork.Value = true;
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)rewards.get_Item(0).itemId);
			m_imgProductIcon.Value = data2.icon[0];
		}
		else
		{
			m_activeWork.Value = false;
		}
		List<ulong> list = new List<ulong>
		{
			buildData.auto.plantPetGuid,
			buildData.auto.waterPetGuid,
			buildData.auto.harvestPetGuid
		};
		bool flag = false;
		foreach (ulong item in list)
		{
			if (StoreManager.GetStore<PetStore>().petDic.TryGetValue(item, out var value))
			{
				flag = value.GetWorkBuildingGuid() != 0 && value.GetAutoWorkState() == 1;
				if (flag)
				{
					break;
				}
			}
		}
		string value2 = TDWordsTable.GetValue(flag ? "notice_cellHomeCenterCollection_01" : "ui_cellFastProductQueue_02");
		HomeConst.HomeCenterProductionBuildingStatus key = (flag ? HomeConst.HomeCenterProductionBuildingStatus.Working : HomeConst.HomeCenterProductionBuildingStatus.Free);
		Dictionary<HomeConst.HomeCenterProductionBuildingStatus, string> homeCenterProductionBuildingStatusColor = HomeConst.HomeCenterProductionBuildingStatusColor;
		m_textWorkStatus.Value = GameUtil.FillColor(value2, homeCenterProductionBuildingStatusColor.get_Item(key));
		Dictionary<HomeConst.HomeCenterProductionBuildingStatus, string> homeCenterProductionBuildingStatusIcon = HomeConst.HomeCenterProductionBuildingStatusIcon;
		m_statusIconShow.Value = !string.IsNullOrEmpty(homeCenterProductionBuildingStatusIcon.get_Item(key));
		m_statusIcon.Value = homeCenterProductionBuildingStatusIcon.get_Item(key);
		if (!flag)
		{
			m_buildFrameTexture.Value.SetFrameId(0);
			m_imgBuilding.Value = data.buildingPixelIcon[0];
		}
	}
}
