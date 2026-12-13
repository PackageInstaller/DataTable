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

	public void UpdateView(int _1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		UpdateChapterInfo(configDataWayPointChapterInfo);
		UpdatePerotry(configDataWayPointChapterInfo);
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024kGb(configDataWayPointChapterInfo.PeotryStrKey)))
		{
			m_mainStateCtrl.SetToUIStateExtra("PoetryShow", _1: false, _1: true, (bool flag) =>
			{
				if (flag)
				{
					AudioPlayUtility.PlayUIMusic("BGM_WorldMap_ZhangJieKaiQi");
					ShowStoryAni(_1: false);
				}
			});
		}
		else
		{
			AudioPlayUtility.PlayUIMusic("BGM_WorldMap_ZhangJieKaiQi");
			ShowStoryAni(_1: false);
		}
	}

	private void ShowStoryAni(bool _1)
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.EnterScenario_PeotryEnd);
		m_mainStateCtrl.SetToUIStateExtra("StoryShow", _1: false, _1: true, OnShowEnd);
	}

	private void OnShowEnd(bool _1)
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}

	public void UpdatePerotry(ConfigDataWayPointChapterInfo _1)
	{
		if (_1 != null)
		{
			string[] array = ConfigDataUtils._0024kGb(_1.PeotryStrKey).Split('|');
			SetSinleText(m_lineText1, 0, array);
			SetSinleText(m_lineText2, 1, array);
			SetSinleText(m_lineText3, 2, array);
			SetSinleText(m_lineText4, 3, array);
		}
	}

	private void UpdateChapterInfo(ConfigDataWayPointChapterInfo _1)
	{
		if (_1 != null)
		{
			m_chapterText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			m_nameText.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
			SetSingleSprite(m_iconImage1, _1.ChapterIcon1);
			SetSingleSprite(m_iconImage2, _1.ChapterIcon2);
			SetSingleSprite(m_iconImage3, _1.ChapterIcon3);
			SetSingleSprite(m_iconImage4, _1.ChapterIcon4);
		}
	}

	private void SetSinleText(Text _1, int _1, string[] _1)
	{
		if (_1 < _1.Length)
		{
			_1.text = _1[_1];
		}
		else
		{
			_1.text = "";
		}
	}

	private void SetSingleSprite(Image _1, string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			_1.sprite = AssetUtility.GetSprite(_1);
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
				ShowStoryAni(_1: false);
			}
			else
			{
				OnShowEnd(_1: false);
			}
		}
	}
}
