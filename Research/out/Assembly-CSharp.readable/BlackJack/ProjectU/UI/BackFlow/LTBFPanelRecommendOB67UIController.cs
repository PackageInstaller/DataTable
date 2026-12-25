using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelRecommendOB67UIController : LTBFPanelBaseUIController
{
	public Action<int, ConfigDataBackFlowActivity> ActionOnGetReward;

	public Action<int> ActionOnGoToBtnClick;

	private int m_recItemInfoId;

	private ConfigDataBackFlowActivity m_backFlowInfo;

	private RecActivityItemUIController m_recItemUIController;

	private Dictionary<int, ButtonEx> m_rightBtnDic = new Dictionary<int, ButtonEx>();

	private Dictionary<int, int> m_funcType2IdDic = new Dictionary<int, int>();

	private Dictionary<int, int> m_funcId2TypeDic = new Dictionary<int, int>();

	private CommonUIStateController m_middleCtrl;

	private List<BagItem> m_lastRewards = new List<BagItem>();

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItemsRoot;

	[AutoBind("./ScrollView/Viewport/Content/ActivityRecommendItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityRecItemProto;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_recScrollRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recItemUIController = GameObjectUtility.AddControllerToGameObject<RecActivityItemUIController>(m_activityRecItemProto);
		m_activityRecItemProto.SetActiveSafely(p2: true);
		ButtonEx component = transform.parent.Find("RightTab/ActivityButton").GetComponent<ButtonEx>();
		component.onClick.RemoveAllListeners();
		component.AddClickListener(OnOldClassBtnClick);
		m_rightBtnDic.set_Item(479, component);
		ButtonEx component2 = transform.parent.Find("RightTab/PlayingMethodButton").GetComponent<ButtonEx>();
		component2.onClick.RemoveAllListeners();
		component2.AddClickListener(OnStorySummaryBtnClick);
		m_rightBtnDic.set_Item(472, component2);
		m_middleCtrl = transform.parent.GetComponent<CommonUIStateController>();
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		m_backFlowInfo = p1;
		UpdateDatas();
		UpdateRecItemInfo();
	}

	private void UpdateDatas()
	{
		List<int> list = GameStaticVar.gamePlayer._0024Nud();
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			if (GameStaticVar.gamePlayer._0024oud(item))
			{
				list2.Add(item);
			}
		}
		if (m_recItemInfoId <= 0 && list2.Count > 0)
		{
			m_recItemInfoId = list2.get_Item(0);
		}
		foreach (int item2 in list2)
		{
			ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(item2);
			if (configDataBackFlowHeadlinesItemInfo != null)
			{
				m_funcType2IdDic.set_Item((int)configDataBackFlowHeadlinesItemInfo.GameFunctionType, item2);
				m_funcId2TypeDic.set_Item(item2, (int)configDataBackFlowHeadlinesItemInfo.GameFunctionType);
			}
		}
	}

	private void UpdateRightBtnState()
	{
		int num = (m_funcId2TypeDic.ContainsKey(m_recItemInfoId) ? m_funcId2TypeDic.get_Item(m_recItemInfoId) : (-1));
		foreach (KeyValuePair<int, ButtonEx> item in m_rightBtnDic)
		{
			if (m_funcType2IdDic.ContainsKey(item.Key))
			{
				item.Value.SetActiveSafely(p2: true);
				item.Value.transform.GetComponent<CommonUIStateController>().SetToUIStateExtra((num == item.Key) ? "Select" : "Unselect");
				RedPointComponent component = item.Value.transform.Find("RedPoint").GetComponent<RedPointComponent>();
				component?._0024OPb(0, m_backFlowInfo.ID, p3: false);
				component?._0024OPb(1, m_funcType2IdDic.get_Item(item.Key));
				component?._0024nPb();
			}
			else
			{
				item.Value.SetActiveSafely(p2: false);
			}
		}
	}

	private void UpdateRecItemInfo()
	{
		if (m_recItemInfoId > 0 && m_backFlowInfo != null)
		{
			UpdateRightBtnState();
			m_activityRecItemProto.SetActiveSafely(p2: true);
			m_recItemUIController.SetPreviewClickReward(m_backFlowInfo, m_recItemInfoId);
			m_recItemUIController.ActionOnRecActivityPreview = OnRecActivityPreview;
			m_recItemUIController.ActionOnRecActivityPreviewReward = OnRecActivityPreviewReward;
			if (m_funcId2TypeDic.ContainsKey(m_recItemInfoId) && m_funcId2TypeDic.get_Item(m_recItemInfoId) == 472)
			{
				UpdateStorySummary();
			}
		}
	}

	public void SetStorySummaryRewards(List<BagItem> p1)
	{
		m_lastRewards.Clear();
		if (p1 != null)
		{
			m_lastRewards.AddRange(p1);
		}
		if (m_backFlowInfo != null && m_recItemUIController != null && m_funcId2TypeDic.ContainsKey(m_recItemInfoId) && m_funcId2TypeDic.get_Item(m_recItemInfoId) == 472)
		{
			UpdateStorySummary();
		}
	}

	private void UpdateStorySummary()
	{
		if (m_lastRewards.Count > 0)
		{
			m_recItemUIController.SetItemRewards(m_lastRewards);
		}
		else
		{
			m_recItemUIController.SetPreviewClickReward(m_backFlowInfo, m_recItemInfoId);
		}
	}

	private void OnRecActivityPreview(ConfigDataBackFlowActivity p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024kiD(p2, out var _))
		{
			if (ActionOnGetReward != null)
			{
				ActionOnGetReward(p2, p1);
			}
		}
		else if (ActionOnGoToBtnClick != null)
		{
			ActionOnGoToBtnClick(m_recItemInfoId);
		}
	}

	private void OnRecActivityPreviewReward(ConfigDataBackFlowActivity p1, int p2)
	{
		if (!GameStaticVar.gamePlayer._0024kiD(p2, out var p3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
		}
		else if (ActionOnGetReward != null)
		{
			ActionOnGetReward(p2, p1);
		}
	}

	private void OnOldClassBtnClick()
	{
		int num = m_recItemInfoId;
		if (m_funcType2IdDic.ContainsKey(479))
		{
			num = m_funcType2IdDic.get_Item(479);
		}
		if (num != m_recItemInfoId)
		{
			m_recItemInfoId = num;
			m_middleCtrl.SetToUIStateExtra("ActivityRecommend");
			UpdateRecItemInfo();
		}
	}

	private void OnStorySummaryBtnClick()
	{
		int num = m_recItemInfoId;
		if (m_funcType2IdDic.ContainsKey(472))
		{
			num = m_funcType2IdDic.get_Item(472);
		}
		if (num != m_recItemInfoId)
		{
			m_recItemInfoId = num;
			m_middleCtrl.SetToUIStateExtra("ActivityRecommend");
			UpdateRecItemInfo();
		}
	}
}
