using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class OperateLongTimeBackFlowUIController : UIControllerBase
{
	public Action ActionOnBackBtnClose;

	public Action<BackFlowType> ActionOnToggleOn;

	private static OperateLongTimeBackFlowTypeComparer m_backFlowTypeComparer = new OperateLongTimeBackFlowTypeComparer();

	private Dictionary<BackFlowType, List<KeyValuePair<string, LTBFBtnUIController>>> m_backFlowBtnMapping = new Dictionary<BackFlowType, List<KeyValuePair<string, LTBFBtnUIController>>>(m_backFlowTypeComparer);

	[AutoBind("./MiddlePanel/RightTab/PlayingMethodButton/Reward/Content", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_storySummaryRewardContent;

	[AutoBind("./MiddlePanel/RightTab/PlayingMethodButton/Reward/Content/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_storySummaryRewardIcon;

	[AutoBind("./MiddlePanel/RightTab/PlayingMethodButton/Reward/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_storySummaryRewardCount;

	[AutoBind("./LeftTabList/Tab1/Reward/Content", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_recommendRewardContent;

	[AutoBind("./LeftTabList/Tab1/Reward/Content/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_recommendRewardIcon;

	[AutoBind("./LeftTabList/Tab1/Reward/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_recommendRewardCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./MiddlePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MiddlePanel/EventTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./LeftTabList/Tab1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRec;

	[AutoBind("./LeftTabList/Tab2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSign;

	[AutoBind("./LeftTabList/Tab3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnTask;

	[AutoBind("./LeftTabList/Tab4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStore;

	[AutoBind("./LeftTabList/Tab5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGift;

	[AutoBind("./LeftTabList/Tab6", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./LeftTabList/Arrow", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_arrow;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backFlowBtnMapping.Clear();
		SetBtnMapping(m_btnCard, BackFlowType.BackFlowType_SelectCardPool, "WishXinYuan");
		SetBtnMapping(m_btnRec, BackFlowType.BackFlowType_RecommendActivity, "ActivityRecommend");
		SetBtnMapping(m_btnTask, BackFlowType.BackFlowType_Task, "ReturnMission");
		SetBtnMapping(m_btnSign, BackFlowType.BackFlowType_Sign, "Reward");
		SetBtnMapping(m_btnStore, BackFlowType.BackFlowType_ExchangeStore, "Shop1");
		SetBtnMapping(m_btnGift, BackFlowType.BackFlowType_Gift, "Shop");
		m_backButton.AddClickListener(() =>
		{
			if (ActionOnBackBtnClose != null)
			{
				ActionOnBackBtnClose();
			}
		});
	}

	private LTBFBtnUIController SetBtnMapping(ButtonEx p1, BackFlowType p2, string p3, LTBFBtnUIController p4 = null)
	{
		LTBFBtnUIController lTBFBtnUIController = GameObjectUtility.AddControllerToGameObject<LTBFBtnUIController>(p1.gameObject);
		lTBFBtnUIController.ParentTaBtn = p4;
		if (!m_backFlowBtnMapping.ContainsKey(p2))
		{
			m_backFlowBtnMapping.set_Item(p2, new List<KeyValuePair<string, LTBFBtnUIController>>
			{
				new KeyValuePair<string, LTBFBtnUIController>(p3, lTBFBtnUIController)
			});
		}
		else
		{
			m_backFlowBtnMapping.get_Item(p2).Add(new KeyValuePair<string, LTBFBtnUIController>(p3, lTBFBtnUIController));
		}
		p1.SetActiveSafely(p2: false);
		return lTBFBtnUIController;
	}

	public bool BindToggleBtnWithPanel(BackFlowType p1, LTBFPanelBaseUIController p2, ConfigDataBackFlowActivity p3)
	{
		if (!m_backFlowBtnMapping.ContainsKey(p1) || p2 == null)
		{
			return false;
		}
		if (p3 == null)
		{
			m_backFlowBtnMapping.Remove(p1);
			return false;
		}
		List<KeyValuePair<string, LTBFBtnUIController>> list = m_backFlowBtnMapping.get_Item(p1);
		p2.SetBackFlowType(p1);
		foreach (KeyValuePair<string, LTBFBtnUIController> item in list)
		{
			item.Value.SetActiveSafely(p2: true);
			item.Value.BindPanelInfo(p2, p3);
			item.Value.ActionOnLTBFPanelBtnClick = (LTBFPanelBaseUIController lTBFPanelBaseUIController) =>
			{
				if (ActionOnToggleOn != null)
				{
					ActionOnToggleOn(lTBFPanelBaseUIController.AttachedBackFlowType);
				}
			};
		}
		return true;
	}

	public BackFlowType UpdateAllToggleInfos(List<ConfigDataBackFlowActivity> p1, int p2 = 0, bool p3 = false, bool p4 = true)
	{
		foreach (List<KeyValuePair<string, LTBFBtnUIController>> value in m_backFlowBtnMapping.Values)
		{
			foreach (KeyValuePair<string, LTBFBtnUIController> item in value)
			{
				item.Value.SetToggleOff();
				item.Value.SetActiveSafely(p2: false);
			}
		}
		if (p1.Count == 0)
		{
			Debug.LogError("UpdateAllToggleInfos infos.Count == 0");
			return BackFlowType.BackFlowType_None;
		}
		for (int num = p1.Count - 1; num >= 0; num--)
		{
			BackFlowType activityType = p1.get_Item(num).ActivityType;
			if (m_backFlowBtnMapping.ContainsKey(activityType))
			{
				m_backFlowBtnMapping.get_Item(activityType).get_Item(0).Value.SetActiveSafely(p2: true);
				if (!m_backFlowBtnMapping.get_Item(activityType).get_Item(0).Value.IsSubTab)
				{
					m_backFlowBtnMapping.get_Item(activityType).get_Item(0).Value.transform.SetAsFirstSibling();
				}
			}
		}
		p2 = Math.Min(p1.Count - 1, Math.Max(0, p2));
		if (m_backFlowBtnMapping.ContainsKey(p1.get_Item(p2).ActivityType))
		{
			ShowSelectInfo(p1.get_Item(p2), p4, p3);
			return p1.get_Item(p2).ActivityType;
		}
		foreach (ConfigDataBackFlowActivity item2 in p1)
		{
			if (m_backFlowBtnMapping.ContainsKey(item2.ActivityType))
			{
				ShowSelectInfo(item2, p4, p3);
				return item2.ActivityType;
			}
		}
		return BackFlowType.BackFlowType_None;
	}

	public void ShowSelectInfo(ConfigDataBackFlowActivity p1, bool p2 = false, bool p3 = false)
	{
		m_timeText.SetTextSafely(OperateBackFlowUtil.GetTimeStr());
		if (!m_backFlowBtnMapping.TryGetValue(p1.ActivityType, out var value))
		{
			Debug.LogWarning("m_backFlowBtnMapping not contain :" + p1.ActivityType);
			return;
		}
		foreach (KeyValuePair<BackFlowType, List<KeyValuePair<string, LTBFBtnUIController>>> item in m_backFlowBtnMapping)
		{
			foreach (KeyValuePair<string, LTBFBtnUIController> item2 in item.Value)
			{
				if (!value.get_Item(0).Value.IsSubTab || item2.Value.IsSubTab)
				{
					item2.Value.SetToggleOff();
				}
			}
		}
		foreach (KeyValuePair<string, LTBFBtnUIController> item3 in value)
		{
			item3.Value.SetToggleOn(p1, p2);
			item3.Value.ParentTaBtn?.SetToggleOn();
		}
		m_panelState.SetToUIStateExtra(value.get_Item(0).Key, !p2 && !p3);
		Transform toArrow = value.get_Item(0).Value.transform.Find("Arrow");
		if (p3)
		{
			m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (toArrow != null)
				{
					m_arrow.transform.position = toArrow.position;
				}
			});
		}
		else if (toArrow != null)
		{
			DOTween.To(() => m_arrow.transform.position, (Vector3 position) =>
			{
				m_arrow.transform.position = position;
			}, toArrow.position, 0.3f);
		}
	}

	public void UpdateStorySummaryReward(List<BagItem> p1)
	{
		bool flag = p1 != null && p1.Count > 0;
		if (flag)
		{
			BagItem bagItem = p1.get_Item(0);
			UIUtility.SetItemIcon(m_storySummaryRewardIcon, bagItem.ItemConfig.ID, bagItem.ItemConfig.ItemType);
			UIUtility.SetItemIcon(m_recommendRewardIcon, bagItem.ItemConfig.ID, bagItem.ItemConfig.ItemType);
			m_storySummaryRewardCount.SetTextSafely(bagItem.m_count);
			m_recommendRewardCount.SetTextSafely(bagItem.m_count);
		}
		m_storySummaryRewardContent.SetActiveSafely(flag);
		m_recommendRewardContent.SetActiveSafely(flag);
	}

	public void CloseAllPanels()
	{
		foreach (List<KeyValuePair<string, LTBFBtnUIController>> value in m_backFlowBtnMapping.Values)
		{
			foreach (KeyValuePair<string, LTBFBtnUIController> item in value)
			{
				item.Value.SetToggleOff();
				item.Value.SetActiveSafely(p2: false);
			}
		}
	}

	public UIProcess CreateClosePanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
