using System;
using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Collections;

namespace UnityEngine.Rendering.Azur;

public class WeatherMotionElement : WeatherBaseModule, IManualUpdate
{
	[Serializable]
	public class MotionElementSetting : FunctionSetting
	{
		[SerializeField]
		[NonReorderable]
		public List<RenderElement> elements = new List<RenderElement>();

		public List<RenderField> renderFields = new List<RenderField>();

		public RenderTextureFormat texureFormat = RenderTextureFormat.ARGBHalf;

		public int textureWidth = 512;

		public int textureHeight = 512;

		public bool useRenderTextureArray = true;

		public float elementIntensityMaster = 1f;
	}

	[Serializable]
	public class MotionElementInput : FunctionInput
	{
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve elementIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve elementFadeValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, -5f, 1f, 10f)]
		public AnimationCurve elementValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve mainTexColorMinValue = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0f, 0f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve mainTexColorMaxValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Header("Interaction")]
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve motionPower = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 1f)]
		public AnimationCurve invertMode = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Header("Advanced")]
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseScaleValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseSpeedValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseIntensityValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 1f)]
		public AnimationCurve noiseMinValue = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, 0f, 1f, 1f)]
		public AnimationCurve noiseMaxValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			MotionElementOutput obj = output as MotionElementOutput;
			obj.elementValue = elementValue.Evaluate(animTime);
			obj.elementIntensity = elementIntensity.Evaluate(animTime);
			obj.elementFadeValue = elementFadeValue.Evaluate(animTime);
			obj.mainTexColorMinValue = mainTexColorMinValue.Evaluate(animTime);
			obj.mainTexColorMaxValue = mainTexColorMaxValue.Evaluate(animTime);
			obj.motionPower = motionPower.Evaluate(animTime);
			obj.invertMode = invertMode.Evaluate(animTime);
			obj.noiseScaleValue = noiseScaleValue.Evaluate(animTime);
			obj.noiseSpeedValue = noiseSpeedValue.Evaluate(animTime);
			obj.noiseIntensityValue = noiseIntensityValue.Evaluate(animTime);
			obj.noiseMinValue = noiseMinValue.Evaluate(animTime);
			obj.noiseMaxValue = noiseMaxValue.Evaluate(animTime);
		}
	}

	[Serializable]
	public class MotionElementOutput : FunctionOutput
	{
		public float elementIntensity;

		public float elementFadeValue;

		public float elementValue;

		public float mainTexColorMinValue;

		public float mainTexColorMaxValue;

		public float motionPower;

		public float invertMode;

		public float noiseScaleValue;

		public float noiseSpeedValue;

		public float noiseIntensityValue;

		public float noiseMinValue;

		public float noiseMaxValue;

		private readonly int _ElementValue = Shader.PropertyToID("_ElementValue");

		private readonly int _ElementIntensity = Shader.PropertyToID("_ElementIntensity");

		private readonly int _ElementFadeValue = Shader.PropertyToID("_ElementFadeValue");

		private readonly int _MotionPower = Shader.PropertyToID("_MotionPower");

		private readonly int _InvertMode = Shader.PropertyToID("_InvertMode");

		private readonly int _NoiseScaleValue = Shader.PropertyToID("_NoiseScaleValue");

		private readonly int _NoiseSpeedValue = Shader.PropertyToID("_NoiseSpeedValue");

		private readonly int _NoiseIntensityValue = Shader.PropertyToID("_NoiseIntensityValue");

		private readonly int _NoiseMinValue = Shader.PropertyToID("_NoiseMinValue");

		private readonly int _NoiseMaxValue = Shader.PropertyToID("_NoiseMaxValue");

		private readonly int _EdgeFadeWidth = Shader.PropertyToID("_EdgeFadeWidth");

		private readonly int _EdgeMinStrength = Shader.PropertyToID("_EdgeMinStrength");

		private readonly int _ElementWorldPos = Shader.PropertyToID("_ElementWorldPos");

		public override void Mul(float mul)
		{
			elementValue *= mul;
			elementIntensity *= mul;
			elementFadeValue *= mul;
			mainTexColorMinValue *= mul;
			mainTexColorMaxValue *= mul;
			motionPower *= mul;
			invertMode *= mul;
			noiseScaleValue *= mul;
			noiseSpeedValue *= mul;
			noiseIntensityValue *= mul;
			noiseMinValue *= mul;
			noiseMaxValue *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			MotionElementOutput motionElementOutput = output as MotionElementOutput;
			elementValue += motionElementOutput.elementValue * weight;
			elementIntensity += motionElementOutput.elementIntensity * weight;
			elementFadeValue += motionElementOutput.elementFadeValue * weight;
			mainTexColorMinValue += motionElementOutput.mainTexColorMinValue * weight;
			mainTexColorMaxValue += motionElementOutput.mainTexColorMaxValue * weight;
			motionPower += motionElementOutput.motionPower * weight;
			invertMode += motionElementOutput.invertMode * weight;
			noiseScaleValue += motionElementOutput.noiseScaleValue * weight;
			noiseSpeedValue += motionElementOutput.noiseSpeedValue * weight;
			noiseIntensityValue += motionElementOutput.noiseIntensityValue * weight;
			noiseMinValue += motionElementOutput.noiseMinValue * weight;
			noiseMaxValue += motionElementOutput.noiseMaxValue * weight;
		}

		public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
		{
			if (RealWeatherController.DisableWeatherMotion)
			{
				return;
			}
			MotionElementSetting motionElementSetting = setting as MotionElementSetting;
			SettingUtility.GetResolutionData();
			elementIntensity *= motionElementSetting.elementIntensityMaster;
			if (isNull)
			{
				for (int i = 0; i < motionElementSetting.elements.Count; i++)
				{
					motionElementSetting.elements.get_Item(i).enabled = false;
				}
				return;
			}
			for (int j = 0; j < motionElementSetting.elements.Count; j++)
			{
				RenderElement renderElement = motionElementSetting.elements.get_Item(j);
				if ((object)renderElement != null)
				{
					renderElement.enabled = true;
					MaterialPropertyBlock propertyBlock = renderElement.propertyBlock;
					if (propertyBlock != null)
					{
						propertyBlock.SetFloat(_ElementValue, elementValue);
						propertyBlock.SetFloat(_MotionPower, motionPower);
						propertyBlock.SetFloat(_InvertMode, invertMode);
						propertyBlock.SetFloat(_NoiseScaleValue, noiseScaleValue);
						propertyBlock.SetFloat(_NoiseSpeedValue, noiseSpeedValue);
						propertyBlock.SetFloat(_NoiseIntensityValue, noiseIntensityValue);
						propertyBlock.SetFloat(_NoiseMinValue, noiseMinValue);
						propertyBlock.SetFloat(_NoiseMaxValue, noiseMaxValue);
					}
				}
			}
		}
	}

	[Serializable]
	public class MotionElementTheme : FunctionTheme
	{
		[SerializeField]
		private MotionElementInput m_input = new MotionElementInput();

		[SerializeField]
		private MotionElementOutput m_output = new MotionElementOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[SerializeField]
	public MotionElementSetting m_setting = new MotionElementSetting();

	[SerializeField]
	private MotionElementOutput m_output = new MotionElementOutput();

	[SerializeField]
	[NonReorderable]
	private List<MotionElementTheme> m_themes = new List<MotionElementTheme>();

	private MotionRenderField m_childField;

	private MotionRenderVolume m_renderVolumes = new MotionRenderVolume();

	private bool _forceNeedUpdate;

	private int _lastElementsCount;

	private int _lastRenderFieldsCount;

	private int _classNameHash;

	public string ClassName => "WeatherMotionElement";

	public int ClassNameHash
	{
		get
		{
			if (_classNameHash == 0)
			{
				return _classNameHash = ClassName.GetHashCode();
			}
			return _classNameHash;
		}
	}

	public bool IsUpdateOnce => false;

	public int UpdateInterval { get; set; } = 1;

	public int CheckDirtyInterval => 1;

	public bool ForceUpdateEveryFrame => false;

	public bool IsNeedUpdate
	{
		get
		{
			return _forceNeedUpdate;
		}
		set
		{
			_forceNeedUpdate = value;
		}
	}

	public int ManagedIndex { get; set; } = -1;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season { get; }

	private bool CheckDirty()
	{
		if (RealWeatherController.DisableWeatherMotion)
		{
			return false;
		}
		if (m_setting.elements.Count != _lastElementsCount)
		{
			return true;
		}
		if (m_setting.renderFields.Count != _lastRenderFieldsCount)
		{
			return true;
		}
		return false;
	}

	bool IManualUpdate.CheckDirty()
	{
		return CheckDirty();
	}

	private void SyncSnapshot()
	{
		_lastElementsCount = m_setting.elements.Count;
		_lastRenderFieldsCount = m_setting.renderFields.Count;
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private static bool ShouldRegisterManualUpdate()
	{
		return Application.isPlaying;
	}

	private static bool UseManualUpdatePath()
	{
		if (Application.isPlaying)
		{
			return Macro._OPEN_MANUALUPDATE;
		}
		return false;
	}

	public void ManualUpdate()
	{
		if (!RealWeatherController.DisableWeatherMotion)
		{
			m_renderVolumes.RenderFields = m_setting.renderFields;
			m_renderVolumes.referenceRenderElements = m_setting.elements;
			m_renderVolumes.Update();
			_forceNeedUpdate = false;
			SyncSnapshot();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_renderVolumes.OnEnable();
		for (int num = m_setting.renderFields.Count - 1; num >= 0; num--)
		{
			if (null == m_setting.renderFields.get_Item(num))
			{
				m_setting.renderFields.RemoveAtSwapBack(num);
			}
		}
		for (int num2 = m_setting.elements.Count - 1; num2 >= 0; num2--)
		{
			if (null == m_setting.elements.get_Item(num2))
			{
				m_setting.elements.RemoveAtSwapBack(num2);
			}
		}
		if (ShouldRegisterManualUpdate())
		{
			_lastElementsCount = -1;
			_lastRenderFieldsCount = -1;
			WorldManager.GetManualUpdateHost()?.RegisterManualUpdate(this);
			IsNeedUpdate = true;
			if (ManagedIndex != -1)
			{
				WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
			}
		}
		if (m_childField == null)
		{
			m_childField = GetComponentInChildren<MotionRenderField>();
			if (m_childField == null)
			{
				GameObject gameObject = new GameObject("MotionRenderField");
				gameObject.transform.SetParent(transform);
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = Vector3.zero;
				m_childField = gameObject.AddComponent<MotionRenderField>();
			}
			m_childField.transform.localScale = new Vector3(32f, 5f, 32f);
		}
		EnsureNativeFallbackDriver();
	}

	protected override void OnDisable()
	{
		m_renderVolumes.OnDisable();
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
		base.OnDisable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<WeatherMotionElement, WeatherMotionElementFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE && !RealWeatherController.DisableWeatherMotion)
		{
			m_renderVolumes.RenderFields = m_setting.renderFields;
			m_renderVolumes.referenceRenderElements = m_setting.elements;
			m_renderVolumes.Update();
		}
	}

	private void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	public void RegisterElement(RenderElement element)
	{
		if (!m_setting.elements.Contains(element))
		{
			m_setting.elements.Add(element);
		}
	}

	public void UnRegisterElement(RenderElement element)
	{
		if (m_setting.elements.Contains(element))
		{
			m_setting.elements.Remove(element);
		}
	}

	public void RegisterField(RenderField field)
	{
		if (!m_setting.renderFields.Contains(field))
		{
			m_setting.renderFields.Add(field);
		}
	}

	public void UnRegisterField(RenderField field)
	{
		if (m_setting.renderFields.Contains(field))
		{
			m_setting.renderFields.Remove(field);
		}
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		m_renderVolumes.textureHeight = m_setting.textureHeight;
		m_renderVolumes.textureWidth = m_setting.textureWidth;
		m_renderVolumes.useRenderTextureArray = m_setting.useRenderTextureArray;
		m_renderVolumes.texureFormat = m_setting.texureFormat;
		m_output.Update(gameObject, m_setting, time, isNull);
		if (UseManualUpdatePath())
		{
			MarkDirty();
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		MotionElementTheme motionElementTheme = new MotionElementTheme();
		m_themes.Add(motionElementTheme);
		return motionElementTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as MotionElementTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
