using UnityEngine;

namespace CSnap.Client;

public class UIAnimSwitch : MonoBehaviour
{
	private Animator animator;

	private UIDoTween uiDotween;

	private void Awake()
	{
		animator = GetComponent<Animator>();
		uiDotween = GetComponent<UIDoTween>();
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			if (animator != null)
			{
				animator.enabled = false;
			}
			if (uiDotween != null)
			{
				uiDotween.enabled = true;
			}
		}
		else
		{
			if (animator != null)
			{
				animator.enabled = true;
			}
			if (uiDotween != null)
			{
				uiDotween.enabled = false;
			}
		}
	}
}
