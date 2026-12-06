using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using DynamicWorld;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World.Model;
using LogEngine;
using Sirenix.OdinInspector;
using UI._3DModel.CollectionRoom;
using UniRx;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lobby.World;

public class LobbyHelper : MonoSingleton<LobbyHelper>
{
	[CompilerGenerated]
	private sealed class APELCDENJPB
	{
		public LobbyHelper _003C_003E4__this;

		public Action callback;

		public APELCDENJPB()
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

		internal void ADLBHDILIAK(GPDCPOHFKPD o)
		{
			_003C_003E4__this.BMKGOAOMBFG = o;
			_003C_003E4__this.OEPOOBDAMJF();
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class BDNPKCMFICJ
	{
		public Action callback;

		public Action cancelCallback;

		internal void BFJPHINAFPE(object obj)
		{
			GPFILNFGKDD(HAGLNLAFGNA: false);
			callback();
		}

		internal void JBACCONJJHA(object obj)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
			if (mCCHHLJGDBF != null && mCCHHLJGDBF is MLICAFOJDLO)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>(true);
			}
			cancelCallback?.Invoke();
		}

		public BDNPKCMFICJ()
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
	private sealed class MKEIOMOJJLJ
	{
		public Action confirmCallback;

		public MKEIOMOJJLJ()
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

		internal void GJALAJHJMDE(object obj)
		{
			confirmCallback?.Invoke();
		}
	}

	private static bool HIMNFJNBMAB = true;

	private static int AIFJJLEKFBM = -1;

	public static bool ForceToLow = false;

	public static bool isSceneDayNightSwitching = false;

	public static bool isSceneReloading = false;

	public BHCPPIICEPK lobbyScene;

	private List<LIBONGKBKDI> ELJLOAIFBPB;

	public CLLCGINKJEH LobbySceneManager;

	public INLNOKLKKLJ InputMgr;

	public BBBAAHIGCHN CameraMgr;

	public JDALEFPFBCL ModelMgr;

	public HJFIHDFHLNM FurnitureMgr;

	public OEDAIDPMFJK InteractMgr;

	public AFNAEDFAIAI RoomMgr;

	public LBMNALPEDBA EventManager;

	public EPFAKANPPBH AsmrManager;

	public LJDJPNNFFDG GunDialogManager;

	public FABJCMHDBFF GunModelManager;

	public LDOHMAOADFM GunNpcManager;

	public HFGMIJCBDME PartyManager;

	public INDACAHMNNN Avg3DManager;

	public KGDLGLCNIIF PartyItemsManager;

	public DFMLKOMDEMF ButtGameManager;

	public JDMKLIPEKKE CustomEditMgr;

	public GLFBLDOKOBK PlantManager;

	public CBHCNJGPDFO TutorialManager;

	public BCAPJEOLFPI FitnessPunchGameManager;

	public JHOFCDOJOLL FitnessBenchGameManager;

	public FJEBDBFNHJN FitnessTreadmillGameManager;

	public LobbyTimelineTransition TimelineTransition;

	public bool isHallScene;

	public bool isHallFlower;

	public bool isAmo3DSpecialPlot;

	private float OANJDKHFIHP;

	public uint curSelFlowerRoomId;

	public bool OtherPanel;

	public static bool hasWelcomeTimeline = false;

	public static uint welcomeTimelineDataId;

	public static uint lastRoomId;

	public static Vector3 lastPlayerPosition;

	public static Vector3 lastPlayerRotate;

	public float commanderEndActRadius = 0.1f;

	private GUIStyle PKKELKGGPJA;

	public static bool isShowInfoPanel = false;

	private Dictionary<int, int> HIGEOJGCJIO = new Dictionary<int, int>();

	private int LKNMJKPFKBC;

	public float GunToPlayerDis;

	public int GunMaxNumIsDis;

	public LINLGPJHBJL curThemeMode;

	public bool isPartyReviewing;

	[CompilerGenerated]
	private bool NHFOLFECODG__BackingField;

	public const string SceneDirPath = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby{2}";

	public string SceneDataPath = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby{2}/{0}/Common/{1}_SubSceneDataV1_Runtime.asset";

	public string ColliderDataPath = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby{2}/{0}/{1}_Collision.prefab";

	public uint testRoomId = 101u;

	public AimoDynamicWorldSubSceneParams subSceneParams;

	[Header("预加载比例")]
	public float percent = 0.5f;

	public JPHJIMGGMGB cookStartState;

	public JPHJIMGGMGB cookEndState;

	public uint CafeBarGunId = 1025u;

	public uint GunTestId = 1025u;

	public string GunAniFolder;

	public string GunAni;

	public uint GunSpotId;

	public uint GunSkinId;

	public Vector3 GunPos;

	public Vector3 GunRot;

	public bool IsUseSpotTable = true;

	public bool IsCameraFollowTable;

	private string DPIGNFCONPB = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/CookBuff/Lobby_GunActionTest.prefab";

	private GameObject HKPFCJPBJHF;

	private GPDCPOHFKPD BMKGOAOMBFG;

	private AnimationClip CDKAEBLCMDP;

	public bool IsUseASMRGM;

	public string AvgIds;

	public bool SkipHoldDutation;

	public bool DebugEventFinished = true;

	public bool FurnitureLineDebug;

	[JDIMOFDFJIA]
	[SerializeField]
	private uint _partyid;

	[SerializeField]
	[JDIMOFDFJIA]
	private List<uint> _inProgressSections = new List<uint>();

	[SerializeField]
	[JDIMOFDFJIA]
	private List<uint> _completedSections = new List<uint>();

	[JDIMOFDFJIA]
	[SerializeField]
	private List<uint> _inProgressNodes = new List<uint>();

	[SerializeField]
	[JDIMOFDFJIA]
	private List<uint> _completedNodes = new List<uint>();

	[JDIMOFDFJIA]
	[SerializeField]
	private uint _partyidReviewing;

	[JDIMOFDFJIA]
	[SerializeField]
	private uint _sectionIdReviewing;

	[SerializeField]
	[JDIMOFDFJIA]
	private List<uint> _inProgressNodesReviewing = new List<uint>();

	[JDIMOFDFJIA]
	[SerializeField]
	private List<uint> _completedNodesReviewing = new List<uint>();

	private const string HPINOADEFLM = "Lobby_Public_ActionwallA";

	private CollectionRoomObjManager MAJGGLBEHEN;

	private Transform EOIAGCKPKFK;

	private Transform BIKHEFGBAIN;

	private MeshRenderer[] MCOHKDLDJJG;

	private Material FLAMFPJHFPH;

	private static Action CPFDLFBAJKA;

	[CompilerGenerated]
	private static bool JPCGJPHDKBP__BackingField;

	private LobbyCommanderAnimOffset OAGPIOGGHBK;

	private const string GKIAKCJHLJE = "Lobby_WeaponRoom_ShelfA";

	private WeaponShowRoomObjManager AIGJMLJONFH;

	public bool LNMFLPBIOAN
	{
		[CompilerGenerated]
		get
		{
			return NHFOLFECODG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHFOLFECODG__BackingField = value;
		}
	}

	public bool JNGAEJFCIFK
	{
		get
		{
			return ENFOKJHHGFG.BNCPNMPMIDK == ENFOKJHHGFG.LALPEMHMLND.ProportionalScaling;
		}
		set
		{
			ENFOKJHHGFG.BNCPNMPMIDK = (value ? ENFOKJHHGFG.LALPEMHMLND.ProportionalScaling : ENFOKJHHGFG.LALPEMHMLND.EdgeCollection);
		}
	}

	public Vector3 AMDBOMLDHLA
	{
		get
		{
			return ENFOKJHHGFG.NPGDOMIJOED;
		}
		set
		{
			ENFOKJHHGFG.NPGDOMIJOED = value;
		}
	}

	public Vector3 LABDHEJCJPA
	{
		get
		{
			return ENFOKJHHGFG.DMOBJNELPJH;
		}
		set
		{
			ENFOKJHHGFG.DMOBJNELPJH = value;
		}
	}

	public float LIFLMCELAGM
	{
		get
		{
			return ENFOKJHHGFG.LGAJJLJHLEE;
		}
		set
		{
			ENFOKJHHGFG.LGAJJLJHLEE = value;
		}
	}

	public int IFKGHMJNAOL => Enumerable.Count(EventManager.KAALFCONENL.TriggeredRandomEventId);

	public uint GOBCDGMHCKO
	{
		get
		{
			if (IFKGHMJNAOL == 0)
			{
				return 0u;
			}
			return EventManager.KAALFCONENL.TriggeredRandomEventId.get_Item(0);
		}
	}

	public static bool PGNKHAHKBGE
	{
		[CompilerGenerated]
		get
		{
			return JPCGJPHDKBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPCGJPHDKBP__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void FGJBKPKFIAJ(int BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038, new MMINMKOMMIA.CHPLDNBCNBE
		{
			MLLNOBKOFHD = true,
			HLEBOIOLOFF = cookStartState,
			PMCPMHAFHCG = cookEndState
		});
	}

	public void CNPBKPOBKKB()
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.CNPBKPOBKKB();
		}
	}

