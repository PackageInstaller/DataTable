using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioSoulEssenceReward")]
public class PageScenarioSoulEssenceReward_New : Page
{
	protected const string MODULE_SCENARIO_SOUL_ESSENCE_REWARD_CUL104001 = "moduleScenarioSoulEssenceReward_cul104001";

	protected const string MODULE_SCENARIO_SOUL_ESSENCE_REWARD_NEW = "ModuleScenarioSoulEssenceRewardNew";

	protected const string TAB_ID = "tab_id";

	protected const string TAB_ID_XIAOYU = "tab_id_xiaoyu";

	protected const string TAB_ID_QIANDAI = "tab_id_qiandai";

	protected const string TXT_XIAOYU_UN = "txt_xiaoyuUn";

	protected const string TXT_XIAOYU_S = "txt_xiaoyuS";

	protected const string TXT_QIANDAI_UN = "txt_qiandaiUn";

	protected const string TXT_QIANDAI_S = "txt_qiandaiS";

	protected const string TAB_ON_SELECT = "tab_onSelect";

	protected const string GO_QIANDAI = "go_qiandai";

	protected const string GO_XIAOYU = "go_xiaoyu";

	protected const string TAB_ON_XIAOYU = "tab_onXiaoyu";

	protected const string TAB_ON_QIANDAI = "tab_onQiandai";

	protected const string GO_COMMON_TOGGLE = "go_common_toggle";

	protected const string BTN_CLOSE = "btn_close";

	protected UIBindingBinderWrap<ModuleScenarioSoulEssenceReward> m_moduleScenarioSoulEssenceRewardCul104001;

	protected UIBindingBinderWrap<ModuleScenarioSoulEssenceReward> m_moduleScenarioSoulEssenceRewardNew;

	protected LTabGroupBinderWrapInt m_tabId;

	protected LTabItemBinderWrapInt m_tabIdXiaoyu;

	protected LTabItemBinderWrapInt m_tabIdQiandai;

	protected LTextMeshProUGUIBinderWrap<string> m_txtXiaoyuUn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtXiaoyuS;

	protected LTextMeshProUGUIBinderWrap<string> m_txtQiandaiUn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtQiandaiS;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabOnSelect;

	protected GameObjectBinderWrapBool m_goQiandai;

	protected GameObjectBinderWrapBool m_goXiaoyu;

	protected LTabItemBinderWrap<UnityAction> m_tabOnXiaoyu;

	protected LTabItemBinderWrap<UnityAction> m_tabOnQiandai;

	protected GameObjectBinderWrapBool m_goCommonToggle;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected const string STATE_CTRL = "stateCtrl";

	protected LUIStateController m_stateCtrl;

	private int _curSelectId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_moduleScenarioSoulEssenceRewardCul104001 = new UIBindingBinderWrap<ModuleScenarioSoulEssenceReward>("moduleScenarioSoulEssenceReward_cul104001", bind, this);
		m_moduleScenarioSoulEssenceRewardNew = new UIBindingBinderWrap<ModuleScenarioSoulEssenceReward>("ModuleScenarioSoulEssenceRewardNew", bind, this);
		m_tabId = new LTabGroupBinderWrapInt("tab_id", bind);
		m_tabIdXiaoyu = new LTabItemBinderWrapInt("tab_id_xiaoyu", bind);
		m_tabIdQiandai = new LTabItemBinderWrapInt("tab_id_qiandai", bind);
		m_txtXiaoyuUn = new LTextMeshProUGUIBinderWrap<string>("txt_xiaoyuUn", bind);
		m_txtXiaoyuS = new LTextMeshProUGUIBinderWrap<string>("txt_xiaoyuS", bind);
		m_txtQiandaiUn = new LTextMeshProUGUIBinderWrap<string>("txt_qiandaiUn", bind);
		m_txtQiandaiS = new LTextMeshProUGUIBinderWrap<string>("txt_qiandaiS", bind);
		m_tabOnSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_onSelect", bind);
		m_goQiandai = new GameObjectBinderWrapBool("go_qiandai", bind);
		m_goXiaoyu = new GameObjectBinderWrapBool("go_xiaoyu", bind);
		m_tabOnXiaoyu = new LTabItemBinderWrap<UnityAction>("tab_onXiaoyu", bind);
		m_tabOnQiandai = new LTabItemBinderWrap<UnityAction>("tab_onQiandai", bind);
		m_goCommonToggle = new GameObjectBinderWrapBool("go_common_toggle", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleScenarioSoulEssenceRewardCul104001.Dispose();
		m_moduleScenarioSoulEssenceRewardNew.Dispose();
	}

	public override void Created()
	{
		m_tabIdXiaoyu.Value = 60001;
		m_tabIdQiandai.Value = 60002;
		m_tabOnSelect.Add = OnTabClick;
		m_btnClose.Add = OnCloseClick;
		string soulRewardGroupName = GetSoulRewardGroupName(60001);
		m_txtXiaoyuS.Value = soulRewardGroupName;
		m_txtXiaoyuUn.Value = soulRewardGroupName;
		string soulRewardGroupName2 = GetSoulRewardGroupName(60002);
		m_txtQiandaiS.Value = soulRewardGroupName2;
		m_txtQiandaiUn.Value = soulRewardGroupName2;
		m_moduleScenarioSoulEssenceRewardCul104001.Value.SetId(60002);
		m_moduleScenarioSoulEssenceRewardNew.Value.SetId(60001);
	}

	private static string GetSoulRewardGroupName(int activityId)
	{
		TDGameEventsRewardGroup data = TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetData(AzurWorld.scenarioManager.GlobalData.GetSoulRewardGroup(activityId));
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.name.value;
	}

	private void OnCloseClick()
	{
		UIManager.Close(name);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		bool flag = IsActivityVisible(60001) && IsActivityVisible(60002);
		m_stateCtrl.SetToUIState(flag ? "有tab" : "无tab");
		m_goCommonToggle.Value = flag;
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		m_tabId.Value = curSelectionID;
		OnTabClick(curSelectionID);
	}

	private void OnTabClick(int id)
	{
		if (IsActivityVisible(id))
		{
			_curSelectId = id;
			m_goQiandai.Value = _curSelectId == 60002;
			m_goXiaoyu.Value = _curSelectId == 60001;
			m_moduleScenarioSoulEssenceRewardNew.Value.inputActionBinding.enabled = _curSelectId == 60001;
			m_moduleScenarioSoulEssenceRewardNew.Value.navigationBinding.enabled = _curSelectId == 60001;
			m_moduleScenarioSoulEssenceRewardCul104001.Value.inputActionBinding.enabled = _curSelectId == 60002;
			m_moduleScenarioSoulEssenceRewardCul104001.Value.navigationBinding.enabled = _curSelectId == 60002;
			if (_curSelectId == 60001)
			{
				m_moduleScenarioSoulEssenceRewardNew.Value.PlayAnim();
			}
			else
			{
				m_moduleScenarioSoulEssenceRewardCul104001.Value.PlayAnim();
			}
		}
	}

	private static bool IsActivityVisible(int activityId)
	{
		if (activityId != 60001 && activityId != 60002)
		{
			return false;
		}
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(activityId, out var gameEventData) && gameEventData != null)
		{
			return gameEventData.IsShow();
		}
		return false;
	}
}
