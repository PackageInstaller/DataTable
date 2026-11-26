using System.Collections;
using UnityEngine;

namespace Lens.Framework.UI;

public class ToggleAnimationController : MonoBehaviour
{
	public LToggle toggle;

	public Animation OnAnimation;

	public Animation OffAnimation;

	private void OnEnable()
	{
		StartCoroutine(DelayBindEvent());
	}

	private IEnumerator DelayBindEvent()
	{
		yield return null;
		if (toggle == null)
		{
			toggle = GetComponent<LToggle>();
			if (toggle == null)
			{
				Debug.LogError("[ToggleAnimationController] LToggle not found.", this);
				yield break;
			}
		}
		toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	private void OnToggleValueChanged(bool isOn)
	{
		Animation animation = (isOn ? OnAnimation : OffAnimation);
		if (animation == null)
		{
			Debug.LogError(isOn ? "[ToggleAnimationController] OnAnimation is null." : "[ToggleAnimationController] OffAnimation is null.", this);
		}
		else
		{
			animation.Play();
		}
	}

	private void OnDisable()
	{
		if (toggle != null)
		{
			toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
		}
	}
}
