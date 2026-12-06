using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class CloneSceneCharacterLight : MonoBehaviour
{
	private void Start()
	{
		Light component = GetComponent<Light>();
		if (component != null && MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight != null)
		{
			component.color = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight.color;
			component.intensity = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight.intensity;
		}
	}
}
