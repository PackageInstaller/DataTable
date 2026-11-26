using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeBagBuildInfo : UIModule
{
	protected const string TXT_NUM = "txt_num";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_TYPE = "txt_type";

	protected const string TXT_DESC = "txt_desc";

	protected const string ACTIVE_PET_TAG = "active_petTag";

	protected const string IMG_LABOR_TYPE = "img_laborType";

	protected const string TXT_PET_SIZE = "txt_petSize";

	protected const string ON_CLICK_BUILD = "onClickBuild";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_activePetTag;

	protected LImageBinderWrap<string> m_imgLaborType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetSize;

	protected LButtonBinderWrap<UnityAction> m_onClickBuild;

	protected const string BUILD_TAG = "buildTag";

	protected RectTransform m_buildTag;

	private int m_buildId;

	private int m_buildLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_buildTag = bind.GetComponent<RectTransform>("buildTag");
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtType = new LTextMeshProUGUIBinderWrap<string>("txt_type", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activePetTag = new GameObjectBinderWrapBool("active_petTag", bind);
		m_imgLaborType = new LImageBinderWrap<string>("img_laborType", bind);
		m_txtPetSize = new LTextMeshProUGUIBinderWrap<string>("txt_petSize", bind);
		m_onClickBuild = new LButtonBinderWrap<UnityAction>("onClickBuild", bind);
	}

	public override void Created()
	{
		m_onClickBuild.Add = OnClickBuild;
	}

	public void SetBuildId(int buildId, int buildLevel, bool isIn, bool forceAni)
	{
		m_buildId = buildId;
		m_buildLevel = buildLevel;
		HomeBagBuildData homeBagBuildData = HomeStore.GetStore().GetHomeBagBuildData(buildId);
		m_txtNum.Value = (homeBagBuildData.IsValid ? (homeBagBuildData.TotalNum - homeBagBuildData.UsedNum).ToString() : "0");
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildId);
		TDHomeBuildingProduction data2 = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildId);
		if (data2.id != 0 && data2.petHomeAttribute != 0)
		{
			m_activePetTag.Value = true;
			string text = string.Empty;
			List<int> petSize = data2.petSize;
			for (int i = 0; i < petSize.Count; i++)
			{
				text += TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>.GetData(petSize.get_Item(i)).sizeName.value;
				if (i < petSize.Count - 1)
				{
					text += "/";
				}
			}
			m_txtPetSize.Value = text;
			TDHomeLaborCapacity data3 = TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetData(data2.petHomeAttribute);
			m_imgLaborType.Value = ((data3.icon.Length != 0) ? data3.icon[0] : string.Empty);
		}
		else
		{
			m_activePetTag.Value = false;
		}
		TDHomeBuildingType data4 = TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetData(TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(data.groupId).type);
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(13, buildId);
		m_txtType.Value = data4.typeName.value;
		m_imgIcon.Value = itemConfig.icon;
		m_txtName.Value = itemConfig.name;
		m_txtDesc.Value = itemConfig.desc;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_buildTag);
	}

	private void OnClickBuild()
	{
		AzurWorld.HomeMgr.BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		if (data.id == 0 || data.blockType != 0 || !HomeUtil.GetIsBlockUnlock((int)blockId))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_homeProduction_13"));
		}
		else if (m_buildId > 0 && AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1502))
		{
			UIManager.Close(PageHomeBag.PageName, null, () =>
			{
				UIManager.Open("pageHomePlayerEditNew", new PageHomePlayerEditNew.PageHomePlayerEditOptions
				{
					BuildingId = m_buildId,
					BuildLevel = m_buildLevel
				});
			});
		}
	}
}