	private ValueDropdownList<string> MKBPBEAHANB()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		string[] files = Directory.GetFiles(GunAniFolder, "*.anim", SearchOption.AllDirectories);
		for (int i = 0; i < files.Length; i++)
		{
			string text = files[i].Replace('\\', '/');
			valueDropdownList.Add(text.Split('/').Last(), text);
		}
		return valueDropdownList;
	}

	public void LANPFADCPIO()
	{
		LobbySceneManager.LANPFADCPIO(testRoomId);
	}

	[KLHOELNDKEP]
	public void MMFDJPHMCIL(uint PKKBGPMCCOA = 101u, uint OFJABDAKEHP = 10101u)
	{
		_partyidReviewing = PKKBGPMCCOA;
		_sectionIdReviewing = OFJABDAKEHP;
		Singleton<ELCLECKEIGP>.Instance.MMFDJPHMCIL(PKKBGPMCCOA, OFJABDAKEHP);
	}

	public static BHCPPIICEPK NMCLGDJLOOG()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene;
		}
		return null;
	}

	public void GLEKKBMNDAN()
	{
		Singleton<BNBBMLJDNKF>.Instance.FGCJFGHOEJF();
	}

	[KLHOELNDKEP]
	public void DIJHDPFBGIL()
	{
		Singleton<ELCLECKEIGP>.Instance.DIJHDPFBGIL();
		AOBKFPNAHJC(HKCAKKGDEIJ: false);
	}

	public void DEGPFNPAGPP(uint BADOOEGGGPL)
	{
		FurnitureMgr.DEGPFNPAGPP(BADOOEGGGPL);
	}

	public void GBEINBNKILA()
	{
		Debug.LogError("CheckTodayRandomEvent: " + Singleton<ELCLECKEIGP>.Instance.CPBNMFAKPBP());
	}

	public void BFCHGICLKCE(uint MKCJOCBBDMM)
	{
		if (!(null == MAJGGLBEHEN))
		{
			MAJGGLBEHEN.DPAFNDEMMFC(MKCJOCBBDMM);
		}
	}

	[CompilerGenerated]
	private void INMINKPNLPG()
	{
		Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int BPHHALPPCME) =>
		{
			GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
			{
				MLLNOBKOFHD = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB);
			if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CafeBarGunId) != null)
			{
				Singleton<ELCLECKEIGP>.Instance.NBJMNPGEMFE(CafeBarGunId);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("没有填写正确的GunId,走系统正常逻辑设置gun");
			}
		});
	}

	public void LBBKCOPLMCK(Transform NMMILDIJDLE)
	{
		if (MAJGGLBEHEN != null)
		{
			DAAMKNPDBNE();
			return;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JPIPIPCLGGE("Lobby_Public_ActionwallA");
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		MAJGGLBEHEN = new GameObject("[CollectionRoomObjManager]").AddComponent<CollectionRoomObjManager>();
		MAJGGLBEHEN.transform.SetParent(gameObject.transform, worldPositionStays: false);
		MAJGGLBEHEN.JLKCLNKNGPK(gameObject);
		DAAMKNPDBNE();
	}

	public unsafe static bool CPNLJKGNMAK()
	{
		//IL_0002: Invalid comparison between Unknown and F8
		if ((double)/*Error near IL_0004: Stack underflow*/ < *(double*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void JLJMHMOOEBB()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.HNENPLKLOCN();
	}

	public static bool LFOGANBBAFE(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			return dataById.DJGPIFCAILJ == 3;
		}
		return false;
	}

	private void NFCOCHHCGLF()
	{
		if (null != OAGPIOGGHBK)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OAGPIOGGHBK);
			OAGPIOGGHBK = null;
		}
	}

	public void CLGBEPGPLJD()
	{
		LobbySceneManager.PLAKOPLDFLN(testRoomId);
	}

	public static LODPNJFOIBN EPJPHOGFLPE(PGHHLLCJJJH MMPKPAEKMHG)
	{
		if (MMPKPAEKMHG == null)
		{
			return LODPNJFOIBN.UILobbyPartyCompletedDialogParty1;
		}
		if (Enum.TryParse<LODPNJFOIBN>("UILobbyPartyCompletedDialog" + MMPKPAEKMHG.DJHKCIMONGH, ignoreCase: true, out var result) && Enum.IsDefined(typeof(LODPNJFOIBN), result))
		{
			return result;
		}
		return LODPNJFOIBN.UILobbyPartyCompletedDialogParty1;
	}

	public void APBNGGDABDN()
	{
		if (HKPFCJPBJHF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKPFCJPBJHF);
		}
		BMKGOAOMBFG?.BGEOHDGJPOC();
		if (CDKAEBLCMDP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CDKAEBLCMDP);
		}
		BMKGOAOMBFG = null;
		InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
	}

	private ValueDropdownList<uint> OKJIBKLHPKA()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GunTestId);
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (uint item in dataById.AAJCEDDLHAD)
		{
			valueDropdownList.Add(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item).LOFOELMBDBM.EFBNCCHMFCE, item);
		}
		return valueDropdownList;
	}

	public void FMCNOMBDLJM()
	{
		foreach (uint item in LobbySceneManager.FJFOIGBJBOF)
		{
			_ = item;
			LobbySceneManager.EEHFNENLADN(testRoomId);
		}
	}

	[KLHOELNDKEP]
	public void GBPAJINPIGF(bool HKCAKKGDEIJ = true)
	{
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info("RefreshMissionNodeReviewingEditor START ...");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"Party Id Value: {_partyidReviewing}");
		stringBuilder.AppendLine($"Section Id Value: {_sectionIdReviewing}");
		_inProgressNodesReviewing.Clear();
		_completedNodesReviewing.Clear();
		foreach (KGMCKCGNLHH item in Singleton<ELCLECKEIGP>.Instance.DNMKIFPEHNP)
		{
			_inProgressNodesReviewing.Add(item.OMLLHNECHED);
			stringBuilder.AppendLine($"Reviewing Node InProgress Value: {item.OMLLHNECHED}");
		}
		foreach (uint item2 in Singleton<ELCLECKEIGP>.Instance.GLACPPFOGAM)
		{
			_completedNodesReviewing.Add(item2);
			stringBuilder.AppendLine($"Reviewing Node Completed Value: {item2}");
		}
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info(stringBuilder.ToString());
		}
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info("RefreshMissionNodeReviewingEditor END ...");
		}
	}

	public static void EGGCOLENKMM(int IEOFCKMDNLC)
	{
		AIFJJLEKFBM = IEOFCKMDNLC;
	}

	[KLHOELNDKEP]
	public void LDAGCEOPDKF(uint LCOENBNFJBE)
	{
		Singleton<ELCLECKEIGP>.Instance.LDAGCEOPDKF(LCOENBNFJBE);
		GBPAJINPIGF(HKCAKKGDEIJ: false);
	}

	public static void GPFILNFGKDD(bool HAGLNLAFGNA)
	{
		PGNKHAHKBGE = HAGLNLAFGNA;
	}

	private void PMLJKGLDMLL(BCAPJEOLFPI BCLHOEEIHEF)
	{
		if (!(BCLHOEEIHEF.PBPEJANPNLF == null) && !(BCLHOEEIHEF.PPOOFHHEHBF == null))
		{
			float num = Screen.width - 10;
			float num2 = 10f;
			GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "游戏模式：" + ((BCLHOEEIHEF.GGPKDNJFKHM == IHGPNMHCOND.PvE) ? "对战" : "观战"), PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"游戏状态：{BCLHOEEIHEF.JLJPLNKNJLE}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第一回合蓄力（道具）分：{BCLHOEEIHEF.PBPEJANPNLF.BuildUpScore1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第一回合qte（随机）分：{BCLHOEEIHEF.PBPEJANPNLF.QteScore1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第二回合蓄力（道具）分：{BCLHOEEIHEF.PBPEJANPNLF.BuildUpScore2}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第二回合qte（随机）分：{BCLHOEEIHEF.PBPEJANPNLF.QteScore2}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第三回合蓄力（道具）分：{BCLHOEEIHEF.PBPEJANPNLF.BuildUpScore3}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1第三回合qte（随机）分：{BCLHOEEIHEF.PBPEJANPNLF.QteScore3}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1一回合总分：{BCLHOEEIHEF.PBPEJANPNLF.FMMLFNHBKOF(1)}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1二回合总分：{BCLHOEEIHEF.PBPEJANPNLF.FMMLFNHBKOF(2)}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p1三回合总分：{BCLHOEEIHEF.PBPEJANPNLF.FMMLFNHBKOF(3)}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第一回合蓄力（道具）分：{BCLHOEEIHEF.PPOOFHHEHBF.BuildUpScore1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第一回合qte（随机）分：{BCLHOEEIHEF.PPOOFHHEHBF.QteScore1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第二回合蓄力（道具）分：{BCLHOEEIHEF.PPOOFHHEHBF.BuildUpScore2}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第二回合qte（随机）分：{BCLHOEEIHEF.PPOOFHHEHBF.QteScore2}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第三回合蓄力（道具）分：{BCLHOEEIHEF.PPOOFHHEHBF.BuildUpScore3}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2第三回合qte（随机）分：{BCLHOEEIHEF.PPOOFHHEHBF.QteScore3}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2一回合总分：{BCLHOEEIHEF.PPOOFHHEHBF.FMMLFNHBKOF(1)}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2二回合总分：{BCLHOEEIHEF.PPOOFHHEHBF.FMMLFNHBKOF(2)}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"p2三回合总分：{BCLHOEEIHEF.PPOOFHHEHBF.FMMLFNHBKOF(3)}", PKKELKGGPJA);
		}
	}

	public void JKGAIAJHFLM()
	{
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MMINMKOMMIA>(LODPNJFOIBN.UILobbyCookBuffPanel) != null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("等待结算完成再打开");
			return;
		}
		LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
		foreach (KIFAHDCJPML item in LKPKEOCIFAI.GCCFAOAADKO.GetList())
		{
			if (BNBIEELLEML.BAPPFLKMIFO(item).IndexOf(604u) > -1)
			{
				Singleton<ELCLECKEIGP>.Instance.HHHHMHEAAHG = item;
				Singleton<ELCLECKEIGP>.Instance.EIIHFHAJMCL((int BPHHALPPCME) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038, new MMINMKOMMIA.CHPLDNBCNBE
					{
						MLLNOBKOFHD = true,
						HLEBOIOLOFF = cookStartState,
						PMCPMHAFHCG = cookEndState
					});
				});
				break;
			}
		}
	}

	public void CLOLOIGJNFF()
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.CLOLOIGJNFF();
		}
	}

	public void CLEEAIPNLCE(HKAOFIKCLIO DELIPLNHMHH, GameObject BPNAMLNEDMJ, KIFAHDCJPML JNDFOMBONDE)
	{
		PJCCJDIDMGK();
		if (!(OAGPIOGGHBK == null) && !(BPNAMLNEDMJ == null) && JNDFOMBONDE != null)
		{
			Vector3 mKEMAJFGGCH = OAGPIOGGHBK.AFIPAKNMBNG(DELIPLNHMHH);
			Vector3 lLKOLAIIBDB = OAGPIOGGHBK.JLPIEIJJJIC(DELIPLNHMHH);
			if (!JNDFOMBONDE.PDANJCBAIDD)
			{
				JOONJNJBHFN(BPNAMLNEDMJ, (InteractMgr.AEAEJFGCDFP as KODADNOCELN)?.JKFOMDOOEEJ, JNDFOMBONDE, mKEMAJFGGCH, lLKOLAIIBDB);
			}
		}
	}

	[KLHOELNDKEP]
	public void INLKJFCLBAI()
	{
		Singleton<ELCLECKEIGP>.Instance.INLKJFCLBAI();
		GBPAJINPIGF(HKCAKKGDEIJ: false);
	}

	public void PPJNAJFOEOE()
	{
		LHMINMILPKI(FPDGKFAJDAB);
	}

	public void JCGNNBHNDED()
	{
		LobbySceneManager.ECMGFKMDJDM.JCGNNBHNDED(testRoomId, percent);
	}

	public override void Awake()
	{
		base.Awake();
		LKNMJKPFKBC = ODMPAONKNJK();
		if (ForceToLow)
		{
			LKNMJKPFKBC = 0;
		}
		GunToPlayerDis = (float)LKPKEOCIFAI.IHMIGPPBMCB.LDPOKCPEEPN[LKNMJKPFKBC];
		GunMaxNumIsDis = (int)LKPKEOCIFAI.IHMIGPPBMCB.KFBGCODBHNI[LKNMJKPFKBC];
		ELJLOAIFBPB = new List<LIBONGKBKDI>();
		LobbySceneManager = OAOFDCFABMC<CLLCGINKJEH>();
		ModelMgr = OAOFDCFABMC<JDALEFPFBCL>();
		CameraMgr = OAOFDCFABMC<BBBAAHIGCHN>();
		InputMgr = OAOFDCFABMC<INLNOKLKKLJ>();
		FurnitureMgr = OAOFDCFABMC<HJFIHDFHLNM>();
		InteractMgr = OAOFDCFABMC<OEDAIDPMFJK>();
		RoomMgr = OAOFDCFABMC<AFNAEDFAIAI>();
		EventManager = OAOFDCFABMC<LBMNALPEDBA>();
		AsmrManager = OAOFDCFABMC<EPFAKANPPBH>();
		GunDialogManager = OAOFDCFABMC<LJDJPNNFFDG>();
		GunModelManager = OAOFDCFABMC<FABJCMHDBFF>();
		GunNpcManager = OAOFDCFABMC<LDOHMAOADFM>();
		PartyManager = OAOFDCFABMC<HFGMIJCBDME>();
		Avg3DManager = OAOFDCFABMC<INDACAHMNNN>();
		PartyItemsManager = OAOFDCFABMC<KGDLGLCNIIF>();
		ButtGameManager = OAOFDCFABMC<DFMLKOMDEMF>();
		PlantManager = OAOFDCFABMC<GLFBLDOKOBK>();
		CustomEditMgr = OAOFDCFABMC<JDMKLIPEKKE>();
		TutorialManager = OAOFDCFABMC<CBHCNJGPDFO>();
		FitnessPunchGameManager = OAOFDCFABMC<BCAPJEOLFPI>();
		FitnessBenchGameManager = OAOFDCFABMC<JHOFCDOJOLL>();
		FitnessTreadmillGameManager = OAOFDCFABMC<FJEBDBFNHJN>();
		TimelineTransition = gameObject.GGIKAPJFCNL<LobbyTimelineTransition>();
		CLOLOIGJNFF();
		PJCCJDIDMGK();
	}

	public void AFPJBABPMGM()
	{
		Transform transform = ModelMgr.LBOBFOJNCCN();
		if (!(transform == null))
		{
			lastRoomId = LobbySceneManager.EEIEEAHLPLH;
			lastPlayerPosition = transform.position;
			lastPlayerRotate = transform.eulerAngles;
		}
	}

	private void EJFMLBMNLJH()
	{
		LobbySceneManager.ObserveEveryValueChanged((CLLCGINKJEH x) => x.EEIEEAHLPLH).Subscribe((uint u) =>
		{
			Debug.Log($"mylog：当前房间：{u}");
		}).AddTo(this);
	}

	public void CLMOKJIENMF()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMRPanelV3);
	}

	[CompilerGenerated]
	private void KNANJHHAKGE()
	{
		LoggerHelper.Info($"[Aimo Dynamic World] Room {subSceneParams.roomId} switch data: {subSceneParams.path}.");
		LobbySceneManager.AIEDLIEOKEG(subSceneParams.roomId);
	}

	[KLHOELNDKEP]
	public void FELANHCKLFB(uint PKKBGPMCCOA = 101u)
	{
		_partyid = PKKBGPMCCOA;
		Singleton<ELCLECKEIGP>.Instance.FELANHCKLFB(PKKBGPMCCOA);
		AOBKFPNAHJC(HKCAKKGDEIJ: false);
	}

	private JEGPBOODPDA BIDIELMEDAD()
	{
		if (FitnessPunchGameManager.JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			return FitnessPunchGameManager;
		}
		if (FitnessBenchGameManager.JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			return FitnessBenchGameManager;
		}
		if (FitnessTreadmillGameManager.JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			return FitnessTreadmillGameManager;
		}
		return null;
	}

	private void OEPOOBDAMJF()
	{
		Vector3 gunPos = GunPos;
		Vector3 gunRot = GunRot;
		if (IsUseSpotTable)
		{
			KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GunSpotId);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById.PMCABJDFNDH) != null)
			{
				BMKGOAOMBFG.NKFIAPEPOBP(GunSpotId);
			}
		}
		else
		{
			BMKGOAOMBFG.PPJGFEAOAKE.position = gunPos;
			BMKGOAOMBFG.PPJGFEAOAKE.localRotation = Quaternion.Euler(gunRot);
		}
	}

	public void CEIHKPENCBM(Action JJKNCOLEFOO, Action OEJGMACPIOE = null)
	{
		BDNPKCMFICJ CS_0024_003C_003E8__locals4 = new BDNPKCMFICJ();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4.cancelCallback = OEJGMACPIOE;
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(mCCHHLJGDBF);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810108), null, (object obj) =>
		{
			GPFILNFGKDD(HAGLNLAFGNA: false);
			CS_0024_003C_003E8__locals4.callback();
		}, (object obj) =>
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
			if (mCCHHLJGDBF2 != null && mCCHHLJGDBF2 is MLICAFOJDLO)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>(true);
			}
			CS_0024_003C_003E8__locals4.cancelCallback?.Invoke();
		});
	}

	public Dictionary<uint, Vector3> IFMMEFHFPEA()
	{
		Dictionary<uint, Vector3> dictionary = new Dictionary<uint, Vector3>();
		foreach (IHHBMCADHEK item in FurnitureMgr.LPENCKMAIMM())
		{
			GameObject gameObject = item.GCOOLHFBGDC();
			if (gameObject == null)
			{
				continue;
			}
			uint num = item.ECPJNEDJIEA();
			if (num == 0)
			{
				continue;
			}
			NBCKIMFGDHN dataById = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.IEFEGJGGKMH)
			{
				if (!dictionary.ContainsKey(item2))
				{
					KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item2);
					Vector3 value = gameObject.transform.TransformPoint(HJFIHDFHLNM.NFDAGKBGOFP(dataById2));
					dictionary.Add(dataById2.ENJFAHGNLKK, value);
				}
			}
		}
		return dictionary;
	}

	public void FFLCBKNIMJB()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < checked(/*Error near IL_000a: Stack underflow*/ * /*Error near IL_0008: ldloc 1 (out-of-bounds)*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0x24*/;
	}

	public static bool OKCKBGDBJJG()
	{
		bool flag = null != MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		bool flag2 = Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == OPAIOHOAACK.Lobby;
		return flag & flag2;
	}

	public void NCNPLLKOMLN(bool COCGMCBLMKI)
	{
		LNMFLPBIOAN = COCGMCBLMKI;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.IsOnlyDoorCanInteract, null, LNMFLPBIOAN);
	}

	public void BJPODIKJPAB(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JPIPIPCLGGE("Lobby_WeaponRoom_ShelfA");
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		AIGJMLJONFH = new GameObject("[WeaponShowRoomManager]").AddComponent<WeaponShowRoomObjManager>();
		AIGJMLJONFH.transform.SetParent(gameObject.transform, worldPositionStays: false);
		AIGJMLJONFH.JLKCLNKNGPK(gameObject);
		MKDIAKHFBIM();
		AIGJMLJONFH.IHEHCKLEJGP(HAGLNLAFGNA: false);
	}

	private void PJCCJDIDMGK()
	{
		if (null == OAGPIOGGHBK)
		{
			OAGPIOGGHBK = Singleton<JIHMNDGPNMF>.Instance.HHEIHPGGFIH();
		}
	}

	public void BKEIGEDHOGF(Action JJKNCOLEFOO)
	{
		CPFDLFBAJKA = JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private void JDLPFHCEEGM()
	{
		LoggerHelper.Info($"[Aimo Dynamic World] Room {subSceneParams.roomId} released.");
		LobbySceneManager.ECMGFKMDJDM.PMKCPOPNIFD(subSceneParams, () =>
		{
			LoggerHelper.Info($"[Aimo Dynamic World] Room {subSceneParams.roomId} switch data: {subSceneParams.path}.");
			LobbySceneManager.AIEDLIEOKEG(subSceneParams.roomId);
		});
	}

	public void BKGMJLNGGBO()
	{
		LobbySceneManager.ECMGFKMDJDM.BKGMJLNGGBO(testRoomId, IMBDBDFDNLH: true);
	}

	public static void GBAEBIFGJDN(uint DMFEFNAJIPD, uint PMGFDGHFHLB)
	{
		if (AIFJJLEKFBM >= 0)
		{
			HIMNFJNBMAB = AIFJJLEKFBM == 0;
			AIFJJLEKFBM = -1;
		}
		else
		{
			HIMNFJNBMAB = AAAPJLAGHMA();
			List<IPBKBCBBFKC> list = Singleton<BNCAOIBMLMO>.Instance.GIAHOINLKBA(DMFEFNAJIPD, PMGFDGHFHLB);
			if (list.Count > 0)
			{
				switch (list.get_Item(0).MADFBJAIEIK)
				{
				case 1u:
					HIMNFJNBMAB = true;
					break;
				case 2u:
					HIMNFJNBMAB = false;
					break;
				}
			}
			else
			{
				switch (DOIAAKIFOEE.IMGCCKBNKIG(11u))
				{
				case 1:
					HIMNFJNBMAB = true;
					break;
				case 2:
					HIMNFJNBMAB = false;
					break;
				}
			}
		}
		string eHPLDGOLFJJ = ((!HIMNFJNBMAB) ? "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby_Night/01Aimo_Combination_Night/01Aimo_Lobby_Night_Running.unity" : "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running.unity");
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<BHCPPIICEPK>(OPAIOHOAACK.Lobby, eHPLDGOLFJJ, OHFDBPPNDNM: true);
	}

	public void CMDAMLKPOOI()
	{
		BHCPPIICEPK bHCPPIICEPK = NMCLGDJLOOG();
		if (bHCPPIICEPK != null)
		{
			GameObject mKNEBOECPAG = bHCPPIICEPK.MKNEBOECPAG;
			if (mKNEBOECPAG != null)
			{
				Transform transform = mKNEBOECPAG.transform.Find("_SceneEffect_GFPC");
				if (transform != null)
				{
					EOIAGCKPKFK = transform.Find("Playroom_Lobby/Lobby_02_Playroom_Light_Realtime_PC/yuleshi_bolifanshenei02");
					BIKHEFGBAIN = transform.Find("Playroom_Lobby/Lobby_02_Playroom_Light_Realtime_PC/Emm_PlaneGroup/Handmade_planeEmission_group");
				}
				else
				{
					Transform transform2 = mKNEBOECPAG.transform.Find("_SceneEffect_GFMB");
					if (transform2 != null)
					{
						EOIAGCKPKFK = transform2.Find("Playroom_Lobby/Lobby_02_Playroom_Light_Realtime_MB/yuleshi_bolifanshenei02");
						BIKHEFGBAIN = transform2.Find("Playroom_Lobby/Lobby_02_Playroom_Light_Realtime_MB/Emm_PlaneGroup/Handmade_planeEmission_group");
					}
				}
				if (BIKHEFGBAIN != null)
				{
					MCOHKDLDJJG = BIKHEFGBAIN.GetComponentsInChildren<MeshRenderer>();
				}
			}
		}
		LCHLCMBHFBA();
		ENLINPAPIIF();
	}

	[KLHOELNDKEP]
	public void OOJJNBOLALM()
	{
		_partyid = 0u;
		Singleton<ELCLECKEIGP>.Instance.OOJJNBOLALM();
		AOBKFPNAHJC(HKCAKKGDEIJ: false);
	}

	private void OnGUI()
	{
		if (PKKELKGGPJA == null)
		{
			PKKELKGGPJA = new GUIStyle();
			PKKELKGGPJA.fontSize = 30;
			PKKELKGGPJA.normal.textColor = Color.green;
			PKKELKGGPJA.alignment = TextAnchor.UpperRight;
		}
		if (IBDELIHLFNC() || !isShowInfoPanel)
		{
			return;
		}
		float num = Screen.width - 10;
		float num2 = 10f;
		GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "当前所在房间：" + LobbySceneManager.EEIEEAHLPLH, PKKELKGGPJA);
		string text = string.Join(",", LobbySceneManager.AKAKBIJFPMK);
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "当前加载的房间：" + text, PKKELKGGPJA);
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "房间加载模式：" + CLLCGINKJEH.CBJIBDCPLKA, PKKELKGGPJA);
		if (CLLCGINKJEH.CBJIBDCPLKA == CLLCGINKJEH.BNFNKEIIKJC.PreloadByDoor)
		{
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "按门距离预加载部分资源的触发距离：" + CLLCGINKJEH.NDFGOHBGBLE, PKKELKGGPJA);
		}
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "房间常驻缓存：" + CLLCGINKJEH.NDKGKPBLJDE, PKKELKGGPJA);
		if (CLLCGINKJEH.NDKGKPBLJDE)
		{
			string text2 = string.Join(",", CLLCGINKJEH.OMKOJPEJGDH);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "常驻房间列表：" + text2, PKKELKGGPJA);
		}
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "距离门多远的家具人形进门前全加载：" + AFNAEDFAIAI.AJNMNFHPCLH, PKKELKGGPJA);
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "根据距离切换人形和武器LOD：" + AFNAEDFAIAI.MMOKBKIKKDE, PKKELKGGPJA);
		if (AFNAEDFAIAI.MMOKBKIKKDE)
		{
			string text3 = string.Join(",", AFNAEDFAIAI.PHJBGAHBAPM);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "LOD切换距离：" + text3, PKKELKGGPJA);
		}
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "当前场景中人形LOD数量：", PKKELKGGPJA);
		HIGEOJGCJIO.Clear();
		foreach (GPDCPOHFKPD item in ModelMgr.AKLNLMDDOOF)
		{
			if (!(item.LLJMDMEOLKJ == null))
			{
				int key = item.MJJHHHAMIGO.FMCPIGLPNFB();
				if (!HIGEOJGCJIO.ContainsKey(key))
				{
					HIGEOJGCJIO.set_Item(key, 0);
				}
				HIGEOJGCJIO.get_Item(key)++;
			}
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		if (HIGEOJGCJIO.TryGetValue(0, out var value))
		{
			num3 = value;
		}
		if (HIGEOJGCJIO.TryGetValue(5, out var value2))
		{
			num4 = value2;
		}
		if (HIGEOJGCJIO.TryGetValue(1, out var value3))
		{
			num5 = value3;
		}
		GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"LOD0：{num3}，LODm0：{num4}，LOD1：{num5}", PKKELKGGPJA);
	}

	public bool DPNNBDGECDL()
	{
		foreach (OOCMCAKJEOO item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OLPFBCODHBE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH))
		{
			if (item.JBOMIDILOMG == PJGBHLNFILI.Open || item.JBOMIDILOMG == PJGBHLNFILI.Waiting)
			{
				return true;
			}
		}
		return false;
	}

	private void ENLINPAPIIF()
	{
		if (MCOHKDLDJJG == null || MCOHKDLDJJG.Length == 0)
		{
			return;
		}
		uint num = Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE;
		FADCCCMEAGF dataById = LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		string text = dataById.KFEDMEIDALM;
		if (text.Equals(MCOHKDLDJJG[0].material.name))
		{
			return;
		}
		text += "_Lobby";
		NHGBIGJNEIN();
		FLAMFPJHFPH = Singleton<JIHMNDGPNMF>.Instance.DFGMIHPMBGE(text);
		if (null == FLAMFPJHFPH)
		{
			return;
		}
		MeshRenderer[] mCOHKDLDJJG = MCOHKDLDJJG;
		foreach (MeshRenderer meshRenderer in mCOHKDLDJJG)
		{
			if (!FLAMFPJHFPH.name.Equals(meshRenderer.material.name))
			{
				meshRenderer.material = FLAMFPJHFPH;
			}
		}
	}

	private void OnDisable()
	{
		RoomMgr?.NGBLJKEDPKL(MDILLKKOJDO: false);
	}

	public void PLANLOGKJEG(uint BADOOEGGGPL)
	{
		FurnitureMgr.PLANLOGKJEG(BADOOEGGGPL);
	}

	public void DEIKPLOBKJD()
	{
		NHGBIGJNEIN();
		if (!(null == MAJGGLBEHEN))
		{
			Transform parent = MAJGGLBEHEN.transform.parent;
			if (null != parent)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(parent.gameObject);
			}
		}
	}

	[KLHOELNDKEP]
	public void MNDJECKOPMF()
	{
		Singleton<ELCLECKEIGP>.Instance.MNDJECKOPMF();
		AOBKFPNAHJC(HKCAKKGDEIJ: false);
	}

	public void DGNMJHDPMJP()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PDNJDHNIIGA();
	}

	public static bool HBDCFIMNEOM()
	{
		if (CPFDLFBAJKA == null)
		{
			return false;
		}
		CPFDLFBAJKA?.Invoke();
		CPFDLFBAJKA = null;
		return true;
	}

	public void EPPABIFNBOF()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int BPHHALPPCME) =>
			{
				GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
				{
					MLLNOBKOFHD = true
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB);
				if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CafeBarGunId) != null)
				{
					Singleton<ELCLECKEIGP>.Instance.NBJMNPGEMFE(CafeBarGunId);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("没有填写正确的GunId,走系统正常逻辑设置gun");
				}
			});
		});
	}

	public static bool JJCNPPPLHIE(uint PKKBGPMCCOA = 0u)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE($"IsAlEnterLobbyParty{PKKBGPMCCOA}", 0) > 0;
	}

	public void ADJEOKOGJNC()
	{
		if (null == MAJGGLBEHEN)
		{
			return;
		}
		MAJGGLBEHEN.IEJCJIFLBMD();
		if (!Singleton<ELCLECKEIGP>.Instance.AHPDLPLOALI())
		{
			return;
		}
		foreach (uint item in Singleton<JAFOLEPKFME>.Instance.DPDBKPCDNHJ)
		{
			MAJGGLBEHEN.DPAFNDEMMFC(item);
		}
	}

	public static void PEPIOKPKPDH(ulong EICKOKPLAJM, Action OHGNMLCHPAA)
	{
		MKEIOMOJJLJ CS_0024_003C_003E8__locals2 = new MKEIOMOJJLJ();
		CS_0024_003C_003E8__locals2.confirmCallback = OHGNMLCHPAA;
		string text = "";
		KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.IDGBHMMFBCO(EICKOKPLAJM);
		if (kGKELGJCHDC != null)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(kGKELGJCHDC.IDCDOBMGOKG);
			LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(kGKELGJCHDC.HGDCIDANMCL);
			HDBDOJNLIMC dataById3 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(kGKELGJCHDC.NDOJOCLFNJM);
			string arg = $"{dataById.NAIMIILIFKG.EFBNCCHMFCE}-{dataById2.JOAPNCJEPOL.EFBNCCHMFCE}-{dataById3.CJNEODFGAGP}";
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810081), arg);
		}
		else
		{
			string arg2 = HOMJKCMHFCE.OEFJKLGKDEC(391025);
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810081), arg2);
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), text, null, (object obj) =>
		{
			CS_0024_003C_003E8__locals2.confirmCallback?.Invoke();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	public static uint PFFKOHAEOAM(bool GHAPCJECKGP, out bool APPCOPHKGAG)
	{
		uint num = 0u;
		if (GHAPCJECKGP && lastRoomId != 0)
		{
			num = lastRoomId;
			APPCOPHKGAG = true;
		}
		else
		{
			num = LKPKEOCIFAI.IHMIGPPBMCB.KLHNLIJPIPO;
			APPCOPHKGAG = false;
		}
		return num;
	}

	public float EABJGKLIJHP()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			return (float)LKPKEOCIFAI.IHMIGPPBMCB.LDPOKCPEEPN[LKPKEOCIFAI.IHMIGPPBMCB.LDPOKCPEEPN.Count - 1];
		}
		return GunToPlayerDis;
	}

	public void NAPGBCPLJIK(bool DOPNDNCHIAB)
	{
		ModelMgr.IDNGBGCMLIL((!DOPNDNCHIAB) ? ICFJNIIILKJ.DisableMove : ICFJNIIILKJ.FreeMove);
	}

	public static bool AJNNEDLFFAO(uint FGGOFDJBDKM)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(FGGOFDJBDKM, HOMJKCMHFCE.AMIMOHLAOML.LobbyRoom);
	}

	public override void OnDestroy()
	{
		GCOIBHGFMOC();
		base.OnDestroy();
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.OGGHOLBNLHO(FACMABGMPMI);
		}
	}

	public void APKIEIHJOPG()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BFHJFJAJPAC();
	}

	private void HECPDIJDBDB()
	{
		using (new ProfilerMarker("_TickAllLobbySystem").Auto())
		{
			foreach (LIBONGKBKDI item in ELJLOAIFBPB)
			{
				item?.PFLEIHMKPJB();
			}
		}
	}

	public static string OILHEGHJIFA(int EDMOPMCAJLP)
	{
		CDLCELDEEAB dataById = LKPKEOCIFAI.AAJDAKBGCAP.GetDataById(EDMOPMCAJLP);
		if (dataById == null)
		{
			Debug.LogErrorFormat("can not find lobbyMsg data by id = {0}", EDMOPMCAJLP);
			return "undefined";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL);
	}

	private void LateUpdate()
	{
		using (new ProfilerMarker("_LateUpdateAllLobbySystem").Auto())
		{
			foreach (LIBONGKBKDI item in ELJLOAIFBPB)
			{
				item?.HDEEKGGDAHK();
			}
		}
	}

	public void AIEDLIEOKEG()
	{
		LobbySceneManager.AIEDLIEOKEG(testRoomId);
	}

	public static bool ELPMFBDPLID()
	{
		return HIMNFJNBMAB;
	}

	public string KBGHEAJLIEK(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return null;
		}
		string empty = string.Empty;
		string item = RoomMgr.MBKKGGABLJG(FGGOFDJBDKM, DJGHFONBCHN: true).Item1;
		string text = (string.IsNullOrEmpty(item) ? dataById.PFGMONFJDKJ : item);
		return string.Format(ColliderDataPath, text, text, empty);
	}

	public void EJNCBIPMFDL(ONJBKAJMPKI FNKLIGFIBEI)
	{
		switch (FNKLIGFIBEI)
		{
		case ONJBKAJMPKI.LobbyCameraNone:
			CameraMgr.AEFKHIBNIHM.OBOONDNMPED<EOIOKNBHKAF>();
			break;
		case ONJBKAJMPKI.LobbyCameraFree:
			CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
			break;
		case ONJBKAJMPKI.LobbyCameraFollow:
			CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DJLJEDGAODF>();
			break;
		}
	}

	[CompilerGenerated]
	private void HMAHNKGINEK(int BPHHALPPCME)
	{
		GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
		{
			MLLNOBKOFHD = true
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB);
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CafeBarGunId) != null)
		{
			Singleton<ELCLECKEIGP>.Instance.NBJMNPGEMFE(CafeBarGunId);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有填写正确的GunId,走系统正常逻辑设置gun");
		}
	}

	public unsafe void CFFJIMNOJFN()
	{
		if (IsUseASMRGM && !string.IsNullOrEmpty(AvgIds))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.NOLCIDDCPGL(1017u);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CIGCGOPKLDN(1u);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CNOGCICNGBH(900);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: true);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.333f, () =>
			{
				_ = *(uint*)7;
				/*Error near IL_0002: Invalid branch target*/;
			}, Ease.Linear, EECHJBEKAJE: false);
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
			Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 0);
		}
	}

	private void DOICBENLBEL()
	{
		if (Application.isPlaying)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41503u, null);
		}
	}

	private ValueDropdownList<uint> HJLHHGCCPPG()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (PCODPEIDJAH item in LKPKEOCIFAI.PEDBKAPFHAB.GetList())
		{
			valueDropdownList.Add(JPKBLHJDOAI.MEKONCAOKFG(item.LOFOELMBDBM), item.IHCHOJFOAAJ);
		}
		return valueDropdownList;
	}

	public void HDHBPLBCFEH()
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.HDHBPLBCFEH();
		}
		if (curThemeMode == LINLGPJHBJL.Party)
		{
			GBCFOKHHMFI(Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA());
		}
	}

	public static void MFLOMKLHODD(bool JHLKLMPEMBJ = false)
	{
		if (AIFJJLEKFBM >= 0)
		{
			HIMNFJNBMAB = AIFJJLEKFBM == 0;
			AIFJJLEKFBM = -1;
		}
		else
		{
			HIMNFJNBMAB = AAAPJLAGHMA();
			if (!JHLKLMPEMBJ && (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF))
			{
				uint num = 1u;
				if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && Singleton<ELCLECKEIGP>.Instance.NODLLGGDHOP.Count > 0)
				{
					num = Singleton<ELCLECKEIGP>.Instance.NODLLGGDHOP.get_Item(0).MADFBJAIEIK;
				}
				else if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && Singleton<ELCLECKEIGP>.Instance.JNBKDLIKDOP.Count > 0)
				{
					num = Singleton<ELCLECKEIGP>.Instance.JNBKDLIKDOP.get_Item(0).MADFBJAIEIK;
				}
				switch (num)
				{
				case 1u:
					HIMNFJNBMAB = true;
					break;
				case 2u:
					HIMNFJNBMAB = false;
					break;
				}
			}
			else
			{
				switch (DOIAAKIFOEE.IMGCCKBNKIG(11u))
				{
				case 1:
					HIMNFJNBMAB = true;
					break;
				case 2:
					HIMNFJNBMAB = false;
					break;
				}
			}
		}
		string eHPLDGOLFJJ = ((!HIMNFJNBMAB) ? "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby_Night/01Aimo_Combination_Night/01Aimo_Lobby_Night_Running.unity" : "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running.unity");
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<BHCPPIICEPK>(OPAIOHOAACK.Lobby, eHPLDGOLFJJ, OHFDBPPNDNM: true);
	}

	private void PHFCCJFNAKP(FJEBDBFNHJN BCLHOEEIHEF)
	{
		if (!(BCLHOEEIHEF.PBPEJANPNLF == null) && !(BCLHOEEIHEF.PPOOFHHEHBF == null))
		{
			float num = Screen.width - 10;
			float num2 = 10f;
			GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "游戏模式：" + ((BCLHOEEIHEF.GGPKDNJFKHM == IHGPNMHCOND.PvE) ? "对战" : "观战"), PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"游戏状态：{BCLHOEEIHEF.JLJPLNKNJLE}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"剩余时间(秒)：{BCLHOEEIHEF.FFIJJHHEPPH:F1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P1距离(米)：{BCLHOEEIHEF.PBPEJANPNLF.Distance:F1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P2距离(米)：{BCLHOEEIHEF.PPOOFHHEHBF.Distance:F1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P1速度(m/s)：{BCLHOEEIHEF.PBPEJANPNLF.Speed:F1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P2速度(m/s)：{BCLHOEEIHEF.PPOOFHHEHBF.Speed:F1}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P1体力：{BCLHOEEIHEF.PBPEJANPNLF.Energy:F1}/{BCLHOEEIHEF.PBPEJANPNLF.CKOEBAOALBD()}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P2体力：{BCLHOEEIHEF.PPOOFHHEHBF.Energy:F1}/{BCLHOEEIHEF.PPOOFHHEHBF.CKOEBAOALBD()}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P1高速档：{BCLHOEEIHEF.PBPEJANPNLF.FBBLNJDOBHP}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P2高速档：{BCLHOEEIHEF.PPOOFHHEHBF.FBBLNJDOBHP}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P1踉跄中：{BCLHOEEIHEF.PBPEJANPNLF.NBHMJGIOODF}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"P2踉跄中：{BCLHOEEIHEF.PPOOFHHEHBF.NBHMJGIOODF}", PKKELKGGPJA);
			if (BCLHOEEIHEF.GGPKDNJFKHM == IHGPNMHCOND.PvE)
			{
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "P1最近按键(旧→新)：" + BCLHOEEIHEF.PBPEJANPNLF.HLODGJIFLEL, PKKELKGGPJA);
			}
		}
	}

	private int ODMPAONKNJK()
	{
		if (!IFONOONFFFM.EHFJNHLJKBN())
		{
			if (!IFONOONFFFM.HHCNFDKCMID())
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public void MKDIAKHFBIM()
	{
		if (!(null == AIGJMLJONFH) && Singleton<ELCLECKEIGP>.Instance.HAEMPNMFLAD())
		{
			RepeatedField<ulong> kMLFDNKNNPH = Singleton<JAFOLEPKFME>.Instance.KMLFDNKNNPH;
			AIGJMLJONFH.HAKELLGJHJO(kMLFDNKNNPH, FJLFIANPFOD: false, NHGDIHHMLJG: true);
		}
	}

	public void AKMOLBJOHID()
	{
		if (!(null == AIGJMLJONFH))
		{
			Transform parent = AIGJMLJONFH.transform.parent;
			if (null != parent)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(parent.gameObject);
			}
			AIGJMLJONFH.IHEHCKLEJGP(HAGLNLAFGNA: false);
		}
	}

	[KLHOELNDKEP]
	public void OHIEEJIEJDH(uint LCOENBNFJBE)
	{
		Singleton<ELCLECKEIGP>.Instance.OHIEEJIEJDH(LCOENBNFJBE);
		AOBKFPNAHJC(HKCAKKGDEIJ: false);
	}

	public void JOONJNJBHFN(GameObject BPNAMLNEDMJ, KOALNCOOKKG ELMFNGIGAFA, KIFAHDCJPML JNDFOMBONDE, Vector3 MKEMAJFGGCH = default(Vector3), Vector3 LLKOLAIIBDB = default(Vector3), GPDCPOHFKPD OLFNFBHBBGC = null, uint GLMHFKJLMDP = 0u)
	{
		if (BPNAMLNEDMJ == null || ELMFNGIGAFA == null)
		{
			return;
		}
		Transform transform = ELMFNGIGAFA.GBNCDMBLKMC()?.transform;
		if (transform == null)
		{
			return;
		}
		Vector3 vector = transform.TransformPoint(HJFIHDFHLNM.NFDAGKBGOFP(JNDFOMBONDE));
		if (GLMHFKJLMDP != 0)
		{
			vector += HJFIHDFHLNM.JALAHGAEDAE(JNDFOMBONDE, GLMHFKJLMDP);
		}
		Vector3 vector2 = transform.TransformDirection((Quaternion.Euler(HJFIHDFHLNM.JHBLCFGLNKI(JNDFOMBONDE)) * Vector3.forward).normalized);
		Vector3 vector3 = transform.TransformDirection((Quaternion.Euler(HJFIHDFHLNM.JHBLCFGLNKI(JNDFOMBONDE)) * Vector3.right).normalized);
		if (MKEMAJFGGCH != default(Vector3))
		{
			Vector3 vector4 = vector2 * MKEMAJFGGCH.x + vector3 * MKEMAJFGGCH.z;
			vector += vector4;
		}
		if (OLFNFBHBBGC != null)
		{
			OLFNFBHBBGC.BMPKMJAHGJB = vector;
			OLFNFBHBBGC.MBBACMGANGM = Quaternion.LookRotation(vector2);
			if (LLKOLAIIBDB != default(Vector3))
			{
				OLFNFBHBBGC.DCLAJKEOCMC(Vector3.up, LLKOLAIIBDB.y);
			}
		}
		else
		{
			BPNAMLNEDMJ.transform.position = vector;
			BPNAMLNEDMJ.transform.rotation = Quaternion.LookRotation(vector2);
			if (LLKOLAIIBDB != default(Vector3))
			{
				BPNAMLNEDMJ.transform.Rotate(Vector3.up, LLKOLAIIBDB.y);
			}
		}
	}

	private ValueDropdownList<uint> LAPKIEHGFOO()
	{
		LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (KIFAHDCJPML item in LKPKEOCIFAI.GCCFAOAADKO.GetList())
		{
			valueDropdownList.Add(item.ENJFAHGNLKK + "-" + item.NMFJNMDMBAH, item.ENJFAHGNLKK);
		}
		return valueDropdownList;
	}

	public void EEHFNENLADN()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < checked(/*Error near IL_000a: Stack underflow*/ * /*Error near IL_0008: ldloc 1 (out-of-bounds)*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0x24*/;
	}

	private void Update()
	{
		using (new ProfilerMarker("_UpdateAllLobbySystem").Auto())
		{
			foreach (LIBONGKBKDI item in ELJLOAIFBPB)
			{
				item?.HIMGLOBHPPI();
			}
		}
		OANJDKHFIHP += Time.deltaTime;
		if (OANJDKHFIHP >= 0.1f)
		{
			OANJDKHFIHP = 0f;
			HECPDIJDBDB();
		}
	}

	private void CDPHODJADHK()
	{
		AOIIOEGJAAK.KODCLKONLGO(new Dictionary<uint, CompoundAnimRangeData>
		{
			{
				1u,
				new CompoundAnimRangeData
				{
					id = 1u,
					rangeType = CompoundAnimRangeType.Box,
					centerPoint = new Vector3(1f, 2f, 3f),
					rotate = new Vector3(2f, 2f, 2f),
					size = new Vector3(4f, 5f, 6f),
					conflictIds = new List<uint> { 2u }
				}
			},
			{
				2u,
				new CompoundAnimRangeData
				{
					id = 2u,
					rangeType = CompoundAnimRangeType.Path,
					tweenPathId = "30002002",
					centerPoint = new Vector3(-36.1f, 18.1f, -53.73774f),
					rotate = new Vector3(0f, 0f, 0f),
					conflictIds = new List<uint> { 1u }
				}
			},
			{
				3u,
				new CompoundAnimRangeData
				{
					id = 3u,
					rangeType = CompoundAnimRangeType.Path,
					tweenPathId = "30002004",
					centerPoint = new Vector3(-36.1f, 18.1f, -53.73774f),
					rotate = new Vector3(0f, 0f, 0f),
					conflictIds = new List<uint> { 1u }
				}
			}
		});
	}

	private void LHMINMILPKI(Action JJKNCOLEFOO)
	{
		APELCDENJPB CS_0024_003C_003E8__locals6 = new APELCDENJPB();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		if (BMKGOAOMBFG != null)
		{
			if (BMKGOAOMBFG.GHOANJEJADK == GunTestId)
			{
				OEPOOBDAMJF();
				CS_0024_003C_003E8__locals6.callback?.Invoke();
				return;
			}
			BMKGOAOMBFG.BGEOHDGJPOC();
			BMKGOAOMBFG = null;
		}
		new GPDCPOHFKPD().DNOKEFJFPGD(BMBAMAFMGMP.AVG, GunTestId, RoomMgr.ACOJLKFKNIB, 0u, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().transform.position, Quaternion.identity, 0u, (GPDCPOHFKPD o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.BMKGOAOMBFG = o;
			CS_0024_003C_003E8__locals6._003C_003E4__this.OEPOOBDAMJF();
			CS_0024_003C_003E8__locals6.callback?.Invoke();
		}, IBGDHGAEIGC: false, OGDLOCNGFKM: true);
	}

	public static LODPNJFOIBN PHCLLBHGMIB(PGHHLLCJJJH MMPKPAEKMHG)
	{
		if (MMPKPAEKMHG == null)
		{
			return LODPNJFOIBN.UILobbyPartyStartItemParty1;
		}
		if (Enum.TryParse<LODPNJFOIBN>("UILobbyPartyStartItem" + MMPKPAEKMHG.DJHKCIMONGH, ignoreCase: true, out var result) && Enum.IsDefined(typeof(LODPNJFOIBN), result))
		{
			return result;
		}
		return LODPNJFOIBN.UILobbyPartyStartItemParty1;
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.OCHEEHEMFOP(DOPNDNCHIAB);
		}
	}

	private void NHGBIGJNEIN()
	{
		if (FLAMFPJHFPH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FLAMFPJHFPH);
			FLAMFPJHFPH = null;
		}
	}

	public void EGNMIPOPOII()
	{
		List<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> list = Singleton<KOOODOBOGBA>.Instance.NPCADFMPBII();
		if (list == null)
		{
			return;
		}
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in list)
		{
			if (item != null && !(item is MLICAFOJDLO))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(item);
			}
		}
	}

	public static void GBCFOKHHMFI(uint PKKBGPMCCOA)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"IsAlEnterLobbyParty{PKKBGPMCCOA}", 1);
	}

	public void DHNAJLICGEF()
	{
		Singleton<BNBBMLJDNKF>.Instance.HGMPFCGBHJJ();
	}

	[KLHOELNDKEP]
	public void LOBEMLPFCDH()
	{
		Singleton<ELCLECKEIGP>.Instance.LOBEMLPFCDH();
		GBPAJINPIGF(HKCAKKGDEIJ: false);
	}

	public static bool AAAPJLAGHMA()
	{
		string[] array = LKPKEOCIFAI.IHMIGPPBMCB.JIIKFFBMANI.Split(',');
		if (array.Length < 2)
		{
			return true;
		}
		DateTime now = DateTime.Now;
		DateTime dateTime = DateTime.Parse(array[0]);
		DateTime dateTime2 = DateTime.Parse(array[1]);
		if (now >= dateTime)
		{
			return now <= dateTime2;
		}
		return false;
	}

	private void AHFHBCIEAIG()
	{
		if (HKPFCJPBJHF != null && BMKGOAOMBFG?.LLJMDMEOLKJ != null)
		{
			Transform transform = HKPFCJPBJHF.transform.Find("FollowCamera");
			InputMgr.CKHJMCOHGNI(!IsCameraFollowTable);
			transform.KJKHOEOBEPE(IsCameraFollowTable);
			CinemachineVirtualCamera component = transform.GetComponent<CinemachineVirtualCamera>();
			Transform lookAt = (component.Follow = BMKGOAOMBFG.PPJGFEAOAKE.Find("CameraPoint"));
			component.LookAt = lookAt;
		}
	}

	private void IILOAKJNBJF(JHOFCDOJOLL BCLHOEEIHEF)
	{
		if (!(BCLHOEEIHEF.PBPEJANPNLF == null) && !(BCLHOEEIHEF.PPOOFHHEHBF == null))
		{
			float num = Screen.width - 10;
			float num2 = 10f;
			GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "游戏模式：" + ((BCLHOEEIHEF.GGPKDNJFKHM == IHGPNMHCOND.PvE) ? "对战" : "观战"), PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"游戏状态：{BCLHOEEIHEF.JLJPLNKNJLE}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家左次数{BCLHOEEIHEF.PBPEJANPNLF.GJAJLBEIINB}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家右次数{BCLHOEEIHEF.PBPEJANPNLF.JANHMLAIJJI}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家需要点击量{BCLHOEEIHEF.PBPEJANPNLF.GEMHMLNFOOP}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家qte次数{BCLHOEEIHEF.PBPEJANPNLF.OAAAPDFFEHL}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p1举起时长{BCLHOEEIHEF.PBPEJANPNLF.npcLiftDuration}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p1疲劳率{BCLHOEEIHEF.PBPEJANPNLF.npcExhaustionRate}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p1疲劳率成功率{BCLHOEEIHEF.PBPEJANPNLF.npcExhaustionFinishRate}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p2举起时长{BCLHOEEIHEF.PPOOFHHEHBF.npcLiftDuration}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p2疲劳率{BCLHOEEIHEF.PPOOFHHEHBF.npcExhaustionRate}", PKKELKGGPJA);
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"电脑p2疲劳率成功率{BCLHOEEIHEF.PPOOFHHEHBF.npcExhaustionFinishRate}", PKKELKGGPJA);
		}
	}

	public void BECGAEHFNLN()
	{
		Singleton<BNBBMLJDNKF>.Instance.HAEMMOPEOCF();
	}

	public void DAAMKNPDBNE()
	{
		if (!(MAJGGLBEHEN == null))
		{
			MAJGGLBEHEN.DAAMKNPDBNE();
			LCHLCMBHFBA();
			ENLINPAPIIF();
		}
	}

	public void HKFJDMLFPKA()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.FPDGKFAJDAB();
	}

	public void PFBGJEBGPBC()
	{
		LobbySceneManager.EEHFNENLADN(subSceneParams.roomId, MJGPOGGHDLM: true, null, () =>
		{
			LoggerHelper.Info($"[Aimo Dynamic World] Room {subSceneParams.roomId} released.");
			LobbySceneManager.ECMGFKMDJDM.PMKCPOPNIFD(subSceneParams, () =>
			{
				LoggerHelper.Info($"[Aimo Dynamic World] Room {subSceneParams.roomId} switch data: {subSceneParams.path}.");
				LobbySceneManager.AIEDLIEOKEG(subSceneParams.roomId);
			});
		}, LPCNPPJJLEI: true);
	}

	public void PDPOILAAKJN()
	{
		EOIAGCKPKFK = null;
		BIKHEFGBAIN = null;
		MCOHKDLDJJG = null;
	}

	private T OAOFDCFABMC<T>() where T : LIBONGKBKDI
	{
		T val = Activator.CreateInstance<T>();
		ELJLOAIFBPB.Add(val);
		return val;
	}

	public string MPDFJBEHBOF(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return null;
		}
		(string, bool) tuple = RoomMgr.MBKKGGABLJG(FGGOFDJBDKM);
		var (text, _) = tuple;
		int num;
		string text2;
		if (string.IsNullOrEmpty(text))
		{
			if (!ELPMFBDPLID())
			{
				num = (string.IsNullOrEmpty(dataById.NIKMMFHKBNH) ? 1 : 0);
				if (num == 0)
				{
					text2 = dataById.NIKMMFHKBNH;
					goto IL_0056;
				}
			}
			else
			{
				num = 1;
			}
			text2 = dataById.PFGMONFJDKJ;
			goto IL_0056;
		}
		string arg = (tuple.Item2 ? string.Empty : "_Night");
		string arg2 = text + IPLBBEFEDIP.CJFACLOEAON();
		return string.Format(SceneDataPath, text, arg2, arg);
		IL_0056:
		string text3 = text2;
		string arg3 = ((num != 0) ? string.Empty : "_Night");
		string arg4 = text3 + IPLBBEFEDIP.CJFACLOEAON();
		return string.Format(SceneDataPath, text3, arg4, arg3);
	}

	private bool IBDELIHLFNC()
	{
		if (ButtGameManager.BPLKEPJDKHM != FGHGOHFDFDO.None)
		{
			if (DFMLKOMDEMF.HOIOFFNJMBP && ButtGameManager.PEDFIIILEGO != null && ButtGameManager.CFBKIDADOAD != null)
			{
				float num = Screen.width - 10;
				float num2 = 10f;
				GUI.Label(new Rect(num - 100f, num2, 100f, 30f), $"玩家血量：{ButtGameManager.PEDFIIILEGO.hp}/{ButtGameManager.PEDFIIILEGO.maxHp}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人血量：{ButtGameManager.CFBKIDADOAD.hp}/{ButtGameManager.CFBKIDADOAD.maxHp}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家当前攻击力/基础攻击力：{ButtGameManager.PEDFIIILEGO.MINGDLJDFFO}/{ButtGameManager.PEDFIIILEGO.atk}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人当前攻击力/基础攻击力：{ButtGameManager.CFBKIDADOAD.MINGDLJDFFO}/{ButtGameManager.CFBKIDADOAD.atk}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家当前防御力：{ButtGameManager.PEDFIIILEGO.def}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人当前防御力：{ButtGameManager.CFBKIDADOAD.def}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家最后闪避伤害：{ButtGameManager.PEDFIIILEGO.lastDodgeDamage}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"玩家最后受击伤害：{ButtGameManager.PEDFIIILEGO.lastHitDamage}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人最后闪避伤害：{ButtGameManager.CFBKIDADOAD.lastDodgeDamage}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人最后受击伤害：{ButtGameManager.CFBKIDADOAD.lastHitDamage}", PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), $"敌人是否主动攻击：{!DFMLKOMDEMF.EOOEEOINMNB}", PKKELKGGPJA);
			}
			return true;
		}
		JEGPBOODPDA jEGPBOODPDA = BIDIELMEDAD();
		if (jEGPBOODPDA != null)
		{
			if (JEGPBOODPDA.HOIOFFNJMBP)
			{
				switch (jEGPBOODPDA.NCOMDIFMKLO)
				{
				case ELCLECKEIGP.BBPACABGNMM.Punch:
					PMLJKGLDMLL((BCAPJEOLFPI)jEGPBOODPDA);
					break;
				case ELCLECKEIGP.BBPACABGNMM.Bench:
					IILOAKJNBJF((JHOFCDOJOLL)jEGPBOODPDA);
					break;
				case ELCLECKEIGP.BBPACABGNMM.Treadmill:
					PHFCCJFNAKP((FJEBDBFNHJN)jEGPBOODPDA);
					break;
				}
			}
			return true;
		}
		return false;
	}

	public void HCDLMGGLPJC(bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
		}
		else
		{
			CameraMgr.AEFKHIBNIHM.OBOONDNMPED<EOIOKNBHKAF>();
		}
	}

	public static bool DKMMAMJLFPG(uint FGGOFDJBDKM)
	{
		bool flag = AJNNEDLFFAO(FGGOFDJBDKM);
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		bool flag2 = dataById != null && (dataById.BOEKBKKKMDD || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(dataById.FDKMFJFIDEI));
		return flag & flag2;
	}

	private void FixedUpdate()
	{
		using (new ProfilerMarker("_FixedUpdateAllLobbySystem").Auto())
		{
			foreach (LIBONGKBKDI item in ELJLOAIFBPB)
			{
				item?.OPHOBEECLBC();
			}
		}
	}

	public void LHLHDDLJBCA()
	{
		ModelMgr.LHLHDDLJBCA(commanderEndActRadius);
	}

	private void LCHLCMBHFBA()
	{
		if (!(EOIAGCKPKFK == null))
		{
			uint num = Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE;
			FADCCCMEAGF dataById = LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(num);
			if (dataById != null)
			{
				bool jLDANEKNAAH = !dataById.ENKJJKDMDHD;
				EOIAGCKPKFK.KJKHOEOBEPE(jLDANEKNAAH);
			}
		}
	}

	[KLHOELNDKEP]
	public void AOBKFPNAHJC(bool HKCAKKGDEIJ = true)
	{
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info("RefreshMissionNodeEditor START ...");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"Party Id Value: {_partyid}");
		_inProgressSections.Clear();
		_completedSections.Clear();
		_inProgressNodes.Clear();
		_completedNodes.Clear();
		if (Singleton<ELCLECKEIGP>.Instance.GOIMCNGCGPJ != null)
		{
			_inProgressSections.Add(Singleton<ELCLECKEIGP>.Instance.GOIMCNGCGPJ.HLONONMPEDJ);
			stringBuilder.AppendLine($"Sections InProgress Value: {Singleton<ELCLECKEIGP>.Instance.GOIMCNGCGPJ.HLONONMPEDJ}");
		}
		foreach (uint item in Singleton<ELCLECKEIGP>.Instance.KGNOAIGGEHO)
		{
			_completedSections.Add(item);
			stringBuilder.AppendLine($"Sections Completed Value: {item}");
		}
		foreach (KGMCKCGNLHH item2 in Singleton<ELCLECKEIGP>.Instance.GGDBNCELPPI)
		{
			_inProgressNodes.Add(item2.OMLLHNECHED);
			stringBuilder.AppendLine($"Node InProgress Value: {item2.OMLLHNECHED}");
		}
		foreach (uint item3 in Singleton<ELCLECKEIGP>.Instance.JJHLDJAOBEJ)
		{
			_completedNodes.Add(item3);
			stringBuilder.AppendLine($"Sections Completed Value: {item3}");
		}
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info(stringBuilder.ToString());
		}
		if (HKCAKKGDEIJ)
		{
			LoggerHelper.Info("RefreshMissionNodeEditor END ...");
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			if (item != null)
			{
				item.EFMIHFBCBBP();
				item.DBACAELENFL();
			}
		}
		ELJLOAIFBPB.Clear();
		NFCOCHHCGLF();
	}

	public bool JFLMJAMGJEO()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 40000 || !mCCHHLJGDBF.PDOHBMDKNGL)
		{
			return false;
		}
		if (!(mCCHHLJGDBF is MLICAFOJDLO mLICAFOJDLO))
		{
			return false;
		}
		int num = mLICAFOJDLO.HIAEGBGMBNN();
		bool flag = false;
		if (mCCHHLJGDBF is MLICAFOJDLO mLICAFOJDLO2)
		{
			flag = mLICAFOJDLO2.CPMKBOONDGJ;
		}
		return (num > 1) | flag;
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		foreach (LIBONGKBKDI item in ELJLOAIFBPB)
		{
			item?.KLNNOEMLAFC(KCILNKKMMAA);
		}
	}

	private void OnEnable()
	{
		RoomMgr?.NGBLJKEDPKL(MDILLKKOJDO: true);
	}

	public void DJFHNDHHLEJ()
	{
		LobbySceneManager.ECMGFKMDJDM.BKGMJLNGGBO(testRoomId, IMBDBDFDNLH: false);
	}

	private void FPDGKFAJDAB()
	{
		if (HKPFCJPBJHF == null)
		{
			HKPFCJPBJHF = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(DPIGNFCONPB);
		}
		PlayableDirector component = HKPFCJPBJHF.GetComponent<PlayableDirector>();
		AnimationTrack animationTrack = (HKPFCJPBJHF.GetComponent<PlayableDirector>().playableAsset as TimelineAsset).GetOutputTracks().OfType<AnimationTrack>().FirstOrDefault((AnimationTrack x) => x.name == "Character");
		component.SetGenericBinding(animationTrack, BMKGOAOMBFG.LLJMDMEOLKJ.GetComponent<Animator>());
		if (CDKAEBLCMDP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CDKAEBLCMDP);
		}
		foreach (TimelineClip clip in animationTrack.GetClips())
		{
			AnimationPlayableAsset animationPlayableAsset = (AnimationPlayableAsset)clip.asset;
			CDKAEBLCMDP = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(GunAni);
			animationPlayableAsset.clip = CDKAEBLCMDP;
			clip.duration = CDKAEBLCMDP.length;
		}
		component.RebuildGraph();
		component.Play();
		AHFHBCIEAIG();
	}

	[KLHOELNDKEP]
	public void MINNCJCNBII()
	{
		_partyidReviewing = 0u;
		_sectionIdReviewing = 0u;
		Singleton<ELCLECKEIGP>.Instance.PAMODHHFHPH();
		GBPAJINPIGF(HKCAKKGDEIJ: false);
	}

	private ValueDropdownList<string> PDFEDLFEDPO()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GunTestId);
		string text = FFHMEDHDOCG.BPEHGDCOJGL(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO).HACANAMJBIG);
		string[] directories = Directory.GetDirectories("Assets/ArtsResource/Player/" + text, "*lobby*", SearchOption.AllDirectories);
		for (int i = 0; i < directories.Length; i++)
		{
			string text2 = directories[i].Replace('\\', '/');
			valueDropdownList.Add(text2.Split('/').Last(), text2);
		}
		return valueDropdownList;
	}

	public static LODPNJFOIBN JKLJIPDJINM(PGHHLLCJJJH MMPKPAEKMHG)
	{
		if (MMPKPAEKMHG == null)
		{
			return LODPNJFOIBN.UILobbyPartyHintDialogParty1;
		}
		if (Enum.TryParse<LODPNJFOIBN>("UILobbyPartyHintDialog" + MMPKPAEKMHG.DJHKCIMONGH, ignoreCase: true, out var result) && Enum.IsDefined(typeof(LODPNJFOIBN), result))
		{
			return result;
		}
		return LODPNJFOIBN.UILobbyPartyHintDialogParty1;
	}
}
