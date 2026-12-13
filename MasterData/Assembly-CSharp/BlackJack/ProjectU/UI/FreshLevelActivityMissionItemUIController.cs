using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FreshLevelActivityMissionItemUIController : UIControllerBase
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	private int m_level;

	private ConfigDataMissionInfo m_curMission;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./CountTextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue1;

	[AutoBind("./CountTextGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue2;

	[AutoBind("./ButtonGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	private event Action<int> m_eventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gotoBtn.OnClick.AddListener(OnBtnClick);
		m_getBtn.OnClick.AddListener(OnBtnClick);
	}

	public void UpdateView(int _1, int _1, Action<int> _1)
	{
		m_level = _1;
		m_eventOnClick = _1;
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || m_curMission == null)
		{
			return;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024mxD(_1)?._0024tHe() ?? false;
		bool flag2 = projectUPlayerContext.GamePlayer._0024rxD(_1);
		bool flag3 = m_curMission.GoToFunction != GameFunctionType.GameFunctionType_None && m_curMission.GoToFunction != GameFunctionType.GameFunctionType_None;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag2)
		{
			text = "Got";
		}
		else
		{
			text = ((flag || !flag3) ? "Get" : "GoTo");
		}
		stateCtrl.SetToUIStateExtra(text);
		if (flag || !flag3)
		{
			m_getBtn.GetComponent<UIGraphicGrayComponent>().SetGrayState(!flag || projectUPlayerContext.GamePlayer._0024uiD() < _1);
		}
		else if (!flag2)
		{
			m_gotoBtn.GetComponent<UIGraphicGrayComponent>().SetGrayState(projectUPlayerContext.GamePlayer._0024uiD() < _1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(_1);
		int num = m_curMission._0024tjb(0);
		Text txtValue = m_txtValue1;
		string text2;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			text2 = iLBGamePlayerProcessingMissionBase._0024THe().ToString();
		}
		else
		{
			text2 = ((flag2 | flag) ? num.ToString() : "0");
		}
		txtValue.text = text2;
		m_txtValue2.text = num.ToString();
		int num2 = projectUPlayerContext.GamePlayer._0024SXD(_1);
		num2 = ((num2 != 0) ? num2 : ((m_curMission != null) ? m_curMission.DropReward : 0));
		if (m_curMission != null)
		{
			string text3 = ConfigDataUtils._0024MGb(m_curMission.DescStrKey);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = ConfigDataUtils._0024MGb(m_curMission.DescStrKey);
			}
			m_txtName.text = text3;
		}
		FreshLevelActivityUIController.UpdateItemIcon(m_itemDummy.transform, num2, m_temBagItems);
		m_itemDummy.SetActiveSafely(num2 > 0);
	}

	private void OnBtnClick()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && m_curMission != null && projectUPlayerContext.GamePlayer._0024uiD() >= m_level && m_eventOnClick != null)
		{
			m_eventOnClick(m_curMission.ID);
		}
	}
}
