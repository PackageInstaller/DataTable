using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalEnvelopeUIController : UIControllerBase
{
	private List<ReceiveWordInfo> m_receiveWordInfo = new List<ReceiveWordInfo>();

	private int m_curIndex;

	private FestivalEnvelopeItemUIController m_curItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group1;

	[AutoBind("./Detail/ButtonGroup/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightImage;

	[AutoBind("./Detail/ButtonGroup/LeftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftImage;

	[AutoBind("./Detail/ButtonGroup/SendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sendButton;

	[AutoBind("./Bg/BKImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bKImage;

	[AutoBind("./Detail/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftGroup;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		m_receiveWordInfo = GameStaticVar.gamePlayer._0024TvD().ToList();
		UpdateBtn();
		ShowList();
	}

	public void CleanCache()
	{
		m_curIndex = 0;
	}

	public void SetPageChg(Action p1)
	{
		m_curItemCtrl.SetShowState(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftImage.onClick.AddListener(OnLeftCb);
		m_rightImage.onClick.AddListener(OnRightCb);
		m_curItemCtrl = GameObjectUtility.AddControllerToGameObject<FestivalEnvelopeItemUIController>(m_group1);
	}

	private void UpdateBtn()
	{
		m_leftImage.SetActiveSafely(m_receiveWordInfo.Count > 1 && m_curIndex > 0);
		m_rightImage.SetActiveSafely(m_receiveWordInfo.Count > 1 && m_curIndex < m_receiveWordInfo.Count - 1);
		int p = GameStaticVar.gamePlayer._0024XvD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(p);
		int num = configDataSpringFestivalInfo.WordsAuspiciousReceiveWordLimit + configDataSpringFestivalInfo.WordsAuspiciousSystemGiveWordCount;
		m_valueText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SpringFestivalTip3), GameStaticVar.gamePlayer._0024VvD() + "/" + num);
	}

	private void ShowList()
	{
		ReceiveWordInfo p = m_receiveWordInfo.get_Item(m_curIndex);
		m_curItemCtrl.ShowItem(p);
		UIUtility.SetGameObjectChildrenActive(m_leftGroup, 0);
		UIUtility.SetGameObjectChildrenActive(m_rightGroup, 0);
		int p2 = m_receiveWordInfo.Count - 1 - m_curIndex;
		int curIndex = m_curIndex;
		SetGroupVis(m_leftGroup, p2);
		SetGroupVis(m_rightGroup, curIndex);
	}

	private void SetGroupVis(GameObject p1, int p2)
	{
		if (!(p1 == null))
		{
			int childCount = p1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				p1.transform.GetChild(childCount - i - 1).gameObject.SetActiveSafely(i < p2);
			}
		}
	}

	private void OnLeftCb()
	{
		if (m_curIndex > 0)
		{
			m_curIndex--;
			SetPageChg(() =>
			{
			});
			ShowList();
			UpdateBtn();
		}
	}

	private void OnRightCb()
	{
		if (m_curIndex < m_receiveWordInfo.Count - 1)
		{
			m_curIndex++;
			SetPageChg(() =>
			{
			});
			ShowList();
			UpdateBtn();
		}
	}
}
