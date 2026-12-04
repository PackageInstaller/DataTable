using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCADistanceSliderOperator : IUTCAMonoOperator<UTCAShowDistanceParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public Slider slider;

	public Image ColorBlock;

	public float MaxDistanceSlider = 50f;

	public float DistanceSliderRange1 = 0.67f;

	public float DistanceSliderRange2 = 0.33f;

	public Color DistanceColorMax = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	public Color DistanceColor1 = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	public Color DistanceColor2 = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	public float smoothTime = 0.2f;

	private float targetValue;

	private float velocity = 0.05f;

	public void Init()
	{
	}

	public void OperateMono(UTCAShowDistanceParam param)
	{
		targetValue = (MaxDistanceSlider - param.distance) / MaxDistanceSlider;
		ChangeBlockColor();
	}

	public void TickProgress()
	{
		if (!Mathf.Approximately(targetValue, slider.value))
		{
			ChangeBlockColor();
		}
	}

	public void ChangeBlockColor()
	{
		float normalizedValue = slider.normalizedValue;
		if (normalizedValue >= DistanceSliderRange1)
		{
			ColorBlock.color = Color.Lerp(DistanceColor1, DistanceColor2, (normalizedValue - DistanceSliderRange1) / (1f - DistanceSliderRange1));
		}
		else if (normalizedValue >= DistanceSliderRange2)
		{
			ColorBlock.color = Color.Lerp(DistanceColorMax, DistanceColor1, (normalizedValue - DistanceSliderRange2) / (DistanceSliderRange1 - DistanceSliderRange2));
		}
		else
		{
			ColorBlock.color = DistanceColorMax;
		}
	}

	public void Dispose()
	{
		slider = null;
	}

	public void Reset()
	{
	}
}
