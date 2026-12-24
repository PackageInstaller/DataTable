[Serializable]
[VolumeComponentMenuForRenderPipeline("VGame/RadiaBlur", new Type[] { typeof(UniversalRenderPipeline) })]
public class RadialBlur : VolumeComponent, IPostProcessComponent
{
	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("Sets the amount to which the screen is blurred away from the center point. Default is 0.0.")]
	public MinFloatParameter intensity = new MinFloatParameter(0f, 0f);

	[Tooltip("Sets the Radial Blur Center Point. Measured in Screen Half-Widths. Screen center is [0.0, 0.0]. Default is [0.0, 0.0]")]
	public Vector2Parameter center = new Vector2Parameter(Vector2.zero);

	[Tooltip("The higher this value, the further out the blur will start. Default is 0.1")]
	public MinFloatParameter delay = new MinFloatParameter(0.1f, 0f);

	[Tooltip("Control the quality of the effect. Higher values are more computationally expensive but can provide smoother results.")]
	public ClampedIntParameter numberOfSamples = new ClampedIntParameter(16, 4, 64);

	public float GetIntensity()
	{
		if (WrappersManagerImpl.IsPatched(99))
		{
			return WrappersManagerImpl.GetPatch(99).__Gen_Wrap_7(this);
		}
		return intensity.GetValue<float>();
	}

	public Vector2 GetCenter()
	{
		if (WrappersManagerImpl.IsPatched(100))
		{
			return WrappersManagerImpl.GetPatch(100).__Gen_Wrap_26(this);
		}
		return center.GetValue<Vector2>();
	}

	public float GetDelay()
	{
		if (WrappersManagerImpl.IsPatched(101))
		{
			return WrappersManagerImpl.GetPatch(101).__Gen_Wrap_7(this);
		}
		return delay.GetValue<float>();
	}

	public int GetSampleCount()
	{
		if (WrappersManagerImpl.IsPatched(102))
		{
			return WrappersManagerImpl.GetPatch(102).__Gen_Wrap_12(this);
		}
		return numberOfSamples.GetValue<int>();
	}

	public void SetIntensity(float intensity)
	{
		if (WrappersManagerImpl.IsPatched(103))
		{
			WrappersManagerImpl.GetPatch(103).__Gen_Wrap_13(this, intensity);
			return;
		}
		this.intensity.overrideState = true;
		this.intensity.value = intensity;
	}

	public void SetSampleCount(int sampleCount)
	{
		if (WrappersManagerImpl.IsPatched(104))
		{
			WrappersManagerImpl.GetPatch(104).__Gen_Wrap_14(this, sampleCount);
			return;
		}
		numberOfSamples.overrideState = true;
		numberOfSamples.value = sampleCount;
	}

	public void SetDelay(float delay)
	{
		if (WrappersManagerImpl.IsPatched(105))
		{
			WrappersManagerImpl.GetPatch(105).__Gen_Wrap_13(this, delay);
			return;
		}
		this.delay.overrideState = true;
		this.delay.value = delay;
	}

	public void SetCenter(Vector2 center)
	{
		if (WrappersManagerImpl.IsPatched(106))
		{
			WrappersManagerImpl.GetPatch(106).__Gen_Wrap_27(this, center);
			return;
		}
		this.center.overrideState = true;
		this.center.value = center;
	}

	public void SetCenterFromScreenPoint(Vector2 screenPoint)
	{
		if (WrappersManagerImpl.IsPatched(107))
		{
			WrappersManagerImpl.GetPatch(107).__Gen_Wrap_27(this, screenPoint);
			return;
		}
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		Vector2 vector2 = screenPoint / vector;
		Vector2 vector3 = Vector2.one - vector2 * new Vector2(2f, 2f);
		SetCenter(vector3);
	}

	public bool IsActive()
	{
		if (WrappersManagerImpl.IsPatched(108))
		{
			return WrappersManagerImpl.GetPatch(108).__Gen_Wrap_0(this);
		}
		return intensity.value > 0f;
	}

	public bool IsTileCompatible()
	{
		if (WrappersManagerImpl.IsPatched(109))
		{
			return WrappersManagerImpl.GetPatch(109).__Gen_Wrap_0(this);
		}
		return false;
	}
}
