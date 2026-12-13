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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		m_receiveWordInfo = GameStaticVar.gamePlayer._0024RuD().ToList();
		UpdateBtn();
		ShowList();
	}

	public void CleanCache()
	{
		m_curIndex = 0;
	}

	public void SetPageChg(Action _1)
	{
		m_curItemCtrl.SetShowState(_1);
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
		int num = GameStaticVar.gamePlayer._0024VuD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		int num2 = configDataSpringFestivalInfo.WordsAuspiciousReceiveWordLimit + configDataSpringFestivalInfo.WordsAuspiciousSystemGiveWordCount;
		m_valueText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip3), GameStaticVar.gamePlayer._0024TuD() + "/" + num2);
	}

	private void ShowList()
	{
		ReceiveWordInfo receiveWordInfo = m_receiveWordInfo.get_Item(m_curIndex);
		m_curItemCtrl.ShowItem(receiveWordInfo);
		UIUtility.SetGameObjectChildrenActive(m_leftGroup, 0);
		UIUtility.SetGameObjectChildrenActive(m_rightGroup, 0);
		int num = m_receiveWordInfo.Count - 1 - m_curIndex;
		int curIndex = m_curIndex;
		SetGroupVis(m_leftGroup, num);
		SetGroupVis(m_rightGroup, curIndex);
	}

	private void SetGroupVis(GameObject _1, int _1)
	{
		if (!(_1 == null))
		{
			int childCount = _1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				_1.transform.GetChild(childCount - i - 1).gameObject.SetActiveSafely(i < _1);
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
