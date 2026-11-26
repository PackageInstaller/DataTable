using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[DefaultExecutionOrder(999)]
[CanMultiModule]
public class WeatherMatUpdater : WeatherBaseModule
{
	[Serializable]
	public class ColorProperty
	{
		public string color = "_Color";

		[GradientUsage(true)]
		public Gradient gradient = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}
		};
	}

	[Serializable]
	public class FloatProperty
	{
		public string value = "_Intensity";

		[Curve(0f, -5f, 1f, 10f)]
		public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
	}

	[Serializable]
	public class ColorValue
	{
		public string color = "_Color";

		public Color value;
	}

	[Serializable]
	public class FloatValue
	{
		public string key = "_Intensity";

		public float value;
	}

	[Serializable]
	public class MatInput : FunctionInput
	{
		[SerializeField]
		[NonReorderable]
		public List<ColorProperty> colors = new List<ColorProperty>();

		[SerializeField]
		[NonReorderable]
		public List<FloatProperty> floats = new List<FloatProperty>();

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			MatOutput matOutput = output as MatOutput;
			int num = matOutput.colors.Count - colors.Count;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					colors.Add(new ColorProperty());
				}
			}
			else
			{
				for (int j = 0; j < -num; j++)
				{
					colors.RemoveAt(colors.Count - 1);
				}
			}
			for (int k = 0; k < colors.Count; k++)
			{
				matOutput.colors.get_Item(k).color = colors.get_Item(k).color;
				matOutput.colors.get_Item(k).value = colors.get_Item(k).gradient.Evaluate(animTime);
			}
			for (int l = 0; l < floats.Count; l++)
			{
				matOutput.floats.get_Item(l).key = floats.get_Item(l).value;
				matOutput.floats.get_Item(l).value = floats.get_Item(l).curve.Evaluate(animTime);
			}
		}
	}

	[Serializable]
	public class MatOutput : FunctionOutput
	{
		[SerializeField]
		[NonReorderable]
		public List<ColorValue> colors = new List<ColorValue>();

		[SerializeField]
		[NonReorderable]
		public List<FloatValue> floats = new List<FloatValue>();

		public override void Mul(float mul)
		{
			for (int i = 0; i < colors.Count; i++)
			{
				colors.get_Item(i).value *= mul;
			}
			for (int j = 0; j < floats.Count; j++)
			{
				floats.get_Item(j).value *= mul;
			}
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			MatOutput matOutput = output as MatOutput;
			for (int i = 0; i < colors.Count; i++)
			{
				colors.get_Item(i).color = matOutput.colors.get_Item(i).color;
				colors.get_Item(i).value += matOutput.colors.get_Item(i).value * weight;
			}
			for (int j = 0; j < floats.Count; j++)
			{
				floats.get_Item(j).key = matOutput.floats.get_Item(j).key;
				floats.get_Item(j).value += matOutput.floats.get_Item(j).value * weight;
			}
		}
	}

	[Serializable]
	public class MatFunctionTheme : FunctionTheme
	{
		[SerializeField]
		private MatInput m_input = new MatInput();

		[SerializeField]
		private MatOutput m_output = new MatOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[SerializeField]
	private List<Renderer> renders;

	[SerializeField]
	private MatOutput m_output = new MatOutput();

	[SerializeField]
	private List<MatFunctionTheme> m_themes = new List<MatFunctionTheme>();

	private MaterialPropertyBlock props;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	private new void OnDisable()
	{
		if (renders == null)
		{
			return;
		}
		foreach (Renderer render in renders)
		{
			if (!(render == null))
			{
				render.AZSetPropertyBlock("WeatherMatUpdater", null);
			}
		}
	}

	private void OnDestroy()
	{
		if (renders == null)
		{
			return;
		}
		foreach (Renderer render in renders)
		{
			if (!(render == null))
			{
				render.MaterialDestroy();
			}
		}
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		if (renders != null)
		{
			m_output.Update(gameObject, null, time, isNull);
			if (Application.isPlaying)
			{
				UpdateMat();
			}
			else
			{
				UpdatepropertyBlock();
			}
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		MatFunctionTheme matFunctionTheme = new MatFunctionTheme();
		m_themes.Add(matFunctionTheme);
		return matFunctionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as MatFunctionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	private void UpdateMat()
	{
		for (int i = 0; i < renders.Count; i++)
		{
			Renderer renderer = renders.get_Item(i);
			if (!(renderer == null))
			{
				renderer.AZSetPropertyBlock("WeatherMatUpdater", null);
				for (int j = 0; j < m_output.floats.Count; j++)
				{
					FloatValue floatValue = m_output.floats.get_Item(j);
					renderer.MaterialGet("WeatherMatUpdater").SetFloat(floatValue.key, floatValue.value);
				}
				for (int k = 0; k < m_output.colors.Count; k++)
				{
					ColorValue colorValue = m_output.colors.get_Item(k);
					renderer.MaterialGet("WeatherMatUpdater").SetColor(colorValue.color, colorValue.value);
				}
			}
		}
	}

	private void UpdatepropertyBlock()
	{
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		else
		{
			props.Clear();
		}
		for (int i = 0; i < m_output.floats.Count; i++)
		{
			FloatValue floatValue = m_output.floats.get_Item(i);
			props.SetFloat(floatValue.key, floatValue.value);
		}
		for (int j = 0; j < m_output.colors.Count; j++)
		{
			ColorValue colorValue = m_output.colors.get_Item(j);
			props.SetColor(colorValue.color, colorValue.value);
		}
		for (int k = 0; k < renders.Count; k++)
		{
			Renderer renderer = renders.get_Item(k);
			if (!(renderer == null))
			{
				renderer.AZSetPropertyBlock("WeatherMatUpdater", props);
			}
		}
	}

	[ContextMenu("AddColor")]
	private void AddColor()
	{
		m_output.colors.Add(new ColorValue());
	}

	[ContextMenu("AddFloat")]
	private void AddFloat()
	{
		m_output.floats.Add(new FloatValue());
	}
}
