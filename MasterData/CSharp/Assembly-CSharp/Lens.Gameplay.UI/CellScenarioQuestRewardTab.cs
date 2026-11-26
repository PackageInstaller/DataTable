using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioQuestRewardTab : UIModule
{
	protected const string TXT_TAB_NAME_UN = "txtTabNameUn";

	protected const string TAB_ID = "tab_id";

	protected const string TXT_NAME_SEL = "txt_NameSel";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTabNameUn;

	protected LTabItemBinderWrapInt m_tabId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameSel;

	protected const string RECT_REDDOT = "rectReddot";

	protected RectTransform m_rectReddot;

	private int m_activityType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectReddot = bind.GetComponent<RectTransform>("rectReddot");
		m_txtTabNameUn = new LTextMeshProUGUIBinderWrap<string>("txtTabNameUn", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
		m_txtNameSel = new LTextMeshProUGUIBinderWrap<string>("txt_NameSel", bind);
	}

	public override void Created()
	{
	}

	private void OnToggleTab(bool isOn)
	{
		if (isOn)
		{
			VarList args = VarList.Get().AddInt(m_activityType);
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.ScenarioRewardTabClick, args);
		}
	}

	private void BindReddot()
	{
		RedDotManager redDotMgr = AzurWorld.RedDotMgr;
		string id = $"ScenarioQuestRewardTab_{m_activityType.ToString()}";
		RedDotRenderConfig config = new RedDotRenderConfig(gameObject.transform)
		{
			externalGameObject = m_rectReddot.gameObject,
			position = ERedDotPosition.Custom
		};
		redDotMgr.BindRedDotRenderer(id, config);
	}

	private void UnbindReddot()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioQuestRewardTab_{m_activityType.ToString()}");
	}

	public void SetData(int type, bool isReload)
	{
		UnbindReddot();
		m_activityType = type;
		m_tabId.Value = type;
		TDGameEventsRewardGroup data = TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetData(m_activityType);
		string value = ((data != null) ? data.name.value : string.Empty);
		m_txtTabNameUn.Value = value;
		m_txtNameSel.Value = value;
		BindReddot();
	}
}
