using UnityEngine;

public class GlobalShaderUtils
{
	private static int cDotTransMatrixKey = Shader.PropertyToID("_DOTTRANSMATRIX");

	private static int cRimColorKey = Shader.PropertyToID("_RimColor");

	private static int cCharBodyFaceAlphaScale = Shader.PropertyToID("_CharBodyFaceAlphaScale");

	private static int cGlobalSfxIntensityScale = Shader.PropertyToID("_GlobalSfxIntensityScale");

	private static int cGlobalBattleSceneObjectHighLightColor = Shader.PropertyToID("_SceneHighlightColor");

	private static int cGlobalBattleSceneObjectHighLightMask = Shader.PropertyToID("_SceneHighlightMask");

	private static int cGlobalSceneOutlineWidth = Shader.PropertyToID("_SceneOutlineWidth");

	private static int cGlobalSceneOutlineColor = Shader.PropertyToID("_SceneOutlineColor");

	private static int cCharGlobalSaturationConst = Shader.PropertyToID("_CharGlobalSaturation");

	private static int cCharUnderBGColorConst = Shader.PropertyToID("_CharUnderBGColor");

	private static int cCharUnderBGOutlineColorConst = Shader.PropertyToID("_CharUnderBGOutlineColor");

	private static string cCharLod1Keyword = "_GF_CHAR_LOD1";

	private static string cCharLod2Keyword = "_GF_CHAR_LOD2";

	private static string cEnvLod1Keyword = "_GF_ENV_LOD1";

	private static string cEnvLod2Keyword = "_GF_ENV_LOD2";

	private static int mSfxLod = 0;

	public static void SetGlobalParams(Color charRimColor, float charBodyFaceAlphaScale, Color sceneObjHighlightColor, Texture scenObjectMask)
	{
		Shader.SetGlobalMatrix(value: new Matrix4x4(new Vector4(0.0625f, 0.5625f, 0.1875f, 0.6875f), new Vector4(0.8125f, 0.3125f, 0.9375f, 0.4375f), new Vector4(0.25f, 0.75f, 0.125f, 0.625f), new Vector4(1f, 0.5f, 0.875f, 0.375f)), nameID: cDotTransMatrixKey);
		Shader.SetGlobalColor(cRimColorKey, charRimColor);
		Shader.SetGlobalFloat(cCharBodyFaceAlphaScale, charBodyFaceAlphaScale);
		Shader.SetGlobalColor(cGlobalBattleSceneObjectHighLightColor, sceneObjHighlightColor);
		Shader.SetGlobalTexture(cGlobalBattleSceneObjectHighLightMask, scenObjectMask);
	}

	public static void SetSfxIntensity(float sfxIntensity)
	{
		Shader.SetGlobalFloat(cGlobalSfxIntensityScale, sfxIntensity);
	}

	public static float GetSfxIntensity()
	{
		return Shader.GetGlobalFloat(cGlobalSfxIntensityScale);
	}

	public static void SetCharShaderLod(int lod)
	{
		if (lod <= 0)
		{
			Shader.DisableKeyword(cCharLod1Keyword);
			Shader.DisableKeyword(cCharLod2Keyword);
		}
		else if (lod == 1)
		{
			Shader.EnableKeyword(cCharLod1Keyword);
			Shader.DisableKeyword(cCharLod2Keyword);
		}
		else
		{
			Shader.DisableKeyword(cCharLod1Keyword);
			Shader.EnableKeyword(cCharLod2Keyword);
		}
	}

	public static void SetEnvShaderLod(int lod)
	{
		if (lod <= 0)
		{
			Shader.DisableKeyword(cEnvLod1Keyword);
			Shader.DisableKeyword(cEnvLod2Keyword);
		}
		else if (lod == 1)
		{
			Shader.EnableKeyword(cEnvLod1Keyword);
			Shader.DisableKeyword(cEnvLod2Keyword);
		}
		else
		{
			Shader.DisableKeyword(cEnvLod1Keyword);
			Shader.EnableKeyword(cEnvLod2Keyword);
		}
	}

	public static void SetSfxLod(int lod)
	{
		mSfxLod = lod;
	}

	public static int GetSfxLod()
	{
		return mSfxLod;
	}

