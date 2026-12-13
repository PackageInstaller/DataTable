using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRVoiceSlider : Slider
{
	public event Action EventOnPointDown;

	public event Action EventOnPointUp;

	public override void OnPointerDown(PointerEventData _1)
	{
		base.OnPointerDown(_1);
		Debug.Log("ULRVoiceSlider.OnPointerDown");
		if (EventOnPointDown != null)
		{
			EventOnPointDown();
		}
	}

	public override void OnPointerUp(PointerEventData _1)
	{
		Debug.Log("ULRVoiceSlider.OnPointerUp");
		base.OnPointerUp(_1);
		if (EventOnPointUp != null)
		{
			EventOnPointUp();
		}
	}
}
