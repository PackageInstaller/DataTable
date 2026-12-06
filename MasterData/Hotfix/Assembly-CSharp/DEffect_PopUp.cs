using UnityEngine;

public class DEffect_PopUp : MonoBehaviour
{
	public UIWidget popup;

	public UIWidget content;

	private void OnEnable()
	{
		popup.alpha = 0.5f;
		TweenAlpha.Begin(popup.gameObject, 0.3f, 1f);
		popup.gameObject.transform.localScale = Vector3.zero;
		TweenScale.Begin(popup.gameObject, 0.3f, Vector3.one);
		if (content != null)
		{
			content.alpha = 0f;
			TweenAlpha.Begin(content.gameObject, 0.3f, 1f, 0.16f);
		}
	}
}
