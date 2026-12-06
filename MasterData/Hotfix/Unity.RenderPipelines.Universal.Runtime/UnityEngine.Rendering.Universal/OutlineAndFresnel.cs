using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Outline And Fresnel")]
public sealed class OutlineAndFresnel : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Enable Scene Fresnel")]
	public BoolParameter enableSceneFresnel = new BoolParameter(value: false);

	[Tooltip("soble instead of fresnel")]
	public BoolParameter useSoble = new BoolParameter(value: false);

	[Tooltip("Fresnel color")]
	public ColorParameter fresnelColor = new ColorParameter(Color.white, hdr: true, showAlpha: true, showEyeDropper: true);

	[Tooltip("Fresnel thickness")]
	public ClampedFloatParameter fresnelThick = new ClampedFloatParameter(2.5f, 0f, 10f);

	[Tooltip("Strengthen the contrast of fresnels, More fresnels if the value is smaller")]
	public ClampedFloatParameter fresnelBias = new ClampedFloatParameter(0.3f, 0f, 10f);

	[Tooltip("Fresnels smaller than threshold will be removed. Calculate after fresnelMulti and fresnelBias. More fresnels if the value is smaller")]
	public ClampedFloatParameter fresnelThreshhold = new ClampedFloatParameter(0.1f, 0f, 1f);

	public Vector2Parameter fresnelDirection = new Vector2Parameter(new Vector2(1f, 0f));

	public static float LightDotViewVar = 1f;

	private static int cOutlinePropKey = Shader.PropertyToID("_OutlineColor");

	private static int cOlFresnelPropKey = Shader.PropertyToID("_OlFresnelIndex");

	private static int cOutlineShadowPropKey = Shader.PropertyToID("_OutlineShadowColor");

	private const int sOutlineAndFresnelParamMax = 64;

	private static Color[] sOutlineParams = null;

	private static Color[] sOutlineShadowParams = null;

	private static int sOutlineAndFresnelParamInx = 0;

	private static Texture2D sParamTex = null;

	private static bool sRebuildTex = false;

	public bool IsActive()
	{
		if (active)
		{
			if (enableSceneFresnel.value)
			{
				return fresnelThick.value > 0.01f;
			}
			return false;
		}
		return false;
	}

	public bool IsRequireDepth()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	private static int GetMatParam(Color cOl, Color cF)
	{
		for (int i = 0; i < sOutlineParams.Length; i++)
		{
			if (sOutlineParams[i] == cOl && sOutlineShadowParams[i] == cF)
			{
				return i;
			}
			if (i >= sOutlineAndFresnelParamInx)
			{
				break;
			}
		}
		return -1;
	}

	public static void AddMatParam(Material mat)
	{
		if (sOutlineParams == null || sOutlineShadowParams == null)
		{
			sOutlineParams = new Color[64];
			sOutlineParams[0] = new Color(0.6f, 0.6f, 0.6f);
			sOutlineShadowParams = new Color[64];
			sOutlineShadowParams[0] = sOutlineParams[0];
			sOutlineAndFresnelParamInx = 0;
		}
		if (!mat.HasProperty(cOutlinePropKey) || !mat.HasProperty(cOutlineShadowPropKey) || !mat.HasProperty(cOlFresnelPropKey))
		{
			return;
		}
		Color color = mat.GetColor(cOutlinePropKey);
		Color color2 = mat.GetColor(cOutlineShadowPropKey);
		int num = GetMatParam(color, color2);
		if (num == -1)
		{
			if (sOutlineAndFresnelParamInx >= 63)
			{
				num = 0;
				Debug.LogError("Too many outline setting in materials, will use default!");
			}
			else
			{
				int num2 = ++sOutlineAndFresnelParamInx;
				sOutlineParams[num2] = color;
				sOutlineShadowParams[num2] = color2;
				num = sOutlineAndFresnelParamInx;
			}
			mat.SetFloat(cOlFresnelPropKey, num);
			sRebuildTex = true;
		}
		else
		{
			mat.SetFloat(cOlFresnelPropKey, num);
			sRebuildTex = true;
		}
		Debug.Log("add index outline:" + num);
	}

	private static bool IsSameColor(Color ori, Color c)
	{
		if (Math.Abs(ori.r - c.r) > 0.01f || Math.Abs(ori.g - c.g) > 0.01f || Math.Abs(ori.b - c.b) > 0.01f)
		{
			return false;
		}
		return true;
	}

	public static Texture2D GetMatParamsTex()
	{
		if (sOutlineParams == null)
		{
			return Texture2D.grayTexture;
		}
		if (sParamTex == null || sRebuildTex)
		{
			if (sParamTex == null)
			{
				sParamTex = new Texture2D(64, 2, TextureFormat.RGBA32, mipChain: false, linear: false);
				sParamTex.filterMode = FilterMode.Point;
				sParamTex.wrapMode = TextureWrapMode.Clamp;
			}
			sParamTex.SetPixels(0, 0, 64, 1, sOutlineParams);
			sParamTex.SetPixels(0, 1, 64, 1, sOutlineShadowParams);
			sParamTex.Apply(updateMipmaps: false);
			sRebuildTex = false;
			if (sParamTex != null)
			{
				Debug.Log("ol texture create success!");
			}
		}
		return sParamTex;
	}

	public static void ResetMatParams()
	{
		sOutlineAndFresnelParamInx = 0;
		sParamTex = null;
	}
}
