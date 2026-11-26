using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherColorElement : WeatherBaseModule
{
	[Serializable]
	public class ColorElementSetting : FunctionSetting
	{
		[SerializeField]
		[NonReorderable]
		public List<RenderElement> elements = new List<RenderElement>();

		public List<RenderField> renderFields = new List<RenderField>();

		public RenderTextureFormat texureFormat = RenderTextureFormat.ARGBHalf;

		public int textureWidth = 512;

		public int textureHeight = 512;

		public bool useRenderTextureArray = true;
	}

	[Serializable]
	public class ColorElementInput : FunctionInput
	{
		public Gradient elementColor = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}
		};

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve fadeValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve influence = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve alphaMinValue = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve alphaMaxValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve raycastFadeValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Header("Hue")]
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve variantionValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve hueValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve hueSaturationValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve hueIntensityValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Header("Noise")]
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseOffset = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseScale = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseMin = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve noiseMax = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public Gradient noiseColor1 = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.black, 0f),
				new GradientColorKey(Color.black, 1f)
			}
		};

		public Gradient noiseColor2 = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}
		};

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			ColorElementOutput obj = output as ColorElementOutput;
			obj.elementColor = elementColor.Evaluate(animTime);
			obj.elementIntensity = intensity.Evaluate(animTime);
			obj.fadeValue = fadeValue.Evaluate(animTime);
			obj.raycastFadeValue = raycastFadeValue.Evaluate(animTime);
			obj.influence = influence.Evaluate(animTime);
			obj.alphaMinValue = alphaMinValue.Evaluate(animTime);
			obj.alphaMaxValue = alphaMaxValue.Evaluate(animTime);
			obj.variantionValue = variantionValue.Evaluate(animTime);
			obj.hueValue = hueValue.Evaluate(animTime);
			obj.hueSaturationValue = hueSaturationValue.Evaluate(animTime);
			obj.hueIntensityValue = hueIntensityValue.Evaluate(animTime);
			obj.noiseOffset = noiseOffset.Evaluate(animTime);
			obj.noiseScale = noiseScale.Evaluate(animTime);
			obj.noiseMin = noiseMin.Evaluate(animTime);
			obj.noiseMax = noiseMax.Evaluate(animTime);
			obj.noiseColor1 = noiseColor1.Evaluate(animTime);
			obj.noiseColor2 = noiseColor2.Evaluate(animTime);
		}
	}

	[Serializable]
	public class ColorElementOutput : FunctionOutput
	{
		public Color elementColor;

		public float elementIntensity;

		public float fadeValue;

		public float raycastFadeValue;

		public float influence;

		public float alphaMinValue;

		public float alphaMaxValue;

		public float variantionValue;

		public float hueValue;

		public float hueSaturationValue;

		public float hueIntensityValue;

		public float noiseOffset;

		public float noiseScale;

		public float noiseMin;

		public float noiseMax;

		public Color noiseColor1;

		public Color noiseColor2;

		private readonly int _ElementColor = Shader.PropertyToID("_ElementColor");

		private readonly int _ElementIntensity = Shader.PropertyToID("_ElementIntensity");

		private readonly int _ElementFadeValue = Shader.PropertyToID("_ElementFadeValue");

		private readonly int _Influence = Shader.PropertyToID("_Influence");

		private readonly int _MainTexAlphaMinValue = Shader.PropertyToID("_MainTexAlphaMinValue");

		private readonly int _MainTexAlphaMaxValue = Shader.PropertyToID("_MainTexAlphaMaxValue");

		private readonly int _ColorVariantionValue = Shader.PropertyToID("_ColorVariantionValue");

		private readonly int _ColorHueValue = Shader.PropertyToID("_ColorHueValue");

		private readonly int _ColorSaturationValue = Shader.PropertyToID("_ColorSaturationValue");

		private readonly int _ColorIntensityValue = Shader.PropertyToID("_ColorIntensityValue");

		private readonly int _NoiseOffset = Shader.PropertyToID("_NoiseOffset");

		private readonly int _NoiseScale = Shader.PropertyToID("_NoiseScale");

		private readonly int _NoiseMin = Shader.PropertyToID("_NoiseMin");

		private readonly int _NoiseMax = Shader.PropertyToID("_NoiseMax");

		private readonly int _NoiseColor1 = Shader.PropertyToID("_NoiseColor1");

		private readonly int _NoiseColor2 = Shader.PropertyToID("_NoiseColor2");

		public override void Mul(float mul)
		{
			elementColor *= mul;
			elementIntensity *= mul;
			fadeValue *= mul;
			raycastFadeValue *= mul;
			influence *= mul;
			alphaMinValue *= mul;
			alphaMaxValue *= mul;
			variantionValue *= mul;
			hueValue *= mul;
			hueSaturationValue *= mul;
			hueIntensityValue *= mul;
			noiseOffset *= mul;
			noiseScale *= mul;
			noiseMin *= mul;
			noiseMax *= mul;
			noiseColor1 *= mul;
			noiseColor2 *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			ColorElementOutput colorElementOutput = output as ColorElementOutput;
			elementColor += colorElementOutput.elementColor * weight;
			elementIntensity += colorElementOutput.elementIntensity * weight;
			fadeValue += colorElementOutput.fadeValue * weight;
			raycastFadeValue += colorElementOutput.raycastFadeValue * weight;
			influence += colorElementOutput.influence * weight;
			alphaMinValue += colorElementOutput.alphaMinValue * weight;
			alphaMaxValue += colorElementOutput.alphaMaxValue * weight;
			variantionValue += colorElementOutput.variantionValue * weight;
			hueValue += colorElementOutput.hueValue * weight;
			hueSaturationValue += colorElementOutput.hueSaturationValue * weight;
			hueIntensityValue += colorElementOutput.hueIntensityValue * weight;
			noiseOffset += colorElementOutput.noiseOffset * weight;
			noiseScale += colorElementOutput.noiseScale * weight;
			noiseMin += colorElementOutput.noiseMin * weight;
			noiseMax += colorElementOutput.noiseMax * weight;
			noiseColor1 += colorElementOutput.noiseColor1 * weight;
			noiseColor2 += colorElementOutput.noiseColor2 * weight;
		}

		public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
		{
			ColorElementSetting colorElementSetting = setting as ColorElementSetting;
			if (isNull)
			{
				for (int i = 0; i < colorElementSetting.elements.Count; i++)
				{
					colorElementSetting.elements.get_Item(i).enabled = false;
				}
				return;
			}
			for (int j = 0; j < colorElementSetting.elements.Count; j++)
			{
				RenderElement renderElement = colorElementSetting.elements.get_Item(j);
				renderElement.enabled = true;
				MaterialPropertyBlock propertyBlock = renderElement.propertyBlock;
				propertyBlock.SetColor(_ElementColor, elementColor);
				propertyBlock.SetFloat(_ElementIntensity, elementIntensity);
				propertyBlock.SetFloat(_ElementFadeValue, fadeValue);
				propertyBlock.SetFloat(_Influence, influence);
				propertyBlock.SetFloat(_MainTexAlphaMinValue, alphaMinValue);
				propertyBlock.SetFloat(_MainTexAlphaMaxValue, alphaMaxValue);
				propertyBlock.SetFloat(_ColorVariantionValue, variantionValue);
				propertyBlock.SetFloat(_ColorHueValue, hueValue);
				propertyBlock.SetFloat(_ColorSaturationValue, hueSaturationValue);
				propertyBlock.SetFloat(_ColorIntensityValue, hueIntensityValue);
				propertyBlock.SetFloat(_NoiseOffset, noiseOffset);
				propertyBlock.SetFloat(_NoiseScale, noiseScale);
				propertyBlock.SetFloat(_NoiseMin, noiseMin);
				propertyBlock.SetFloat(_NoiseMax, noiseMax);
				propertyBlock.SetColor(_NoiseColor1, noiseColor1);
				propertyBlock.SetColor(_NoiseColor2, noiseColor2);
			}
		}
	}

	[Serializable]
	public class ColorElementTheme : FunctionTheme
	{
		[SerializeField]
		private ColorElementInput m_input = new ColorElementInput();

		[SerializeField]
		private ColorElementOutput m_output = new ColorElementOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[SerializeField]
	private ColorElementSetting m_setting = new ColorElementSetting();

	[SerializeField]
	private ColorElementOutput m_output = new ColorElementOutput();

	[SerializeField]
	[NonReorderable]
	private List<ColorElementTheme> m_themes = new List<ColorElementTheme>();

	private ColorRenderVolume m_renderVolumes = new ColorRenderVolume();

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season => null;

	protected override void OnEnable()
	{
		base.OnEnable();
		m_renderVolumes.OnEnable();
	}

	private void Update()
	{
		m_renderVolumes.renderFields = m_setting.renderFields;
		m_renderVolumes.referenceRenderElements = m_setting.elements;
		m_renderVolumes.Update();
	}

	protected override void OnDisable()
	{
		for (int i = 0; i < m_setting.elements.Count; i++)
		{
			m_renderVolumes.RemoveElement(m_setting.elements.get_Item(i));
		}
		m_renderVolumes.OnDisable();
		base.OnDisable();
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
		for (int i = 0; i < m_setting.elements.Count; i++)
		{
			if (m_setting.elements.get_Item(i).groupType != groupType)
			{
				m_setting.elements.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < m_setting.renderFields.Count; j++)
		{
			if (m_setting.renderFields.get_Item(j).groupType != groupType)
			{
				m_setting.renderFields.RemoveAt(j);
				j--;
			}
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		ColorElementTheme colorElementTheme = new ColorElementTheme();
		m_themes.Add(colorElementTheme);
		return colorElementTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as ColorElementTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
