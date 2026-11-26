using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeBagCropInfo : UIModule
{
	protected const string TXT_NUM = "txt_num";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_COLOR = "img_color";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_REWARD = "txt_reward";

	protected const string TXT_WATER = "txt_water";

	protected const string TXT_REWARD_HAVE = "txt_rewardHave";

	protected const string ON_CLICK_PLANT = "onClickPlant";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string ACTIVE_START_BTN = "active_startBtn";

	protected const string ACTIVE_EMPTY_BTN = "active_emptyBtn";

	protected const string ON_CLICK_EMPTY_BTN = "onClickEmptyBtn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgColor;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWater;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardHave;

	protected LButtonBinderWrap<UnityAction> m_onClickPlant;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected GameObjectBinderWrapBool m_activeStartBtn;

	protected GameObjectBinderWrapBool m_activeEmptyBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickEmptyBtn;

	protected const string CROP_TAG = "cropTag";

	protected const string LIST_STAR = "list_star";

	protected RectTransform m_cropTag;

	protected LList m_listStar;

	protected LTextMeshProUGUI m_seedRankUpText;

	protected LTextMeshProUGUI m_seedReturnText;

	protected LTextMeshProUGUI m_seedRankUpCondText;

	private int m_seedItemId;

	private int m_seedId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cropTag = bind.GetComponent<RectTransform>("cropTag");
		m_listStar = bind.GetComponent<LList>("list_star");
		m_seedRankUpText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpText");
		m_seedReturnText = bind.GetComponent<LTextMeshProUGUI>("seedReturnText");
		m_seedRankUpCondText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpCondText");
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgColor = new LImageBinderWrap<string>("img_color", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtReward = new LTextMeshProUGUIBinderWrap<string>("txt_reward", bind);
		m_txtWater = new LTextMeshProUGUIBinderWrap<string>("txt_water", bind);
		m_txtRewardHave = new LTextMeshProUGUIBinderWrap<string>("txt_rewardHave", bind);
		m_onClickPlant = new LButtonBinderWrap<UnityAction>("onClickPlant", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_activeStartBtn = new GameObjectBinderWrapBool("active_startBtn", bind);
		m_activeEmptyBtn = new GameObjectBinderWrapBool("active_emptyBtn", bind);
		m_onClickEmptyBtn = new LButtonBinderWrap<UnityAction>("onClickEmptyBtn", bind);
	}

	public override void Created()
	{
		m_onClickPlant.Add = OnClickPlant;
		m_onClickEmptyBtn.Add = OnClickEmptyBtn;
	}

	public void SetSeedId(int seedItemId, bool isIn, bool forceAni)
	{
		m_seedItemId = seedItemId;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, seedItemId);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(seedItemId);
		int num = (m_seedId = data.subId);
		TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(num);
		if (data2.id == 0)
		{
			return;
		}
		List<int> homeItemSize = data2.homeItemSize;
		if (homeItemSize == null || homeItemSize.Count != 2)
		{
			return;
		}
		bool flag = homeItemSize.get_Item(0) == 2 && homeItemSize.get_Item(1) == 2;
		m_activeStartBtn.Value = flag;
		m_activeEmptyBtn.Value = !flag;
		m_txtNum.Value = AzurWorld.BagMgr.getItemNum(seedItemId).ToString();
		m_txtName.Value = itemConfig.name;
		m_imgIcon.Value = itemConfig.icon;
		m_imgColor.Value = $"UI/Atlas/HomeBag/tex_homewarehouse_bg_seedquality{itemConfig.quality}.png";
		m_imgIconFilter.Value = ((data.filterIcon != null && data.filterIcon.Length != 0) ? data.filterIcon[0] : string.Empty);
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(3, seedItemId);
		m_listStar.totalCount = itemShowStarNum;
		m_listStar.ReloadData();
		HomeStoreModule_HomeBuff homeBuffModule = HomeStore.GetStore().HomeBuffModule;
		Dictionary<int, int> cropCondition = homeBuffModule.GetCropCondition(num);
		HomeCropGrowParamResult cropGrowParamTable = homeBuffModule.GetCropGrowParamTable(num, cropCondition);
		int num2 = cropGrowParamTable.growTime + cropGrowParamTable.preHarTime;
		m_txtTime.Value = TimeUtility.SecondToString(num2, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_txtReward.Value = data2.numShow.value;
		m_txtWater.Value = TDWordsTable.Get("ui_moduleHomeBagCropInfo_03", data2.needWater.ToString());
		RefreshSeedRankText(data2);
		RefreshSeedReturnText(data2);
		List<int> homeDropId = data2.homeDropId;
		if (homeDropId != null && homeDropId.Count != 0)
		{
			TDHomeDrop data3 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(homeDropId.get_Item(0));
			if (data3.id != 0)
			{
				int num3 = data3.itemId.get_Item(0);
				int itemType = data3.itemType;
				ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(itemType, num3);
				long num4 = AzurWorld.BagMgr.getItemNum(num3);
				m_txtRewardHave.Value = TDWordsTable.Get("ui_moduleHomeBagCropInfo_02", itemConfig2.name, num4.ToString());
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_cropTag);
			}
		}
	}

	private void RefreshSeedRankText(TDHomeSeeds tdHomeSeeds)
	{
		bool flag = tdHomeSeeds.nextLevelSeedId == 0;
		string upgradeCondition = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(tdHomeSeeds.nextLevelSeedId).upgradeCondition;
		List<List<int>> list = (string.IsNullOrEmpty(upgradeCondition) ? new List<List<int>>() : AzurWorld.ConditionMgr.ParseConditionStrGroup(upgradeCondition));
		bool flag2 = AzurWorld.ConditionMgr.CheckCond(list);
		m_seedRankUpText.transform.ActiveTrans(!flag & flag2);
		m_seedRankUpCondText.transform.ActiveTrans(!flag && !flag2);
		if (flag2)
		{
			float cropUpgradeProbabilityOnHarvest = tdHomeSeeds.GetCropUpgradeProbabilityOnHarvest();
			if (cropUpgradeProbabilityOnHarvest > 0f)
			{
				m_seedRankUpText.text = TDWordsTable.Get("home_seed_text_rankup") + " " + $"<size=24><color=#111A22>{cropUpgradeProbabilityOnHarvest:P2}</color></size>";
			}
			else
			{
				m_seedRankUpText.transform.ActiveTrans(isActive: false);
			}
			return;
		}
		list.TryGet(0, out var result);
		if (result == null)
		{
			result = new List<int>();
		}
		m_seedRankUpCondText.text = TDWordsTable.Get("home_seed_text_rankup_condition", result.SafeGetDataSlient(1, 0));
	}

	private void RefreshSeedReturnText(TDHomeSeeds tdHomeSeeds)
	{
		float returnSeedProbabilityOnHarvest = tdHomeSeeds.GetReturnSeedProbabilityOnHarvest();
		m_seedReturnText.transform.ActiveTrans(returnSeedProbabilityOnHarvest > 0f);
		if (returnSeedProbabilityOnHarvest > 0f)
		{
			m_seedReturnText.text = TDWordsTable.Get("home_seed_text_return") + " " + $"<size=24><color=#111A22>{returnSeedProbabilityOnHarvest:P2}</color></size>";
		}
	}

	private void OnClickEmptyBtn()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_canNot_plant_from_homeBag"));
	}

	private void OnClickPlant()
	{
		uint currentInteractBuildGuid = AzurWorld.HomeMgr.GetCurrentInteractBuildGuid();
		HomeBuildData buildData = HomeUtil.GetBuildData(currentInteractBuildGuid);
		BaseHomeBuild buildingEntity = AzurWorld.HomeMgr.GetHomeBuild(currentInteractBuildGuid);
		if (buildData == null || buildingEntity == null)
		{
			return;
		}
		int type = buildData.GetGroupConfig().type;
		if (type != 15 && type != 19)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_moduleHomeBagCropInfo_04"));
			return;
		}
		if (buildData.crop.seedId != 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_moduleHomeBagCropInfo_04"));
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_seedItemId).subId);
		if (data.id == 0)
		{
			return;
		}
		string cropUnlockCondition = data.cropUnlockCondition;
		if (!WorldAdapter.CheckConditionIsComplete(cropUnlockCondition, isGroup: true))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(WorldAdapter.GetConditionTipDesc(cropUnlockCondition, isGroup: true));
			return;
		}
		List<int> fieldType = data.fieldType;
		int id = TDHomeFieldtypeTable.GetDataByBuildId((int)buildData.buildId).id;
		if (!fieldType.Contains(id))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_crop_1"));
			return;
		}
		UIManager.Close(PageHomeBag.PageName, null, () =>
		{
			if (buildingEntity is HomeCropBuild homeCropBuild)
			{
				homeCropBuild.InvokePlant((uint)m_seedItemId);
			}
		});
	}
}
