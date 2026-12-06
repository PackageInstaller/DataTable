using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Battle;
using GF2.Message;
using Lobby.World;
using Lobby.World.Model;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

public class JIHMNDGPNMF : global::MMAJNENNFBA<JIHMNDGPNMF>
{
	public enum IPIFOIPCDMF
	{
		birth,
		trigger,
		enemyInfo,
		npcInfo,
		StageConfig,
		StageAddConfig
	}

	[CompilerGenerated]
	private sealed class BKNIIMJGDKA
	{
		public Action<string, UnityEngine.Object, object> callback;

		public BKNIIMJGDKA()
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

		internal void HKKCEOCIFLB(string _path, UnityEngine.Object go, object ud)
		{
			callback(_path, go, ud);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MELKFNADIPN
	{
		public JEFMLGKFABP animPathData;

		public bool isLow;
	}

	[CompilerGenerated]
	private sealed class CMGIDPFKCLL
	{
		public Action<GameObject> callback;

		public CMGIDPFKCLL()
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

		internal void OEMGKMPCBCD(string s, UnityEngine.Object o, object arg3)
		{
			callback?.Invoke(o as GameObject);
		}
	}

	[CompilerGenerated]
	private sealed class JOOOBCKMGHH
	{
		public Action<GameObject> callback;

		public JOOOBCKMGHH()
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

		internal void LOGLHNGPBFA(string s, UnityEngine.Object o, object arg3)
		{
			GameObject obj = o as GameObject;
			callback?.Invoke(obj);
		}
	}

	[CompilerGenerated]
	private sealed class AEMJJOAOIKM
	{
		public Action<GameObject> callback;

		internal void NEGDDLNEDKC(string s, UnityEngine.Object o, object arg3)
		{
			GameObject obj = o as GameObject;
			callback?.Invoke(obj);
		}

		public AEMJJOAOIKM()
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

	private const string BIKNABMIGBC = ".prefab";

	private const string IPJIIHEENCK = ".bt";

	private const string KNLJKBAOBNE = ".xml";

	private const string HEFHLDPIMGC = ".mat";

	private const string DEIFJJBGAMI = ".anim";

	private const string MACIPDEDDLB = ".png";

	private const string HNMAHOFDCEE = ".playable";

	private const string MIKKEAJONAE = ".lua";

	private const string IPMADPMKGPK = ".controller";

	private const string OEPDIKEBMFA = ".overrideController";

	private const string IOMEDJJFACK = ".asset";

	private const string AIPAFHGCIHM = ".shader";

	private const string ELGOMEANOAA = ".bytes";

	private const string LPLNHKPOPPN = ".mat_config.bytes";

	private const string FHCLFACIJHA = ".pb";

	private const string HIEIAACBCMJ = ".otf";

	public const string BGOCHKJGFOJ = "-";

	public const string EOPKKFGMJJL = "_Body";

	public const string GCCAPNANKEG = "_Head";

	public const string NCFHHAOJLHB = "Uni";

	public const string KEHKEFJJMIH = "PUni";

	public const string PKMONBLAOGG = "WUni";

	public const string CKOJFGEBENH = "SUni";

	private const string NHOKBIOGGJI = "_Mirage";

	private IHCLGFGJEKC CKOHFKIKAIM;

	private readonly Dictionary<string, string> KBPLCGKGFJF = new Dictionary<string, string>();

	public static readonly string BIGPMNALJBK = "MapPoint.xml";

	public static readonly string KOBDAAICBEI = "SpawnPoint.xml";

	public static readonly string FKKLFGIJIJJ = "GridPoint.xml";

	public static readonly string OCKBMIEOLDC = "GridCover.xml";

	public Sprite GAAKIGODILO(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return null;
		}
		if (!OICLNGFHCKK.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
		{
			OICLNGFHCKK = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK;
		}
		string lJOKKHADJFE = OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public string IIFDDEEGKPE(string LJOKKHADJFE)
	{
		return "Assets/ConfigPrefab/Nonbattle_Timeline/HallScene_Timeline/" + LJOKKHADJFE + ".prefab";
	}

	public string EBKOMGGCDEB(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public string OPFEHNODOGA(string OICLNGFHCKK)
	{
		return "Assets/Level/" + OICLNGFHCKK;
	}

	public string KDILHCGDOAC(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public Sprite INOLJPEOLIH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/DarkzoneExplore/" + OICLNGFHCKK + ".png";
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	private string IKPNGCKMJKH(string CLPIBAHMDDP, uint IHPGBEIMPGG, bool HMGCGPEGJNL = false, bool GKBBIJKAJJF = false)
	{
		string text = ((IHPGBEIMPGG != 1) ? (CLPIBAHMDDP + "_N") : CLPIBAHMDDP);
		string text2 = FPJKGAIBCFM(CLPIBAHMDDP);
		string text3 = (HMGCGPEGJNL ? "_Gen" : string.Empty);
		string text4 = (OAONAKMOCFH(GKBBIJKAJJF, text2) ? "Low" : string.Empty);
		return string.Format("{0}/{1}/{2}/Animations_0{3}{4}{5}/{6}{7}{8}{9}", "Assets/ArtsResource/Player", text2, CLPIBAHMDDP, IHPGBEIMPGG, text4, text3, text, text4, text3, ".controller");
	}

	public AnimationClip FNJBPNOHJJF(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + "Lobby/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public UnityEngine.Object JIOIOGPMGPN()
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE("Assets/Cutscene/Film/MainStory/Temp/Video/Prefab/CommonVideoPlayer.prefab");
	}

	public T OKECIFAAHKA<T>(string OICLNGFHCKK) where T : UnityEngine.Object
	{
		string lJOKKHADJFE = "Assets/ArtsResource/DarkSpace/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(lJOKKHADJFE);
	}

	public void CDMNPNOIDHE(string OEGJLBAHNMI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe/common/" + OEGJLBAHNMI + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void CEFLMGJLLMM(string CLPIBAHMDDP, uint JPPMKKFOGKO, string MCIGEDGMPKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + "/Animations_0" + JPPMKKFOGKO + "/" + MCIGEDGMPKK + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public UnityEngine.Object MPJNOAENHDA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/Timeline/TimelinePrefabs/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject FEFGPJKFHJM(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/" + OICLNGFHCKK;
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public void JHDHJBEFLBG(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Formation_Anim/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + "_DarkZoneTeam.controller";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<RuntimeAnimatorController>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite KCCFIPDJKCO(int LLHOLOLDGHL)
	{
		string text = "";
		string lJOKKHADJFE = "Assets/_UI/CombatPreparation/Res/CombatPreparation_Character_BG_" + LLHOLOLDGHL switch
		{
			3 => "R", 
			4 => "SR", 
			5 => "SSR", 
			_ => "R", 
		} + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void DBNFBGPNKFL(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object CEGOMBCLFEM = null, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/Effect/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, CEGOMBCLFEM);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<UnityEngine.Object>(lJOKKHADJFE, JJKNCOLEFOO, CEGOMBCLFEM);
		}
	}

	public GameObject DIGJEIDLIMM(string OICLNGFHCKK)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	public GameObject PBOKNLGLLIA(string LOFOELMBDBM, string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Dorm/" + LOFOELMBDBM + "/parts/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject DBMFNBPIJNA(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_interaction/" + LOFOELMBDBM + ".prefab";
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return null;
	}

	public Material AGKKAPCGEOD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public RuntimeAnimatorController LJALFHHOFDC()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Prop/HandmadeController.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public Sprite FMLJOANAJKF(string CLPIBAHMDDP, string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/CharacterRes/" + CLPIBAHMDDP + "/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject IPFKJDBEIDH(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public AnimationClip EDBJGLPKIDD(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + "/Animations/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public bool PALHALGPGHD(string CMIJCFHPPEM)
	{
		return Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(BJFCDPINMKJ(CMIJCFHPPEM));
	}

	public RuntimeAnimatorController KGDHMNPLLLC()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/LobbyController/LobbyController.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public GameObject CHJIBGKGNPM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Editor/EditorPrefab/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public RuntimeAnimatorController HPEGLGINJBF(string LJOKKHADJFE)
	{
		string lJOKKHADJFE = "Assets/_UI/Animation/" + LJOKKHADJFE + ".controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public string IMLMEEFDOEL(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/SceneCfg/" + OICLNGFHCKK + "/" + FKKLFGIJIJJ;
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(lJOKKHADJFE);
		if (textAsset == null)
		{
			LoggerHelper.Error("找不到格子配置文件：" + OICLNGFHCKK);
			return string.Empty;
		}
		string text = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return text;
	}

	public ContourOutlineEffectConfig JDFJPJHJFCK(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/EffectConfig/" + OICLNGFHCKK + ".asset";
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<ContourOutlineEffectConfig>(lJOKKHADJFE);
	}

	public void INNDJOJIBMC(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Weapon/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject MOFICEILCPE(string AJBFGKLLGIO, string HDMDHPJBBHP)
	{
		HDMDHPJBBHP = string.Format(HDMDHPJBBHP, AJBFGKLLGIO);
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_NPC_Timeline/" + AJBFGKLLGIO + "/" + HDMDHPJBBHP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject IDOCLMMMDFD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void ICIKGCOPEJC(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	private void CGEGAPNJMCD(string OICLNGFHCKK)
	{
		if (!Singleton<FBMILMFLJFI>.Instance.KNBPDFINHAD)
		{
			Debug.LogError("[ResSys] EffectManager 已释放后仍尝试加载战斗特效！fileName = " + OICLNGFHCKK);
		}
	}

	public GameObject AIENFCKDMCG(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UICommonFramework/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public static string BIKLDDDGCOO(HAFCFMEDFKB FJOHFBDLKDH, string JBDJOANEGBO)
	{
		if (FJOHFBDLKDH.NLCJHAFHLMG != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FJOHFBDLKDH.NLCJHAFHLMG);
			if (dataById != null)
			{
				string text = "_SpecialSkill";
				return "Assets/Cutscene/3D/Common/Timeline/SkillTimeline/" + dataById.MMJMDKLAPAH + "/" + dataById.MMJMDKLAPAH + text + JBDJOANEGBO + ".prefab";
			}
		}
		Debug.LogError($"找不到id = {FJOHFBDLKDH.NLCJHAFHLMG} 的Clothes表数据");
		return null;
	}

	public Sprite BNBMHALNOEH(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>("Assets/ArtsResource/2DRes/CG/" + OICLNGFHCKK + ".png");
	}

	public void JGEKIDNCDCA(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/NPC/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject MBLCGLHCGJA(string KEPFOCNKMLC, string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/lounge/Player/" + KEPFOCNKMLC + "/Timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void GHPNMCHAFEO(string JEDILGLPDCD, string MICLJJNHJEA, string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Avatar/" + JEDILGLPDCD + "_" + MICLJJNHJEA + "_" + CLPIBAHMDDP + DDAEOAEOPFF;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public GameObject DEBLBKMAFNE(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public VolumeProfile DBFEMBGJNLM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/VolumeProfile/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<VolumeProfile>(lJOKKHADJFE);
	}

	public Font BDLOLCOEHLF(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Fonts/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Font>(lJOKKHADJFE);
	}

	public byte[] HMKPNHOFCAD(string OICLNGFHCKK)
	{
		string text = "Assets/Config/darkzone_config/DzEditorMapPkg/map_config/" + OICLNGFHCKK + ".bytes";
		byte[] result = Singleton<AHLDGDCHIPA>.Instance.KJGJDMKBCJI(text);
		Debug.Log("原生资源加载" + text);
		return result;
	}

	public string DCBJJBJKONI(HGDAPNHKOBM OHOBGIGFMNL, uint MFEDIPDEJIO)
	{
		return DCBJJBJKONI(OHOBGIGFMNL.OIHEGFCFBPG, OHOBGIGFMNL.IHOPFHFDILB(MFEDIPDEJIO));
	}

	public AnimationClip AHGINPMENMH(string CLPIBAHMDDP, uint JPPMKKFOGKO, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + "/Animations_0" + JPPMKKFOGKO + "/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public GameObject LLLONIEJFCK(string CLPIBAHMDDP, bool MAJCNGOOKII)
	{
		string lJOKKHADJFE = (MAJCNGOOKII ? "Assets/ConfigPrefab/Character/Enemy" : "Assets/ConfigPrefab/Character/Player") + "/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void PLNADIGFDNH(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object CEGOMBCLFEM = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0003: Unknown opcode: 0xA6*/;
	}

	public GameObject CPGMCIAPIKN(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = LJOKKHADJFE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void LPBOJIEKONB(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Character/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void CIALDILCLKN(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = EBKOMGGCDEB(OICLNGFHCKK);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public string BOCLIEFPKMP(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return string.Empty;
		}
		return "Assets/ArtsResource/Effect/Effect_sum/Es/" + OICLNGFHCKK + ".prefab";
	}

	public byte[] NHDNPCJCGFP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/MoveData/" + OICLNGFHCKK + ".bytes";
		TextAsset textAsset = (TextAsset)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
		byte[] result = ((textAsset != null) ? textAsset.bytes : null);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return result;
	}

	public UnityEngine.Object JOHKHPHPKGK(string PPGCGCIKIIF, string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/BossPerform/" + PPGCGCIKIIF + "/" + PPGCGCIKIIF + "_" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject GDCANOBHPMI(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/TutorialGuide/" + OICLNGFHCKK + ".prefab";
		return (GameObject)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public Material BMEGCGKDHBM(int LLHOLOLDGHL)
	{
		string lJOKKHADJFE = string.Format("{0}/Gacha/Materials/s_gacha_container_{1}{2}", "Assets/ArtsResource/Scene", LLHOLOLDGHL, ".mat");
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject PJKLGBAFLLN(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string DPMPGCOKPEE(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/MiniShoot/Prefabs/" + OICLNGFHCKK;
		return OICLNGFHCKK;
	}

	public GameObject IKMAHCNNMNC(string OEGJLBAHNMI)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/" + OEGJLBAHNMI + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject DIGNNLMKBAB(uint CABMHIFLLGP)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		if (dataById != null)
		{
			string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/SupportTeam_Timeline/" + dataById.CLPIBAHMDDP + "/c_" + dataById.CLPIBAHMDDP + "_MemberA_Idle.prefab";
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return null;
	}

	public void AIOGGLLGCBD(string CLPIBAHMDDP, string MCIGEDGMPKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		MCIGEDGMPKK = string.Format(MCIGEDGMPKK, CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + "Lobby/" + MCIGEDGMPKK + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject EOOODOPGDDP(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/Object/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string MAHBLGKJABK(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public void ICPJCIANIHH(string CLPIBAHMDDP, float PJPHIKMGLDE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + text + "Love/Animations/c_" + CLPIBAHMDDP + "_Love_" + PJPHIKMGLDE + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject GMPKOEHJFDB(string OICLNGFHCKK, string LKJJDDCIOML, bool BLHNANEHGND)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Weapon/" + (BLHNANEHGND ? "Player" : "Enemy") + "/" + OICLNGFHCKK + "/" + OICLNGFHCKK + LKJJDDCIOML + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public UnityEngine.Object LFGEHBFNCNF(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/Timeline/AVGTimeline/Playable/" + OICLNGFHCKK + ".playable";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public string NEHMCPEMAEC(string CLPIBAHMDDP)
	{
		return "Assets/ArtsResource/DarkSpace/DarkWorldAniCtrl/Enemy/DzAniList/" + CLPIBAHMDDP + ".overrideController";
	}

	public GameObject ALIEOMDMDBN(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Character/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public static string FPJKGAIBCFM(string CLPIBAHMDDP)
	{
		int num = CLPIBAHMDDP.IndexOf("SSR", StringComparison.Ordinal);
		if (num == -1)
		{
			num = CLPIBAHMDDP.IndexOf("SR", StringComparison.Ordinal);
		}
		if (num > 0)
		{
			return CLPIBAHMDDP.Substring(0, num);
		}
		return CLPIBAHMDDP;
	}

	public string CBIPFKHDBAA(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public Sprite OOIALDOLBOF(string EJNJHOLBNFI, string OICLNGFHCKK)
	{
		if (!EJNJHOLBNFI.StartsWith("Assets/_UI/"))
		{
			EJNJHOLBNFI = "Assets/_UI/" + EJNJHOLBNFI;
		}
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public GameObject CGPCEHKGGOI(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string OBHNKMMMGCL(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return string.Empty;
		}
		return "Assets/ArtsResource/Effect/Effect_sum/Es/SFX/" + OICLNGFHCKK + ".prefab";
	}

	public void BALGOGOBLNM(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/CommandCenter/Character/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE);
	}

	public Sprite BKBKGPKNAFI(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Combat/" + OICLNGFHCKK + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void OJLLFBELLFB(string LOFOELMBDBM, Action<GameObject> JJKNCOLEFOO)
	{
		JOOOBCKMGHH CS_0024_003C_003E8__locals2 = new JOOOBCKMGHH();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/" + LOFOELMBDBM + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string s, UnityEngine.Object o, object arg3) =>
		{
			GameObject obj = o as GameObject;
			CS_0024_003C_003E8__locals2.callback?.Invoke(obj);
		});
	}

	public UnityEngine.Object EBNFHPIIMIE(string OIHEGFCFBPG, string IFPFEPOKMOK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/BossPerform/" + OIHEGFCFBPG + "/" + IFPFEPOKMOK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void LDPOLOBFHJO(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public string HHAJFINFCML(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		return "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/" + CLPIBAHMDDP + "/" + MCIGEDGMPKK + ".anim";
	}

	public Sprite AHPLGKIEBKA(string EJNJHOLBNFI, string OICLNGFHCKK)
	{
		if (!EJNJHOLBNFI.StartsWith("Assets/_UI/UIRes/Atlas"))
		{
			EJNJHOLBNFI = "Assets/_UI/UIRes/Atlas/" + EJNJHOLBNFI;
		}
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public Sprite NGOEMBEOPEN(string JMEANDNHGMI, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Avatar/" + JMEANDNHGMI + DDAEOAEOPFF;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject DCDJCMFEBIA(HAFCFMEDFKB FJOHFBDLKDH, string JBDJOANEGBO, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(BIKLDDDGCOO(FJOHFBDLKDH, JBDJOANEGBO), NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void AMBJMMHHOBL(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/" + CLPIBAHMDDP + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public RuntimeAnimatorController IFCJHMEBKND(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Formation_Anim/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + "_DarkZoneTeam.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public void HDJBHLLKGNP(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Character/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite NHJEDHPGNFD(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/ChrSkinPic/" + CLPIBAHMDDP + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void JCNEDICJGPH(string CLPIBAHMDDP, string MCIGEDGMPKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Command_Anim/" + CLPIBAHMDDP + "/" + MCIGEDGMPKK + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject PABFNFAAMEK(string CLPIBAHMDDP, string HDMDHPJBBHP)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/" + text + "Lobby/" + HDMDHPJBBHP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Material PBKOGBDEILC(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Replacement/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject PEBDABPDEND(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Weapon/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public UnityEngine.Object AEGFAPFCJBF(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/ScreenSwitch/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public AnimationClip NKIIEIBBJLL(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/DormRes/I_dorm_bedroom/animation/clips/" + OICLNGFHCKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public GameObject LLFCEAMCMLE(string KHLHKEJGHCE)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(BJFCDPINMKJ(KHLHKEJGHCE));
	}

	public Sprite DBJLKJJIBFH(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>("Assets/ArtsResource/2DRes/TutorialRes/" + OICLNGFHCKK + ".png");
	}

	public string PFBGFCKCJFC(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/Darkzone/BT/MonsterState/" + OICLNGFHCKK + ".bt";
		return OICLNGFHCKK;
	}

	public GameObject GMPKOEHJFDB(string OICLNGFHCKK, string LKJJDDCIOML)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Weapon/" + OICLNGFHCKK + "/" + OICLNGFHCKK + LKJJDDCIOML + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Material CAIABEJGCGI(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Aimo_room/Replacement/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public unsafe AnimationClip BDLNFCAACPI(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/) && /*Error near IL_0008: Stack underflow*/== /*Error near IL_0008: Stack underflow*/)
			{
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error near IL_000a: Unknown opcode: 0xB2*/;
				}
				/*Error near IL_0023: Invalid calli metadata token*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((ushort[])/*Error near IL_0042: Stack underflow*/)[/*Error near IL_0042: Stack underflow*/];
			_ = 6;
			/*Error near IL_0043: Unknown opcode: 0xF6*/;
		}
		_ = null;
		/*Error near IL_001f: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public RuntimeAnimatorController GIEPMGHIEPE(string CLPIBAHMDDP, string DDMNDLPGIIF)
	{
		string text = CLPIBAHMDDP + "/" + DDMNDLPGIIF;
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/" + text + ".controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public string PFMDGGCDKJF(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/MiniShoot/" + OICLNGFHCKK;
		return OICLNGFHCKK;
	}

	public AnimationClip EFEKCGPAGHC(string FBIHLBMACFJ, string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Dorm/Prop/" + FBIHLBMACFJ + "/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public GameObject FEEHJALECPN(string LJOKKHADJFE)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/LobbyTimeline/" + LJOKKHADJFE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject LNNBHKCMLHP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/VictoryPerfomance/Environment/VictoryPerfomanceStage/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void HPOHDPMNPBM(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/_UI/Character/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public UnityEngine.Object AGAKFHCPBKP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject EDCACEKPLIO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/OtherPrefab/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject FGEBCNHFIHI(HGDAPNHKOBM CINJEKNFILK, uint MFEDIPDEJIO)
	{
		string lJOKKHADJFE = DCBJJBJKONI(CINJEKNFILK, MFEDIPDEJIO);
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void BCHPMAMIDMN(string AIAFJJENNMK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(AIAFJJENNMK, JJKNCOLEFOO);
	}

	public string GLCCDLDAOMO(string FMEGPAFPPMG)
	{
		if (string.IsNullOrEmpty(FMEGPAFPPMG))
		{
			return null;
		}
		if (!FMEGPAFPPMG.StartsWith("Assets/_UI/UIRes/Atlas/"))
		{
			FMEGPAFPPMG = "Assets/_UI/UIRes/Atlas/" + FMEGPAFPPMG;
		}
		return FMEGPAFPPMG + ".png";
	}

	public void EIBLKELKLLG(HAFCFMEDFKB FJOHFBDLKDH, bool JNICACFKOOD, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(GBEENGDMMIA(FJOHFBDLKDH, JNICACFKOOD), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void OEDGIPJPNLI(string KHLHKEJGHCE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE8*/;
	}

	public void DNEJNHECBLN(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		if (MOAEJIFDJCF)
		{
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO);
		}
	}

	public GameObject EIAEHMJLNOC(string LJOKKHADJFE)
	{
		string lJOKKHADJFE = "Assets/_UI/Lobby/" + LJOKKHADJFE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject LLLONIEJFCK(HGDAPNHKOBM CINJEKNFILK, uint MFEDIPDEJIO)
	{
		string lJOKKHADJFE = JECEFMFGDIA(CINJEKNFILK, MFEDIPDEJIO);
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void GOLBIFBBINH(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0003: Unknown opcode: 0xA6*/;
	}

	public string JPPDPPLDBFK(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ArtsResource/Effect/Effect_activity/Shootspace/" + OICLNGFHCKK + ".prefab";
		return OICLNGFHCKK;
	}

	public GameObject JLBDBEKGABD(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Barrack_Timeline/" + LJOKKHADJFE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void PLLIELMDCGP(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public string HPDMLGGGKNB(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return string.Empty;
		}
		return "Assets/ArtsResource/CommonRes/Materials/DarKov/" + OICLNGFHCKK + ".mat";
	}

	public void PFIPJOPMKJC(OHMJJOBIMHE KJLDMPIDMEC, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		string lJOKKHADJFE = JECEFMFGDIA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public string HJCPPFBMDMO(string CLPIBAHMDDP, string MNEODOOAINF)
	{
		return "Assets/ConfigPrefab/Character/Enemy/" + CLPIBAHMDDP + "/" + MNEODOOAINF + ".prefab";
	}

	public string CFFEEGGPKPJ(string OICLNGFHCKK)
	{
		return "Assets/ConfigPrefab/Debug/" + OICLNGFHCKK;
	}

	public Sprite DJPIJMGCPPB(string FMEGPAFPPMG)
	{
		string text = GLCCDLDAOMO(FMEGPAFPPMG);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public GameObject JBBBPIIOMNI(string KABMNOLANPI)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Enemy/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public UnityEngine.Object LOEAKIEGMMD(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Scene/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public string LJPLDDNEOFJ(string CLPIBAHMDDP, string MNEODOOAINF)
	{
		return "Assets/ConfigPrefab/Character/Mirage/" + CLPIBAHMDDP + "_Mirage/" + MNEODOOAINF + "_Mirage.prefab";
	}

	public void FNKKNOJAHDD(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (short)/*Error near IL_0008: Stack underflow*/;
		checked
		{
			_ = (sbyte)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public string OEKBEPMPDDP(string OICLNGFHCKK)
	{
		_ = string.Empty;
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/Config/AVGCfg/" + OICLNGFHCKK);
		if (textAsset == null)
		{
			LoggerHelper.Error("找不到avg文件：" + OICLNGFHCKK);
			return null;
		}
		string text = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return text;
	}

	public string OOKJBAKFGOI(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/Darkzone/BT/CarState/" + OICLNGFHCKK + ".bt";
		return OICLNGFHCKK;
	}

	public Sprite GBMBEEHEMDB(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public Material GDMFDCCOAHO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = GCFKELOLGEJ(OICLNGFHCKK);
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject FGNCBNADIMI(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public AnimationClip FMFOBPLIJKG(string LJOKKHADJFE, string OICLNGFHCKK)
	{
		string lJOKKHADJFE;
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			LJOKKHADJFE = "Groza";
			lJOKKHADJFE = "Assets/lounge/Player/" + LJOKKHADJFE + "/AnimationClips/" + OICLNGFHCKK + ".anim";
		}
		else
		{
			LJOKKHADJFE = LJOKKHADJFE.Replace("\\", "/");
			lJOKKHADJFE = "Assets/ArtsResource/" + LJOKKHADJFE + "/" + OICLNGFHCKK + ".anim";
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public AnimationClip GNAMJBPNPDH(string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Commander/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public void NALPNDBFKCM(string KHLHKEJGHCE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE8*/;
	}

	public string DCBJJBJKONI(string CLPIBAHMDDP, string FPGEFLMBLHH)
	{
		return "Assets/ConfigPrefab/BarrackModel/Character/" + CLPIBAHMDDP + "/" + FPGEFLMBLHH + ".prefab";
	}

	private GameObject PIDKHLCBEBN(string OICLNGFHCKK)
	{
		GameObject gameObject = new GameObject("[DummyVFX]" + OICLNGFHCKK);
		gameObject.AddComponent<DummyVFXMarker>();
		ParticleSystem particleSystem = gameObject.AddComponent<ParticleSystem>();
		ParticleSystem.EmissionModule emission = particleSystem.emission;
		emission.enabled = false;
		ParticleSystem.MainModule main = particleSystem.main;
		main.playOnAwake = false;
		main.loop = false;
		main.startLifetime = new ParticleSystem.MinMaxCurve(0.1f);
		main.startSpeed = new ParticleSystem.MinMaxCurve(0f);
		main.simulationSpeed = 0f;
		particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		return gameObject;
	}

	public Sprite MINGAFFLONE(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/CharacterRes/" + CLPIBAHMDDP + "/Head.png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public UnityEngine.Object DMMPGKHBGNM(string LJOKKHADJFE, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = BDKJCGIIGBE(LJOKKHADJFE);
		if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
		{
			lJOKKHADJFE = IIFDDEEGKPE(LJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void FHIJIPKBGAO(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = BDKJCGIIGBE(LJOKKHADJFE);
		if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
		{
			lJOKKHADJFE = IIFDDEEGKPE(LJOKKHADJFE);
		}
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE);
	}

	public GameObject CNAFAPODFNF(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_interaction/" + LOFOELMBDBM + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject JPIBCGDBGPA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/SLG/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void INAMAANCGNF(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Npc/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public GameObject FGFDKKNHMBE(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public void AHOOJBJEFHL(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, bool FNBGMOGLAIP = true)
	{
		string text = (FNBGMOGLAIP ? "BarrackFX_" : "");
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Other/" + text + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public GameObject HDMGJNCJKKA(string OBPFFNOFNIO)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Handmade/" + OBPFFNOFNIO + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void DHAMPOMHHCM(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/2DRes/CommandCenter/Prefab/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite AHIABDPPLGH(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Activity/AmoWish/Img_AmoWish_Sign_" + CLPIBAHMDDP + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public Sprite IKOBLPKAEOP(string CLPIBAHMDDP, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Item/" + CLPIBAHMDDP + DDAEOAEOPFF;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject HENCCPPEIIC(string LLKBANHJNDK, bool JNFINIOCLBP)
	{
		string text = (JNFINIOCLBP ? "_On" : "_Off");
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/" + LLKBANHJNDK + text + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject ECEIEJGCGOD(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Aimo_MiniInteract/Prefab/" + LOFOELMBDBM + ".prefab";
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return null;
	}

	public void LNMLBNMGHGM(HAFCFMEDFKB FJOHFBDLKDH, string JBDJOANEGBO, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(BIKLDDDGCOO(FJOHFBDLKDH, JBDJOANEGBO), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		LDJMDLCGKLL();
	}

	public Sprite IDCLFCHCJHK(string EJNJHOLBNFI, string OICLNGFHCKK)
	{
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public string IIBOIJDCHGD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/TextData/" + OICLNGFHCKK;
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(lJOKKHADJFE);
		if (textAsset == null)
		{
			LoggerHelper.Error("找不到文件：" + OICLNGFHCKK);
			return null;
		}
		string text = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return text;
	}

	public GameObject DHKMLGNKDEB(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Darkzone/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public UnityEngine.Object FLLEGILJMCA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/" + OICLNGFHCKK + ".asset";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public AnimationClip PBCBAGIOFDG(string FBIHLBMACFJ, string EOBKHEAPFMH, string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + FBIHLBMACFJ + "/" + EOBKHEAPFMH + "/Animations/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public void CFJODGHFGIN(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe/common/Animation/" + CLPIBAHMDDP + ".controller";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<RuntimeAnimatorController>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject JIHBCHBANFI(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/Handmade/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Sprite FGLAHPHKOAM(string FMEGPAFPPMG)
	{
		if (!FMEGPAFPPMG.StartsWith("Assets/ArtsResource/"))
		{
			FMEGPAFPPMG = "Assets/ArtsResource/" + FMEGPAFPPMG;
		}
		string text = FMEGPAFPPMG + ".png";
		ICGIBJMKKJL.JDBICMFCDPD("GetCGSprte Load大CG图打印日志" + text);
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public void PDMBCNDJAMD(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Skill/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject ODLEAPGENCK(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Scene/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public TextAsset GKBPEOOMFBD(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/Config/TextData/" + OICLNGFHCKK);
	}

	public GameObject NHPFPPALJGE(string CLPIBAHMDDP)
	{
		string text = CLPIBAHMDDP.Split('/').Last();
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Showcase/" + CLPIBAHMDDP + "/Models/" + text + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Sprite JPCAGGHMNCH(string JEDILGLPDCD, string MICLJJNHJEA, string CLPIBAHMDDP, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Avatar/" + JEDILGLPDCD + "_" + MICLJJNHJEA + "_" + CLPIBAHMDDP + DDAEOAEOPFF;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void PLLBNEIOPDL(string CLPIBAHMDDP, string HDMDHPJBBHP, Action<GameObject> JJKNCOLEFOO)
	{
		CMGIDPFKCLL CS_0024_003C_003E8__locals2 = new CMGIDPFKCLL();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		HDMDHPJBBHP = string.Format(HDMDHPJBBHP, CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/" + text + "Lobby/" + HDMDHPJBBHP + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string s, UnityEngine.Object o, object arg3) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke(o as GameObject);
		});
	}

	public void DEMNALEAGIL(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public string BGGJMHHOMHH(string LOFOELMBDBM, uint JJDBINEHHEK)
	{
		return "Assets/Config/SceneCfg/" + LOFOELMBDBM + "/" + JJDBINEHHEK;
	}

	public string NGCDDPDCDOM()
	{
		return "Assets/_UI/Sandbox/SandboxChrArrowItem.prefab";
	}

	public GameObject IJEMHDFEJII(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Items/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public RuntimeAnimatorController GKOCOONNFNG()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/AudioChecker_Anim/AudioCheckerCharacter.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public RuntimeAnimatorController EEGHGOFIBPL(string CLPIBAHMDDP, uint IHPGBEIMPGG)
	{
		string lJOKKHADJFE = IKPNGCKMJKH(CLPIBAHMDDP, IHPGBEIMPGG);
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public GameObject BEPJPHMCGMM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UICommonFramework/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public UnityEngine.Object NHBIPOGGIAJ(string OICLNGFHCKK)
	{
		CGEGAPNJMCD(OICLNGFHCKK);
		if (DummyVFXMarker.JEKKLONAJKK)
		{
			return PIDKHLCBEBN(OICLNGFHCKK);
		}
		string text = CBIPFKHDBAA(OICLNGFHCKK);
		UnityEngine.Object obj = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (obj == null)
		{
			Debug.LogErrorFormat("资源找不到！ path = {0}", text);
			obj = new GameObject();
		}
		return obj;
	}

	public void HLKMMMMJFMK(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/GunGetShow/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, null, NMMILDIJDLE);
	}

	public string OKLEOMICCGO(HGDAPNHKOBM CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM, bool HMGCGPEGJNL, bool GKBBIJKAJJF, bool JCBBEFCBIGO = false)
	{
		bool aIMCJLMIGNA = EGPCDADEGAM != null && EGPCDADEGAM.LIAKJDDNDCD() == CINJEKNFILK.OPEILMDEOON;
		return OKLEOMICCGO(CINJEKNFILK, aIMCJLMIGNA, HMGCGPEGJNL, GKBBIJKAJJF, JCBBEFCBIGO);
	}

	public GameObject HFBLFLGPANF(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/Enemy/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject ONCLIIBIPMO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Tokens/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public Material IDMDLIFCFCK(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public Texture NOKJENGDOCF(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/Textures/" + CLPIBAHMDDP + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(lJOKKHADJFE);
	}

	public GameObject OGHIPBNEMIK(Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/_UI/UIEffect/BarrackCamera/P_CameraAnimation.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public GameObject NJLOFJGFLBO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/BattlePass/Effect/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public AnimatorOverrideController ICHAAFLKCJH()
	{
		string text = "";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.OPBFALBBDNO)
		{
			string text2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			string text3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BGACJJINPEP();
			text = "Assets/ArtsResource/Player/" + text2 + "/" + text3 + "Control/" + text3 + ".overrideController";
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GGBBBPHOCHO)
		{
			string text4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			text = "Assets/ArtsResource/Lobby_NPC/" + text4 + "/" + text4 + "Control/" + text4 + ".overrideController";
		}
		else
		{
			string text5 = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
			string text6 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			text = "Assets/ArtsResource/Commander/" + text5 + "/" + text6 + "Control/Animations/" + text6 + ".overrideController";
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimatorOverrideController>(text);
	}

	public GameObject HKDEHNOOPNI(string LJOKKHADJFE, string CLPIBAHMDDP, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/" + LJOKKHADJFE + "/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
	}

	public RuntimeAnimatorController MLLOHFCOMEM(string FBIHLBMACFJ, string EOBKHEAPFMH)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + FBIHLBMACFJ + "/" + EOBKHEAPFMH + "/Animations/" + EOBKHEAPFMH + ".controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public void FAOLJCMFECE(string OEGJLBAHNMI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/ThemeActivity/ActivityKittyCafe/Common/" + OEGJLBAHNMI + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Material MBGKFNGPJBI()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/Materials/Mirage/LeneSSR_Weapon.mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public string JECEFMFGDIA(HGDAPNHKOBM OHOBGIGFMNL, uint MFEDIPDEJIO)
	{
		switch (OHOBGIGFMNL.HGNEHDNOFMH)
		{
		case 1u:
			return OMBBBJONBJB(OHOBGIGFMNL.OIHEGFCFBPG, OHOBGIGFMNL.IHOPFHFDILB(MFEDIPDEJIO));
		case 2u:
			return HJCPPFBMDMO(OHOBGIGFMNL.OIHEGFCFBPG, OHOBGIGFMNL.IHOPFHFDILB(MFEDIPDEJIO));
		case 3u:
			return BBDCHDKFHPP(OHOBGIGFMNL.OIHEGFCFBPG, OHOBGIGFMNL.IHOPFHFDILB(MFEDIPDEJIO));
		case 4u:
			return LJPLDDNEOFJ(OHOBGIGFMNL.OIHEGFCFBPG, OHOBGIGFMNL.IHOPFHFDILB(MFEDIPDEJIO));
		default:
			Debug.LogError($"检查id:{OHOBGIGFMNL.BJHIGAPDGBP}所属的modelconfig的typecode填写是否正确");
			return "";
		}
	}

	public LobbyCommanderAnimOffset HHEIHPGGFIH()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Commander/ControlCommanderAnimOffset.asset";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LobbyCommanderAnimOffset>(lJOKKHADJFE);
	}

	public AnimationClip GIECLDBAIBD(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		MCIGEDGMPKK = string.Format(MCIGEDGMPKK, text);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + text + "Dorm/Animations/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public byte[] MGEKGBJNPAF(string OICLNGFHCKK)
	{
		string text = "Assets/Config/darkzone_config/map_config/" + OICLNGFHCKK + ".bytes";
		byte[] result = Singleton<AHLDGDCHIPA>.Instance.KJGJDMKBCJI(text);
		Debug.Log("原生资源加载" + text);
		return result;
	}

	public void IPCNIHDMMJP(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Npc/" + KABMNOLANPI + "/AutoGenerate_UI.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	internal UnityEngine.Object MBCEMMPGHIA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sub/Materials/" + OICLNGFHCKK + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public void PFBMNIEDBFB(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (short)/*Error near IL_0008: Stack underflow*/;
		checked
		{
			_ = (sbyte)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public GameObject CHKILFLBFME(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Level/Main/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject DHEMOHEABAG(string LOFOELMBDBM)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public string CJNAEBAKDCF(string OICLNGFHCKK)
	{
		return "Assets/Config/darkzone_config/Collider/" + OICLNGFHCKK + ".prefab";
	}

	public Sprite AHLNEAIBCDJ(string DEPHBDAEDJM)
	{
		int num = DEPHBDAEDJM.LastIndexOf('/');
		if (num >= 0)
		{
			DEPHBDAEDJM = DEPHBDAEDJM.Substring(num + 1);
		}
		DEPHBDAEDJM = "Assets/ArtsResource/2DRes/0ob/CG_S/" + DEPHBDAEDJM;
		string lJOKKHADJFE = DEPHBDAEDJM + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public UnityEngine.Object HLPDICOGDCG(string OICLNGFHCKK)
	{
		CGEGAPNJMCD(OICLNGFHCKK);
		string lJOKKHADJFE = CBIPFKHDBAA(OICLNGFHCKK);
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public UnityEngine.Object LCIHEEAFBCD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = JELEFONDEIF(OICLNGFHCKK);
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public void EAEJBHGPCCI(string EJNJHOLBNFI, string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		if (!string.IsNullOrEmpty(OICLNGFHCKK) && !string.IsNullOrEmpty(EJNJHOLBNFI))
		{
			if (!EJNJHOLBNFI.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
			{
				EJNJHOLBNFI = "Assets/_UI/UIRes/Atlas/Icon/" + EJNJHOLBNFI;
			}
			string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
		}
	}

	public void JGFCGAHOGKM(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, uint IHCHOJFOAAJ)
	{
		string lJOKKHADJFE = NNPFJPOPOHG(CLPIBAHMDDP);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, IHCHOJFOAAJ);
	}

	public UnityEngine.Object IODGKIAMDNN(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/" + OICLNGFHCKK + ".asset";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public string BBDCHDKFHPP(string CLPIBAHMDDP, string MNEODOOAINF)
	{
		return "Assets/ConfigPrefab/Character/Summon/" + CLPIBAHMDDP + "/" + MNEODOOAINF + ".prefab";
	}

	public GameObject GMPKOEHJFDB(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(KDILHCGDOAC(OICLNGFHCKK));
	}

	public AnimationClip PKJKKNAGKFN(string MCIGEDGMPKK, bool ENGECHCLIPL = false)
	{
		string text = "";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.OPBFALBBDNO)
		{
			string text2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			string text3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BGACJJINPEP();
			text = ((!ENGECHCLIPL) ? ("Assets/ArtsResource/Player/" + text2 + "/" + text3 + "Control/" + MCIGEDGMPKK + ".anim") : ("Assets/ArtsResource/Player/" + text2 + "/" + text3 + "Lobby/" + MCIGEDGMPKK + ".anim"));
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GGBBBPHOCHO)
		{
			string text4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			text = ((!ENGECHCLIPL) ? ("Assets/ArtsResource/Lobby_NPC/" + text4 + "/" + text4 + "Control/" + MCIGEDGMPKK + ".anim") : ("Assets/ArtsResource/Lobby_NPC/" + text4 + "/Animations/" + MCIGEDGMPKK + ".anim"));
		}
		else
		{
			string text5 = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
			string text6 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NAAAOAMPGIP();
			text = "Assets/ArtsResource/Commander/" + text5 + "/" + text6 + "Control/Animations/" + MCIGEDGMPKK + ".anim";
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(text);
	}

	public GameObject OBNCHEPPIOE(HAFCFMEDFKB FJOHFBDLKDH, bool JNICACFKOOD, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(GBEENGDMMIA(FJOHFBDLKDH, JNICACFKOOD), NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void DBFPGDEJHAL(string DEPHBDAEDJM, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		int num = DEPHBDAEDJM.LastIndexOf('/');
		if (num >= 0)
		{
			DEPHBDAEDJM = DEPHBDAEDJM.Substring(num + 1);
		}
		DEPHBDAEDJM = "Assets/ArtsResource/2DRes/0ob/CG_S/" + DEPHBDAEDJM;
		string text = DEPHBDAEDJM + ".png";
		ICGIBJMKKJL.JDBICMFCDPD("GetCGSprte Load小CG图打印日志" + text);
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(text, JJKNCOLEFOO);
	}

	public GameObject OOOJIIDGEIB(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Character/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject OAHPBMLOFMB(string OICLNGFHCKK, Transform NMMILDIJDLE)
	{
		string lJOKKHADJFE = "Assets/_UI/SimCombat/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
	}

	public GameObject CJCDHJNIAMH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/AVG/Background/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void BKBJOJBOPPC(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Scene/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public void KDAFEIGIOKJ(string LLKBANHJNDK, bool JNFINIOCLBP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, Transform NMMILDIJDLE = null)
	{
		string text = (JNFINIOCLBP ? "_On" : "_Off");
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/" + LLKBANHJNDK + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, null, NMMILDIJDLE);
	}

	public Material ADNAKFBGNCP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Resources/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject HHIFJBGAEDF(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = NNPFJPOPOHG(CLPIBAHMDDP);
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void PGOJGKJKKLL(string PEEPMPDOIEH, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/" + PEEPMPDOIEH + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public byte[] LDOJBPBMJGD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/darkzone_config/" + OICLNGFHCKK + ".bytes";
		TextAsset textAsset = (TextAsset)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
		byte[] result = ((textAsset != null) ? textAsset.bytes : null);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return result;
	}

	public AnimationClip EEPNDPANCPK(string AIAFJJENNMK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(AIAFJJENNMK);
	}

	public GameObject ICLGPIHGEBI(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/KittyCafe/Effect/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public RuntimeAnimatorController POPHMBFOFKP()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Commander/CommanderOtherBase.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public GameObject KMMGLNHOJDD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/DarkSpace/Timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string GCFKELOLGEJ(string OICLNGFHCKK)
	{
		return "Assets/_UI/Combat/Effect/Cover/Materials/" + OICLNGFHCKK + ".mat";
	}

	public T EKFIJHICOJE<T>(string OICLNGFHCKK) where T : UnityEngine.Object
	{
		string lJOKKHADJFE = "Assets/Adv/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(lJOKKHADJFE);
	}

	public GameObject ODKICLAJLGD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UICommonFramework/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject GFALCPLCNLP(Transform NMMILDIJDLE)
	{
		return Singleton<AHLDGDCHIPA>.Instance.KNCABBLGKEH("Assets/ConfigPrefab/HIDInput/VirtualMouse.prefab", NMMILDIJDLE);
	}

	private static bool OAONAKMOCFH(bool GKBBIJKAJJF, string LOFOELMBDBM, bool BNEBOMLBDOL = false)
	{
		if (GKBBIJKAJJF)
		{
			return IFONOONFFFM.EENECLOJDOM(LOFOELMBDBM, BNEBOMLBDOL);
		}
		if (IFONOONFFFM.CIACNDBKDHJ && IFONOONFFFM.DHJHGPKPPKI())
		{
			return IFONOONFFFM.EENECLOJDOM(LOFOELMBDBM, BNEBOMLBDOL);
		}
		return false;
	}

	public GameObject ENHLIJIJOEI()
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/Cutscene/Film/MainStory/Temp/Video/Prefab/CriWareVideoPanel.prefab");
	}

	public GameObject AIGKKKLBFHA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Character/Effect/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Material NPECIJAKOOD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/Effect/GridSfx/Materials/" + OICLNGFHCKK + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject COKDLKJIIIO(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/LOCKED/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string MINDDDKNBDM(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public UnityEngine.Object KLJKKMPLBEP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/" + OICLNGFHCKK + ".playable";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public Sprite DJDHLIOAKLJ(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/CharacterRes/" + CLPIBAHMDDP + "/Bust.png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void NIILHKNGFMC(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/_UI/Lobby/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite LNACCOBCIAP(string AKNDKFHDPIL)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Sprites/" + AKNDKFHDPIL + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject HGAELDHMNFC(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_activity/KittyCafe/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject AOAHJMCFENH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Skill/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void JBAKIDADFJP()
	{
		if (CKOHFKIKAIM != null)
		{
			CKOHFKIKAIM.JNONLBEGMOG();
			CKOHFKIKAIM = null;
		}
	}

	public Material CJBMOAEAKCN(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public Sprite GAAKIGODILO(string EJNJHOLBNFI, string OICLNGFHCKK)
	{
		if (!EJNJHOLBNFI.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
		{
			EJNJHOLBNFI = "Assets/_UI/UIRes/Atlas/Icon/" + EJNJHOLBNFI;
		}
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public void FMKIMMPOMEK(string LOFOELMBDBM, Action<GameObject> JJKNCOLEFOO)
	{
		AEMJJOAOIKM CS_0024_003C_003E8__locals2 = new AEMJJOAOIKM();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/LOCKED/" + LOFOELMBDBM + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string s, UnityEngine.Object o, object arg3) =>
		{
			GameObject obj = o as GameObject;
			CS_0024_003C_003E8__locals2.callback?.Invoke(obj);
		});
	}

	public static string IOGKBLJBFIL(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return string.Empty;
		}
		if (!OICLNGFHCKK.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
		{
			OICLNGFHCKK = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK;
		}
		return OICLNGFHCKK + ".png";
	}

	public void OLEOJDEHIMH(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		if (!string.IsNullOrEmpty(OICLNGFHCKK))
		{
			if (!OICLNGFHCKK.StartsWith("Assets/_UI/UIRes/Atlas"))
			{
				OICLNGFHCKK = "Assets/_UI/UIRes/Atlas/" + OICLNGFHCKK;
			}
			string lJOKKHADJFE = OICLNGFHCKK + ".png";
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
		}
	}

	public string BDKJCGIIGBE(string LJOKKHADJFE)
	{
		return "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/" + LJOKKHADJFE + ".prefab";
	}

	public GameObject MEHMFFFDPNM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Character/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<GameObject>(lJOKKHADJFE);
	}

	public GameObject EPJKAPGKGFE(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Dorm/" + LOFOELMBDBM + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public void NFBFCDMMJBO(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, bool FNBGMOGLAIP = true)
	{
		string text = (FNBGMOGLAIP ? "BarrackFX_" : "");
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Other/" + text + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void ELNFDKEFCJG(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Item/" + CLPIBAHMDDP + DDAEOAEOPFF;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public GameObject EDLCGCOJHEO(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject EBDIKFMNGIM(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_planting/" + LOFOELMBDBM + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	[CompilerGenerated]
	internal static bool EFLOBJNFMIO(ref MELKFNADIPN P_0)
	{
		if (!P_0.animPathData.NHINFNIMJPI)
		{
			return false;
		}
		if (P_0.isLow)
		{
			return true;
		}
		if (IFONOONFFFM.CIACNDBKDHJ && IFONOONFFFM.DHJHGPKPPKI())
		{
			return true;
		}
		return false;
	}

	public GameObject EBKGALAJMJM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Scene/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public Sprite NAMDLNMPNAN(string CLPIBAHMDDP)
	{
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/WeaponPart/" + CLPIBAHMDDP + ".png");
	}

	public Material MDOFIDEIOGB(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ == /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: Invalid branch target*/;
	}

	public AnimationClip LHGJNNIGBBL(string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Store_Anim/Mayling/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public Sprite GBLNAHAECNG(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>("Assets/_UI/Picture/ChapterStory/" + OICLNGFHCKK + ".png");
	}

	public void BOIILBNEIEI(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/Cutscene/DarkSpace/Timeline/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public RuntimeAnimatorController JMMECCMHPBB(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/DarKovFormation_Anim/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public Material ODKNJMMCOKB(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_tpsshoot/Materials/" + OICLNGFHCKK + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject BAGJCMOOBKO(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public GameObject LJDDFMOCHIL(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public GameObject OLEMALPNOHM(string LLKBANHJNDK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/" + LLKBANHJNDK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject IOPIBFFJGGB(string OICLNGFHCKK, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Summon_Cover/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
	}

	public GameObject EIGJJNPGMIG(string KABMNOLANPI)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Character/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public T AAIMHEABHJA<T>(string OICLNGFHCKK) where T : UnityEngine.Object
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/VolumetricLight/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<T>(lJOKKHADJFE);
	}

	public GameObject BNIPOPBOMPI(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void IAOMENHHAAA(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe/common/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject JPIPIPCLGGE(string LOFOELMBDBM)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public void FAFMDKNLKKH(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		JJKNCOLEFOO?.Invoke(OICLNGFHCKK, Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE), LCHDHKPOFMB);
	}

	public GameObject MNIKJNGBCJJ(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public UnityEngine.Object FMBIGMCFGGE(string OBPFFNOFNIO, bool MOAEJIFDJCF = true)
	{
		string text = "Assets/ArtsResource/Effect/AVG/" + OBPFFNOFNIO + ".prefab";
		UnityEngine.Object obj = ((!MOAEJIFDJCF) ? Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(text) : Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text));
		if (obj == null)
		{
			Debug.LogErrorFormat("资源找不到！ path = {0}", text);
			obj = new GameObject();
		}
		return obj;
	}

	public GameObject ECELDPEPMPP(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/DroneAsset/DronePrefab/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string NNPFJPOPOHG(string CLPIBAHMDDP)
	{
		string text = CLPIBAHMDDP;
		int num = text.LastIndexOf('/');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		return "Assets/ConfigPrefab/Weapon/Attachments/" + CLPIBAHMDDP + "/" + text + ".prefab";
	}

	public string ELDBKIMAAON(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/MiniShoot/Prefabs/Normal/" + OICLNGFHCKK;
		return OICLNGFHCKK;
	}

	public RuntimeAnimatorController KBHCDPKJAEK()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Command_Anim/AnimeController/CommonBackDrop.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	private void IDLFBBEDCKE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GameRoot.Instance.CNPBKPOBKKB();
	}

	public UnityEngine.Object KJCMGKJDPIF(string OICLNGFHCKK, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/Effect/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
	}

	public void HNKAGNGMLLC(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite IEBFHBLONCB(string OICLNGFHCKK)
	{
		return APCFNMEIDEM.IEBFHBLONCB(OICLNGFHCKK);
	}

	public Sprite PPPIGJBOECF(string NOAHFPNCGBI)
	{
		string lJOKKHADJFE = "Assets/_UI/Icon/Weapon/" + NOAHFPNCGBI + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public RuntimeAnimatorController CDAOGEFFLOM(string FBIHLBMACFJ, string EOBKHEAPFMH)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Dorm/Prop/" + FBIHLBMACFJ + "/Animations_" + EOBKHEAPFMH + "/" + FBIHLBMACFJ + ".controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public UnityEngine.Object AILJOAOPPHC(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Timeline/Dorm/" + OICLNGFHCKK + ".playable";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public Material DFGMIHPMBGE(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject EPAPLELECAJ(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene/" + LOFOELMBDBM + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public string FEKFJIFCGEG(string OICLNGFHCKK)
	{
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			return string.Empty;
		}
		return "Assets/_UI/ES/KillEffect/" + OICLNGFHCKK + ".prefab";
	}

	public AnimationClip JECHGOANBAH(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Command_Anim/" + CLPIBAHMDDP + "/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public Material FIBNLCPAECP(string OBPFFNOFNIO)
	{
		string text = "Assets/ArtsResource/Effect/AVG/" + OBPFFNOFNIO + ".mat";
		Material material = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(text);
		if (material == null)
		{
			Debug.LogErrorFormat("资源找不到！ path = {0}", text);
		}
		return material;
	}

	public void CIJCAMBJOHK(uint GLMELCHINHI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string text = LKPKEOCIFAI.MPOCLKIHHIM.GetDataById(GLMELCHINHI).EAJAOJPAMGL;
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Lounge/Furniture/Simple/" + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public GameObject FEBHAKGMFLL(string LJOKKHADJFE, string CLPIBAHMDDP)
	{
		string text = CLPIBAHMDDP.Split('/').Last();
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Prop/" + LJOKKHADJFE + "/" + CLPIBAHMDDP + "/Models/" + text + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void EAEJBHGPCCI(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		if (!string.IsNullOrEmpty(OICLNGFHCKK))
		{
			if (!OICLNGFHCKK.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
			{
				OICLNGFHCKK = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK;
			}
			string lJOKKHADJFE = OICLNGFHCKK + ".png";
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
		}
	}

	public GameObject NHOMFONNAHN(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public TimelineAsset EMENALJGNNF(string KEPFOCNKMLC, string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/lounge/Player/" + KEPFOCNKMLC + "/Timeline/" + OICLNGFHCKK + ".playable";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TimelineAsset>(lJOKKHADJFE);
	}

	public void OPCOLFCDCPA(string CLPIBAHMDDP, string MCIGEDGMPKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/" + CLPIBAHMDDP + "/" + MCIGEDGMPKK + ".anim";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public AnimationClip OJHCFODMOAB(string AIAFJJENNMK)
	{
		if (string.IsNullOrWhiteSpace(AIAFJJENNMK))
		{
			return null;
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(AIAFJJENNMK);
	}

	public GameObject HCNPLIFFIEA(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Dorm_Timeline/" + LJOKKHADJFE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public Sprite MPBGKBLILJK(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/" + OICLNGFHCKK + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public bool EDNBIPHLBFA(string LLKBANHJNDK, bool JNFINIOCLBP)
	{
		string text = (JNFINIOCLBP ? "_On" : "_Off");
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/" + LLKBANHJNDK + text + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE);
	}

	public void DACEMNPMOMI(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string text = CLPIBAHMDDP.Split('/').Last();
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Showcase/" + CLPIBAHMDDP + "/Models/" + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public AnimationClip PHPLBPIHNEF(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/" + CLPIBAHMDDP + "/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public UnityEngine.Object IEEBABMKJGB(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject LLOFCPJKMCN(string CLPIBAHMDDP, bool MAJCNGOOKII, string OEGJLBAHNMI)
	{
		string lJOKKHADJFE = (MAJCNGOOKII ? "Assets/ConfigPrefab/Character/Enemy" : "Assets/ConfigPrefab/Character/Player") + "/" + CLPIBAHMDDP + "/" + OEGJLBAHNMI + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject IGMBFJJELJC(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/" + OICLNGFHCKK;
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public void HKGNLLAFOJK(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject GBNCFEAHFNK()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/GrassCtrl/GrassCollision.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject AMNIODKKPKG(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/CommandCenter/Character/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void DOMDDFINCHM()
	{
		if (CKOHFKIKAIM == null)
		{
			Transform transform = new GameObject("UIObjectPoolRoot", typeof(RectTransform)).transform;
			transform.SetParent(GameObject.Find("UICanvasRoot").transform.Find("Canvas"), worldPositionStays: false);
			transform.localPosition = Vector3.up * 1000000f;
			transform.localScale = Vector3.one;
			transform.gameObject.SetActive(value: false);
			CKOHFKIKAIM = new IHCLGFGJEKC(transform);
			transform.gameObject.SetActive(value: true);
		}
	}

	public Material EDDLANMCIDN(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Aimo_room/Materials/" + CLPIBAHMDDP + ".mat";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject CHKBMBHAMEE(string KABMNOLANPI)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Character/" + KABMNOLANPI + "/AutoGenerate_UI.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public void DCMKPKDLGNL(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/DarKovFormation_Anim/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".controller";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<RuntimeAnimatorController>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void OGJPFMIKDNJ(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, Transform NMMILDIJDLE = null, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, null, NMMILDIJDLE);
	}

	public GameObject LLKJNCMEBJG(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_MoodBubble/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void HMIAOFJIMBH(GameObject LLJMDMEOLKJ)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			CKOHFKIKAIM.NALMLFBHNBK(LLJMDMEOLKJ);
		}
	}

	public GameObject LAJNFHJMGNL(string KABMNOLANPI)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/MiniShoot/Prefabs/Monster/" + KABMNOLANPI + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject OOJNAABAKAO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Lounge/Camera/Cam_timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject JGELCNKLOBF(string KABMNOLANPI)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Npc/" + KABMNOLANPI + "/AutoGenerate_Scene.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	private void PEOOHCGEIOO(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public byte[] AMOCLINJIKO(string OICLNGFHCKK)
	{
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/ArtsResource/Audio/CriWare/" + OICLNGFHCKK + ".bytes");
		if (textAsset == null)
		{
			LoggerHelper.Error("找不到Auido文件：" + OICLNGFHCKK);
			return null;
		}
		byte[] bytes = textAsset.bytes;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return bytes;
	}

	public AnimationClip HMPMCCCJLMF(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		MCIGEDGMPKK = string.Format(MCIGEDGMPKK, text);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + text + "DormLobby/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public string JHNDHINFBAH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/AnimCfg/" + OICLNGFHCKK + ".xml";
		TextAsset textAsset = (TextAsset)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
		if (textAsset == null)
		{
			LoggerHelper.Error("找技能动画配置文件：" + OICLNGFHCKK);
			return string.Empty;
		}
		lJOKKHADJFE = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return lJOKKHADJFE;
	}

	public GameObject OKECIFAAHKA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/DarkSpace/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	private void LDJMDLCGKLL()
	{
		KBPLCGKGFJF.Clear();
		TextAsset textAsset = (TextAsset)Resources.Load("Version");
		if (!(textAsset != null))
		{
			return;
		}
		string[] array = textAsset.ToString().Split(FOLNGIKNDAM.AMCLHIDDLND);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim('\r').Split(FOLNGIKNDAM.MGNBHHBDMLM);
			if (array2.Length == 3)
			{
				KBPLCGKGFJF.set_Item(array2[0], array2[1]);
			}
		}
	}

	public Texture HFACMPNILGM(string EJNJHOLBNFI, string OICLNGFHCKK)
	{
		if (!EJNJHOLBNFI.StartsWith("Assets/_UI/"))
		{
			EJNJHOLBNFI = "Assets/_UI/" + EJNJHOLBNFI;
		}
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Texture texture = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(lJOKKHADJFE);
		if (texture == null)
		{
			return null;
		}
		return texture;
	}

	public GameObject DJHPNDJKPND(string OICLNGFHCKK, Transform NMMILDIJDLE, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public AnimationClip CCLEGKLFPFH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/AVG/" + OICLNGFHCKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public void EOHFFFHFAKI(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/BarrackModel/Character/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE);
	}

	public void ONENFGKCKEF(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/NPCLobby/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		DAFNCGFKBBD(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE);
	}

	public GameObject IKGCJMNCOMB(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public GameObject LLLONIEJFCK(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	public string LKKENKKIIDK(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/MiniShoot/BT/" + OICLNGFHCKK + ".bt";
		return OICLNGFHCKK;
	}

	public string OKLEOMICCGO(HGDAPNHKOBM CINJEKNFILK, bool AIMCJLMIGNA, bool HMGCGPEGJNL, bool GKBBIJKAJJF, bool JCBBEFCBIGO = false)
	{
		MELKFNADIPN mELKFNADIPN = default;
		mELKFNADIPN.isLow = GKBBIJKAJJF;
		mELKFNADIPN.animPathData = LKPKEOCIFAI.FIKFEJMOOLB.GetDataById(CINJEKNFILK.BJHIGAPDGBP, ignoreEmpty: true);
		if (mELKFNADIPN.animPathData == null)
		{
			return string.Empty;
		}
		bool flag = !JCBBEFCBIGO && EFLOBJNFMIO(ref mELKFNADIPN);
		return string.Format(mELKFNADIPN.animPathData.EDMLKCMJGCP, AIMCJLMIGNA ? "_01" : "_02", AIMCJLMIGNA ? string.Empty : "_N", HMGCGPEGJNL ? "_Gen" : string.Empty, flag ? "Low" : string.Empty);
	}

	public static string GBEENGDMMIA(HAFCFMEDFKB FJOHFBDLKDH, bool JNICACFKOOD)
	{
		if (FJOHFBDLKDH.NLCJHAFHLMG != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FJOHFBDLKDH.NLCJHAFHLMG);
			if (dataById != null)
			{
				string text = (JNICACFKOOD ? "_UltraSkill_Skip" : "_UltraSkill");
				if (JNICACFKOOD && FJOHFBDLKDH.PIPOEJLOHME)
				{
					text += "_Volley";
				}
				string text2 = dataById.NJIHOIAPGNF(FJOHFBDLKDH.MGOJBDPJPNK);
				return "Assets/Cutscene/3D/Common/Timeline/SkillTimeline/" + text2 + "/" + text2 + text + ".prefab";
			}
		}
		Debug.LogError($"找不到id = {FJOHFBDLKDH.NLCJHAFHLMG} 是否转换人形{FJOHFBDLKDH.MGOJBDPJPNK} 的Clothes表数据");
		return null;
	}

	public void DAFNCGFKBBD(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null)
	{
		BKNIIMJGDKA CS_0024_003C_003E8__locals2 = new BKNIIMJGDKA();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(LJOKKHADJFE, (string _path, UnityEngine.Object go, object ud) =>
		{
			CS_0024_003C_003E8__locals2.callback(_path, go, ud);
		}, LCHDHKPOFMB, NMMILDIJDLE);
	}

	public Sprite PGBKBEJEHBC(string FMEGPAFPPMG)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Lobby/Room/" + FMEGPAFPPMG + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject PPBHLMEIAEM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Config/darkzone_config/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public string KCKEFIKIPOB(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ConfigPrefab/MiniShoot/Prefabs/Bullet/" + OICLNGFHCKK;
		return OICLNGFHCKK;
	}

	public GameObject EIPMELHPOAE(string CLPIBAHMDDP)
	{
		string text = CLPIBAHMDDP.Split('/').Last();
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Showcase/" + CLPIBAHMDDP + "/Models/" + text + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public GameObject DGPKEBJPCPG(string LAIGGDHAOMK, bool ECACABAAFDJ = true)
	{
		return CKOHFKIKAIM.KMELIOFCLEM(LAIGGDHAOMK, ECACABAAFDJ);
	}

	public string OMBBBJONBJB(string CLPIBAHMDDP, string FPGEFLMBLHH)
	{
		return "Assets/ConfigPrefab/Character/Player/" + CLPIBAHMDDP + "/" + FPGEFLMBLHH + ".prefab";
	}

	public void BIAKKIANPBK(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/BarrackModel/Character/" + OICLNGFHCKK + "/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public Material IJHPDJCCLJE(string OICLNGFHCKK, bool LBNKMCAKICF = false)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/Materials/" + OICLNGFHCKK + ".mat";
		if (LBNKMCAKICF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<Material>(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public string PNPAPDLNFPB(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public Sprite NOOLGABMGDJ(string LAIGGDHAOMK)
	{
		return APCFNMEIDEM.FMDKIMCMDMB(LAIGGDHAOMK);
	}

	public Material IGGGOOPDAHI(string OICLNGFHCKK, bool LBNKMCAKICF = false)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/" + OICLNGFHCKK + ".mat";
		if (LBNKMCAKICF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<Material>(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public byte[] ACAJDKEMHAM(string FBIHLBMACFJ)
	{
		byte[] array = null;
		if (FBIHLBMACFJ.Length > 200)
		{
			FBIHLBMACFJ = "\\\\?\\" + FBIHLBMACFJ;
		}
		try
		{
			using FileStream fileStream = new FileStream(FBIHLBMACFJ, FileMode.Open);
			int num = (int)fileStream.Length;
			if (array == null)
			{
				array = new byte[num];
			}
			fileStream.Read(array, 0, num);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"Load Lua FileError: {FBIHLBMACFJ} ErrorMsg {arg}");
		}
		return array;
	}

	public GameObject FJNHKJNFGKE(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Resources/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public string JIFMMLMOBGI(string OICLNGFHCKK)
	{
		return "Assets/Cutscene/DarkSpace/Timeline/" + OICLNGFHCKK + ".asset";
	}

	public Texture HMKEECLDKPN(string LOFOELMBDBM)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Sprites/" + LOFOELMBDBM;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(lJOKKHADJFE);
	}

	public Sprite CMOFDBMNOHJ(string CLPIBAHMDDP)
	{
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/WeaponBg/" + CLPIBAHMDDP + ".png");
	}

	public Texture PMCMEMPGGBF(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(lJOKKHADJFE);
	}

	public unsafe AnimationClip DMGDHINPKAL(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/) && /*Error near IL_0008: Stack underflow*/== /*Error near IL_0008: Stack underflow*/)
			{
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error near IL_000a: Unknown opcode: 0xB2*/;
				}
				/*Error near IL_0023: Invalid calli metadata token*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((ushort[])/*Error near IL_0042: Stack underflow*/)[/*Error near IL_0042: Stack underflow*/];
			_ = 6;
			/*Error near IL_0043: Unknown opcode: 0xF6*/;
		}
		_ = null;
		/*Error near IL_001f: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public GameObject MMBIPOOKNNK(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/ReinforceSpawn/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public UnityEngine.Object DFHLIJFHJEO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/DormRes/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public AnimationClip FBIJPNABLID(string AJBFGKLLGIO, string MCIGEDGMPKK)
	{
		MCIGEDGMPKK = string.Format(MCIGEDGMPKK, AJBFGKLLGIO);
		string lJOKKHADJFE = "Assets/ArtsResource/Lobby_NPC/" + AJBFGKLLGIO + "/Animations/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public void MNAHIEMCIFN(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/TutorialGuide/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void LPKMONMKGKJ(string EJNJHOLBNFI, string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public string BJFCDPINMKJ(string KHLHKEJGHCE)
	{
		return "Assets/ConfigPrefab/SkillTimeline/" + KHLHKEJGHCE + ".prefab";
	}

	public bool PADJFNPOCDL(string ONECLGPFCNG)
	{
		if (string.IsNullOrEmpty(ONECLGPFCNG))
		{
			return false;
		}
		ONECLGPFCNG = "\\\\?\\" + ONECLGPFCNG;
		if (new FileInfo(ONECLGPFCNG).Exists)
		{
			return true;
		}
		int length = ONECLGPFCNG.LastIndexOf('.');
		string text = ONECLGPFCNG.Substring(0, length);
		string fileName = text.Replace("/" + ClientConfig.ResForceVersion + "-", "/") + ".ab";
		string fileName2 = text + ".gf";
		string fileName3 = text.Replace("/" + ClientConfig.ResForceVersion + "-", "/");
		FileInfo fileInfo = new FileInfo(fileName);
		FileInfo fileInfo2 = new FileInfo(fileName2);
		FileInfo fileInfo3 = new FileInfo(fileName3);
		if (fileInfo.Exists || fileInfo2.Exists || fileInfo3.Exists)
		{
			return true;
		}
		string text2 = text.Replace("/" + ClientConfig.ResForceVersion + "-", "/");
		int num = text2.LastIndexOf("/");
		string text3 = text2.Substring(num, text2.Length - num);
		text3 = text3.Replace('-', Path.AltDirectorySeparatorChar);
		FileInfo fileInfo4 = new FileInfo((text2.Substring(0, num) + text3).Replace("_acb_bytes", ".acb.bytes").Replace("_acb", ".acb").Replace("_awb", ".awb")
			.Replace("_acf_bytes", ".acf.bytes")
			.Replace("_acf", ".acf")
			.Replace("_usm", ".usm"));
		_ = fileInfo4.Exists;
		return fileInfo4.Exists;
	}

	public HIDInputSystemConfig GBBPFCNBEMO()
	{
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<HIDInputSystemConfig>("Assets/ConfigPrefab/HIDInput/HIDInputSystemConfig.asset");
	}

	public void MPGHFBGKOOD(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK + ".png";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public UnityEngine.Object BDEHNJBIPPJ(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject DGPKEBJPCPG(LPNFBECFMHC BCMDBALGHBD, bool ECACABAAFDJ = true)
	{
		return CKOHFKIKAIM.KMELIOFCLEM(BCMDBALGHBD, ECACABAAFDJ);
	}

	public string LIDPLOLFLAM(uint EFEKNNAJONG)
	{
		return string.Format("{0}/{1}{2}", "Assets/ConfigPrefab/Darkzone/LevelGrassData", EFEKNNAJONG, ".asset");
	}

	public void CDEMICMKGBD(string KABMNOLANPI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/SpinePrefab/Enemy/" + KABMNOLANPI + "/AutoGenerate_UI.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public RuntimeAnimatorController KMMENLEPBOP()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/BarrackController/BarrackController.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public void KDCMMAIAAKP(string CLPIBAHMDDP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/BarrackModel/Character/" + CLPIBAHMDDP + "/" + CLPIBAHMDDP + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite PGBDLJBPFFK(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/" + OICLNGFHCKK + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public Sprite PEEMLABCGPA(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/" + OICLNGFHCKK + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public AnimationClip IGMAGBGGDBA(string CLPIBAHMDDP, string BNDAAFFGFAA, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		string lJOKKHADJFE = "Assets/ArtsResource/Player/" + text + "/" + CLPIBAHMDDP + BNDAAFFGFAA + "/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public GameObject OLAPFEPPINP(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public AnimationClip KPCFPPJCDBK(string CLPIBAHMDDP, string MCIGEDGMPKK)
	{
		string text = FFHMEDHDOCG.BPEHGDCOJGL(CLPIBAHMDDP);
		MCIGEDGMPKK = string.Format(MCIGEDGMPKK, text);
		string lJOKKHADJFE = "Assets/ArtsResource/Dorm/Prop/Apron/Animations_" + text + "DormLobby/" + MCIGEDGMPKK + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public Sprite FOHKDDKLNPB(string LOFOELMBDBM, string DDAEOAEOPFF = ".png")
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/LoungeClothesPic/" + LOFOELMBDBM + DDAEOAEOPFF;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public void BCFLJCAGOOP(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/Barrack_Timeline/" + LJOKKHADJFE + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GameObject NNNPAGNLIFC(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Items/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject PLDAACHHEPD(string MNEODOOAINF, bool NMOHJBHKBPL, out string PKLENEOPMCN)
	{
		PKLENEOPMCN = (NMOHJBHKBPL ? "Assets/ConfigPrefab/Character/Enemy" : "Assets/ConfigPrefab/Character/Player") + "/" + MNEODOOAINF + "/" + MNEODOOAINF + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(PKLENEOPMCN);
	}

	public void MCMGHPFJECJ(string EJNJHOLBNFI, string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		if (!EJNJHOLBNFI.StartsWith("Assets/_UI/UIRes/Atlas"))
		{
			EJNJHOLBNFI = "Assets/_UI/UIRes/Atlas/" + EJNJHOLBNFI;
		}
		string lJOKKHADJFE = EJNJHOLBNFI + "/" + OICLNGFHCKK + ".png";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public Sprite CEJALICDPPC(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Activity/Guiding/" + CLPIBAHMDDP + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public GameObject BMONKJBNEEJ(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0008: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public Material MBCEMMPGHIA(string OICLNGFHCKK, bool LBNKMCAKICF = false)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sub/Materials/" + OICLNGFHCKK + ".mat";
		if (LBNKMCAKICF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<Material>(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
	}

	public GameObject NCMNDICMHNH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject DHCAOKPMNKJ(string OICLNGFHCKK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(OICLNGFHCKK);
	}

	public void OENICFMEENI(string FMEGPAFPPMG, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		if (!FMEGPAFPPMG.StartsWith("Assets/ArtsResource/"))
		{
			FMEGPAFPPMG = "Assets/ArtsResource/" + FMEGPAFPPMG;
		}
		string lJOKKHADJFE = FMEGPAFPPMG + ".png";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public string NAGCMOFJIHB(string NKLOIHCAJOG, uint JJDBINEHHEK, IPIFOIPCDMF KODBKDJMNEH)
	{
		NKLOIHCAJOG = NKLOIHCAJOG.Replace(NLHLGOCIKCJ._EDIT.ToString(), "");
		string lJOKKHADJFE = string.Format("{0}/{1}/{2}/{3}.xml", "Assets/Config/SceneCfg", NKLOIHCAJOG, JJDBINEHHEK, KODBKDJMNEH);
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(lJOKKHADJFE);
		if (textAsset == null)
		{
			LoggerHelper.Error("找不到关卡配置文件[level-" + JJDBINEHHEK + "]:" + KODBKDJMNEH);
			return string.Empty;
		}
		string text = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		return text;
	}

	public Sprite GOHMGLIPIEM(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/WeaponSkinPic/" + CLPIBAHMDDP + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public Sprite EAMBMCEBDEM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/BPPic/" + OICLNGFHCKK + ".png";
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public string JELEFONDEIF(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public UnityEngine.Object AMBGMGIIDGD(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/VictoryPerfomance/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject LKNFLDIGAGF(string LOFOELMBDBM)
	{
		return FEEHJALECPN("InteractDoor/" + LOFOELMBDBM);
	}

	public GameObject FKPBBEGHJCE(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/AVG/Character/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public GameObject JFEKMOCMPDN(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		return EDLCGCOJHEO(OICLNGFHCKK, MOAEJIFDJCF);
	}

	public InputHintConfig BEDDHAKACCA()
	{
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<InputHintConfig>("Assets/ConfigPrefab/HIDInput/PSHintConfig.asset");
	}

	public override void PIAIIPACHOK()
	{
		base.PIAIIPACHOK();
		Singleton<MessageSystemEx>.Instance.RemoveListener(40002u, PEOOHCGEIOO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(40000u, IDLFBBEDCKE);
	}

	public RuntimeAnimatorController FCJNEMMBJHD()
	{
		string lJOKKHADJFE = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Command_Anim/AnimeController/CommonAdjustant.controller";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
	}

	public AnimationClip NGCBLGNMKAN(string LIDCGLCPCMA, string MCIGEDGMPKK)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Handmade/Prop/" + LIDCGLCPCMA + "/Animations/" + MCIGEDGMPKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
	}

	public bool KFDFEMMCGDH(string IEBCFGDBCFE, string MPLIDEIMHPF)
	{
		if (KBPLCGKGFJF.Count == 0)
		{
			return false;
		}
		if (KBPLCGKGFJF.ContainsKey(IEBCFGDBCFE) && KBPLCGKGFJF.get_Item(IEBCFGDBCFE) == MPLIDEIMHPF)
		{
			return true;
		}
		return false;
	}

	public Material DPBDOJCHLFE(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ == /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: Invalid branch target*/;
	}

	public GameObject PDFJOBIILAE(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/Level/Timeline/" + OICLNGFHCKK + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public Sprite KAJNAHAOMFG(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/GunTypeIcon/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public UnityEngine.Object ADJKJMFNNEE(string OICLNGFHCKK, bool MOAEJIFDJCF = true)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/Effect/" + OICLNGFHCKK + ".prefab";
		if (MOAEJIFDJCF)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public GameObject NCMDEMKDAGO(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/Guide/" + OICLNGFHCKK + ".prefab";
		return (GameObject)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
	}

	public void BPNIJNJNJEO(uint GLMELCHINHI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		string text = LKPKEOCIFAI.HPMIJFCFAIP.GetDataById(GLMELCHINHI).NNMMEPDOHAB;
		string lJOKKHADJFE = "Assets/lounge/Player/" + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO);
	}

	public GameObject ADFMNCLBGPH(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = FFHMEDHDOCG.MELMBNMOKGO(OICLNGFHCKK);
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public LobbyCameraConfig PAOJAANMEIC(string CLPIBAHMDDP)
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/Config/" + CLPIBAHMDDP + ".asset";
		return Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<LobbyCameraConfig>(lJOKKHADJFE);
	}

	public string OHFJKEBCGLE(string OICLNGFHCKK)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public string FHDKOEPEEDI(string OICLNGFHCKK)
	{
		OICLNGFHCKK = "Assets/ArtsResource/Effect/Effect_activity/Monopoly/" + OICLNGFHCKK;
		return OICLNGFHCKK;
	}

	public override void BLKFLKMDMDO()
	{
		base.BLKFLKMDMDO();
		Singleton<MessageSystemEx>.Instance.AddListener(40002u, PEOOHCGEIOO);
		Singleton<MessageSystemEx>.Instance.AddListener(40000u, IDLFBBEDCKE);
	}

	public void DCKMFDKLJGK(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/2DRes/Barrack/Prefab/" + OICLNGFHCKK + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public Sprite CBCCOEEJCOB(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/_UI/" + OICLNGFHCKK + ".png";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
	}

	public Texture LGBLGLBBLFM(string OICLNGFHCKK)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sub/Textures/Mask/" + OICLNGFHCKK;
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(lJOKKHADJFE);
	}
}
