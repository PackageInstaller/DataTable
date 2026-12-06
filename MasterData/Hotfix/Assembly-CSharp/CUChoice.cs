using Framework.Helper;
using UnityEngine;
using UnityEngine.UI;

public class CUChoice : MonoBehaviour
{
	public Text uText;

	private static int _globalIndex = 1;

	private int _index = -1;

	private float _showBegin;

	private void OnEnable()
	{
		_index = _globalIndex++;
		_showBegin = Time.realtimeSinceStartup;
	}

	private void OnDisable()
	{
		_globalIndex = 1;
		_index = -1;
	}

	public void CB_Choose()
	{
		if (_index > 0 && uText != null && !uText.text.IsNullOrEmpty())
		{
			Singleton<ScenarioManager>.Get().NowPlayingScenarioName.IsNullOrEmpty();
		}
	}
}
