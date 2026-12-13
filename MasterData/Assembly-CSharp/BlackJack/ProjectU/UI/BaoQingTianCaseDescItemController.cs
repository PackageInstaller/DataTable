using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCaseDescItemController : UIControllerBase
{
	private int m_caseDescId;

	[AutoBind("./Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Scroll/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Recall", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recallButton;

	[AutoBind("./Reason", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMaskObj;

	private event Action<int> EventOnRecallButtonClick;

	public void InitItem(Action<int> _1)
	{
		m_recallButton.OnClick.RemoveListener(OnButtonClick);
		m_recallButton.OnClick.AddListener(OnButtonClick);
		EventOnRecallButtonClick = null;
		EventOnRecallButtonClick += _1;
	}

	public void UpdateItem(int _1)
	{
		m_caseDescId = _1;
		ConfigDataBaoQingTianCaseDescriptInfo configDataBaoQingTianCaseDescriptInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseDescriptInfo(m_caseDescId);
		m_titleText.text = ConfigDataUtils._0024kGb(configDataBaoQingTianCaseDescriptInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(configDataBaoQingTianCaseDescriptInfo.DescStrKey);
		UIStateDesc uIStateDescByName = m_tabStateCtrl.GetUIStateDescByName(configDataBaoQingTianCaseDescriptInfo.TitleImageState.ToString());
		m_tabStateCtrl.SetToUIStateExtra((uIStateDescByName != null) ? configDataBaoQingTianCaseDescriptInfo.TitleImageState.ToString() : "0");
		m_recallButton.SetActiveSafely(configDataBaoQingTianCaseDescriptInfo.VideoId != 0 || configDataBaoQingTianCaseDescriptInfo.WayPointId != 0);
		List<int> caseDescReadList = BaoQTUtilty.GetCaseDescReadList(configDataBaoQingTianCaseDescriptInfo.CaseId);
		m_redMaskObj.SetActiveSafely(!caseDescReadList.Contains(m_caseDescId));
	}

	private void OnButtonClick()
	{
		if (EventOnRecallButtonClick != null)
		{
			EventOnRecallButtonClick(m_caseDescId);
		}
	}
}
