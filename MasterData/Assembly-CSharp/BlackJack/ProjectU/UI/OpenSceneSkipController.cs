using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OpenSceneSkipController : MonoBehaviour
{
	public void Start()
	{
		DoSomething();
	}

	private void DoSomething()
	{
	}

	public void OnSkipButtonClick(int p1)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.CommonSkipButtonClick);
	}
}
