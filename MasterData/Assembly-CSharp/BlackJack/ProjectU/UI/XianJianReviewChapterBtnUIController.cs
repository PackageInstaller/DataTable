using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianReviewChapterBtnUIController : UIControllerBase
{
	private ConfigDataWayPointChapterInfo m_chapterConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public bool IsOpen { get; set; }

	public bool IsComplete { get; set; }

	public int ChapterIndex { get; set; }

	public bool IsSelect { get; private set; }

	public ConfigDataWayPointChapterInfo ChapterConf => m_chapterConf;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<XianJianReviewChapterBtnUIController> EventOnClick;

	public void ShowView(ConfigDataWayPointChapterInfo _1, int _1)
	{
		m_chapterConf = _1;
		IsOpen = m_playerContext.GamePlayer._0024cLD(_1.ID);
		IsComplete = m_playerContext.GamePlayer._0024CLD(_1.ID);
		ChapterIndex = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		if (IsOpen)
		{
			IsSelect = _1;
			m_panelState.SetToUIStateExtra(_1 ? "Normal" : "Dark");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	private void ShowInternal()
	{
		m_nameText.text = ConfigDataUtils._0024MGb(m_chapterConf.NameStrKey);
		m_panelState.SetToUIStateExtra(IsOpen ? "Dark" : "UnKnow");
	}

	private void OnButtonClick()
	{
		if (!IsOpen)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampDiaryTip1);
		}
		else if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
