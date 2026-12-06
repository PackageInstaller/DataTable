using UnityEngine;

[ExecuteInEditMode]
public class CameraPathSpeedList : CameraPathPointList
{
	public enum Interpolation
	{
		None,
		Linear,
		SmoothStep
	}

	public Interpolation interpolation = Interpolation.SmoothStep;

	[SerializeField]
	private bool _enabled = true;

	public new CameraPathSpeed this[int index] => (CameraPathSpeed)base[index];

	public bool listEnabled
	{
		get
		{
			if (_enabled)
			{
				return realNumberOfPoints > 0;
			}
			return false;
		}
		set
		{
			_enabled = value;
		}
	}

	private void OnEnable()
	{
		hideFlags = HideFlags.HideInInspector;
	}

	public override void Init(CameraPath _cameraPath)
	{
		if (!initialised)
		{
			pointTypeName = "Speed";
			base.Init(_cameraPath);
		}
	}

	public void AddSpeedPoint(CameraPathControlPoint atPoint)
	{
		CameraPathSpeed cameraPathSpeed = gameObject.AddComponent<CameraPathSpeed>();
		cameraPathSpeed.hideFlags = HideFlags.HideInInspector;
		AddPoint(cameraPathSpeed, atPoint);
		RecalculatePoints();
	}

	public CameraPathSpeed AddSpeedPoint(CameraPathControlPoint curvePointA, CameraPathControlPoint curvePointB, float curvePercetage)
	{
		CameraPathSpeed cameraPathSpeed = gameObject.AddComponent<CameraPathSpeed>();
		cameraPathSpeed.hideFlags = HideFlags.HideInInspector;
		AddPoint(cameraPathSpeed, curvePointA, curvePointB, Mathf.Clamp01(curvePercetage));
		RecalculatePoints();
		return cameraPathSpeed;
	}

	public float GetLowesetSpeed()
	{
		float num = float.PositiveInfinity;
		int num2 = numberOfPoints;
		for (int i = 0; i < num2; i++)
		{
			if (this[i].speed < num)
			{
				num = this[i].speed;
			}
		}
		return num;
	}

	public float GetSpeed(float percentage)
	{
		if (realNumberOfPoints < 2)
		{
			if (realNumberOfPoints == 1)
			{
				return this[0].speed;
			}
			return 0f;
		}
		if (percentage >= 1f)
		{
			return ((CameraPathSpeed)GetPoint(realNumberOfPoints - 1)).speed;
		}
		percentage = Mathf.Clamp(percentage, 0f, 0.999f);
		return interpolation switch
		{
			Interpolation.SmoothStep => SmoothStepInterpolation(percentage), 
			Interpolation.Linear => LinearInterpolation(percentage), 
			Interpolation.None => ((CameraPathSpeed)GetPoint(GetNextPointIndex(percentage))).speed, 
			_ => LinearInterpolation(percentage), 
		};
	}

	private float LinearInterpolation(float percentage)
	{
		int lastPointIndex = GetLastPointIndex(percentage);
		CameraPathSpeed cameraPathSpeed = (CameraPathSpeed)GetPoint(lastPointIndex);
		CameraPathSpeed cameraPathSpeed2 = (CameraPathSpeed)GetPoint(lastPointIndex + 1);
		if (percentage < cameraPathSpeed.percent)
		{
			return cameraPathSpeed.speed;
		}
		if (percentage > cameraPathSpeed2.percent)
		{
			return cameraPathSpeed2.speed;
		}
		float percent = cameraPathSpeed.percent;
		float num = cameraPathSpeed2.percent;
		if (percent > num)
		{
			num++;
		}
		float num2 = num - percent;
		float t = (percentage - percent) / num2;
		return Mathf.Lerp(cameraPathSpeed.speed, cameraPathSpeed2.speed, t);
	}

	private float SmoothStepInterpolation(float percentage)
	{
		int lastPointIndex = GetLastPointIndex(percentage);
		CameraPathSpeed cameraPathSpeed = (CameraPathSpeed)GetPoint(lastPointIndex);
		CameraPathSpeed cameraPathSpeed2 = (CameraPathSpeed)GetPoint(lastPointIndex + 1);
		if (percentage < cameraPathSpeed.percent)
		{
			return cameraPathSpeed.speed;
		}
		if (percentage > cameraPathSpeed2.percent)
		{
			return cameraPathSpeed2.speed;
		}
		float percent = cameraPathSpeed.percent;
		float num = cameraPathSpeed2.percent;
		if (percent > num)
		{
			num++;
		}
		float num2 = num - percent;
		float val = (percentage - percent) / num2;
		return Mathf.Lerp(cameraPathSpeed.speed, cameraPathSpeed2.speed, CPMath.SmoothStep(val));
	}
}
