using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapEnterScenarioUIController : UIControllerBase
{
	public Action actionOnEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./PoetryGroup/Line4Mask/LineText4", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_lineText4;

	[AutoBind("./PoetryGroup/Line3Mask/LineText3", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_lineText3;

	[AutoBind("./PoetryGroup/Line2Mask/LineText2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_lineText2;

	[AutoBind("./PoetryGroup/Line1Mask/LineText1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_lineText1;

	[AutoBind("./IconGroup/IconImage3", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage3;

	[AutoBind("./IconGroup/IconImage1", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage1;

	[AutoBind("./IconGroup/IconImage2", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage2;

	[AutoBind("./IconGroup/IconImage4", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage4;

	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_skipButton;

	public void UpdateView(int p1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1);
		UpdateChapterInfo(configDataWayPointChapterInfo);
		UpdatePerotry(configDataWayPointChapterInfo);
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024Shb(configDataWayPointChapterInfo.PeotryStrKey)))
		{
			m_mainStateCtrl.SetToUIStateExtra("PoetryShow", p2: false, p3: true, (bool flag) =>
			{
				if (flag)
				{
					AudioPlayUtility.PlayUIMusic("BGM_WorldMap_ZhangJieKaiQi");
					ShowStoryAni(p1: false);
				}
			});
		}
		else
		{
			AudioPlayUtility.PlayUIMusic("BGM_WorldMap_ZhangJieKaiQi");
			ShowStoryAni(p1: false);
		}
	}

	private void ShowStoryAni(bool p1)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.EnterScenario_PeotryEnd);
		m_mainStateCtrl.SetToUIStateExtra("StoryShow", p2: false, p3: true, OnShowEnd);
	}

	private void OnShowEnd(bool p1)
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}

	public void UpdatePerotry(ConfigDataWayPointChapterInfo p1)
	{
		if (p1 != null)
		{
			string[] p2 = ConfigDataUtils._0024Shb(p1.PeotryStrKey).Split('|');
			SetSinleText(m_lineText1, 0, p2);
			SetSinleText(m_lineText2, 1, p2);
			SetSinleText(m_lineText3, 2, p2);
			SetSinleText(m_lineText4, 3, p2);
		}
	}

	private void UpdateChapterInfo(ConfigDataWayPointChapterInfo p1)
	{
		if (p1 != null)
		{
			m_chapterText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			m_nameText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
			SetSingleSprite(m_iconImage1, p1.ChapterIcon1);
			SetSingleSprite(m_iconImage2, p1.ChapterIcon2);
			SetSingleSprite(m_iconImage3, p1.ChapterIcon3);
			SetSingleSprite(m_iconImage4, p1.ChapterIcon4);
		}
	}

	private void SetSinleText(Text p1, int p2, string[] p3)
	{
		if (p2 < p3.Length)
		{
			p1.text = p3[p2];
		}
		else
		{
			p1.text = "";
		}
	}

	private void SetSingleSprite(Image p1, string p2)
	{
		if (!string.IsNullOrEmpty(p2))
		{
			p1.sprite = AssetUtility.GetSprite(p2);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skipButton.onClick.AddListener(OnSkipCb);
	}

	private void OnSkipCb()
	{
		if (m_mainStateCtrl.GetCurrentUIState() != null)
		{
			if (m_mainStateCtrl.GetCurrentUIState().StateName == "PoetryShow")
			{
				ShowStoryAni(p1: false);
			}
			else
			{
				OnShowEnd(p1: false);
			}
		}
	}
}
