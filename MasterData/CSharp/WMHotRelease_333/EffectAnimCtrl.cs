using UnityEngine;

public class EffectAnimCtrl : HotBehaviour
{
	public GameObject animStart;

	public float animStartLength = 0.2f;

	public GameObject animLoop;

	private WMTimer _delayPlayLoop;

	private void OnEnable()
	{
		animLoop.SetActive(value: false);
		animStart.SetActive(value: true);
		WMTimer.Cancel(_delayPlayLoop);
		_delayPlayLoop = WMTimer.Delay(animStartLength, () =>
		{
			if (animStart != null)
			{
				animStart.SetActive(value: false);
			}
			if (animLoop != null)
			{
				animLoop.SetActive(value: true);
			}
		});
	}
}
