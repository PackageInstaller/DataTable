using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CSnap.Client;

public class DragGrid : UIComponentBase
{
	public Image slotImage;

	public bool isDragImage;

	public UnityEvent<GameObject> OnDragInto = new UnityEvent<GameObject>();

	public UnityEvent<GameObject> OnDragEnter = new UnityEvent<GameObject>();

	public UnityEvent<GameObject> OnDragExit = new UnityEvent<GameObject>();

	public UnityEvent<object> callback;

	public UnityEvent<object> enterCallback;

	public UnityEvent<object> exitCallback;

	public bool triggerDragEnter;

	public bool triggerDragExit;

	public virtual void DoDragInto(GameObject obj)
	{
		OnDragInto?.Invoke(obj);
	}

	public virtual void DoDragEnter(GameObject obj)
	{
		OnDragEnter?.Invoke(obj);
	}

	public virtual void DoDragExit(GameObject obj)
	{
		if (triggerDragExit)
		{
			OnDragExit?.Invoke(obj);
		}
	}

	public void ChangeImage(Image _image)
	{
		if (isDragImage)
		{
			slotImage.sprite = _image.sprite;
			slotImage.GetComponent<RectTransform>().sizeDelta = _image.GetComponent<RectTransform>().sizeDelta;
		}
	}
}
