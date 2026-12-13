using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ShaderLibrary;

[RequireComponent(typeof(Light))]
[ExecuteInEditMode]
public class TraditionalCelPointLight : MonoBehaviour
{
	[Range(0.001f, 0.999f)]
	public float falloff = 0.999f;

	[Range(0f, 1f)]
	public float attenuationMax = 0.3f;

	private float _dynamicScale = 1f;

	[Range(0f, 1f)]
	public float dynamicIntensityMin;

	[Range(0f, 1f)]
	public float dynamicIntensityMax = 0.2f;

	[Range(0f, 1f)]
	public float extraSaturate = 0.32f;

	public float darkLightFactor;

	public Gradient gradient = new Gradient();

	public Texture2D gradientTex;

	public TraditionalCelPointLightMode pointLightMode;

	public Gradient darkGradient = new Gradient();

	public Texture2D darkGradientTex;

	public Gradient faceDarkGradient = new Gradient();

	public Texture2D faceDarkGradientTex;

	private Color lightColorInGradient;

	private static List<TraditionalCelPointLight> mInstances = new List<TraditionalCelPointLight>();

	private Transform mCachedTransform;

	private Color albedo;

	private float intensity;

	private Light lightData;

	private const int textureHeight = 1;

	private const int textureWidthPerKey = 8;

	private Color hdrColor => lightData.color;

	public float dynamicScale
	{
		private get
		{
			return _dynamicScale;
		}
		set
		{
			_dynamicScale = value;
		}
	}

	public float range => dynamicScale * radius;

	public float radius => lightData.range;

	public Color lightColor
	{
		get
		{
			DecomposeLightColor();
			return (albedo * (1f + intensity)).gamma;
		}
	}

	public Texture2D GradientTex => gradientTex;

	public Texture2D DarkGradientTex => darkGradientTex;

	public Texture2D FaceDarkGradientTex => faceDarkGradientTex;

	public void SetParam(float _1, float _1, float _1, float _1)
	{
		attenuationMax = _1;
		dynamicIntensityMax = _1;
		dynamicIntensityMin = _1;
		extraSaturate = _1;
	}

	private void Update()
	{
		dynamicIntensityMin = Mathf.Min(dynamicIntensityMin, dynamicIntensityMax);
	}

	public static TraditionalCelPointLight GetMostSignificantAt(Vector3 _1)
	{
		TraditionalCelPointLight result = null;
		if (mInstances.Count > 0)
		{
			float num = float.MaxValue;
			foreach (TraditionalCelPointLight mInstance in mInstances)
			{
				float num2 = Vector3.SqrMagnitude(mInstance.mCachedTransform.position - _1);
				if (num2 < num && mInstance.IsLegal())
				{
					num = num2;
					result = mInstance;
				}
			}
		}
		return result;
	}

	private void OnEnable()
	{
		mInstances.RemoveAll((TraditionalCelPointLight traditionalCelPointLight) => !traditionalCelPointLight);
		mCachedTransform = transform;
		mInstances.Add(this);
		lightData = gameObject.GetComponent<Light>();
		lightColorInGradient = lightColor;
		gradientTex = CreateGradientTexture(TraditionalCelPointLightGradientType.Default);
		darkGradientTex = CreateGradientTexture(TraditionalCelPointLightGradientType.Dark);
		faceDarkGradientTex = CreateGradientTexture(TraditionalCelPointLightGradientType.FaceDark);
	}

	private void OnDisable()
	{
		mInstances.Remove(this);
	}

	private bool IsLegal()
	{
		if (lightData == null)
		{
			lightData = gameObject.GetComponent<Light>();
		}
		if (!lightData || !lightData.isActiveAndEnabled)
		{
			return false;
		}
		if (!DecomposeLightColor())
		{
			return false;
		}
		return true;
	}

	private bool DecomposeLightColor()
	{
		float V = 0f;
		Color.RGBToHSV(hdrColor, out var H, out var S, out V);
		S += extraSaturate;
		Color color = Color.HSVToRGB(H, S, V);
		float num = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
		if (num < float.Epsilon)
		{
			albedo = Color.black;
			intensity = -1f;
			return false;
		}
		float num2 = Mathf.Log10(num);
		albedo = color / num;
		intensity = num2 * 0.18f;
		return true;
	}

	private int GetLegalTextureWidth(Gradient _1)
	{
		return _1.colorKeys.Length * 8;
	}

	public void UpdateGradientTexture(TraditionalCelPointLightGradientType _1)
	{
		Gradient gradient = _1 switch
		{
			TraditionalCelPointLightGradientType.Dark => darkGradient, 
			TraditionalCelPointLightGradientType.Default => this.gradient, 
			_ => faceDarkGradient, 
		};
		Texture2D texture2D = _1 switch
		{
			TraditionalCelPointLightGradientType.Dark => darkGradientTex, 
			TraditionalCelPointLightGradientType.Default => gradientTex, 
			_ => faceDarkGradientTex, 
		};
		int legalTextureWidth = GetLegalTextureWidth(gradient);
		if (texture2D.height != 1 || texture2D.width != legalTextureWidth)
		{
			texture2D.Resize(legalTextureWidth, 1);
		}
		Color[] array = new Color[legalTextureWidth];
		for (int i = 0; i < legalTextureWidth; i++)
		{
			float time = (float)i / (float)(legalTextureWidth - 1);
			array[i] = gradient.Evaluate(time);
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
	}

	public Texture2D CreateGradientTexture(TraditionalCelPointLightGradientType _1)
	{
		Gradient gradient = _1 switch
		{
			TraditionalCelPointLightGradientType.Dark => darkGradient, 
			TraditionalCelPointLightGradientType.Default => this.gradient, 
			_ => faceDarkGradient, 
		};
		int legalTextureWidth = GetLegalTextureWidth(gradient);
		Texture2D texture2D = new Texture2D(legalTextureWidth, 1, TextureFormat.ARGB32, mipChain: false);
		texture2D.name = _1.ToString();
		texture2D.wrapMode = TextureWrapMode.Clamp;
		Color[] array = new Color[legalTextureWidth];
		for (int i = 0; i < legalTextureWidth; i++)
		{
			float time = (float)i / (float)(legalTextureWidth - 1);
			array[i] = gradient.Evaluate(time);
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}
}
