using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundInfoUIController : UIControllerBase
{
	private int m_roundId;

	private string[] m_splitArr = new string[3]
	{
		Environment.NewLine,
		"\\n",
		"\n"
	};

	private GameObjectPoolIns m_itemPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/PageButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_prevBtn;

	[AutoBind("./Detail/PageButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextBtn;

	[AutoBind("./Detail/TextGroup/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/TextGroup/Viewport/Content/TextItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_item;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prevBtn.OnClick.AddListener(OnPreButtonClick);
		m_nextBtn.onClick.AddListener(OnNextButtonClick);
		m_itemPool.Setup(m_item, m_content);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1)
	{
		m_roundId = p1;
		UpdatePrevNextBtnState(p1);
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1);
		if (configDataFengShenRoundInfo != null)
		{
			m_titleTxt.text = ConfigDataUtils._0024Shb(configDataFengShenRoundInfo.TitleStrKey);
			string[] array = ConfigDataUtils._0024Shb(configDataFengShenRoundInfo.DescStrKey).Split(m_splitArr, StringSplitOptions.None);
			bool p2 = false;
			for (int i = 0; i < array.Length; i++)
			{
				m_itemPool.Refresh(i, out p2).transform.Find("Text").GetComponent<Text>().text = array[i];
			}
			m_itemPool.DeactiveFrom(array.Length);
		}
	}

	private void OnPreButtonClick()
	{
		Dictionary<int, ConfigDataFengShenRoundInfo> allConfigDataFengShenRoundInfo = ConfigDataLoader.Instance.GetAllConfigDataFengShenRoundInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataFengShenRoundInfo> item in allConfigDataFengShenRoundInfo)
		{
			if (item.Value.NextRoundId == m_roundId)
			{
				num = item.Key;
				break;
			}
		}
		if (num <= 0)
		{
			UpdatePrevNextBtnState(m_roundId);
		}
		else
		{
			UpdatePanel(num);
		}
	}

	private void OnNextButtonClick()
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(m_roundId);
		if (configDataFengShenRoundInfo == null || configDataFengShenRoundInfo.NextRoundId <= 0)
		{
			UpdatePrevNextBtnState(m_roundId);
		}
		else
		{
			UpdatePanel(configDataFengShenRoundInfo.NextRoundId);
		}
	}

	private void UpdatePrevNextBtnState(int p1)
	{
		ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
		bool flag = entryInfo != null && entryInfo.StartRoundId == p1;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1);
		bool flag2 = configDataFengShenRoundInfo != null && configDataFengShenRoundInfo.NextRoundId <= 0;
		m_prevBtn.SetActiveSafely(!flag);
		m_nextBtn.SetActiveSafely(!flag2);
	}
}
