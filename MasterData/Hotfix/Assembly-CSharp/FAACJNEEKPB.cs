using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FAACJNEEKPB
{
	public enum PFAIMPNOOBD
	{
		eNone,
		eCommon,
		eCommonNoBG
	}

	public enum NDFJGBOMCAM
	{
		eNormal,
		eLightRain,
		eRainStorm,
		eLightSnow,
		eBlizzard,
		eSand
	}

	private static int IGLAAAMFGKE = Shader.PropertyToID("_DOTTRANSMATRIX");

	private static int JDENBBCDIIC = Shader.PropertyToID("_RimColor");

	private static int NBECAGGEKHN = Shader.PropertyToID("_CharBodyFaceAlphaScale");

	private static int OPNHPMMJGJJ = Shader.PropertyToID("_GlobalSfxIntensityScale");

	private static int OMILJFJKGMJ = Shader.PropertyToID("_SceneHighlightColor");

	private static int HABFBFENLCI = Shader.PropertyToID("_SceneHighlightMask");

	private static int KOFMJFCCCDF = Shader.PropertyToID("_SceneOutlineWidth");

	private static int AIIPFHAKDCG = Shader.PropertyToID("_SceneOutlineColor");

	private static int CACEDLKFLID = Shader.PropertyToID("_CharGlobalSaturation");

	private static int CGKPABOILNF = Shader.PropertyToID("_CharUnderBGColor");

	private static int AINFAFCOIOK = Shader.PropertyToID("_CharUnderBGOutlineColor");

	private static readonly HashSet<int> GLGBMIHPAGA = new HashSet<int>();

	private static string BNBBHCCGHNB = "_GF_CHAR_LOD1";

	private static string IKPIJMKDPDC = "_GF_CHAR_LOD2";

	private static string CDMFOENJLDK = "_GF_ENV_LOD1";

	private static string EOJEEOHMLBD = "_GF_ENV_LOD2";

	private static int KNCJNPGHOHO = 0;

	public static PFAIMPNOOBD MGOPAAIBMGG = PFAIMPNOOBD.eCommon;

	private static int AOPOHIDGLMO = -1;

	private static int KNPEGOPPBGB = Shader.PropertyToID("_HarmonyOn");

	private static int NNCLFENFOEC = Shader.PropertyToID("_HarmonyColor");

	private const string EIONAABAECD = "_BattleFogTex";

	private const string AGDLJIHBMMI = "_BattleFogParams";

	private const string JDJGMIKCKFK = "BATTLE_FOG_ON";

	private const string FHHNPAIFHKN = "_LmStep";

	private const string LGPOFAMMDGP = "_LmShadow";

	private const string JBIJIBNEIDC = "_LmColor";

	private const string PJEMLHFHMPF = "_ShadowSHBoost";

	private const string JJBBADPOJAM = "_ShadowSHBoostColorInfluence";

	private const string EIHCDJJHKMK = "_lmDotNLScale";

	private const string LJOMDEOCLCC = "_ShadowMaskAddationalLight";

	private const string BIDIJKALEPB = "GF_ENV_SNOW";

	private const string BMGJJILINEP = "GF_ENV_SAND";

	private static NDFJGBOMCAM CIIMCIKCPCE = NDFJGBOMCAM.eNormal;

	private const string OPCAFKAKOBP = "_WeatherColor";

	private const string GMIHFIHKNDC = "_WeatherColor1";

	private const string NBMHAIHLEBC = "_WeatherParam";

	private const string BCENAFIHKMJ = "_WeatherParam1";

	private const string EBBPBCMDOJF = "_WeatherParam2";

	private const string PGGDEIIDOMN = "_WeatherParam3";

	private const string FLOAGCAANEI = "_WeatherTexBase";

	private const string AJINKJIMPMD = "_RoadParam";

	private const string PEIAOKFCNPK = "_RoadNormalParam";

	private const string LJADAIFJAKO = "_RoadTexBase";

	private static Color OCENJLDGBOM = new Color(1f, 1f, 1f, 1f);

	private const CompareFunction BGODBGBHCGL = CompareFunction.Disabled;

	public static float AKNAMBMJIGE()
	{
		return ScriptableRenderer.ShaderTimeExt.timeScale;
	}

	public static void OJMFJFECIPJ(Color DEMILDDLMBN, Color JCABMPANOIB, Vector4 DOOOCCJFIMP, Vector4 FEKKDCGBBIJ, Vector4 MIJIDJNGFPF, float KKCIMCDMNBK, float JMJEHHBICNB, float CJPLKHPDMIC, Vector4 HAKEGAOFKAM, float BLNKAKLJPHO, float MODGKMNFFKL, float LLLCEENGMNP, float FFHCEFIEIII, float JCJLFALDGFE, Texture2D KONAKKJCJPJ, Texture2D HDKDAIPAGHD)
	{
		Shader.SetGlobalVector("_WeatherParam1", HAKEGAOFKAM);
		Shader.SetGlobalColor("_WeatherColor", DEMILDDLMBN);
		Shader.SetGlobalColor("_WeatherColor1", JCABMPANOIB);
		Shader.SetGlobalVector("_WeatherParam", new Vector4(KKCIMCDMNBK, JMJEHHBICNB, CJPLKHPDMIC, JCJLFALDGFE));
		Shader.SetGlobalVector("_WeatherParam2", new Vector4(BLNKAKLJPHO, 1f - MODGKMNFFKL, 1f - LLLCEENGMNP, 1f - FFHCEFIEIII));
		Shader.SetGlobalVector("_WeatherParam3", DOOOCCJFIMP);
		Vector4 value = new Vector4(1f / FEKKDCGBBIJ.x, 1f / FEKKDCGBBIJ.y, FEKKDCGBBIJ.z, FEKKDCGBBIJ.w);
		Shader.SetGlobalVector("_RoadParam", value);
		Vector4 value2 = new Vector4(1f / MIJIDJNGFPF.x, 1f / MIJIDJNGFPF.y, MIJIDJNGFPF.z, MIJIDJNGFPF.w);
		Shader.SetGlobalVector("_RoadNormalParam", value2);
		Shader.SetGlobalTexture("_WeatherTexBase", KONAKKJCJPJ);
		Shader.SetGlobalTexture("_RoadTexBase", HDKDAIPAGHD);
	}

	public static void JGECKBPPKDM(List<Vector4> FCCBAOGFLFI)
	{
		Shader.SetGlobalVectorArray(AINFAFCOIOK, FCCBAOGFLFI);
	}

	public static void BFIEOOLNCGO(float FFABEPFMOEI)
	{
		ScriptableRenderer.ShaderTimeExt.timeScale = FFABEPFMOEI;
	}

	public static void AFLJOEFAKCJ(float FEGJKBFPHCK, float GPGCNGMLJLF, Color DEMILDDLMBN, bool JOEKLDMPCKB, float DKIMJCKICPN, float ACFEDIDGMNH)
	{
		Shader.SetGlobalFloat("_lmDotNLScale", FEGJKBFPHCK);
		Shader.SetGlobalFloat("_LmShadow", GPGCNGMLJLF);
		Shader.SetGlobalColor("_LmColor", DEMILDDLMBN);
		Shader.SetGlobalFloat("_ShadowSHBoost", DKIMJCKICPN);
		Shader.SetGlobalFloat("_ShadowSHBoostColorInfluence", ACFEDIDGMNH);
		if (JOEKLDMPCKB)
		{
			Shader.SetGlobalFloat("_ShadowMaskAddationalLight", 1f);
		}
		else
		{
			Shader.SetGlobalFloat("_ShadowMaskAddationalLight", 0f);
		}
	}

	public static void PIMKKNFJIFG(Texture AJFJAIAOOCK)
	{
		Shader.SetGlobalTexture("_BattleFogTex", AJFJAIAOOCK);
	}

	public static void KMDNALAKFFA(bool KCILNKKMMAA)
	{
		ScriptableRenderer.ShaderTimeExt.pausedTime = Time.time;
		ScriptableRenderer.ShaderTimeExt.isPaused = KCILNKKMMAA;
	}

	public static void COCDBFFGLNN(Color GEPDJFOJGPP, float JBFPNCALKOK, Color MFELNKHFJPI, Texture FLKAMJPJNFN)
	{
		Shader.SetGlobalMatrix(value: new Matrix4x4(new Vector4(0.0625f, 0.5625f, 0.1875f, 0.6875f), new Vector4(0.8125f, 0.3125f, 0.9375f, 0.4375f), new Vector4(0.25f, 0.75f, 0.125f, 0.625f), new Vector4(1f, 0.5f, 0.875f, 0.375f)), nameID: IGLAAAMFGKE);
		Shader.SetGlobalColor(JDENBBCDIIC, GEPDJFOJGPP);
		Shader.SetGlobalFloat(NBECAGGEKHN, JBFPNCALKOK);
		Shader.SetGlobalColor(OMILJFJKGMJ, MFELNKHFJPI);
		Shader.SetGlobalTexture(HABFBFENLCI, FLKAMJPJNFN);
	}

	private static bool ACKHMGMPDEF(Material DJJEAPHOLIM)
	{
		if (DJJEAPHOLIM != null)
		{
			return GLGBMIHPAGA.Contains(DJJEAPHOLIM.GetInstanceID());
		}
		return false;
	}

	public FAACJNEEKPB()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void HCFDIAKLBLC(bool KBMLLJLEJII, Color OFBHPEKHHCD)
	{
		Shader.SetGlobalFloat(KNPEGOPPBGB, KBMLLJLEJII ? 1 : 0);
		Shader.SetGlobalColor(NNCLFENFOEC, OFBHPEKHHCD);
	}

	public static int MCCFKIAKEDO()
	{
		return KNCJNPGHOHO;
	}

	public static void LLKEEENDMLO(int EGMNGJHACHK)
	{
		KNCJNPGHOHO = EGMNGJHACHK;
	}

	public static void FFANHNKBLOH(int EGMNGJHACHK)
	{
		if (EGMNGJHACHK <= 0)
		{
			Shader.DisableKeyword(CDMFOENJLDK);
			Shader.DisableKeyword(EOJEEOHMLBD);
		}
		else if (EGMNGJHACHK == 1)
		{
			Shader.EnableKeyword(CDMFOENJLDK);
			Shader.DisableKeyword(EOJEEOHMLBD);
		}
		else
		{
			Shader.DisableKeyword(CDMFOENJLDK);
			Shader.EnableKeyword(EOJEEOHMLBD);
		}
	}

	public static void DBKLLFHICLA(Vector4 BLBAOLKJKLI)
	{
		Shader.SetGlobalVector("_BattleFogParams", BLBAOLKJKLI);
	}

	private static void BHKJDCHMBJP(Material DJJEAPHOLIM)
	{
		if (ACKHMGMPDEF(DJJEAPHOLIM))
		{
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBG", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: false);
		}
	}

	public static void LCDHMODDDKK(Material DJJEAPHOLIM)
	{
		DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBG", enabled: true);
		DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: true);
		BHKJDCHMBJP(DJJEAPHOLIM);
	}

	public static void HJCMLLNLPCJ(float OIFOBPNFKMF)
	{
		Shader.SetGlobalFloat(OPNHPMMJGJJ, OIFOBPNFKMF);
	}

	public static void ICADJNCPHCP(Color DEMILDDLMBN, Vector4 FCHDGHFOCME, float ADJPNLHAAGF, float LLGEBOIHNDE, float HHLEJLPEBBK, float GBEEPHBOGIA, float OOJECLEIEPE, Texture2D AJFJAIAOOCK)
	{
		Shader.SetGlobalColor("_WeatherColor", DEMILDDLMBN);
		Shader.SetGlobalVector("_WeatherParam", new Vector4(ADJPNLHAAGF, GBEEPHBOGIA, LLGEBOIHNDE, OOJECLEIEPE));
		Shader.SetGlobalVector("_WeatherParam2", new Vector4(0f, HHLEJLPEBBK, 0f, 0f));
		Shader.SetGlobalVector("_WeatherParam3", FCHDGHFOCME);
		Shader.SetGlobalTexture("_WeatherTexBase", AJFJAIAOOCK);
	}

	public static float FGPAGJDCKDG()
	{
		return ((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset).shadowDistance;
	}

	public static void AOJDMPMLNFK(float NJGANAFNJKD)
	{
		Shader.SetGlobalFloat(CACEDLKFLID, NJGANAFNJKD);
	}

	public static void ENABIIDNBLG(Material DJJEAPHOLIM, bool MIKOCHOFHKA)
	{
		if (!(DJJEAPHOLIM == null))
		{
			int instanceID = DJJEAPHOLIM.GetInstanceID();
			if (MIKOCHOFHKA)
			{
				GLGBMIHPAGA.Add(instanceID);
			}
			else
			{
				GLGBMIHPAGA.Remove(instanceID);
			}
		}
	}

	public static void MCGDLEMAIKP(List<Vector4> FCCBAOGFLFI)
	{
		Shader.SetGlobalVectorArray(CGKPABOILNF, FCCBAOGFLFI);
	}

	public static void EJEGKPANDLI(float MEEPBPJJGMN)
	{
		((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset).shadowDistance = MEEPBPJJGMN;
	}

	public static void JFLJCNPEHAM(bool KCILNKKMMAA)
	{
		if (Singleton<NDLNNHLNJAP>.Instance.DPLOAMHFIBC())
		{
			if (KCILNKKMMAA)
			{
				Shader.DisableKeyword("BATTLE_FOG_ON");
			}
			else
			{
				Shader.EnableKeyword("BATTLE_FOG_ON");
			}
		}
	}

	public static void FBODMJNGBKK(Material DJJEAPHOLIM, string DKHGBAMAFGN, bool HGLDJBJGBHH = false)
	{
		int passCount = DJJEAPHOLIM.passCount;
		for (int i = 0; i < passCount; i++)
		{
			DJJEAPHOLIM.SetShaderPassEnabled(DJJEAPHOLIM.GetPassName(i), enabled: true);
		}
		if (DJJEAPHOLIM.HasProperty("_UseAlphaTest"))
		{
			DJJEAPHOLIM.SetShaderPassEnabled("GFOutline", DJJEAPHOLIM.GetFloat("_UseAlphaTest") > float.Epsilon);
		}
		if (DJJEAPHOLIM.HasProperty("_OutlineWidth"))
		{
			DJJEAPHOLIM.SetShaderPassEnabled("GFOutline", DJJEAPHOLIM.GetFloat("_OutlineWidth") > float.Epsilon);
		}
		DJJEAPHOLIM.SetShaderPassEnabled("GFHairShadow", enabled: false);
		DJJEAPHOLIM.SetShaderPassEnabled("GFCharFaceShadow", enabled: false);
		DJJEAPHOLIM.SetShaderPassEnabled("GFCharHairTransE", enabled: false);
		DJJEAPHOLIM.SetShaderPassEnabled("GFStencilOutline", enabled: false);
		DJJEAPHOLIM.SetShaderPassEnabled("GFStencilBGOutline", enabled: false);
		DJJEAPHOLIM.SetShaderPassEnabled("GFStencilUnderBG", enabled: false);
		DJJEAPHOLIM.SetFloat("_StencilComp", 0f);
		DJJEAPHOLIM.SetFloat("_StencilOp", 2f);
		DJJEAPHOLIM.SetFloat("_StencilRefC", 200f);
		DJJEAPHOLIM.SetFloat("_WriteMask", 255f);
		DJJEAPHOLIM.SetFloat("_UseGIFlatten", 0f);
		DJJEAPHOLIM.DisableKeyword("_GI_FLATTEN");
		switch (DKHGBAMAFGN)
		{
		case "faceuber":
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharFaceShadow", enabled: true);
			DJJEAPHOLIM.renderQueue = 2012;
			DJJEAPHOLIM.SetFloat("_UseGIFlatten", 1f);
			DJJEAPHOLIM.EnableKeyword("_GI_FLATTEN");
			break;
		case "hairuber":
			DJJEAPHOLIM.SetFloat("_StencilRefC", 203f);
			DJJEAPHOLIM.SetFloat("_Cull", 0f);
			DJJEAPHOLIM.renderQueue = 2014;
			break;
		case "skinuber":
			DJJEAPHOLIM.SetFloat("_UseGIFlatten", 1f);
			DJJEAPHOLIM.EnableKeyword("_GI_FLATTEN");
			break;
		case "fringeuber":
			DJJEAPHOLIM.SetFloat("_WriteMask", 248f);
			DJJEAPHOLIM.SetFloat("_StencilRefC", 204f);
			EHDMFLDGGDI(DJJEAPHOLIM, DKHGBAMAFGN, HGLDJBJGBHH);
			DJJEAPHOLIM.SetFloat("_StencilOp", 2f);
			DJJEAPHOLIM.SetShaderPassEnabled("GFHairShadow", enabled: true);
			DJJEAPHOLIM.renderQueue = 2015;
			break;
		case "eyelashuber":
			EHDMFLDGGDI(DJJEAPHOLIM, DKHGBAMAFGN, HGLDJBJGBHH);
			DJJEAPHOLIM.renderQueue = 2013;
			DJJEAPHOLIM.SetFloat("_UseGIFlatten", 1f);
			DJJEAPHOLIM.EnableKeyword("_GI_FLATTEN");
			break;
		case "dissolve":
		case "giant":
		case "itemuber":
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBG", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: false);
			break;
		case "holographic":
			DJJEAPHOLIM.SetShaderPassEnabled("GFOutline", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharTransOutline", enabled: false);
			break;
		case "conceal":
			if (DJJEAPHOLIM.name.Contains("eyelashuber"))
			{
				DJJEAPHOLIM.SetShaderPassEnabled("GFCharForward", enabled: false);
			}
			DJJEAPHOLIM.SetShaderPassEnabled("GFOutline", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharFaceSign", enabled: false);
			break;
		case "tutorial":
			DJJEAPHOLIM.SetFloat("_StencilRefC", 209f);
			if (DJJEAPHOLIM.name.Contains("eyelashuber"))
			{
				DJJEAPHOLIM.SetShaderPassEnabled("GFCharForward", enabled: false);
			}
			DJJEAPHOLIM.SetShaderPassEnabled("GFOutline", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharFaceSign", enabled: false);
			DJJEAPHOLIM.SetShaderPassEnabled("GFStencilBGOutline", enabled: true);
			DJJEAPHOLIM.SetShaderPassEnabled("GFStencilUnderBG", enabled: true);
			break;
		}
		BHKJDCHMBJP(DJJEAPHOLIM);
		DFBFPIPEODI.JNEIGMKMJCL(DJJEAPHOLIM, DKHGBAMAFGN);
	}

	public static void BDNLAAMGANC(int EGMNGJHACHK)
	{
		if (EGMNGJHACHK <= 0)
		{
			Shader.DisableKeyword(BNBBHCCGHNB);
			Shader.DisableKeyword(IKPIJMKDPDC);
		}
		else if (EGMNGJHACHK == 1)
		{
			Shader.EnableKeyword(BNBBHCCGHNB);
			Shader.DisableKeyword(IKPIJMKDPDC);
		}
		else
		{
			Shader.DisableKeyword(BNBBHCCGHNB);
			Shader.EnableKeyword(IKPIJMKDPDC);
		}
	}

	public static void CHGLJGNLPCO(NDFJGBOMCAM PAPJDGEPNMB)
	{
		if (CIIMCIKCPCE != PAPJDGEPNMB)
		{
			switch ((int)PAPJDGEPNMB)
			{
			case 3:
			case 4:
				Shader.EnableKeyword("GF_ENV_SNOW");
				Shader.DisableKeyword("GF_ENV_SAND");
				break;
			case 5:
				Shader.EnableKeyword("GF_ENV_SAND");
				Shader.DisableKeyword("GF_ENV_SNOW");
				break;
			default:
				Shader.DisableKeyword("GF_ENV_SNOW");
				Shader.DisableKeyword("GF_ENV_SAND");
				break;
			}
			CIIMCIKCPCE = PAPJDGEPNMB;
			Shader.SetGlobalFloat("_WeatherType", 0f);
		}
	}

	public static void EHDMFLDGGDI(Material DJJEAPHOLIM, string DKHGBAMAFGN, bool HGLDJBJGBHH)
	{
		if (DKHGBAMAFGN == "fringeuber")
		{
			DJJEAPHOLIM.SetFloat("_StencilComp", (!HGLDJBJGBHH) ? 6 : 0);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharHairTransE", !HGLDJBJGBHH);
		}
		else if (DKHGBAMAFGN == "eyelashuber")
		{
			DJJEAPHOLIM.SetFloat("_StencilComp", 0f);
			DJJEAPHOLIM.SetShaderPassEnabled("GFCharHairTransE", enabled: false);
			DJJEAPHOLIM.SetFloat("_StencilRefC", HGLDJBJGBHH ? 200f : 204f);
		}
	}

	public static void HBOABKMPABD(float FGCMPAFPBJP, Color DEMILDDLMBN)
	{
		Shader.SetGlobalFloat(KOFMJFCCCDF, FGCMPAFPBJP);
		Shader.SetGlobalVector(AIIPFHAKDCG, DEMILDDLMBN);
	}
}
