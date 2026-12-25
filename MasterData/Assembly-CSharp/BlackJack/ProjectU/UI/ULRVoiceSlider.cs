using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRVoiceSlider : Slider
{
	public event Action EventOnPointDown;

	public event Action EventOnPointUp;

	public override void OnPointerDown(PointerEventData p1)
	{
		base.OnPointerDown(p1);
		Debug.Log("ULRVoiceSlider.OnPointerDown");
		if (EventOnPointDown != null)
		{
			EventOnPointDown();
		}
	}

	public override void OnPointerUp(PointerEventData p1)
	{
		Debug.Log("ULRVoiceSlider.OnPointerUp");
		base.OnPointerUp(p1);
		if (EventOnPointUp != null)
		{
			EventOnPointUp();
		}
	}
}