	public static void HandleCharMaterial(Material mat)
	{
		mat.SetShaderPassEnabled("GFCharUnderBG", enabled: true);
		mat.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: true);
	}

	public static void HandleCharUberShaderMaterial(Material mat, string shaderName, bool isBarrackModel = true)
	{
		int passCount = mat.passCount;
		for (int i = 0; i < passCount; i++)
		{
			mat.SetShaderPassEnabled(mat.GetPassName(i), enabled: true);
		}
		if (mat.HasProperty("_UseAlphaTest"))
		{
			mat.SetShaderPassEnabled("GFOutline", mat.GetFloat("_UseAlphaTest") > float.Epsilon);
		}
		if (mat.HasProperty("_OutlineWidth"))
		{
			mat.SetShaderPassEnabled("GFOutline", mat.GetFloat("_OutlineWidth") > float.Epsilon);
		}
		mat.SetShaderPassEnabled("GFHairShadow", enabled: false);
		mat.SetShaderPassEnabled("GFCharFaceShadow", enabled: false);
		mat.SetShaderPassEnabled("GFCharHairTransE", enabled: false);
		mat.SetShaderPassEnabled("GFStencilOutline", enabled: false);
		mat.SetShaderPassEnabled("GFStencilBGOutline", enabled: false);
		mat.SetShaderPassEnabled("GFStencilUnderBG", enabled: false);
		mat.SetFloat("_StencilComp", 0f);
		mat.SetFloat("_StencilOp", 2f);
		mat.SetFloat("_StencilRefC", 200f);
		mat.SetFloat("_WriteMask", 255f);
		if (mat.HasProperty("_UseGIFlatten"))
		{
			mat.SetShaderPassEnabled("_GI_FLATTEN", mat.GetFloat("_UseGIFlatten") > float.Epsilon);
		}
		switch (shaderName)
		{
		case "skinuber":
			break;
		case "ubertrans":
			break;
		case "faceuber":
			mat.SetShaderPassEnabled("GFCharFaceShadow", enabled: true);
			mat.renderQueue = 2000;
			break;
		case "hairuber":
			mat.SetFloat("_StencilRefC", 203f);
			mat.renderQueue = 2000;
			break;
		case "fringeuber":
			mat.SetFloat("_WriteMask", 248f);
			mat.SetFloat("_StencilRefC", 204f);
			if (isBarrackModel)
			{
				mat.SetFloat("_StencilComp", 6f);
				mat.SetShaderPassEnabled("GFCharHairTransE", enabled: true);
			}
			mat.SetFloat("_StencilOp", 2f);
			mat.SetShaderPassEnabled("GFHairShadow", enabled: true);
			mat.renderQueue = 2000;
			break;
		case "eyelashuber":
			mat.SetFloat("_StencilRefC", 204f);
			mat.renderQueue = 2000;
			break;
		case "dissolve":
			mat.SetShaderPassEnabled("GFCharUnderBG", enabled: false);
			mat.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: false);
			mat.SetShaderPassEnabled("GFOutline", enabled: false);
			break;
		case "holographic":
			mat.SetShaderPassEnabled("GFOutline", enabled: false);
			mat.SetShaderPassEnabled("GFCharTransBack", enabled: false);
			mat.SetShaderPassEnabled("GFCharTransOutline", enabled: false);
			break;
		case "conceal":
			if (mat.name.Contains("eyelashuber"))
			{
				mat.SetShaderPassEnabled("GFCharForward", enabled: false);
			}
			mat.SetShaderPassEnabled("GFOutline", enabled: false);
			mat.SetShaderPassEnabled("GFCharFaceSign", enabled: false);
			break;
		case "tutorial":
			mat.SetFloat("_StencilRefC", 209f);
			if (mat.name.Contains("eyelashuber"))
			{
				mat.SetShaderPassEnabled("GFCharForward", enabled: false);
			}
			mat.SetShaderPassEnabled("GFOutline", enabled: false);
			mat.SetShaderPassEnabled("GFCharFaceSign", enabled: false);
			mat.SetShaderPassEnabled("GFStencilBGOutline", enabled: true);
			mat.SetShaderPassEnabled("GFStencilUnderBG", enabled: true);
			break;
		}
	}
}
