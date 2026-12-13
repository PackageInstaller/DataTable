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

	public void ShowEnterScenario(int _1, Action _1 = null)
	{
		m_enterScenarioUIStateController.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			_1 = null;
			StartCoroutine(DelayHideEnterStory());
		});
	}

	private IEnumerator DelayHideEnterStory()
	{
		yield return null;
		yield return null;
		m_enterScenarioUIStateController.SetActiveSafely(_1: false);
		if (EventonClose != null)
		{
			EventonClose();
		}
	}
}
