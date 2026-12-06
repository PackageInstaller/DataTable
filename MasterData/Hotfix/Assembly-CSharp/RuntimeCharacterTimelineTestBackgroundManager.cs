using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class RuntimeCharacterTimelineTestBackgroundManager : MonoBehaviour
{
	public class EABENNIGAAA
	{
		public uint BJHIGAPDGBP;

		public string MJLOJFKOEED;

		public string JFALKJFCCDE;

		public string MKOAPFHOOAG;

		public string BCOCAKLHABK;

		public bool KGEIJOMGBFG;

		public EABENNIGAAA()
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
	}

	public class MAICMAJDFPL
	{
		public int NLCEOGLCJCH;

		public string MJLOJFKOEED;

		public string GPKNFCNHCDE;

		public List<EABENNIGAAA> OLDCFFCHHMK = new List<EABENNIGAAA>();
	}

	private class OLFHMLIEIGL
	{
		public string MJLOJFKOEED;

		public string LPKNPCOLKDJ;

		public OLFHMLIEIGL()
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
	}

	[CompilerGenerated]
	private sealed class GJAPPEDPKDK
	{
		public RuntimeCharacterTimelineTestBackgroundManager _003C_003E4__this;

		public PJOKNCHLJOE loaded;

		public EABENNIGAAA entry;

		public GJAPPEDPKDK()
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

		internal void BAOIMEADMKL()
		{
			if (_003C_003E4__this.HLLANNBCICD == loaded)
			{
				loaded.MHHAIEKFFEC(NMBFAHLNFFF: true);
				LoggerHelper.Info("[TestBackground] 背景场景已就绪 " + entry.JFALKJFCCDE);
			}
		}
	}

	[CompilerGenerated]
	private sealed class KCJENFNGCOC
	{
		public LODCustomGroup lod;

		public KCJENFNGCOC()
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

		internal void EELLABIHJFA()
		{
			lod.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
		}
	}

	public const string NodeName = "[CharacterTestBackgroundManager]";

	private const int OBKHFJEJNHO = 6;

	private const string AAEIMENPKHB = "Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/{0}/{0}.unity";

	private static readonly string[] ADJPLLDAHEB = new string[14]
	{
		"_ArtNode", "_LightSetting", "_Environment", "_Environment_GFPC", "_Terrain_GFPC", "_SceneEffect", "_SceneEffect_GFPC", "_PostEffect", "Skybox-Panoramic Light", "Reflection Box Background",
		"Reflection Prebake Camera Root", "Light Probe Group", "collider", "Panel"
	};

	public static readonly string[] PrefabPresets = new string[1] { "test_char_up" };

	private static readonly OLFHMLIEIGL[] PHKOFPGBCIO = new OLFHMLIEIGL[3]
	{
		new OLFHMLIEIGL
		{
			MJLOJFKOEED = "指挥室 02Aimo_Command_Room",
			LPKNPCOLKDJ = "Assets/ArtsResource/Scene/Aimo/02Aimo_Command_Room/02Aimo_Command_Room.unity"
		},
		new OLFHMLIEIGL
		{
			MJLOJFKOEED = "休息室 06Aimo_Dorm",
			LPKNPCOLKDJ = "Assets/ArtsResource/Scene/Aimo/06Aimo_Dorm/06Aimo_Dorm.unity"
		},
		new OLFHMLIEIGL
		{
			MJLOJFKOEED = "大休息室 01Aimo_Lobby_Running",
			LPKNPCOLKDJ = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running.unity"
		}
	};

	private const int JNAPLJCHJLM = 100;

	private const uint JHFDJEDAFIH = 900001u;

	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestBackgroundManager DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private string PKCIMHDBKPA__BackingField;

	[CompilerGenerated]
	private uint BMDMALGDKLA__BackingField;

	[CompilerGenerated]
	private int KCKINDHNNNN__BackingField;

	[CompilerGenerated]
	private float LAANNGFFNHC__BackingField;

	private List<MAICMAJDFPL> PLGBHNIOJNE;

	private PJOKNCHLJOE HLLANNBCICD;

	private GameObject MLJDJMHELDN;

	private readonly List<GameObject> KCJOKHAHECK = new List<GameObject>();

	[CompilerGenerated]
	private bool KENGBPJMGIP__BackingField = true;

	public static RuntimeCharacterTimelineTestBackgroundManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public string MNKLCLCPFKM
	{
		[CompilerGenerated]
		get
		{
			return PKCIMHDBKPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKCIMHDBKPA__BackingField = value;
		}
	}

	public uint OMAIKMJICLN
	{
		[CompilerGenerated]
		get
		{
			return BMDMALGDKLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMDMALGDKLA__BackingField = value;
		}
	}

	public List<MAICMAJDFPL> FFLPODLAEAA
	{
		get
		{
			LDJAFODBFKH();
			return PLGBHNIOJNE;
		}
	}

	public int ADEAABHAMIJ
	{
		[CompilerGenerated]
		get
		{
			return KCKINDHNNNN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KCKINDHNNNN__BackingField = value;
		}
	}

	public float OLDPHLPCCLF
	{
		[CompilerGenerated]
		get
		{
			return LAANNGFFNHC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LAANNGFFNHC__BackingField = value;
		}
	}

	public bool IOKMGCHEKCA
	{
		[CompilerGenerated]
		get
		{
			return KENGBPJMGIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KENGBPJMGIP__BackingField = value;
		}
	}

	public bool HEFMGNKCGDO => MLJDJMHELDN != null;

	public void KCCFLHAEGFG()
	{
		ACLJJGJIGON();
		ALLAJFEAIEK();
		FNAMAEALBEI(KGLHBNLBMMA: true);
		OMAIKMJICLN = 0u;
		MNKLCLCPFKM = null;
	}

	private void BKOILNGLFBN(EABENNIGAAA AKOPIEPIMGE)
	{
		MLJDJMHELDN = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AKOPIEPIMGE.MKOAPFHOOAG);
		if (MLJDJMHELDN == null)
		{
			LoggerHelper.Error("[TestBackground] 取不到背景 timeline prefab：" + AKOPIEPIMGE.MKOAPFHOOAG);
			return;
		}
		MLJDJMHELDN.name = "[TestBackgroundTimeline] " + AKOPIEPIMGE.MJLOJFKOEED;
		MLJDJMHELDN.transform.SetParent(transform, worldPositionStays: false);
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(MLJDJMHELDN.transform);
		FNAMAEALBEI(KGLHBNLBMMA: false);
		PPJKDDCDKHC(NBAGLKOAJLE: false);
		LODCustomGroup[] componentsInChildren = MLJDJMHELDN.GetComponentsInChildren<LODCustomGroup>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			KCJENFNGCOC CS_0024_003C_003E8__locals4 = new KCJENFNGCOC();
			CS_0024_003C_003E8__locals4.lod = componentsInChildren[i];
			CS_0024_003C_003E8__locals4.lod.MLMEEEDKBPA(DEGIKJNDPNE: true);
			CS_0024_003C_003E8__locals4.lod.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				CS_0024_003C_003E8__locals4.lod.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
			});
		}
		MLGLLFFLEIO();
		PlayableDirector componentInChildren = MLJDJMHELDN.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.Play();
			LoggerHelper.Info("[TestBackground] 背景 timeline 开播：" + MLJDJMHELDN.name + "（" + AKOPIEPIMGE.MKOAPFHOOAG + "）");
		}
		else
		{
			LoggerHelper.Info("[TestBackground] " + AKOPIEPIMGE.MKOAPFHOOAG + " 里没有 PlayableDirector，只把美术摆上来了");
		}
		PBDKMBDDFCI();
		OMAIKMJICLN = AKOPIEPIMGE.BJHIGAPDGBP;
		MNKLCLCPFKM = AKOPIEPIMGE.MJLOJFKOEED;
		LoggerHelper.Info($"[TestBackground] 切背景（timeline）id={AKOPIEPIMGE.BJHIGAPDGBP} prefab={AKOPIEPIMGE.MKOAPFHOOAG} lods={componentsInChildren.Length} " + $"接管相机={IOKMGCHEKCA}");
	}

	public void PPJKDDCDKHC(bool NBAGLKOAJLE)
	{
		IOKMGCHEKCA = NBAGLKOAJLE;
		MLGLLFFLEIO();
	}

	private Scene CHNADHPKJPP()
	{
		PLDJEJPNAMB pLDJEJPNAMB = BarrackHelper.GMOEDEAPDJM;
		if (pLDJEJPNAMB != null && pLDJEJPNAMB.GAIJCGKOOKH.IsValid())
		{
			return pLDJEJPNAMB.GAIJCGKOOKH;
		}
		return gameObject.scene;
	}

	private static string DOHJNCMAJAB(PFBGCEMMBHO DMLAAAJAFLL)
	{
		string text = ((DMLAAAJAFLL.LOFOELMBDBM != null) ? DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE : null);
		if (string.IsNullOrEmpty(text))
		{
			return $"#{DMLAAAJAFLL.IHCHOJFOAAJ}";
		}
		return text;
	}

	private void MLGLLFFLEIO()
	{
		RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
		Camera camera = ((runtimeCharacterTimelineTestCameraManager != null) ? runtimeCharacterTimelineTestCameraManager.HCLHKANHJGB : null);
		if (MLJDJMHELDN == null)
		{
			if (camera != null)
			{
				camera.enabled = true;
			}
			return;
		}
		Camera[] componentsInChildren = MLJDJMHELDN.GetComponentsInChildren<Camera>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = !IOKMGCHEKCA;
		}
		if (!IOKMGCHEKCA && componentsInChildren.Length == 0)
		{
			LoggerHelper.Info("[TestBackground] 这套背景 prefab 里没有相机，镜头还是我们的（否则纯黑）");
		}
		bool flag = !IOKMGCHEKCA && componentsInChildren.Length != 0;
		if (camera != null)
		{
			camera.enabled = !flag;
		}
	}

	private void LDJAFODBFKH()
	{
		if (PLGBHNIOJNE != null)
		{
			return;
		}
		PLGBHNIOJNE = new List<MAICMAJDFPL>();
		try
		{
			StcTableDataMap<DCBHOFEKLFP> stcTableDataMap = LKPKEOCIFAI.BOJPKHFJILB;
			if (stcTableDataMap == null)
			{
				LoggerHelper.Error("[TestBackground] 取不到 listCommandBackgroundByTypeDatas");
				return;
			}
			stcTableDataMap.ForcePreLoadAll();
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				DCBHOFEKLFP dCBHOFEKLFP = stcTableDataMap[i];
				if (dCBHOFEKLFP == null || dCBHOFEKLFP.BJHIGAPDGBP == null)
				{
					continue;
				}
				int num = (int)dCBHOFEKLFP.NLCEOGLCJCH;
				MAICMAJDFPL mAICMAJDFPL = new MAICMAJDFPL
				{
					NLCEOGLCJCH = num,
					MJLOJFKOEED = IBJABHBGBOE(num),
					GPKNFCNHCDE = CDAKKMKKJAE(num)
				};
				for (int j = 0; j < dCBHOFEKLFP.BJHIGAPDGBP.Count; j++)
				{
					PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(dCBHOFEKLFP.BJHIGAPDGBP[j]);
					if (dataById != null)
					{
						EABENNIGAAA eABENNIGAAA = new EABENNIGAAA
						{
							BJHIGAPDGBP = dataById.IHCHOJFOAAJ,
							MJLOJFKOEED = DOHJNCMAJAB(dataById)
						};
						DOEEGLGOHGP(dataById, eABENNIGAAA);
						mAICMAJDFPL.OLDCFFCHHMK.Add(eABENNIGAAA);
					}
				}
				PLGBHNIOJNE.Add(mAICMAJDFPL);
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[TestBackground] listCommandBackgroundByTypeDatas 遍历失败：{arg}");
		}
		PLGBHNIOJNE.Sort((MAICMAJDFPL a, MAICMAJDFPL b) => a.NLCEOGLCJCH.CompareTo(b.NLCEOGLCJCH));
		MAICMAJDFPL mAICMAJDFPL2 = new MAICMAJDFPL
		{
			NLCEOGLCJCH = 100,
			MJLOJFKOEED = "场景美术",
			GPKNFCNHCDE = "场景"
		};
		for (int num2 = 0; num2 < PHKOFPGBCIO.Length; num2++)
		{
			mAICMAJDFPL2.OLDCFFCHHMK.Add(new EABENNIGAAA
			{
				BJHIGAPDGBP = (uint)(900001 + num2),
				MJLOJFKOEED = PHKOFPGBCIO[num2].MJLOJFKOEED,
				JFALKJFCCDE = PHKOFPGBCIO[num2].LPKNPCOLKDJ,
				BCOCAKLHABK = PHKOFPGBCIO[num2].LPKNPCOLKDJ,
				KGEIJOMGBFG = true
			});
		}
		PLGBHNIOJNE.Add(mAICMAJDFPL2);
		string text = string.Empty;
		for (int num3 = 0; num3 < PLGBHNIOJNE.Count; num3++)
		{
			int num4 = 0;
			for (int num5 = 0; num5 < PLGBHNIOJNE.get_Item(num3).OLDCFFCHHMK.Count; num5++)
			{
				if (PLGBHNIOJNE.get_Item(num3).OLDCFFCHHMK.get_Item(num5).KGEIJOMGBFG)
				{
					num4++;
				}
			}
			text += $"\n  type{PLGBHNIOJNE.get_Item(num3).NLCEOGLCJCH} {PLGBHNIOJNE.get_Item(num3).MJLOJFKOEED}：{PLGBHNIOJNE.get_Item(num3).OLDCFFCHHMK.Count} 条，可加载 {num4}";
		}
		LoggerHelper.Info($"[TestBackground] 背景共 {PLGBHNIOJNE.Count} 类：{text}");
	}

	private void OnDestroy()
	{
		KCCFLHAEGFG();
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(transform);
	}

	private void ACLJJGJIGON()
	{
		if (MLJDJMHELDN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MLJDJMHELDN);
			MLJDJMHELDN = null;
		}
		if (HLLANNBCICD != null)
		{
			HLLANNBCICD.GCOIBHGFMOC();
			HLLANNBCICD = null;
		}
		MLGLLFFLEIO();
	}

	public void FJCKNDEFDKB(EABENNIGAAA AKOPIEPIMGE)
	{
		if (AKOPIEPIMGE == null)
		{
			return;
		}
		if (!AKOPIEPIMGE.KGEIJOMGBFG)
		{
			LoggerHelper.Info("[TestBackground] " + AKOPIEPIMGE.MJLOJFKOEED + " 不能当背景加载：" + AKOPIEPIMGE.BCOCAKLHABK);
			return;
		}
		ACLJJGJIGON();
		if (!string.IsNullOrEmpty(AKOPIEPIMGE.JFALKJFCCDE))
		{
			IADCFBGBEMO(AKOPIEPIMGE);
		}
		else if (!string.IsNullOrEmpty(AKOPIEPIMGE.MKOAPFHOOAG))
		{
			BKOILNGLFBN(AKOPIEPIMGE);
		}
		else
		{
			LoggerHelper.Error("[TestBackground] " + AKOPIEPIMGE.MJLOJFKOEED + " 标着可加载但两条路径都是空的（策略写错了）");
		}
	}

	private static void FNAMAEALBEI(bool KGLHBNLBMMA)
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		if (!(runtimeCharacterTimelineTestActorManager == null) && !(runtimeCharacterTimelineTestActorManager.FGHIOHCPJCF == null))
		{
			runtimeCharacterTimelineTestActorManager.FGHIOHCPJCF.SetActive(KGLHBNLBMMA);
		}
	}

	public void HAHEOJMIAFE(string OEGJLBAHNMI)
	{
		if (!string.IsNullOrEmpty(OEGJLBAHNMI))
		{
			ACLJJGJIGON();
			MLJDJMHELDN = Singleton<JIHMNDGPNMF>.Instance.EBKGALAJMJM(OEGJLBAHNMI);
			if (MLJDJMHELDN == null)
			{
				LoggerHelper.Error("[TestBackground] 取不到 prefab：Assets/Scene/" + OEGJLBAHNMI + ".prefab");
				return;
			}
			MLJDJMHELDN.name = "[TestBackgroundPrefab] " + OEGJLBAHNMI;
			MLJDJMHELDN.transform.SetParent(transform, worldPositionStays: false);
			RuntimeCharacterTimelineTestManager.BILNIAFOJML(MLJDJMHELDN.transform);
			PBDKMBDDFCI();
			OMAIKMJICLN = 0u;
			MNKLCLCPFKM = OEGJLBAHNMI;
			LoggerHelper.Info("[TestBackground] 切 prefab " + OEGJLBAHNMI);
		}
	}

	private static string IBJABHBGBOE(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => "3D背景", 
			2 => "副官内外景", 
			3 => "Timeline背景", 
			4 => "休息室", 
			5 => "整备室", 
			6 => "T0背景", 
			7 => "大休息室", 
			8 => "大休息室-种花", 
			_ => $"type{PAPJDGEPNMB}", 
		};
	}

	private void PBDKMBDDFCI()
	{
		if (KCJOKHAHECK.Count > 0)
		{
			return;
		}
		Scene scene = CHNADHPKJPP();
		if (!scene.IsValid())
		{
			LoggerHelper.Error("[TestBackground] 找不到要藏的环境场景，背景会和原场景叠在一起");
			return;
		}
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (!(gameObject == null))
			{
				if (Array.IndexOf(ADJPLLDAHEB, gameObject.name) < 0)
				{
					text2 = text2 + " " + gameObject.name;
				}
				else if (gameObject.activeSelf)
				{
					KCJOKHAHECK.Add(gameObject);
					gameObject.SetActive(value: false);
					text = text + " " + gameObject.name;
				}
			}
		}
		LoggerHelper.Info($"[TestBackground] 场景 {scene.name} 根节点 {rootGameObjects.Length} 个，" + $"隐藏 {KCJOKHAHECK.Count} 个：{text}；保留：{text2}");
	}

	private void IADCFBGBEMO(EABENNIGAAA AKOPIEPIMGE)
	{
		GJAPPEDPKDK CS_0024_003C_003E8__locals14 = new GJAPPEDPKDK();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.entry = AKOPIEPIMGE;
		CS_0024_003C_003E8__locals14.loaded = new PJOKNCHLJOE(CS_0024_003C_003E8__locals14.entry.JFALKJFCCDE, OHFDBPPNDNM: true);
		HLLANNBCICD = CS_0024_003C_003E8__locals14.loaded;
		CS_0024_003C_003E8__locals14.loaded.IBCFINMOFJL(() =>
		{
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.HLLANNBCICD == CS_0024_003C_003E8__locals14.loaded)
			{
				CS_0024_003C_003E8__locals14.loaded.MHHAIEKFFEC(NMBFAHLNFFF: true);
				LoggerHelper.Info("[TestBackground] 背景场景已就绪 " + CS_0024_003C_003E8__locals14.entry.JFALKJFCCDE);
			}
		});
		PBDKMBDDFCI();
		PPJKDDCDKHC(NBAGLKOAJLE: true);
		FNAMAEALBEI(KGLHBNLBMMA: true);
		OMAIKMJICLN = CS_0024_003C_003E8__locals14.entry.BJHIGAPDGBP;
		MNKLCLCPFKM = CS_0024_003C_003E8__locals14.entry.MJLOJFKOEED;
		LoggerHelper.Info($"[TestBackground] 切背景（场景）id={CS_0024_003C_003E8__locals14.entry.BJHIGAPDGBP} scene={CS_0024_003C_003E8__locals14.entry.JFALKJFCCDE}");
	}

	private static void DOEEGLGOHGP(PFBGCEMMBHO DMLAAAJAFLL, EABENNIGAAA AKOPIEPIMGE)
	{
		switch ((int)DMLAAAJAFLL.PAPJDGEPNMB)
		{
		case 6:
		{
			OGICBECHJNO dataById = LKPKEOCIFAI.MMHALPADLPJ.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ);
			if (dataById == null || string.IsNullOrEmpty(dataById.PPGDKONNEKJ))
			{
				AKOPIEPIMGE.BCOCAKLHABK = "缺 T0Timeline 行，推不出场景路径";
				break;
			}
			AKOPIEPIMGE.JFALKJFCCDE = string.Format("Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/{0}/{0}.unity", dataById.PPGDKONNEKJ);
			AKOPIEPIMGE.BCOCAKLHABK = AKOPIEPIMGE.JFALKJFCCDE;
			AKOPIEPIMGE.KGEIJOMGBFG = true;
			break;
		}
		case 3:
			if (string.IsNullOrEmpty(DMLAAAJAFLL.OFCGONAHHGK))
			{
				AKOPIEPIMGE.BCOCAKLHABK = "表里 bg 为空，推不出 prefab 路径";
				break;
			}
			AKOPIEPIMGE.MKOAPFHOOAG = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/" + DMLAAAJAFLL.OFCGONAHHGK + ".prefab";
			AKOPIEPIMGE.BCOCAKLHABK = AKOPIEPIMGE.MKOAPFHOOAG;
			AKOPIEPIMGE.KGEIJOMGBFG = true;
			break;
		default:
			AKOPIEPIMGE.BCOCAKLHABK = "不是独立资源：背景逻辑在对应的 Scene 里（切机位 / 方案），表里没有资源字段";
			break;
		}
	}

	private void ALLAJFEAIEK()
	{
		for (int i = 0; i < KCJOKHAHECK.Count; i++)
		{
			if (KCJOKHAHECK.get_Item(i) != null)
			{
				KCJOKHAHECK.get_Item(i).SetActive(value: true);
			}
		}
		KCJOKHAHECK.Clear();
	}

	private static string CDAKKMKKJAE(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => "3D", 
			2 => "副官", 
			3 => "Timeline", 
			4 => "休息室", 
			5 => "整备室", 
			6 => "T0", 
			7 => "大休息", 
			8 => "种花", 
			_ => PAPJDGEPNMB.ToString(), 
		};
	}
}
