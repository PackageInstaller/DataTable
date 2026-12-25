using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapEnterSmallScenarioUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enterScenarioUIStateController;

	public event Action EventonClose;

	public void ShowEnterScenario(int p1, Action p2 = null)
	{
		m_enterScenarioUIStateController.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
			p2 = null;
			StartCoroutine(DelayHideEnterStory());
		});
	}

	private IEnumerator DelayHideEnterStory()
	{
		yield return null;
		yield return null;
		m_enterScenarioUIStateController.SetActiveSafely(p2: false);
		if (EventonClose != null)
		{
			EventonClose();
		}
	}
}
