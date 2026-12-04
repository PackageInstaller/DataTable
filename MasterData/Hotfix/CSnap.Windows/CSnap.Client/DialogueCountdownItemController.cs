using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class DialogueCountdownItemController : AUIItemView
{
	public Image sliderImage;

	private float startTime;

	private float totalTime;

	protected override void OnInit()
	{
		totalTime = 0f;
		startTime = 0f;
		AddUpdate();
	}

	public void SetData(float time)
	{
		totalTime = time;
		startTime = Time.time;
	}

	protected override void OnUpdate()
	{
		if (totalTime != 0f && startTime != 0f)
		{
			float fillAmount = (Time.time - startTime) / totalTime;
			sliderImage.fillAmount = fillAmount;
		}
	}

	protected override void OnClose()
	{
		totalTime = 0f;
		startTime = 0f;
		RemoveUpdate();
	}
}
