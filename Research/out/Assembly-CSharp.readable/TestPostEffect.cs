using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TestPostEffect : MonoBehaviour
{
	private PostProcessVolume mVolume;

	private void Start()
	{
		mVolume = GetComponent<PostProcessVolume>();
	}

	private void Update()
	{
	}

	private void ChangeValue(float p1)
	{
		foreach (PostProcessEffectSettings setting in mVolume.profile.settings)
		{
			if (setting is Bloom)
			{
				(setting as Bloom).intensity.Override(p1);
				break;
			}
		}
	}

	private void ToggleValue(bool p1)
	{
		foreach (PostProcessEffectSettings setting in mVolume.profile.settings)
		{
			if (setting is Bloom)
			{
				setting.enabled.Override(p1);
				break;
			}
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(300f, 300f, 100f, 40f), "111"))
		{
			ChangeValue(50f);
		}
		if (GUI.Button(new Rect(300f, 350f, 100f, 40f), "222"))
		{
			ToggleValue(p1: false);
		}
	}
}
