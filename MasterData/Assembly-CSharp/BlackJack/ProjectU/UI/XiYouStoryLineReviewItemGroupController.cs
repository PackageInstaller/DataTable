using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouStoryLineReviewItemGroupController : UIControllerBase
{
	public Action<bool> ActionOnUnfoldBtnClick;

	private bool m_isAnySectionCompleted;

	private bool m_currUnfold;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockState;

	[AutoBind("./ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_arrowBtnState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unfoldBtn;

	[AutoBind("./ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./TopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_unfoldBtn.AddClickListener(OnUnfoldBtnClick);
	}

	public void FillInfo(int p1, bool p2)
	{
		m_isAnySectionCompleted = p2;
		m_currUnfold = p2;
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		m_chapterText.text = configDataUnrealSeaInfo.Name;
		m_titleText.SetTextSafely(configDataUnrealSeaInfo.Scenario);
		m_unlockState.SetToUIStateExtra(p2 ? "Normal" : "Locking", p2: true);
		if (p2)
		{
			m_arrowBtnState.SetToUIStateExtra(m_currUnfold ? "Normal" : "Shou");
		}
	}

	public void SwitchUnfoldState(bool p1)
	{
		m_currUnfold = p1;
		m_arrowBtnState.SetToUIStateExtra(p1 ? "Normal" : "Shou");
	}

	private void OnUnfoldBtnClick()
	{
		if (m_isAnySectionCompleted && ActionOnUnfoldBtnClick != null)
		{
			ActionOnUnfoldBtnClick(!m_currUnfold);
		}
	}
}
