using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioCommonEntries : UIModule
{
	protected const string BTN_REWARD_DETAIL = "btnRewardDetail";

	protected const string BTN_REWARD_ENTRY = "btnRewardEntry";

	protected const string BTN_ACTIVITY_SHOP = "btnActivityShop";

	protected LButtonBinderWrap<UnityAction> m_btnRewardDetail;

	protected LButtonBinderWrap<UnityAction> m_btnRewardEntry;

	protected LButtonBinderWrap<UnityAction> m_btnActivityShop;

	protected const string REDDOT_REWARD_DETAIL = "reddot_reward_detail";

	protected const string REDDOT_REWARD_ENTRY = "reddot_reward_entry";

	protected const string REDDOT_ACTIVITY_SHOP = "reddot_activity_shop";

	protected RectTransform m_reddotRewardDetail;

	protected RectTransform m_reddotRewardEntry;

	protected RectTransform m_reddotActivityShop;

	private int _soulEssId;

	private int _boundRedDotActivityId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotRewardDetail = bind.GetComponent<RectTransform>("reddot_reward_detail");
		m_reddotRewardEntry = bind.GetComponent<RectTransform>("reddot_reward_entry");
		m_reddotActivityShop = bind.GetComponent<RectTransform>("reddot_activity_shop");
		m_btnRewardDetail = new LButtonBinderWrap<UnityAction>("btnRewardDetail", bind);
		m_btnRewardEntry = new LButtonBinderWrap<UnityAction>("btnRewardEntry", bind);
		m_btnActivityShop = new LButtonBinderWrap<UnityAction>("btnActivityShop", bind);
	}

	public override void Created()
	{
		m_btnRewardEntry.Add = OnBtnRewardEntryClick;
		m_btnRewardDetail.Add = OnBtnRewardDetailClick;
		m_btnActivityShop.Add = OnBtnActivityShopClick;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVActivitySelectionChanged, OnActivitySelectionChanged);
		BindRedDot();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVActivitySelectionChanged, OnActivitySelectionChanged);
		UnbindRedDot();
	}

	private void BindRedDot()
	{
		_boundRedDotActivityId = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		string id = $"ScenarioQuestReward_{_boundRedDotActivityId}";
		string id2 = $"ScenarioSoulReward_{_boundRedDotActivityId}";
		Transform transform = bind.Get<LButton>("btnRewardEntry").transform;
		RedDotRenderConfig config;
		if (transform != null)
		{
			RedDotManager redDotMgr = AzurWorld.RedDotMgr;
			config = new RedDotRenderConfig(transform.transform)
			{
				externalGameObject = m_reddotRewardEntry.gameObject,
				position = ERedDotPosition.Custom
			};
			redDotMgr.BindRedDotRenderer(id, config);
		}
		Transform transform2 = bind.Get<LButton>("btnRewardDetail").transform;
		if (transform2 != null)
		{
			RedDotManager redDotMgr2 = AzurWorld.RedDotMgr;
			config = new RedDotRenderConfig(transform2.transform)
			{
				externalGameObject = m_reddotRewardDetail.gameObject,
				position = ERedDotPosition.Custom
			};
			redDotMgr2.BindRedDotRenderer(id2, config);
		}
	}

	private void UnbindRedDot()
	{
		if (_boundRedDotActivityId >= 0)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioQuestReward_{_boundRedDotActivityId}");
			AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioSoulReward_{_boundRedDotActivityId}");
			_boundRedDotActivityId = -1;
		}
	}

	private void OnActivitySelectionChanged(EScenarioEvent id, VarList args)
	{
		UnbindRedDot();
		BindRedDot();
	}

	private void OnBtnRewardEntryClick()
	{
		switch (AzurWorld.scenarioManager.GlobalData.CurSelectionID)
		{
		case 60002:
			UIManager.Open<PageScenarioQuestReward_Qiandai>();
			break;
		case 60001:
			UIManager.Open<PageScenarioQuestReward>();
			break;
		}
	}

	private void OnBtnRewardDetailClick()
	{
		UIManager.Open<PageScenarioSoulEssenceReward_New>();
	}

	private void OnBtnActivityShopClick()
	{
	}
}
