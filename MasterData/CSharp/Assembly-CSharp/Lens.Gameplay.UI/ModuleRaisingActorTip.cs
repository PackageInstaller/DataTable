using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleRaisingActorTip : UIModule
{
	protected const string TXT_SPEAKER = "txt_speaker";

	protected const string TXT_CONTENT = "txt_content";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpeaker;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSpeaker = new LTextMeshProUGUIBinderWrap<string>("txt_speaker", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		gameObject.SetActive(value: false);
	}

	public void SetBg(string path)
	{
	}

	public void SetTip(string actorName, string tip, bool show = true, float showTime = 3f)
	{
		m_txtContent.Value = tip;
		m_txtSpeaker.Value = actorName;
		if (show)
		{
			gameObject.SetActive(value: true);
			m_timer.AddTimerOnce("showTimer", OnShowTimer, showTime);
		}
	}

	private void OnShowTimer(float time)
	{
		gameObject.SetActive(value: false);
	}
}
