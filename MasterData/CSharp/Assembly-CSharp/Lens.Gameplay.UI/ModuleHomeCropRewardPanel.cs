using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleHomeCropRewardPanel : UIModule
{
	public enum ERewardTab
	{
		CanReward = 1,
		Empty,
		Lock
	}

	protected const string GROUP_REWARD = "group_reward";

	protected const string LIST_REWARD = "list_reward";

	protected const string TXT_REWARD_NUM = "txt_rewardNum";

	protected const string ACTIVE_REWARD_LIST = "active_rewardList";

	protected const string ACTIVE_HARVEST_BAG_BG = "active_harvestBagBg";

	protected const string ON_VALUE_CHANGED_AUTO_RECEIVED = "onValueChanged_autoReceived";

	protected const string TXT_HOME_EXP = "txt_homeExp";

	protected const string GO_HOME_EXP = "go_homeExp";

	protected const string ON_CLICK_REWARD = "onClick_reward";

	protected const string ON_CLICK_ADD_SEED = "onClick_addSeed";

	protected LTabGroupBinderWrapInt m_groupReward;

	protected LGridViewBinderModuleWrap<CellHomeCropReward> m_listReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	protected GameObjectBinderWrapBool m_activeRewardList;

	protected GameObjectBinderWrapBool m_activeHarvestBagBg;

	protected LToggleBinderWrap<UnityAction<bool>> m_onValueChangedAutoReceived;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHomeExp;

	protected GameObjectBinderWrapBool m_goHomeExp;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickAddSeed;

	protected const string REWARD_BOX_MODULE = "rewardBoxModule";

	protected const string TOGGLE_IS_ON_AUTO_RECEIVED = "toggle_isOnAutoReceived";

	protected RectTransform m_rewardBoxModule;

	protected LToggle m_toggleIsOnAutoReceived;

	private ModuleRewardBox m_rewardBox;

	private int m_buildingGuid;

	private HomeBuildData m_buildingData;

	private HomeBuildAutoData m_autoData;

	private HomeStoreModule_Crop m_moduleCrop;

	private List<CommonItem> m_rewardItems = new List<CommonItem>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardBoxModule = bind.GetComponent<RectTransform>("rewardBoxModule");
		m_toggleIsOnAutoReceived = bind.GetComponent<LToggle>("toggle_isOnAutoReceived");
		m_groupReward = new LTabGroupBinderWrapInt("group_reward", bind);
		m_listReward = new LGridViewBinderModuleWrap<CellHomeCropReward>("list_reward", bind, this);
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_activeRewardList = new GameObjectBinderWrapBool("active_rewardList", bind);
		m_activeHarvestBagBg = new GameObjectBinderWrapBool("active_harvestBagBg", bind);
		m_onValueChangedAutoReceived = new LToggleBinderWrap<UnityAction<bool>>("onValueChanged_autoReceived", bind);
		m_txtHomeExp = new LTextMeshProUGUIBinderWrap<string>("txt_homeExp", bind);
		m_goHomeExp = new GameObjectBinderWrapBool("go_homeExp", bind);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("onClick_reward", bind);
		m_onClickAddSeed = new LButtonBinderWrap<UnityAction>("onClick_addSeed", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_rewardBox = AddModule<ModuleRewardBox, GameObject>(this, m_rewardBoxModule.gameObject);
		m_listReward.SetOnAddAction(OnRefreshCell);
		m_onClickReward.Add = OnClick_Reward;
		m_onClickAddSeed.Add = OnClick_AddSeed;
		m_onValueChangedAutoReceived.Add = OnValueChanged_AutoReceived;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		HomeStore homeStore = AzurWorld.HomeMgr.GetHomeStore();
		m_moduleCrop = homeStore.cropModule;
		RefreshAutoReceivedState();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeCropSettingRefresh, OnHomeCropSettingRefresh);
	}

	public override void OnClose()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeCropSettingRefresh, OnHomeCropSettingRefresh);
		m_onClickReward.Remove = OnClick_Reward;
		m_onClickAddSeed.Remove = OnClick_AddSeed;
		m_onValueChangedAutoReceived.Remove = OnValueChanged_AutoReceived;
		m_rewardItems.Clear();
		base.OnClose();
	}

	private void OnClick_Reward()
	{
		int count = m_autoData.rewards.Count;
		RefreshRewardAnim(count > 0);
		if (count > 0)
		{
			m_autoData.RequestGetHomeCrop(RefreshCropData);
		}
	}

	private void OnClick_AddSeed()
	{
		UIManager.Open("pageHomeCropBox", new PageHomeCropBox.PageHomeCropBoxOptions
		{
			BuildingGuid = (uint)m_buildingGuid
		});
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellHomeCropReward cell)
	{
		if (index < m_rewardItems.Count)
		{
			CommonItem commonItem = m_rewardItems.get_Item(index);
			cell.SetData((int)commonItem.itemId, (int)commonItem.itemType, (int)commonItem.itemNum);
		}
	}

	private void OnValueChanged_AutoReceived(bool value)
	{
		AzurWorld.HomeMgr.CropModule.ReqSetHomeCropOptionSettingStatus(HomeStoreModule_Crop.EHomeCorpSetting.AUTO_HARVEST_SEED_TO_PLANT, value);
	}

	private void OnHomeCropSettingRefresh(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		RefreshAutoReceivedState();
	}

	private void RefreshAutoReceivedState()
	{
		bool isHomeCropSettingOn = m_moduleCrop.GetIsHomeCropSettingOn(HomeStoreModule_Crop.EHomeCorpSetting.AUTO_HARVEST_SEED_TO_PLANT);
		m_toggleIsOnAutoReceived.SetIsOnWithoutNotify(isHomeCropSettingOn);
	}

	public void InitCropData(int buildingGuid)
	{
		m_buildingGuid = buildingGuid;
		m_buildingData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid);
		m_autoData = m_buildingData.auto;
		RefreshCropData();
	}

	private void RefreshCropData()
	{
		m_rewardItems.Clear();
		m_rewardItems.AddRange(m_autoData.rewards);
		m_rewardItems.Sort((CommonItem a, CommonItem b) => -TDHomeDropTable.IsSurpriseHarvest((int)a.itemId).CompareTo(TDHomeDropTable.IsSurpriseHarvest((int)b.itemId)));
		m_listReward.Count = m_rewardItems.Count;
		m_groupReward.Value = ((m_rewardItems.Count > 0) ? 1 : 2);
		bool isHadReward = m_rewardItems.Count > 0;
		RefreshExp(m_autoData.HomeExp, isHadReward);
	}

	private void RefreshExp(int homeExp, bool isHadReward)
	{
		m_txtHomeExp.Value = homeExp.ToString();
		m_goHomeExp.Value = homeExp > 0;
		m_rewardBox.SetReward(isHadReward);
	}

	private void RefreshRewardAnim(bool isHadReward)
	{
		if (!isHadReward)
		{
			m_rewardBox.Shake();
		}
	}
}
