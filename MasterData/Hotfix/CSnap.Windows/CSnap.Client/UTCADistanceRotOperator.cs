using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCADistanceRotOperator : IUTCAMonoOperator<UTCAShowDistanceParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public RectTransform center;

	public Image ColorBlock;

	public float MaxDistanceSlider = 50f;

	public float DistanceSliderRange1 = 0.67f;

	public float DistanceSliderRange2 = 0.33f;

	public Color DistanceColorMax = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	public Color DistanceColor1 = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	public Color DistanceColor2 = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	public float RotMax = 39f;

	public float RotMin = -39f;

	public float smoothTime = 0.2f;

	private float targetValue;

	private float percet;

	private float velocity = 0.05f;

	public void Init()
	{
	}

	public void TickProgress()
	{
		if (!Mathf.Approximately(targetValue, percet))
		{
			percet = Mathf.SmoothDamp(percet, targetValue, ref velocity, smoothTime);
			float z = Mathf.Lerp(RotMax, RotMin, percet);
			center.localEulerAngles = new Vector3(0f, 0f, z);
			ChangeBlockColor(1f - percet);
		}
	}

	public void OperateMono(UTCAShowDistanceParam param)
	{
		targetValue = param.distance / MaxDistanceSlider;
	}

	public void ChangeBlockColor(float normalizedValue)
	{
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
	}

	public void Reset()
	{
	}
}
