using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FunctionDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part1;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part2;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part3;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part4;

	[AutoBind("./Detail/GraphicButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_graphicButton;

	[AutoBind("./Detail/GraphicButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_graphicButtonStateCtrl;

	public void UpdatView(GameFunctionType p1)
	{
		gameObject.SetActive(value: true);
		m_stateCtrl.SetToUIStateExtra("Show");
		ConfigDataExplainDescription functionExplainConfig = FunctionDescUITask.GetFunctionExplainConfig(p1);
		string p2 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Name1StrKey) : string.Empty);
		string p3 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Desc1StrKey) : string.Empty);
		string p4 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Name2StrKey) : string.Empty);
		string p5 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Desc2StrKey) : string.Empty);
		string p6 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Name3StrKey) : string.Empty);
		string p7 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Desc3StrKey) : string.Empty);
		string p8 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Name4StrKey) : string.Empty);
		string p9 = ((functionExplainConfig != null) ? ConfigDataUtils._0024Shb(functionExplainConfig.Desc4StrKey) : string.Empty);
		UpdateViewImp(p2, p3, p4, p5, p6, p7, p8, p9, (functionExplainConfig != null) ? new List<int>(functionExplainConfig.GuideGraphicIdList) : null);
	}

	public void UpdatView(ConfigDataOperationalActivityDescription p1)
	{
		gameObject.SetActive(value: true);
		m_stateCtrl.SetToUIStateExtra("Show");
		string p2 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Name1StrKey) : string.Empty);
		string p3 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Desc1StrKey) : string.Empty);
		string p4 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Name2StrKey) : string.Empty);
		string p5 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Desc2StrKey) : string.Empty);
		string p6 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Name3StrKey) : string.Empty);
		string p7 = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.Desc3StrKey) : string.Empty);
		UpdateViewImp(p2, p3, p4, p5, p6, p7, "", "", (p1 != null) ? new List<int>(p1.GuideGraphicIdList) : null);
	}

	public void UpdateView(ConfigDataCardContentDescription p1, UnityAction<string, string> p2 = null)
	{
		m_part1.SetActiveSafely(p2: false);
		m_part2.SetActiveSafely(p2: false);
		m_part3.SetActiveSafely(p2: false);
		m_part4.SetActiveSafely(p2: false);
		m_graphicButton.SetActiveSafely(p2: false);
		if (!string.IsNullOrEmpty(p1.Name1) || !string.IsNullOrEmpty(p1.Desc1))
		{
			m_part1.SetActiveSafely(p2: true);
			m_part1.transform.Find("TitleText").GetComponent<Text>().text = p1.Name1;
			UnderscoreLinkText component = m_part1.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component.SetContentText(p1.Desc1);
			component.OnLinkClick.RemoveAllListeners();
			component.OnLinkClick.AddListener(p2);
			m_part1.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		if (!string.IsNullOrEmpty(p1.Name2) || !string.IsNullOrEmpty(p1.Desc2))
		{
			m_part2.SetActiveSafely(p2: true);
			m_part2.transform.Find("TitleText").GetComponent<Text>().text = p1.Name2;
			UnderscoreLinkText component2 = m_part2.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component2.SetContentText(p1.Desc2);
			component2.OnLinkClick.RemoveAllListeners();
			component2.OnLinkClick.AddListener(p2);
			m_part2.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		if (!string.IsNullOrEmpty(p1.Name3) || !string.IsNullOrEmpty(p1.Desc3))
		{
			m_part3.SetActiveSafely(p2: true);
			m_part3.transform.Find("TitleText").GetComponent<Text>().text = p1.Name3;
			UnderscoreLinkText component3 = m_part3.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component3.SetContentText(p1.Desc3);
			component3.OnLinkClick.RemoveAllListeners();
			component3.OnLinkClick.AddListener(p2);
			m_part3.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		m_stateCtrl.SetToUIStateExtra("ShowCard");
	}

	private void UpdateViewImp(string p1, string p2, string p3, string p4, string p5, string p6, string p7 = "", string p8 = "", List<int> p9 = null)
	{
		m_part1.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", p2: true);
		m_part2.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", p2: true);
		m_part3.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", p2: true);
		m_part4.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", p2: true);
		m_part1.transform.Find("TitleText").GetComponent<Text>().text = p1;
		m_part1.transform.Find("DescText").GetComponent<Text>().text = p2;
		m_part2.transform.Find("TitleText").GetComponent<Text>().text = p3;
		m_part2.transform.Find("DescText").GetComponent<Text>().text = p4;
		m_part3.transform.Find("TitleText").GetComponent<Text>().text = p5;
		m_part3.transform.Find("DescText").GetComponent<Text>().text = p6;
		m_part4.transform.Find("TitleText").GetComponent<Text>().text = p7;
		m_part4.transform.Find("DescText").GetComponent<Text>().text = p8;
		m_part1.transform.Find("DropRateText").SetActiveSafely(p2: false);
		m_part1.transform.Find("RewardTitleText").SetActiveSafely(p2: false);
		m_part1.transform.Find("ItemGroup").SetActiveSafely(p2: false);
		m_part2.transform.Find("DropRateText").SetActiveSafely(p2: false);
		m_part2.transform.Find("RewardTitleText").SetActiveSafely(p2: false);
		m_part2.transform.Find("ItemGroup").SetActiveSafely(p2: false);
		m_part3.transform.Find("DropRateText").SetActiveSafely(p2: false);
		m_part3.transform.Find("RewardTitleText").SetActiveSafely(p2: false);
		m_part3.transform.Find("ItemGroup").SetActiveSafely(p2: false);
		m_part4.transform.Find("DropRateText").SetActiveSafely(p2: false);
		m_part4.transform.Find("RewardTitleText").SetActiveSafely(p2: false);
		m_part4.transform.Find("ItemGroup").SetActiveSafely(p2: false);
		m_part1.transform.Find("TitleText").SetActiveSafely(p2: true);
		m_part1.transform.Find("DescText").SetActiveSafely(p2: true);
		m_part2.transform.Find("TitleText").SetActiveSafely(p2: true);
		m_part2.transform.Find("DescText").SetActiveSafely(p2: true);
		m_part3.transform.Find("TitleText").SetActiveSafely(p2: true);
		m_part3.transform.Find("DescText").SetActiveSafely(p2: true);
		m_part4.transform.Find("TitleText").SetActiveSafely(p2: true);
		m_part4.transform.Find("DescText").SetActiveSafely(p2: true);
		m_part1.SetActiveSafely(!string.IsNullOrEmpty(p1) && !string.IsNullOrEmpty(p2));
		m_part2.SetActiveSafely(!string.IsNullOrEmpty(p3) && !string.IsNullOrEmpty(p4));
		m_part3.SetActiveSafely(!string.IsNullOrEmpty(p5) && !string.IsNullOrEmpty(p6));
		m_part4.SetActiveSafely(!string.IsNullOrEmpty(p7) && !string.IsNullOrEmpty(p8));
		bool flag = p9 != null && p9.Count > 0;
		m_graphicButtonStateCtrl.SetToUIStateExtra(flag ? "Show" : "Close", !flag);
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_graphicButtonStateCtrl, "Close", !m_graphicButton.gameObject.activeSelf, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}
}
