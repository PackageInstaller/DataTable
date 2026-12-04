using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExSlider : Slider, IUGUIEx
{
	public object dynamicData { get; set; }

	public UnityEvent onPointerUp { get; } = new UnityEvent();

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		onPointerUp.Invoke();
	}
}
