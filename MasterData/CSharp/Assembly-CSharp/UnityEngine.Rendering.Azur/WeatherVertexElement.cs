using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherVertexElement : WeatherBaseModule
{
	[Serializable]
	public class VertexElementSetting : FunctionSetting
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
	public class VertexElementInput : FunctionInput
	{
		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve fadeValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve elementBlendA = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve mapRIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve mainTexColorMinValue = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve mainTexColorMaxValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[Curve(0f, 0f, 1f, 5f)]
		public AnimationCurve raycastFadeValue = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			VertexElementOutput obj = output as VertexElementOutput;
			obj.elementBlendA = elementBlendA.Evaluate(animTime);
			obj.mapRIntensity = mapRIntensity.Evaluate(animTime);
			obj.elementIntensity = intensity.Evaluate(animTime);
			obj.fadeValue = fadeValue.Evaluate(animTime);
			obj.raycastFadeValue = raycastFadeValue.Evaluate(animTime);
			obj.mainTexColorMinValue = mainTexColorMinValue.Evaluate(animTime);
			obj.mainTexColorMaxValue = mainTexColorMaxValue.Evaluate(animTime);
		}
	}

	[Serializable]
	public class VertexElementOutput : FunctionOutput
	{
		public float vertexParams;

		public float elementBlendA;

		public float mapRIntensity;

		public float elementIntensity;

		public float fadeValue;

		public float raycastFadeValue;

		public float mainTexColorMinValue;

		public float mainTexColorMaxValue;

		private readonly int _ElementBlendA = Shader.PropertyToID("_ElementBlendA");

		private readonly int _MapRIntensity = Shader.PropertyToID("_MapRIntensity");

		private readonly int _ElementIntensity = Shader.PropertyToID("_ElementIntensity");

		private readonly int _ElementFadeValue = Shader.PropertyToID("_ElementFadeValue");

		private readonly int _MainTexColorMinValue = Shader.PropertyToID("_MainTexColorMinValue");

		private readonly int _MainTexColorMaxValue = Shader.PropertyToID("_MainTexColorMaxValue");

		public override void Mul(float mul)
		{
			elementBlendA *= mul;
			mapRIntensity *= mul;
			elementIntensity *= mul;
			fadeValue *= mul;
			raycastFadeValue *= mul;
			mainTexColorMinValue *= mul;
			mainTexColorMaxValue *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			VertexElementOutput vertexElementOutput = output as VertexElementOutput;
			elementBlendA += vertexElementOutput.elementBlendA * weight;
			mapRIntensity += vertexElementOutput.mapRIntensity * weight;
			elementIntensity += vertexElementOutput.elementIntensity * weight;
			fadeValue += vertexElementOutput.fadeValue * weight;
			raycastFadeValue += vertexElementOutput.raycastFadeValue * weight;
			mainTexColorMinValue += vertexElementOutput.mainTexColorMinValue * weight;
			mainTexColorMaxValue += vertexElementOutput.mainTexColorMaxValue * weight;
		}

		public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
		{
			VertexElementSetting vertexElementSetting = setting as VertexElementSetting;
			if (isNull)
			{
				for (int i = 0; i < vertexElementSetting.elements.Count; i++)
				{
					vertexElementSetting.elements.get_Item(i).enabled = false;
				}
				return;
			}
			for (int j = 0; j < vertexElementSetting.elements.Count; j++)
			{
				RenderElement renderElement = vertexElementSetting.elements.get_Item(j);
				renderElement.enabled = true;
				MaterialPropertyBlock propertyBlock = renderElement.propertyBlock;
				propertyBlock.SetFloat(_ElementBlendA, elementBlendA);
				propertyBlock.SetFloat(_MapRIntensity, mapRIntensity);
				propertyBlock.SetFloat(_ElementIntensity, elementIntensity);
				propertyBlock.SetFloat(_ElementFadeValue, fadeValue);
				propertyBlock.SetFloat(_MainTexColorMinValue, mainTexColorMinValue);
				propertyBlock.SetFloat(_MainTexColorMaxValue, mainTexColorMaxValue);
			}
		}
	}

	[Serializable]
	public class VertexElementTheme : FunctionTheme
	{
		[SerializeField]
		private VertexElementInput m_input = new VertexElementInput();

		[SerializeField]
		private VertexElementOutput m_output = new VertexElementOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[Serializable]
	public class VertexElementSeason : FunctionSeason
	{
	}

	[SerializeField]
	private VertexElementSetting m_setting = new VertexElementSetting();

	[SerializeField]
	private VertexElementOutput m_output = new VertexElementOutput();

	[SerializeField]
	[NonReorderable]
	private List<VertexElementTheme> m_themes = new List<VertexElementTheme>();

	private VertexRenderVolume m_renderVolumes = new VertexRenderVolume();

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season { get; }

	private void Update()
	{
		m_renderVolumes.renderFields = m_setting.renderFields;
		m_renderVolumes.referenceRenderElements = m_setting.elements;
		m_renderVolumes.Update();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_renderVolumes.OnEnable();
	}

	protected override void OnDisable()
	{
		for (int i = 0; i < m_setting.elements.Count; i++)
		{
			m_renderVolumes.RemoveElement(m_setting.elements.get_Item(i));
		}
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
		VertexElementTheme vertexElementTheme = new VertexElementTheme();
		m_themes.Add(vertexElementTheme);
		return vertexElementTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as VertexElementTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
