using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHomeCrop : UIModule
{
	private ModuleHomeBeltPlatform m_moduleHomeBeltPlatform;

	private int m_chooseSeedItemId;

	private int m_chooseViewIndex;

	private RectTransform m_seedsTipsTrans;

	private RectTransform m_seedsTipsControlTrans;

	private LTextMeshProUGUI m_seedNameText;

	private LTextMeshProUGUI m_seedLimitText;

	private LTextMeshProUGUI m_seedTimeText;

	private LTextMeshProUGUI m_seedRewardText;

	private LTextMeshProUGUI m_seedWaterText;

	private LTextMeshProUGUI m_seedStoreText;

	private LTextMeshProUGUI m_seedRankUpText;

	private LTextMeshProUGUI m_seedReturnText;

	private LTextMeshProUGUI m_seedRankUpCondText;

	private RectTransform m_panelTips;

	private RectTransform m_transSelf;

	public override void Created()
	{
		InitBindComponents();
	}

	public void Show()
	{
	}

	public override void OnOpen()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (!(data == null) && data.type == 3)
		{
			InitPage(m_moduleHomeBeltPlatform);
		}
	}

	public void InitPage(ModuleHomeBeltPlatform moduleHomeBeltPlatform)
	{
		if (moduleHomeBeltPlatform != null)
		{
			m_moduleHomeBeltPlatform = moduleHomeBeltPlatform;
			m_moduleHomeBeltPlatform.SetBelt(HomeShortcutBarType.HsbtCrop, isCanSelect: true, isGamepadCanSelect: true, new ModuleHomeBeltPlatformSetBeltParams
			{
				OnClickCell = OnHomeBeltPlatformClickCellOfCropType,
				OnChangeEmpty = OnHomeBeltPlatformChangeEmpty,
				OnPressCell = OnHomeBeltPlatformPressCell,
				OnEnterCell = OnHomeBeltPlatformEnterCell,
				OnExitCell = OnHomeBeltPlatformExitCell,
				SelectedIndex = m_chooseViewIndex
			});
		}
	}

	public void HideTip()
	{
		m_seedsTipsTrans.ActiveTrans(isActive: false);
	}

	public void RefreshTips(int viewIndex, int seedItemId)
	{
		if (seedItemId == 0)
		{
			m_seedsTipsTrans.ActiveTrans(isActive: false);
			return;
		}
		m_seedsTipsTrans.ActiveTrans(isActive: true);
		Transform transform = m_moduleHomeBeltPlatform.GetRaycastGo(viewIndex).transform;
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(seedItemId);
		if (data.id == 0)
		{
			MJLog.LogError("itemId:{0},没有common_item配置", seedItemId);
			return;
		}
		m_seedNameText.text = data.name.value;
		int subId = data.subId;
		TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(subId);
		if (data2.id == 0)
		{
			MJLog.LogError("itemId:{0}, homeSeedId:{1},没有home_seeds配置", seedItemId, subId);
			return;
		}
		string cropUnlockCondition = data2.cropUnlockCondition;
		bool flag = WorldAdapter.CheckConditionIsComplete(cropUnlockCondition, isGroup: true);
		m_seedLimitText.GetComponent<RectTransform>().ActiveTrans(!flag);
		m_seedLimitText.text = (string.IsNullOrEmpty(cropUnlockCondition) ? "" : WorldAdapter.GetConditionTipDesc(cropUnlockCondition, isGroup: true));
		HomeStoreModule_HomeBuff homeBuffModule = HomeStore.GetStore().HomeBuffModule;
		Dictionary<int, int> cropCondition = homeBuffModule.GetCropCondition(subId);
		HomeCropGrowParamResult cropGrowParamTable = homeBuffModule.GetCropGrowParamTable(subId, cropCondition);
		int growTime = cropGrowParamTable.growTime;
		int preHarTime = cropGrowParamTable.preHarTime;
		int num = growTime + preHarTime;
		m_seedTimeText.text = TimeUtility.SecondToString(num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		int num2 = data2.homeDropId.SafeGetDataSlient(0, 0);
		TDHomeDrop data3 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(num2);
		if (data3.id == 0)
		{
			MJLog.LogError("homeSeedsId:{0}, homeDropId:{1}, 没有home_drop配置", subId, num2);
			return;
		}
		int t = data3.itemId.SafeGetDataSlient(0, 0);
		int itemType = data3.itemType;
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", itemType, t);
		int minValue = data3.minValue;
		m_seedRewardText.text = minValue.ToString();
		int num3 = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", itemType, t);
		string arg = luaTable.Get<string, string>("name");
		m_seedStoreText.text = TDWordsTable.Get("home_farm_cropstorage", arg) + $"<color=#96F9FF>{num3}</color>";
		m_seedWaterText.text = TDWordsTable.Get("ui_moduleHomeCrop") + $"<color=#96F9FF>{data2.needWater}</color>";
		RefreshSeedRankText(data2);
		RefreshSeedReturnText(data2);
		m_panelTips.position = new Vector3(transform.position.x, m_panelTips.position.y, m_panelTips.position.z);
	}

	private void RefreshSeedRankText(TDHomeSeeds tdHomeSeeds)
	{
		string upgradeCondition = tdHomeSeeds.upgradeCondition;
		List<List<int>> list = (string.IsNullOrEmpty(upgradeCondition) ? new List<List<int>>() : AzurWorld.ConditionMgr.ParseConditionStrGroup(upgradeCondition));
		bool flag = AzurWorld.ConditionMgr.CheckCond(list);
		m_seedRankUpText.transform.ActiveTrans(flag);
		m_seedRankUpCondText.transform.ActiveTrans(!flag);
		if (flag)
		{
			float cropUpgradeProbabilityOnHarvest = tdHomeSeeds.GetCropUpgradeProbabilityOnHarvest();
			if (cropUpgradeProbabilityOnHarvest > 0f)
			{
				m_seedRankUpText.text = TDWordsTable.Get("home_seed_text_rankup") + $"<color=#96f9ff>{cropUpgradeProbabilityOnHarvest:P2}</color>";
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
			m_seedReturnText.text = TDWordsTable.Get("home_seed_text_return") + $"<color=#96f9ff>{returnSeedProbabilityOnHarvest:P2}</color>";
		}
	}

	private void OnHomeBeltPlatformClickCellOfCropType(int id, int viewIndex)
	{
		m_chooseSeedItemId = id;
		m_chooseViewIndex = viewIndex;
		LuaShitManager.L_HomeManager.Set("selectedCropItemId", m_chooseSeedItemId);
		AzurWorld.HomeMgr.InteractModule.selectSeedItemId = (uint)m_chooseSeedItemId;
	}

	private void OnHomeBeltPlatformChangeEmpty()
	{
		LuaShitManager.L_HomeManager.Set("selectedCropItemId", 0);
		m_chooseViewIndex = 0;
	}

	private void OnHomeBeltPlatformPressCell(int id, int viewIndex)
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_chooseSeedItemId = id;
			m_chooseViewIndex = viewIndex;
			RefreshTips(m_chooseViewIndex, m_chooseSeedItemId);
		}
	}

	private void OnHomeBeltPlatformEnterCell(int id, int viewIndex)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			RefreshTips(viewIndex, id);
		}
	}

	private void OnHomeBeltPlatformExitCell(int id, int viewIndex)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			HideTip();
		}
	}

	private void InitBindComponents()
	{
		m_seedsTipsTrans = bind.GetComponent<RectTransform>("seedsTipsTrans");
		m_seedsTipsControlTrans = bind.GetComponent<RectTransform>("seedsTipsControlTrans");
		m_seedNameText = bind.GetComponent<LTextMeshProUGUI>("seedNameText");
		m_seedLimitText = bind.GetComponent<LTextMeshProUGUI>("seedLimitText");
		m_seedTimeText = bind.GetComponent<LTextMeshProUGUI>("seedTimeText");
		m_seedRewardText = bind.GetComponent<LTextMeshProUGUI>("seedRewardText");
		m_seedWaterText = bind.GetComponent<LTextMeshProUGUI>("seedWaterText");
		m_seedStoreText = bind.GetComponent<LTextMeshProUGUI>("seedStoreText");
		m_seedRankUpText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpText");
		m_seedReturnText = bind.GetComponent<LTextMeshProUGUI>("seedReturnText");
		m_seedRankUpCondText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpCondText");
		m_panelTips = bind.GetComponent<RectTransform>("panelTips");
		m_transSelf = bind.GetComponent<RectTransform>("transSelf");
		m_seedsTipsTrans.ActiveTrans(isActive: false);
		m_seedsTipsControlTrans.ActiveTrans(isActive: true);
		m_seedNameText.text = "";
		m_seedLimitText.text = "";
		m_seedLimitText.GetComponent<RectTransform>().ActiveTrans(isActive: false);
		m_seedTimeText.text = "";
		m_seedRewardText.text = "";
		m_seedWaterText.text = "";
		m_seedStoreText.text = "";
	}
}
