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

	public void OnSkipButtonClick(int _1)
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.CommonSkipButtonClick);
	}
}
