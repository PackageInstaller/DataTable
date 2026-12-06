using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ModalBaseDialog : WMBaseDialog
{
	[HideInInspector]
	public string TriggerName = "orignal";

	public override void Update()
	{
		if (TriggerName == "orignal")
		{
			Debug.LogError("未设置_uniqueKey");
		}
		else
		{
			if (!(EventSystem.current.currentSelectedGameObject == null) && !(EventSystem.current.currentSelectedGameObject.name != TriggerName))
			{
				return;
			}
			bool flag = true;
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			while (currentSelectedGameObject != null)
			{
				if (currentSelectedGameObject == gameObject || currentSelectedGameObject.name == "AlertWaitLoading(Clone)")
				{
					flag = false;
					break;
				}
				if (currentSelectedGameObject.name == "SceneAnchor")
				{
					break;
				}
				currentSelectedGameObject = currentSelectedGameObject.transform.parent.gameObject;
			}
			if (!flag)
			{
				return;
			}
			CanvasGroup component = gameObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.DOFade(0f, 0.3f).OnComplete(() =>
				{
					Object.DestroyImmediate(gameObject);
				});
			}
			else
			{
				Object.DestroyImmediate(gameObject);
			}
		}
	}
}
