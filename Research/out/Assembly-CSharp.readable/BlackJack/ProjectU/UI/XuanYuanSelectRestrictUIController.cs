using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectRestrictUIController : UIControllerBase
{
	private int m_selectAssistId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_close2Btn;

	[AutoBind("./Detail/LeftPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/RightPanel/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/LeftPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[AutoBind("./Detail/RightPanel/TopTitle/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./Detail/RightPanel/TopTitle/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectTitleTxt;

	[AutoBind("./Detail/RightPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectDescTxt;

	[AutoBind("./Detail/RightPanel/ChoosenNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chooseNumTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_content.GetChild(0).gameObject.AddComponent<XuanYuanSelectRestrictItemUIController>();
	}

	public void UpdateView(IEnumerable<int> p1, int p2)
	{
		m_selectAssistId = p2;
		FillTotalAssistItems(p1);
		UpdateRightPanel();
		UpdateScrollContentAnchor();
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void FillTotalAssistItems(IEnumerable<int> p1)
	{
		int num = p1?.Count() ?? 0;
		if (m_content.childCount > num)
		{
			for (int i = num; i < m_content.childCount; i++)
			{
				m_content.GetChild(i).SetActiveSafely(p2: false);
			}
		}
		for (int j = 0; j < m_content.childCount && j < num; j++)
		{
			m_content.GetChild(j).SetActiveSafely(p2: true);
		}
		Transform child = m_content.GetChild(0);
		int num2 = num - m_content.childCount;
		for (int k = 0; k < num2; k++)
		{
			GameObjectUtility.CreateObject(child.gameObject, m_content);
		}
		if (num2 > 0)
		{
			Canvas.ForceUpdateCanvases();
		}
		for (int l = 0; l < num; l++)
		{
			m_content.GetChild(l).GetComponent<XuanYuanSelectRestrictItemUIController>().UpdateView(p1.ElementAt(l), m_selectAssistId, OnAssistClick);
		}
	}

	private void OnAssistClick(XuanYuanSelectRestrictItemUIController p1)
	{
		if (!(null == p1))
		{
			RectTransform selectRect = GetSelectRect();
			XuanYuanSelectRestrictItemUIController xuanYuanSelectRestrictItemUIController = ((null != selectRect) ? selectRect.GetComponent<XuanYuanSelectRestrictItemUIController>() : null);
			if (!XuanYuanSwordTowerClimbData.Instance.ChangeRestrictId(p1.m_assistId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XuanYuanSwordRestrictMaxHint);
			}
			p1.UpdateState(p1.m_assistId);
			if (null != xuanYuanSelectRestrictItemUIController)
			{
				xuanYuanSelectRestrictItemUIController.UpdateState(p1.m_assistId);
			}
			m_selectAssistId = p1.m_assistId;
			UpdateRightPanel();
		}
	}

	private void UpdateRightPanel()
	{
		int num = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds?.Count ?? 0;
		m_chooseNumTxt.text = num.ToString();
		ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(m_selectAssistId);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ((configDataClimbTowerLimitatorInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataClimbTowerLimitatorInfo.Param) : null);
		if (configDataBattleAssistInfo != null)
		{
			m_selectImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			string input = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
			string pattern = "[+-]?\\d+%?";
			string text = Regex.Replace(input, pattern, "<color=#1F8128FF>$0</color>");
			m_selectDescTxt.text = text;
			m_selectTitleTxt.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.SceneNameStrKey);
		}
	}

	private void UpdateScrollContentAnchor()
	{
		RectTransform component = m_content.parent.GetComponent<RectTransform>();
		int num = 0;
		float b = m_content.rect.size.y - component.rect.size.y;
		b = Mathf.Max(0f, b);
		RectTransform selectRect = GetSelectRect();
		float y = m_content.anchoredPosition.y;
		float a = y;
		if (null == selectRect)
		{
			a = num;
		}
		else if (selectRect.anchoredPosition.y + y >= -10f)
		{
			a = 0f - selectRect.anchoredPosition.y - 100f;
		}
		else if (0f - selectRect.anchoredPosition.y - y >= component.rect.size.y - selectRect.rect.size.y)
		{
			a = 0f - selectRect.anchoredPosition.y - component.rect.size.y + selectRect.rect.size.y + 100f;
		}
		a = Mathf.Max(a, num);
		a = Mathf.Min(a, b);
		m_content.anchoredPosition = new Vector2(m_content.anchoredPosition.x, a);
	}

	private RectTransform GetSelectRect()
	{
		for (int i = 0; i < m_content.childCount; i++)
		{
			XuanYuanSelectRestrictItemUIController component = m_content.GetChild(i).GetComponent<XuanYuanSelectRestrictItemUIController>();
			if (component.m_assistId == m_selectAssistId)
			{
				return component.GetComponent<RectTransform>();
			}
		}
		return null;
	}
}
