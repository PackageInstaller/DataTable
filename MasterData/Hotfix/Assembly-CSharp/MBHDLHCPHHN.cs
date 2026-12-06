using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CommonFrameWork;
using GF2.Message;
using GraphSettings;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MBHDLHCPHHN : Singleton<MBHDLHCPHHN>
{
	public enum BKFKPIOFPBB
	{
		eOff,
		eLow,
		eMid,
		eHigh,
		eVeryHigh
	}

	public enum CNMAJMHOJCM
	{
		eOff = 0,
		eBloom = 1,
		eTonemapping = 2,
		eLightShaft = 4,
		eExpHeightFog = 8,
		eVignette = 0x10,
		eDepthOfField = 0x20,
		eColorGrading = 0x40
	}

	public enum HMKGEBEPHCC
	{
		SuperHigh,
		High,
		Medium,
		Low,
		VeryLow
	}

	private static string ALEDFINLLDB = "Assets/CpuGrade/Platform/" + MAFEKCAGODC() + "/SceneProfile";

	private OPAIOHOAACK MPFMCCHNEDA;

	private Dictionary<string, GraphicsProfile> FCBECOJBEKM = new Dictionary<string, GraphicsProfile>();

	private GraphicsProfile JHEGANBKOKM;

	private Volume[] BBHODOKCFEH;

	private List<Resolution> HOOKFELFHPG;

	private Vector2Int FEBKOIPPNLD;

	private HMKGEBEPHCC FPDDMAJDCAF;

	private Dictionary<GraphicsProfile, string> IPCMGMKIPFG = new Dictionary<GraphicsProfile, string>();

	private JEPOKOBOKOA HGPAFJNOENM;

	private int JBNBKGMKMBE;

	private int HGFCOAMKMHA;

	private bool CLNBLIEAFHJ;

	private float GPFCCIIOAOP;

	private bool DEOKFECFABF;

	private float CLIKOLJKAKI;

	private UniversalRenderPipelineAsset IGEKDLHIGFD;

	private Vector4 NEIOBBFHMAL = Vector4.zero;

	public GraphicsProfile EGEKCMFCBFI => JHEGANBKOKM;

	public List<Resolution> GFPFANNINGN
	{
		get
		{
			if (HOOKFELFHPG == null)
			{
				HOOKFELFHPG = (from a in Screen.resolutions
					group a by a.width * a.height into it
					select it.OrderByDescending((Resolution r) => r.refreshRate).First()).ToList();
				HOOKFELFHPG.Reverse();
			}
			return HOOKFELFHPG;
		}
	}

	public bool HJAKFJPFEEL => CLNBLIEAFHJ;

	public int DKKFANOCCEH => JBNBKGMKMBE;

	public int AHPEECNCKPF => HGFCOAMKMHA;

	public static event Action BDEIBBJGCDE;

	public void LMJKLKJBHPG()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eRenderQualityValue");
			FGJOHBEKDNN(JHEGANBKOKM);
			HKCDANBODIF(JHEGANBKOKM);
			BDEIBBJGCDE?.Invoke();
		}
	}

	private static DevicesGrading.GLLLEKDMIHA OIIIGEAILBJ()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAD*/;
	}

	private void LLAOMNCNDFE(GraphicsProfile EOPJNCCLKLE)
	{
		EOPJNCCLKLE.IsLobbyScene.value = MPFMCCHNEDA == OPAIOHOAACK.Lobby || MPFMCCHNEDA == OPAIOHOAACK.Regress;
		CameraProfileData[] array = UnityEngine.Object.FindObjectsOfType<CameraProfileData>();
		foreach (CameraProfileData cameraProfileData in array)
		{
			if (cameraProfileData != null)
			{
				cameraProfileData.HGPFPFOEHLC(EOPJNCCLKLE);
			}
		}
	}

	public void IHKJCDENJGJ()
	{
		if (JBNBKGMKMBE <= 0 || HGFCOAMKMHA <= 0)
		{
			CLIKOLJKAKI = (float)Screen.width / (float)Screen.height;
			if (IFONOONFFFM.DHJHGPKPPKI())
			{
				int num = IFONOONFFFM.DGIBGFDDICD(Screen.width);
				float num2 = (float)num / CLIKOLJKAKI;
				GAEMHBDNJKE(num, (int)num2);
			}
			else
			{
				GAEMHBDNJKE(Screen.width, Screen.height);
			}
		}
	}

	private void FGJOHBEKDNN(GraphicsProfile EMFHHFBJIBH)
	{
		UniversalRenderPipelineAsset APCKACAFNBB = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (!(APCKACAFNBB == null))
		{
			APCKACAFNBB.supportsCameraDepthTexture = EMFHHFBJIBH.CameraDepthTexture.value;
			APCKACAFNBB.supportsCameraOpaqueTexture = EMFHHFBJIBH.CameraOpaqueTexture.value;
			APCKACAFNBB.supportsMainLightShadows = EMFHHFBJIBH.ShadowOn.value;
			if (MPFMCCHNEDA == OPAIOHOAACK.LobbyASMR)
			{
				APCKACAFNBB.shadowDistance = 3f;
			}
			else
			{
				APCKACAFNBB.shadowDistance = EMFHHFBJIBH.ShadowDistance.value;
			}
			APCKACAFNBB.shadowCascadeOption = EMFHHFBJIBH.ShadowCascadeOption.value;
			APCKACAFNBB.mainLightShadowmapResolution = (int)EMFHHFBJIBH.ShadowResolution.value;
			APCKACAFNBB.shadowNormalBias = 1f;
			APCKACAFNBB.maxAdditionalLightsCount = EMFHHFBJIBH.MaxAdditionalLightsCount.value;
			APCKACAFNBB.additionalLightsShadowmapResolution = (int)EMFHHFBJIBH.AdditionLightShadowResolution.value;
			APCKACAFNBB.debugLevel = PipelineDebugLevel.Disabled;
			DHIPGPGNPAB();
			KCFEMHDBOHB(ref APCKACAFNBB, EMFHHFBJIBH);
			HPHLBHMGALH(EMFHHFBJIBH.CharLODLevel.value == 0);
			FAACJNEEKPB.BDNLAAMGANC(EMFHHFBJIBH.CharLODLevel.value);
			FAACJNEEKPB.FFANHNKBLOH(EMFHHFBJIBH.EnvLODLevel.value);
			QualitySettings.lodBias = EMFHHFBJIBH.EnvLODBias.value;
			CAMCFPMBDLM(APCKACAFNBB, EMFHHFBJIBH);
			if (MPFMCCHNEDA == OPAIOHOAACK.Lobby || MPFMCCHNEDA == OPAIOHOAACK.Regress)
			{
				NEIOBBFHMAL = new Vector4(APCKACAFNBB.cascade2Split, APCKACAFNBB.cascade4Split.x, APCKACAFNBB.cascade4Split.y, APCKACAFNBB.cascade4Split.z);
				APCKACAFNBB.cascade2Split = 0.4f;
				APCKACAFNBB.cascade4Split = new Vector3(0.035f, 0.185f, 0.465f);
			}
			else if (NEIOBBFHMAL != Vector4.zero)
			{
				APCKACAFNBB.cascade2Split = NEIOBBFHMAL.x;
				APCKACAFNBB.cascade4Split = new Vector3(NEIOBBFHMAL.y, NEIOBBFHMAL.z, NEIOBBFHMAL.w);
				NEIOBBFHMAL = Vector4.zero;
			}
		}
	}

	public void IMAIFHEGJBG()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eVSyncValue");
			NMJAJEHPKPE(JHEGANBKOKM);
		}
	}

	public void EAFKOLJEMLL(OPAIOHOAACK FHDLBDNJBBA)
	{
		MPFMCCHNEDA = FHDLBDNJBBA;
		HGPAFJNOENM.EJCJBKAJDBH(MPFMCCHNEDA);
		GraphicsProfile eOPJNCCLKLE = FFJMAOCJMNE(MPFMCCHNEDA);
		HMKGEBEPHCC jJDBINEHHEK = BMCLCCNMKFE();
		IGNGHLFJLEN(jJDBINEHHEK);
		EAFKOLJEMLL(eOPJNCCLKLE);
		BDEIBBJGCDE?.Invoke();
	}

	private bool ILCLIHIHMJC(Volume NGIIIJKBPKB, GraphicsProfile EOPJNCCLKLE)
	{
		if (!NGIIIJKBPKB.isActiveAndEnabled || !NGIIIJKBPKB.isGlobal)
		{
			return false;
		}
		TemporalAntiAliasing AAKDAINNPBB = null;
		BKLHEOFBNPP<TemporalAntiAliasing>(NGIIIJKBPKB, out AAKDAINNPBB, EOPJNCCLKLE.TAA.value);
		if (AAKDAINNPBB != null && EOPJNCCLKLE.TAA.value)
		{
			AAKDAINNPBB.TAAQuality.value = EOPJNCCLKLE.TAAQuality.value;
		}
		BKLHEOFBNPP<BloomExt>(NGIIIJKBPKB, out var AAKDAINNPBB2, EOPJNCCLKLE.EnableCameraHDR.value && EOPJNCCLKLE.BloomOn.value);
		if (AAKDAINNPBB2 != null)
		{
			AAKDAINNPBB2.highQuality.value = EOPJNCCLKLE.HighQualityBloom.value;
		}
		BKLHEOFBNPP<Tonemapping>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.TonemappingOn.value);
		BKLHEOFBNPP<ExponentialHeightFog>(NGIIIJKBPKB, out var AAKDAINNPBB4, ECACABAAFDJ: true);
		if (AAKDAINNPBB4 != null)
		{
			AAKDAINNPBB4.ExponentialHeightFogEnabled.Override(EOPJNCCLKLE.ExpHeightFogOn.value);
		}
		BKLHEOFBNPP<ColorAdjustments>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.ColorGradingOn.value);
		BKLHEOFBNPP<LiftGammaGain>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.ColorGradingOn.value);
		BKLHEOFBNPP<ShadowsMidtonesHighlights>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.ColorGradingOn.value);
		BKLHEOFBNPP<Vignette>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.VignetteOn.value);
		BKLHEOFBNPP<FilmGrain>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.FilmGrainOn.value);
		BKLHEOFBNPP<Sharpen>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.SharpenOn.value);
		BKLHEOFBNPP<ChromaticAberration>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.ChromaticAberrationOn.value);
		BKLHEOFBNPP<LightShaft>(NGIIIJKBPKB, out var AAKDAINNPBB12, EOPJNCCLKLE.LightShaftOn.value);
		if (AAKDAINNPBB12 != null)
		{
			AAKDAINNPBB12.downscale.value = EOPJNCCLKLE.LightShaftDownScale.value;
		}
		BKLHEOFBNPP<SunFlares>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.SunFlareOn.value);
		BKLHEOFBNPP<DepthOfField>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.DepthOfFieldOn.value);
		BKLHEOFBNPP<OutlineAndFresnel>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.MRTOn.value && EOPJNCCLKLE.OutlineAndFresnel.value);
		BKLHEOFBNPP<ScreenSpaceAmbientOcclusion>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.SSAO.value);
		BKLHEOFBNPP<GroundTruthAmbientOcclusion>(NGIIIJKBPKB, out var _, EOPJNCCLKLE.SSAO.value);
		return true;
	}

	public void JBJEEMIGDBK()
	{
		if (Screen.width < 320 || Screen.height < 240)
		{
			JDOOOPHOOOC(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
		}
	}

	public void LKAAIILLGJE()
	{
		if (MPFMCCHNEDA == OPAIOHOAACK.None)
		{
			return;
		}
		LJGHGGAFCNP("eBloomValue");
		BBHODOKCFEH = UnityEngine.Object.FindObjectsOfType<Volume>();
		bool eCACABAAFDJ = JHEGANBKOKM.EnableCameraHDR.value && JHEGANBKOKM.BloomOn.value;
		Volume[] bBHODOKCFEH = BBHODOKCFEH;
		foreach (Volume nGIIIJKBPKB in bBHODOKCFEH)
		{
			BKLHEOFBNPP<BloomExt>(nGIIIJKBPKB, out var AAKDAINNPBB, eCACABAAFDJ);
			if (AAKDAINNPBB != null)
			{
				AAKDAINNPBB.highQuality.value = JHEGANBKOKM.HighQualityBloom.value;
			}
		}
	}

	private bool GFGGMNPFADC()
	{
		return SystemInfo.supportsComputeShaders;
	}

	public static HMKGEBEPHCC BMCLCCNMKFE()
	{
		HMKGEBEPHCC hMKGEBEPHCC = HMKGEBEPHCC.VeryLow;
		return Singleton<MBHDLHCPHHN>.Instance.MHLMGFELEJF("eRenderQualityValue", Singleton<MBHDLHCPHHN>.Instance.MPFMCCHNEDA) switch
		{
			MDAJHMOKBBG.VeryLow => HMKGEBEPHCC.VeryLow, 
			MDAJHMOKBBG.Low => HMKGEBEPHCC.Low, 
			MDAJHMOKBBG.Medium => HMKGEBEPHCC.Medium, 
			MDAJHMOKBBG.High => HMKGEBEPHCC.High, 
			MDAJHMOKBBG.Super => HMKGEBEPHCC.SuperHigh, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private void HKCDANBODIF(GraphicsProfile EOPJNCCLKLE)
	{
		GameObject gameObject = GameObject.Find("ReflectionPlane");
		if (gameObject != null)
		{
			gameObject.SetActive(EOPJNCCLKLE.ReflectionOn.value);
		}
	}

	public void DOLCDACJAGB()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			if (DevicesGrading.FAOEJDLNMEH())
			{
				JHEGANBKOKM.SnapdragonGSR.value = GFGGMNPFADC();
			}
			else
			{
				JHEGANBKOKM.SnapdragonGSR.value = HGPAFJNOENM.BBFINDBJOKF() > 0 && GFGGMNPFADC();
			}
			LLAOMNCNDFE(JHEGANBKOKM);
		}
	}

	public void IOKIHNIKGLE()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eAntiAliasingValue");
			UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
			if (universalRenderPipelineAsset != null)
			{
				CAMCFPMBDLM(universalRenderPipelineAsset, JHEGANBKOKM);
			}
			ILCLIHIHMJC(JHEGANBKOKM);
			LLAOMNCNDFE(JHEGANBKOKM);
		}
	}

	public void JKJACODPAKN()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			JHEGANBKOKM.FPSMode.value = HGPAFJNOENM.DNKLBLOECLD();
			NMJAJEHPKPE(JHEGANBKOKM);
		}
	}

	private void IGNGHLFJLEN(HMKGEBEPHCC JJDBINEHHEK, bool ACJEJGGOAJF = false)
	{
		if (FPDDMAJDCAF == JJDBINEHHEK && !ACJEJGGOAJF)
		{
			return;
		}
		JJDBINEHHEK = HMKGEBEPHCC.SuperHigh;
		if (FPDDMAJDCAF != JJDBINEHHEK || ACJEJGGOAJF)
		{
			FPDDMAJDCAF = JJDBINEHHEK;
			string[] names = QualitySettings.names;
			for (int i = 0; i < names.Length; i++)
			{
				_ = names[i];
			}
			QualitySettings.SetQualityLevel((int)FPDDMAJDCAF, applyExpensiveChanges: true);
			QualitySettings.streamingMipmapsActive = false;
			QualitySettings.streamingMipmapsActive = false;
			QualitySettings.streamingMipmapsMemoryBudget = 1024f;
			QualitySettings.asyncUploadBufferSize = 32;
			QualitySettings.asyncUploadTimeSlice = 4;
			QualitySettings.streamingMipmapsMaxLevelReduction = 8;
			Texture.streamingTextureDiscardUnusedMips = true;
			if ((Application.isMobilePlatform && Application.platform == RuntimePlatform.IPhonePlayer && SystemInfo.systemMemorySize <= 4096) || (Application.isMobilePlatform && Application.platform == RuntimePlatform.Android && SystemInfo.systemMemorySize <= 4096))
			{
				LoggerHelper.Info("Low Ram Tex half size");
				QualitySettings.masterTextureLimit = 1;
				QualitySettings.SetQualityLevel(3, applyExpensiveChanges: true);
				QualitySettings.asyncUploadBufferSize = 4;
				QualitySettings.asyncUploadTimeSlice = 2;
				QualitySettings.asyncUploadPersistentBuffer = false;
			}
			QualitySettings.asyncUploadPersistentBuffer = false;
			FFADHFGKCBB();
		}
	}

	private void NMJAJEHPKPE(GraphicsProfile EOPJNCCLKLE)
	{
		EBCJIPKAPGO.CDBMPCFCPOC(EOPJNCCLKLE.FPSMode.value);
		int b = Mathf.Max(1, Screen.currentResolution.refreshRate / EBCJIPKAPGO.OIGNLOMJACA());
		QualitySettings.vSyncCount = ((HGPAFJNOENM.ALJNEAICCBP() > 0) ? Mathf.Min(4, b) : 0);
		Application.targetFrameRate = EBCJIPKAPGO.OIGNLOMJACA();
	}

	public GraphicsProfile FFJMAOCJMNE(OPAIOHOAACK IHDOLLGDFEG)
	{
		JHEGANBKOKM.NIJCKENBIHJ();
		foreach (KeyValuePair<string, string[]> item in GraphicsProfile.s_GraphicsSettingGroup)
		{
			MDAJHMOKBBG mDAJHMOKBBG = MHLMGFELEJF(item.Key, IHDOLLGDFEG);
			string key = $"{IHDOLLGDFEG}_{mDAJHMOKBBG}";
			if (!FCBECOJBEKM.TryGetValue(key, out var value))
			{
				key = $"DefaultScene_{mDAJHMOKBBG}";
				if (!FCBECOJBEKM.TryGetValue(key, out value))
				{
					LoggerHelper.Error("[GraphicsSettingsManager] GetUserGraphicsProfile missing GraphicsProfile, " + $"sceneType:{IHDOLLGDFEG}, group:{item.Key}, level:{mDAJHMOKBBG}, key:{key}, " + $"profileRoot:{ALEDFINLLDB}, loadedProfileCount:{FCBECOJBEKM.Count}");
					continue;
				}
				value = FCBECOJBEKM.get_Item(key);
			}
			string[] value2 = item.Value;
			foreach (string text in value2)
			{
				if (!GraphicsProfile.s_FieldOfParameterInfos.TryGetValue(text, out var value3))
				{
					LoggerHelper.Error("[GraphicsSettingsManager] GetUserGraphicsProfile missing FieldInfo, " + $"sceneType:{IHDOLLGDFEG}, group:{item.Key}, level:{mDAJHMOKBBG}, setting:{text}, " + $"graphicsProfile:{value}");
				}
				else
				{
					object value4 = value3.GetValue(value);
					value3.SetValue(JHEGANBKOKM, value4);
				}
			}
		}
		JHEGANBKOKM.FPSMode.value = HGPAFJNOENM.DNKLBLOECLD();
		if (DevicesGrading.FAOEJDLNMEH())
		{
			JHEGANBKOKM.SnapdragonGSR.value = GFGGMNPFADC();
		}
		else
		{
			JHEGANBKOKM.SnapdragonGSR.value = HGPAFJNOENM.BBFINDBJOKF() > 0 && GFGGMNPFADC();
		}
		JHEGANBKOKM.ShadowNormalBias.value = ((IHDOLLGDFEG != OPAIOHOAACK.Battle) ? 1 : 0);
		return JHEGANBKOKM;
	}

	public void PGHIAKEBLLJ(float NLEPJEHDPIN)
	{
		if (!(GraphicsSettings.renderPipelineAsset == null))
		{
			((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset).renderScale = NLEPJEHDPIN;
		}
	}

	private void BCPOHOJMHIG()
	{
		foreach (KeyValuePair<string, GraphicsProfile> item in FCBECOJBEKM)
		{
			UnityEngine.Object.Destroy(item.Value);
		}
		FCBECOJBEKM.Clear();
		IPCMGMKIPFG.Clear();
		string[] names = Enum.GetNames(typeof(OPAIOHOAACK));
		for (int i = 0; i < names.Length; i++)
		{
			string text = names[i];
			if (text == "None")
			{
				text = "DefaultScene";
			}
			string[] names2 = Enum.GetNames(typeof(MDAJHMOKBBG));
			foreach (string text2 in names2)
			{
				if (text2 != "VeryLow" && text2 != "Low" && text2 != "Medium" && text2 != "High" && text2 != "Super")
				{
					continue;
				}
				string key = text + "_" + text2;
				string lJOKKHADJFE = ALEDFINLLDB + "/" + text + "/GraphicsProfile_" + text2 + ".asset";
				if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
				{
					GraphicsProfile graphicsProfile = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GraphicsProfile>(lJOKKHADJFE);
					IPCMGMKIPFG.Add(graphicsProfile, null);
					if (graphicsProfile != null)
					{
						GraphicsProfile value = UnityEngine.Object.Instantiate(graphicsProfile);
						FCBECOJBEKM.Add(key, value);
					}
				}
			}
		}
		foreach (KeyValuePair<GraphicsProfile, string> item2 in IPCMGMKIPFG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Key);
		}
		IPCMGMKIPFG.Clear();
	}

	private void IMCGNLCICMH(GraphicsProfile EOPJNCCLKLE)
	{
		FAACJNEEKPB.MGOPAAIBMGG = EOPJNCCLKLE.OutlineStyle.value;
	}

	public void IGNGHLFJLEN()
	{
		HMKGEBEPHCC jJDBINEHHEK = HMKGEBEPHCC.High;
		IGNGHLFJLEN(jJDBINEHHEK, ACJEJGGOAJF: true);
	}

	private MDAJHMOKBBG MHLMGFELEJF(string MHCLLDKNEPE, OPAIOHOAACK IHDOLLGDFEG)
	{
		return HGPAFJNOENM.MHLMGFELEJF(MHCLLDKNEPE, IHDOLLGDFEG);
	}

	private void ILCLIHIHMJC(GraphicsProfile EOPJNCCLKLE)
	{
		TemporalAntiAliasing.s_GlobalEnable = EOPJNCCLKLE.TAA.value;
		BloomExt.s_GlobalEnable = EOPJNCCLKLE.EnableCameraHDR.value && EOPJNCCLKLE.BloomOn.value;
		GroundTruthAmbientOcclusion.s_GlobalEnable = EOPJNCCLKLE.SSAO.value;
		BBHODOKCFEH = UnityEngine.Object.FindObjectsOfType<Volume>();
		Volume[] bBHODOKCFEH = BBHODOKCFEH;
		foreach (Volume nGIIIJKBPKB in bBHODOKCFEH)
		{
			if (ILCLIHIHMJC(nGIIIJKBPKB, EOPJNCCLKLE))
			{
				break;
			}
		}
	}

	public void JEEGINFBBOA()
	{
		JBJEEMIGDBK();
		IHKJCDENJGJ();
		DOIAAKIFOEE.KGKMOPIGDNL();
	}

	private void LJGHGGAFCNP(string NLNIODAMACF)
	{
		string[] array = GraphicsProfile.s_GraphicsSettingGroup.get_Item(NLNIODAMACF);
		MDAJHMOKBBG mDAJHMOKBBG = MHLMGFELEJF(NLNIODAMACF, MPFMCCHNEDA);
		string key = $"{MPFMCCHNEDA}_{mDAJHMOKBBG}";
		if (!FCBECOJBEKM.TryGetValue(key, out var value))
		{
			key = $"DefaultScene_{mDAJHMOKBBG}";
			value = FCBECOJBEKM.get_Item(key);
		}
		if (array != null)
		{
			string[] array2 = array;
			foreach (string key2 in array2)
			{
				FieldInfo fieldInfo = GraphicsProfile.s_FieldOfParameterInfos.get_Item(key2);
				fieldInfo.SetValue(value: fieldInfo.GetValue(value), obj: JHEGANBKOKM);
			}
		}
	}

	public void GNMKNEAOFMB(bool FMDHHEJLPML)
	{
		UniversalRenderPipeline.EnableBaseCameraRender = FMDHHEJLPML;
	}

	public float COIDGLLAMHB()
	{
		if ((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset == null)
		{
			return 1f;
		}
		return ((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset).renderScale;
	}

	public void EAFKOLJEMLL()
	{
		EAFKOLJEMLL(MPFMCCHNEDA);
	}

	protected override void AJDJGIBPJBJ()
	{
		HGPAFJNOENM = new JEPOKOBOKOA();
		HGPAFJNOENM.LPGHBBNLIFA();
	}

	public void CEDHGPOIIGK()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eRenderQualityValue");
			DHIPGPGNPAB();
			FGJOHBEKDNN(JHEGANBKOKM);
		}
	}

	public void BKLHEOFBNPP<T>(Volume NGIIIJKBPKB, out T AAKDAINNPBB, bool ECACABAAFDJ) where T : VolumeComponent
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Not a type handle*/;
	}

	public void CBHMJFEEFEI()
	{
	}

	public void GAEMHBDNJKE(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		if (FGCMPAFPBJP > 0 && KLCPEBDGJAM > 0)
		{
			JBNBKGMKMBE = FGCMPAFPBJP;
			HGFCOAMKMHA = KLCPEBDGJAM;
		}
	}

	public Volume[] BGACNEOLCLB()
	{
		return BBHODOKCFEH;
	}

	private static string MAFEKCAGODC()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public void EAFKOLJEMLL(GraphicsProfile EOPJNCCLKLE)
	{
		BBHODOKCFEH = null;
		if (!(EOPJNCCLKLE == null))
		{
			FGJOHBEKDNN(EOPJNCCLKLE);
			LLAOMNCNDFE(EOPJNCCLKLE);
			ILCLIHIHMJC(EOPJNCCLKLE);
			HKCDANBODIF(EOPJNCCLKLE);
			NMJAJEHPKPE(EOPJNCCLKLE);
			IMCGNLCICMH(EOPJNCCLKLE);
		}
	}

	private float OGKEPHALOMP(float NLEPJEHDPIN)
	{
		if (Screen.width > 1920)
		{
			float num = 3840f / (float)Screen.width;
			float num2 = 1920f / (float)Screen.width;
			return (float)Mathf.CeilToInt((num2 + (num - num2) * Mathf.Max(NLEPJEHDPIN - 1f, 0f) * 2f) * 100f) * 0.01f;
		}
		return NLEPJEHDPIN;
	}

	public void HPHLBHMGALH(bool NMBFAHLNFFF)
	{
		QualitySettings.shadowmaskMode = (NMBFAHLNFFF ? ShadowmaskMode.DistanceShadowmask : ShadowmaskMode.Shadowmask);
	}

	private void CAMCFPMBDLM(UniversalRenderPipelineAsset MKHNCNABBAL, GraphicsProfile EMFHHFBJIBH)
	{
		MKHNCNABBAL.msaaSampleCount = 1;
		AntialiasingMode value = EMFHHFBJIBH.AntialiasingMode.value;
		if (value == AntialiasingMode.MSAA)
		{
			MKHNCNABBAL.msaaSampleCount = (int)EMFHHFBJIBH.MSAAQuality.value;
			if (SystemInfo.graphicsDeviceVendor == "ARM" && EMFHHFBJIBH.MSAAQuality.value == MSAAQuality.X2)
			{
				MKHNCNABBAL.msaaSampleCount = 4;
			}
		}
	}

	public void FFLGMECCCPJ()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eEffectValue");
			FAACJNEEKPB.LLKEEENDMLO(JHEGANBKOKM.SfxLod.value);
		}
	}

	public void LPGHBBNLIFA()
	{
		UnityEngine.Object.Destroy(JHEGANBKOKM);
		JHEGANBKOKM = ScriptableObject.CreateInstance<GraphicsProfile>();
		BCPOHOJMHIG();
		FFADHFGKCBB();
	}

	public void EMGKNFFEFAF()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eShadowValue");
			FGJOHBEKDNN(JHEGANBKOKM);
		}
	}

	public void DHIPGPGNPAB()
	{
		if (HGPAFJNOENM.COIDGLLAMHB() < DOIAAKIFOEE.CJCNMFMKLGE.Length)
		{
			JHEGANBKOKM.RenderScale.value = DOIAAKIFOEE.CJCNMFMKLGE[HGPAFJNOENM.COIDGLLAMHB()] + 0.1f;
		}
	}

	public void FJADCPBDBJH()
	{
		Debug.Log("mem " + SystemInfo.systemMemorySize + " pad " + IFONOONFFFM.HMANJPOECNA().ToString());
		if (IFONOONFFFM.DHJHGPKPPKI())
		{
			float num = (float)Screen.width / (float)Screen.height;
			int num2 = IFONOONFFFM.DGIBGFDDICD(Screen.width);
			float num3 = (float)num2 / num;
			Debug.Log("setRes " + num2 + " " + num3);
			Screen.SetResolution(num2, (int)num3, fullscreen: true);
		}
	}

	public bool KMKDHDLJMKE()
	{
		return UniversalRenderPipeline.EnableBaseCameraRender;
	}

	public void MJGMEHKLALF()
	{
	}

	public static HMKGEBEPHCC EOMACILKPHN()
	{
		if (SystemInfo.systemMemorySize < 4096)
		{
			return HMKGEBEPHCC.Low;
		}
		return Singleton<MBHDLHCPHHN>.Instance.FPDDMAJDCAF;
	}

	public void HCOBOFAEIHC()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("ePostprocessingValue");
			ILCLIHIHMJC(JHEGANBKOKM);
			LLAOMNCNDFE(JHEGANBKOKM);
		}
	}

	public void FFADHFGKCBB()
	{
		if (!DEOKFECFABF)
		{
			VolumeManager.instance.AddBaseComponentTypes(HPAALGOLIFL.PKNGBLGCNKC());
			DEOKFECFABF = true;
		}
		string text = "";
		string text2 = "Assets/Settings/GFRenderPipelineAsset_DX11_GL.asset";
		if (text == "")
		{
			text = text2;
		}
		if (!(IGEKDLHIGFD != null) || !(GraphicsSettings.renderPipelineAsset == IGEKDLHIGFD))
		{
			if ((bool)GraphicsSettings.renderPipelineAsset)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(GraphicsSettings.renderPipelineAsset);
			}
			UniversalRenderPipelineAsset iGEKDLHIGFD = Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<UniversalRenderPipelineAsset>(text);
			IGEKDLHIGFD = iGEKDLHIGFD;
		}
		GraphicsSettings.renderPipelineAsset = IGEKDLHIGFD;
		QualitySettings.renderPipeline = IGEKDLHIGFD;
		LoggerHelper.Error("-->【GraphicssettingsManager.setRenderPipelineAsset】 8");
	}

	protected override void PPDFDNHBAIB()
	{
		HGPAFJNOENM.GCOIBHGFMOC();
		base.PPDFDNHBAIB();
	}

	public void LMJHCOPDAFK()
	{
		IntPtr processWnd = ClientTools.GetProcessWnd();
		GameRoot.Instance.StartCoroutineSys(ClientTools.RestoreFullScreen(processWnd));
	}

	public void OBGGPALDDAL()
	{
		if (MPFMCCHNEDA != OPAIOHOAACK.None)
		{
			LJGHGGAFCNP("eOutlineValue");
			IMCGNLCICMH(JHEGANBKOKM);
		}
	}

	public void JDOOOPHOOOC(int FGCMPAFPBJP, int KLCPEBDGJAM, FullScreenMode GDOKHMHOCKH)
	{
		FullScreenMode fullScreenMode = GDOKHMHOCKH;
		fullScreenMode = GDOKHMHOCKH;
		FEBKOIPPNLD = ((FGCMPAFPBJP > KLCPEBDGJAM) ? new Vector2Int(FGCMPAFPBJP, KLCPEBDGJAM) : new Vector2Int(KLCPEBDGJAM, FGCMPAFPBJP));
		Screen.SetResolution(FEBKOIPPNLD.x, FEBKOIPPNLD.y, fullScreenMode);
		CLNBLIEAFHJ = true;
		GPFCCIIOAOP = Time.unscaledTime;
		Singleton<MessageSystemEx>.Instance.SendMessage(4015u, null);
	}

	public void AMNHCOFGHKD()
	{
	}

	private void FOIJIAIACJP(string KPCLALOPPDC, bool FMDHHEJLPML)
	{
		if (FMDHHEJLPML)
		{
			Shader.EnableKeyword(KPCLALOPPDC);
		}
		else
		{
			Shader.DisableKeyword(KPCLALOPPDC);
		}
	}

	private void KCFEMHDBOHB(ref UniversalRenderPipelineAsset APCKACAFNBB, GraphicsProfile EMFHHFBJIBH)
	{
		APCKACAFNBB.renderScale = OGKEPHALOMP(EMFHHFBJIBH.RenderScale.value);
	}
}
