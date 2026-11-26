using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Module;

public class CellMapAbbysNewsInfo : UIModule
{
	private const string TEXT_TITLENAME = "text_titleName";

	private const string TEXT_CONTENT = "text_content";

	private const string GO_STAR = "go_star";

	private LTextMeshProUGUIBinderWrap<string> m_textTitleName;

	private LTextMeshProUGUIBinderWrap<string> m_textContent;

	private GameObjectBinderWrapBool m_goStar;

	private const string TIMER_COUNTDOWN = "TIMER_COUNTDOWN";

	private AbbysStore m_abbysStore;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textTitleName = new LTextMeshProUGUIBinderWrap<string>("text_titleName", bind);
		m_textContent = new LTextMeshProUGUIBinderWrap<string>("text_content", bind);
		m_goStar = new GameObjectBinderWrapBool("go_star", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		m_timer.Destroy();
	}

	internal void RefreshNews(MapAbbysNewsTitleEnum type, string title, string content)
	{
		m_textTitleName.Value = title;
		m_goStar.Value = type == MapAbbysNewsTitleEnum.RewardStarNum;
		if (type == MapAbbysNewsTitleEnum.TimeRemaining)
		{
			RefreshRotation();
		}
		else
		{
			m_textContent.Value = content;
		}
	}

	private void RefreshRotation()
	{
		RefreshCountDownTime(0f);
		if (m_timer.FindTimer("TIMER_COUNTDOWN"))
		{
			m_timer.RemoveTimer("TIMER_COUNTDOWN");
		}
		m_timer.AddTimer("TIMER_COUNTDOWN", RefreshCountDownTime, 1f);
	}

	private void RefreshCountDownTime(float deltaTime)
	{
		string rotateModeTimeStr = m_abbysStore.GetRotateModeTimeStr(isLimit: false);
		if (string.IsNullOrEmpty(rotateModeTimeStr) && m_timer.FindTimer("TIMER_COUNTDOWN"))
		{
			m_timer.RemoveTimer("TIMER_COUNTDOWN");
		}
		m_textContent.Value = rotateModeTimeStr;
	}
}
