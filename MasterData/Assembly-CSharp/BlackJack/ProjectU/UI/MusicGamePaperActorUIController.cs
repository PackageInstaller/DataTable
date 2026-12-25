using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MusicGamePaperActorUIController : UIControllerBase
{
	[AutoBind("./People", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_paperActorRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show()
	{
		m_paperActorRoot.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void Hide(bool p1)
	{
		if (!m_paperActorRoot.gameObject.activeSelf)
		{
			return;
		}
		string text = "close";
		if (p1)
		{
			UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_paperActorRoot, text)).Start((UIProcess uIProcess, bool flag) =>
			{
				m_paperActorRoot.gameObject.SetActive(value: false);
			});
		}
		else
		{
			m_paperActorRoot.gameObject.SetActive(value: false);
			m_paperActorRoot.SetToUIStateExtra(text, p2: true);
		}
	}
}
