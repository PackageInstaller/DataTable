using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonRankingToggleUIController : UIControllerBase
{
	private bool m_hasSubToggle;

	private RankingListType m_type;

	private int m_param;

	private bool m_preIsOn;

	public List<CommonRankingSubToggleUIController> m_subToggleList = new List<CommonRankingSubToggleUIController>();

	[AutoBind("./ArenaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle;

	[AutoBind("./Group/ToggleItem", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_subItemRoot;

	[AutoBind("./Group/Image (1)", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_subItemBg;

	[AutoBind("./ArenaButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleSelectedNameText;

	[AutoBind("./ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleNameText;

	[AutoBind("./Group", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_group;

	public event Action<RankingListType, int> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_subToggleList.Clear();
		if (null != m_subItemRoot)
		{
			foreach (GameObject child in m_subItemRoot.GetChildren())
			{
				CommonRankingSubToggleUIController commonRankingSubToggleUIController = GameObjectUtility.AddControllerToGameObject<CommonRankingSubToggleUIController>(child);
				m_subToggleList.Add(commonRankingSubToggleUIController);
				commonRankingSubToggleUIController.EventOnToggleClick += OnSubToggleClick;
			}
		}
		m_preIsOn = m_toggle.isOn;
	}

	public void InitToggle()
	{
		m_toggle.onValueChanged.RemoveAllListeners();
		m_toggle.onValueChanged.AddListener(OnToggleSelect);
		m_toggle.OnClickBefore = OnToggleClick;
		m_preIsOn = m_toggle.isOn;
	}

	public void RefreshToggle(bool _1)
	{
		m_preIsOn = _1;
		m_toggle.SetIsOn(_1);
		m_toggle.isOn = _1;
	}

	public void UpdateItem(RankingListType _1, int _1 = 0)
	{
		m_type = _1;
		m_param = _1;
		ShowOrHideSubToggle(_1: false);
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		string text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024kGb(configDataRankingListInfo.NameStrKey) : string.Empty);
		if (m_type == RankingListType.RankingListType_BuddhaChallengeScore)
		{
			ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
			ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ((configDataBuddhaLevelGroupInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaLevelGroupInfo.BuddhaId));
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_Buddha);
			if (configDataBuddhaCityInfo != null && configDataBuddhaCityInfo.Type == BuddhaType.BuddhaType_Activity && activityInfo != null)
			{
				text = ConfigDataUtils._0024kGb(activityInfo._0024ECe().TitleStrKey);
			}
		}
		else if (m_type == RankingListType.RankingListType_CliqueChallengeEnergyAct)
		{
			RankingListType rankingListType = JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(_1);
			configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)rankingListType);
			if (configDataRankingListInfo != null)
			{
				text = configDataRankingListInfo.Name;
			}
		}
		m_toggleNameText.text = text;
		m_toggleSelectedNameText.text = text;
	}

	public void UpdateItem(string _1, List<RankingListType> _1, List<int> _1)
	{
		ShowOrHideSubToggle(_1: true);
		m_toggleNameText.text = _1;
		m_toggleSelectedNameText.text = _1;
		for (int i = 0; i > m_subToggleList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_subToggleList.get_Item(i).UpdateItem(_1.get_Item(i), (_1.Count > i) ? _1.get_Item(i) : 0);
				m_subToggleList.get_Item(i).SetActiveSafely(_1: true);
			}
			else
			{
				m_subToggleList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	private void ShowOrHideSubToggle(bool _1)
	{
		m_subItemRoot.SetActiveSafely(_1);
		m_subItemBg.SetActiveSafely(_1);
		m_hasSubToggle = _1;
	}

	private void OnToggleSelect(bool _1)
	{
		if (m_preIsOn != _1)
		{
			m_preIsOn = _1;
			m_toggle.SetIsOn(_1);
		}
		if (!_1)
		{
			m_group.SetActiveSafely(_1: false);
		}
	}

	private bool OnToggleClick()
	{
		if (null != m_group)
		{
			m_group.SetActiveSafely(!m_group.activeSelf);
		}
		if (!m_hasSubToggle && EventOnToggleClick != null)
		{
			EventOnToggleClick(m_type, m_param);
		}
		return true;
	}

	private void OnSubToggleClick(RankingListType _1, int _1)
	{
		if (m_hasSubToggle && EventOnToggleClick != null)
		{
			EventOnToggleClick(_1, _1);
		}
	}
}
