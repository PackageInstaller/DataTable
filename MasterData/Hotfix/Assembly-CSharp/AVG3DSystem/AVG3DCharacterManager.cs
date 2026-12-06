using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AVG3D.Common;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using Lobby.World;
using LogEngine;
using RootMotion.FinalIK;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

public class AVG3DCharacterManager : MonoBehaviour
{
	public class NMHEAHMIGMN
	{
		public string ECKIOIOPFIB = "";

		public List<AnimationParam> MFAGODJLAOG = new List<AnimationParam>();

		public List<DAKFKHMHMGB> FKKIKECAIHI = new List<DAKFKHMHMGB>();

		public uint OMPKIALFHKL;

		public bool IGJFBPFCPCC;

		public bool LNLKCGIIGPE;

		public string JIHMJKMMILL = "";

		public NMHEAHMIGMN(string EEOJANDGDGI, uint GLMHFKJLMDP, List<AnimationParam> CJEDAHBCPJG, DAKFKHMHMGB[] OPLHBDHKIJK, bool LKAHMMGPCIF, bool NONFPDEKGEH = false)
		{
			ECKIOIOPFIB = EEOJANDGDGI;
			OMPKIALFHKL = GLMHFKJLMDP;
			if (CJEDAHBCPJG != null)
			{
				MFAGODJLAOG = CJEDAHBCPJG;
			}
			else
			{
				MFAGODJLAOG = new List<AnimationParam>();
			}
			if (OPLHBDHKIJK != null)
			{
				FKKIKECAIHI = OPLHBDHKIJK.ToList();
			}
			else
			{
				FKKIKECAIHI = new List<DAKFKHMHMGB>();
			}
			IGJFBPFCPCC = LKAHMMGPCIF;
			LNLKCGIIGPE = NONFPDEKGEH;
		}
	}

	public class DJAKHOIDGCE
	{
		public string ECKIOIOPFIB = "";

		public string APFFCLMCJAH = "";

		public DJAKHOIDGCE(string EEOJANDGDGI, string FDPFLMLGKMJ)
		{
			ECKIOIOPFIB = EEOJANDGDGI;
			APFFCLMCJAH = FDPFLMLGKMJ;
		}
	}

	public class EFKAMIONIPN
	{
		public bool HGCFNPPBLAP;

		public bool INFGPHBFFKK = true;

		public Vector3 PKILCFJLIDB = Vector3.zero;

		public Vector3 KPOEMBNNKPI = Vector3.zero;

		public float IEFDKAJHLFM;

		public float NDIFKILJLJO = 1f;

		public GameObject PIIKDLBAMKG;

		public void OAPLLADICPI()
		{
			PIIKDLBAMKG = null;
		}

		public void NBJLEEGALKL(bool BMFPPNKEHFL)
		{
			HGCFNPPBLAP = BMFPPNKEHFL;
		}

		public EFKAMIONIPN(bool BMFPPNKEHFL, Vector3 KBMIOPOODDH, Vector3 GLLBHMIBINE, float JBKEGAJPFAH, GameObject LEKEKFPGCAC = null)
		{
			HGCFNPPBLAP = BMFPPNKEHFL;
			PKILCFJLIDB = KBMIOPOODDH;
			KPOEMBNNKPI = GLLBHMIBINE;
			IEFDKAJHLFM = 0f;
			NDIFKILJLJO = JBKEGAJPFAH;
			PIIKDLBAMKG = LEKEKFPGCAC;
			INFGPHBFFKK = true;
		}

		public void LPHFOGHHBKO()
		{
			IEFDKAJHLFM = 0f;
		}

		public void LABCMHOIBAD(bool INNMCONJKDK)
		{
			INFGPHBFFKK = INNMCONJKDK;
		}
	}

	public class NLDJPJDOOFH
	{
		public string EEOJANDGDGI = "";

		public float PLMGEHDBGHL;

		public float DICDPMKDPDN;

		public float BIHMLNMMIFD;

		public int EGGEFINGMOK;

		public float NLEPJEHDPIN = 1f;

		public NLDJPJDOOFH(string EEOJANDGDGI, float PLMGEHDBGHL, float DICDPMKDPDN, float BIHMLNMMIFD, int EGGEFINGMOK, float NLEPJEHDPIN)
		{
			this.EEOJANDGDGI = EEOJANDGDGI;
			this.PLMGEHDBGHL = PLMGEHDBGHL;
			this.DICDPMKDPDN = DICDPMKDPDN;
			this.BIHMLNMMIFD = BIHMLNMMIFD;
			this.EGGEFINGMOK = EGGEFINGMOK;
			this.NLEPJEHDPIN = NLEPJEHDPIN;
		}
	}

	[CompilerGenerated]
	private sealed class IMFAGOFBGJL
	{
		public LookAtIK _lookAtIK;

		internal void AOBFGNNFBFN(float x)
		{
			_lookAtIK.solver.IKPositionWeight = x;
		}

		public IMFAGOFBGJL()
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

		internal float MJPCNKOILLH()
		{
			return _lookAtIK.solver.IKPositionWeight;
		}
	}

	[CompilerGenerated]
	private sealed class FICDJGNHDCH
	{
		public LookAtIK _lookAtIK;

		internal float BPJCOBDAGED()
		{
			return _lookAtIK.solver.IKPositionWeight;
		}

		internal void EGGALFJEKGI(float x)
		{
			_lookAtIK.solver.IKPositionWeight = x;
		}

		internal void BFJAKMIANPI()
		{
			_lookAtIK.solver.target = null;
			_lookAtIK.enabled = false;
		}

		public FICDJGNHDCH()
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

	public Dictionary<string, List<IAMNDJBEGHA>> RotateBehaviors = new Dictionary<string, List<IAMNDJBEGHA>>();

	private static readonly Regex PHODPKMCJKB = new Regex("(Left|Right)(\\d+)", RegexOptions.Compiled);

	private Dictionary<GameObject, EFKAMIONIPN> LLEFBDAHIGC = new Dictionary<GameObject, EFKAMIONIPN>();

	private List<string> BNABMEHOIEG = new List<string>();

	private KNBFPKMPLLC ADLDDADNHFB;

	private uint NIAFNMFIAHO;

	private HashSet<string> HGNIJEEKBCA = new HashSet<string>();

	private Tweener CMCFBJMIHPJ;

	private Dictionary<string, Action> KKADMOGKICK = new Dictionary<string, Action>();

	private HashSet<CinemachineDollyCart> EAKNIKOGKIP = new HashSet<CinemachineDollyCart>();

	private Dictionary<string, Action> NOCEONBNGDN = new Dictionary<string, Action>();

	private List<GameObject> JMALAPNFJHF = new List<GameObject>();

	[SerializeField]
	protected AVG3DEngine engine;

	private Dictionary<Animator, bool> EKNIDHCFLNC = new Dictionary<Animator, bool>();

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public Dictionary<string, GameObject> LHHHMMOBKLP
	{
		get
		{
			if (engine?.IBLHFEPPAHI?.MetaData == null)
			{
				return new Dictionary<string, GameObject>();
			}
			return engine.IBLHFEPPAHI.MetaData.LHHHMMOBKLP;
		}
	}

	public Dictionary<string, GPDCPOHFKPD> JHDMGCNNFCP
	{
		get
		{
			if (engine?.IBLHFEPPAHI?.MetaData == null)
			{
				return new Dictionary<string, GPDCPOHFKPD>();
			}
			return engine.IBLHFEPPAHI.MetaData.JHDMGCNNFCP;
		}
	}

	private void KOCHECCGFCM()
	{
		if (CMCFBJMIHPJ != null)
		{
			DOTween.Kill(CMCFBJMIHPJ);
			CMCFBJMIHPJ = null;
		}
		ADLDDADNHFB = KNBFPKMPLLC.None;
		LLEFBDAHIGC.Clear();
		BNABMEHOIEG.Clear();
		HGNIJEEKBCA.Clear();
	}

	private void DHEJGCDEICO()
	{
		foreach (List<IAMNDJBEGHA> value in RotateBehaviors.Values)
		{
			foreach (IAMNDJBEGHA item in value)
			{
				item.LKOLLIOIEBI();
			}
		}
	}

	public float GIFOPFHMLNM(string EFGBOBEHCGC)
	{
		float num = 0f;
		Match match = PHODPKMCJKB.Match(EFGBOBEHCGC);
		if (match.Success)
		{
			float num2 = float.Parse(match.Groups.get_Item(2).Value);
			num = ((match.Groups.get_Item(1).Value == "Left") ? (0f - num2) : num2);
		}
		LoggerHelper.Info($"[AVG3D] GetAngleByAnimName return angle[{num}] from anim[{EFGBOBEHCGC}]");
		return num;
	}

	private void IEGIKNMLAJB(GameObject FAFFBPAHJGJ, GameObject CFGDGCENDIO)
	{
		IMFAGOFBGJL iMFAGOFBGJL = new IMFAGOFBGJL();
		if (!(FAFFBPAHJGJ == null) && !(CFGDGCENDIO == null) && !(FAFFBPAHJGJ == CFGDGCENDIO))
		{
			iMFAGOFBGJL._lookAtIK = FAFFBPAHJGJ.GetComponent<LookAtIK>();
			if (!(iMFAGOFBGJL._lookAtIK == null))
			{
				HEGFGEDBGPP(FAFFBPAHJGJ, CFGDGCENDIO);
			}
		}
	}

	private void ENMPJBKFHNA()
	{
		foreach (Action item in KKADMOGKICK.Values.ToList())
		{
			item();
		}
	}

	private void FixedUpdate()
	{
		JBLGFEDOAGK();
	}

	public void CCKOKMKAOBD()
	{
		foreach (string key in RotateBehaviors.Keys)
		{
			NNDILPIJKBE(key);
		}
		RotateBehaviors.Clear();
	}

	private GameObject DHGIBNMENKI(string FDPFLMLGKMJ, out bool CBCFEDKKBNL)
	{
		CBCFEDKKBNL = false;
		if (string.Equals(FDPFLMLGKMJ, "Commander", StringComparison.OrdinalIgnoreCase))
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
			{
				return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.gameObject;
			}
			return AFCNKFAELJK.GGADMIEBMAC.CurrentVirtualCameraGO;
		}
		if (string.Equals(FDPFLMLGKMJ, "CommanderModel", StringComparison.OrdinalIgnoreCase))
		{
			return AFCNKFAELJK.IBLHFEPPAHI.MetaData.BKBDAJIKDND;
		}
		GameObject gameObject = JIPOHBMMHEL(FDPFLMLGKMJ);
		if (gameObject != null)
		{
			return gameObject;
		}
		GameObject gameObject2 = LLIBLJNJBLB(FDPFLMLGKMJ);
		if (gameObject2 != null)
		{
			CBCFEDKKBNL = true;
			return gameObject2;
		}
		return null;
	}

	public void JAKEBIAHLDN(string EEOJANDGDGI, Action CALAGKJPPDG)
	{
		KKADMOGKICK.Add(EEOJANDGDGI, CALAGKJPPDG);
	}

	public void MPOIKDBDDDD(NLDJPJDOOFH BLBAOLKJKLI)
	{
		string eEOJANDGDGI = BLBAOLKJKLI.EEOJANDGDGI;
		GameObject gameObject = JIPOHBMMHEL(eEOJANDGDGI);
		if (gameObject == null)
		{
			LoggerHelper.Info("AVG3D AVG3DCharacterManager targetGun == null. " + eEOJANDGDGI);
			return;
		}
		gameObject.transform.localPosition = new Vector3(BLBAOLKJKLI.PLMGEHDBGHL, BLBAOLKJKLI.DICDPMKDPDN, BLBAOLKJKLI.BIHMLNMMIFD);
		gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, BLBAOLKJKLI.EGGEFINGMOK, 0f));
		gameObject.transform.localScale = new Vector3(BLBAOLKJKLI.NLEPJEHDPIN, BLBAOLKJKLI.NLEPJEHDPIN, BLBAOLKJKLI.NLEPJEHDPIN);
	}

	private void ALBMHDEDAGK()
	{
		JMALAPNFJHF.Clear();
	}

	public void CENLNELBNFN(uint JCJGNCDKBAD)
	{
		NIAFNMFIAHO = JCJGNCDKBAD;
	}

	public void PANGNBKHLDF(string EEOJANDGDGI, Action GNGLHKOHFFM)
	{
		NOCEONBNGDN.set_Item(EEOJANDGDGI, GNGLHKOHFFM);
	}

	public void EFHBIAMHLOO()
	{
		if (NOCEONBNGDN.Count == 0)
		{
			return;
		}
		List<Action> list = new List<Action>(NOCEONBNGDN.Values);
		NOCEONBNGDN.Clear();
		foreach (Action item in list)
		{
			item?.Invoke();
		}
	}

	protected virtual void Awake()
	{
		if (!(AFCNKFAELJK == null))
		{
			if (AFCNKFAELJK.EEIOAOJHJIA != null)
			{
				AFCNKFAELJK.EEIOAOJHJIA.KOPFMFNGIPO.AddListener(KOPFMFNGIPO);
			}
			if (AFCNKFAELJK.GGADMIEBMAC != null)
			{
				AFCNKFAELJK.GGADMIEBMAC.JJJIBAJONAA.AddListener(JJJIBAJONAA);
			}
		}
	}

	public void LBCCJPICGHC(NMHEAHMIGMN BLBAOLKJKLI, bool BNOPMGHLOHL = true, bool IINHHHNKGOE = false)
	{
		if (engine.IBLHFEPPAHI.MetaData != null)
		{
			BLBAOLKJKLI.JIHMJKMMILL = engine.BAECKMHJHKB?.HPLPHLEFEFM?.JIHMJKMMILL ?? "";
			engine.IBLHFEPPAHI.MetaData.BLNHJDFAADF(BLBAOLKJKLI, BNOPMGHLOHL, IINHHHNKGOE);
		}
	}

	public void OPOFDLNIJED()
	{
		foreach (KeyValuePair<Animator, bool> item in EKNIDHCFLNC)
		{
			if (item.Key != null)
			{
				item.Key.applyRootMotion = item.Value;
			}
		}
		EKNIDHCFLNC.Clear();
	}

	private void GIKNDGHOFPK(GameObject FAFFBPAHJGJ)
	{
		FICDJGNHDCH CS_0024_003C_003E8__locals6 = new FICDJGNHDCH();
		if (FAFFBPAHJGJ == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals6._lookAtIK = FAFFBPAHJGJ.GetComponent<LookAtIK>();
		if (!(CS_0024_003C_003E8__locals6._lookAtIK == null))
		{
			if (CMCFBJMIHPJ != null)
			{
				DOTween.Kill(CMCFBJMIHPJ);
				CMCFBJMIHPJ = null;
			}
			HGNIJEEKBCA.Add(FAFFBPAHJGJ.name);
			CMCFBJMIHPJ = TweenExtensions.Play(DOTween.To(() => CS_0024_003C_003E8__locals6._lookAtIK.solver.IKPositionWeight, (float x) =>
			{
				CS_0024_003C_003E8__locals6._lookAtIK.solver.IKPositionWeight = x;
			}, 0f, 0.3f).SetEase(Ease.InOutQuad).SetAutoKill()).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals6._lookAtIK.solver.target = null;
				CS_0024_003C_003E8__locals6._lookAtIK.enabled = false;
			});
		}
	}

	public void NNDILPIJKBE(string OAICAFBHBBE)
	{
		if (!RotateBehaviors.TryGetValue(OAICAFBHBBE, out var value))
		{
			return;
		}
		foreach (IAMNDJBEGHA item in value)
		{
			item.NIJCKENBIHJ();
		}
		value.Clear();
	}

	public GPDCPOHFKPD ENCCNKJMGJM(string DCILFHENEEI)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(DCILFHENEEI))
		{
			return null;
		}
		if (this == null || AFCNKFAELJK == null)
		{
			return null;
		}
		if (JHDMGCNNFCP.ContainsKey(DCILFHENEEI) && JHDMGCNNFCP.get_Item(DCILFHENEEI) != null)
		{
			return JHDMGCNNFCP.get_Item(DCILFHENEEI);
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCharacterManager GetTargetLobbyModelGameObject engine.DataManager.MetaData == null.");
			return null;
		}
		GPDCPOHFKPD gPDCPOHFKPD = AFCNKFAELJK.IBLHFEPPAHI.MetaData.ENCCNKJMGJM(DCILFHENEEI);
		JHDMGCNNFCP.set_Item(DCILFHENEEI, gPDCPOHFKPD);
		return gPDCPOHFKPD;
	}

	public void CBDEFOAKJEP(string EEOJANDGDGI)
	{
		NOCEONBNGDN.Remove(EEOJANDGDGI);
	}

	public CinemachineSmoothPath FPAIKGBHDKI(string JANFKIIFBHG)
	{
		if (AFCNKFAELJK.IBLHFEPPAHI.KJDJDABADOF == null)
		{
			LoggerHelper.Error("[AVG3D] Cannot obtain track path cuz TrackRoot is NULL.");
			return null;
		}
		return AFCNKFAELJK.IBLHFEPPAHI.KJDJDABADOF.transform.Find(JANFKIIFBHG)?.GetComponent<CinemachineSmoothPath>();
	}

	public void KOPFMFNGIPO(AVG3DSoundManager JKGJEPINPPH, GameObject NHEJLOIOLBN)
	{
		if (ADLDDADNHFB == KNBFPKMPLLC.None || ADLDDADNHFB != KNBFPKMPLLC.LookAtSpeaker)
		{
			return;
		}
		foreach (GameObject item in PMBENKICBLA())
		{
			HEGFGEDBGPP(item, NHEJLOIOLBN);
		}
	}

	private void JBLGFEDOAGK()
	{
		foreach (KeyValuePair<GameObject, EFKAMIONIPN> item in LLEFBDAHIGC)
		{
			GameObject key = item.Key;
			EFKAMIONIPN value = item.Value;
			LookAtIK component = key.GetComponent<LookAtIK>();
			if (component == null)
			{
				continue;
			}
			if (value.HGCFNPPBLAP)
			{
				value.IEFDKAJHLFM += Time.deltaTime;
				float num = Mathf.SmoothStep(0f, 1f, value.IEFDKAJHLFM / value.NDIFKILJLJO);
				if (component.solver.APNIIKPPKDN() != 1f)
				{
					if (AFCNKFAELJK.IBLHFEPPAHI.KDJBCGOBDIB())
					{
						num = 1f;
					}
					component.solver.AFDNJLJFNAG(num);
				}
				Vector3 vector = value.PKILCFJLIDB;
				Vector3 vector2 = value.KPOEMBNNKPI;
				if (vector == Vector3.zero)
				{
					vector = vector2;
				}
				if (vector2 == Vector3.zero)
				{
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE != null)
					{
						vector2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.gameObject.transform.position;
					}
					else if (AFCNKFAELJK.GGADMIEBMAC.CurrentVirtualCameraGO != null)
					{
						vector2 = AFCNKFAELJK.GGADMIEBMAC.CurrentVirtualCameraGO.transform.position;
					}
					if (AFCNKFAELJK.IBLHFEPPAHI.KDJBCGOBDIB())
					{
						num = 1f;
					}
				}
				if (component.solver.JEIECADFLNO() != vector2)
				{
					if (vector == Vector3.zero)
					{
						component.solver.KJFMAGFJALF(vector2);
					}
					else
					{
						component.solver.KJFMAGFJALF(Vector3.Lerp(vector, vector2, num));
					}
				}
			}
			else
			{
				value.IEFDKAJHLFM += Time.deltaTime;
				if (component.solver.APNIIKPPKDN() != 0f)
				{
					float hKBKMKOIBMD = Mathf.SmoothStep(1f, 0f, value.IEFDKAJHLFM / value.NDIFKILJLJO);
					component.solver.AFDNJLJFNAG(hKBKMKOIBMD);
				}
			}
		}
	}

	private float DAANKGCMKNM()
	{
		if (NIAFNMFIAHO != 0)
		{
			return NIAFNMFIAHO;
		}
		return 1f;
	}

	public void NIJCKENBIHJ()
	{
		OPOFDLNIJED();
		KOCHECCGFCM();
		ALBMHDEDAGK();
		PDPJGAPBJCA();
		CCKOKMKAOBD();
	}

	public void HEGFGEDBGPP(DJAKHOIDGCE BLBAOLKJKLI)
	{
		string eCKIOIOPFIB = BLBAOLKJKLI.ECKIOIOPFIB;
		string text = BLBAOLKJKLI.APFFCLMCJAH;
		if (text == "")
		{
			if (ADLDDADNHFB == KNBFPKMPLLC.LookAtCamera)
			{
				text = "Commander";
			}
			else if (ADLDDADNHFB == KNBFPKMPLLC.LookAtCommander)
			{
				text = "CommanderModel";
			}
		}
		GameObject gameObject = JIPOHBMMHEL(eCKIOIOPFIB);
		GameObject cFGDGCENDIO = DHGIBNMENKI(text, out var _);
		if (gameObject != null)
		{
			if (text == "Commander" || text == "CommanderModel")
			{
				if (BNABMEHOIEG.Contains(gameObject.name))
				{
					BNABMEHOIEG.Remove(gameObject.name);
				}
			}
			else if (!BNABMEHOIEG.Contains(gameObject.name))
			{
				BNABMEHOIEG.Add(gameObject.name);
			}
		}
		HEGFGEDBGPP(gameObject, cFGDGCENDIO);
	}

	public List<GameObject> PMBENKICBLA()
	{
		if (JMALAPNFJHF.Count != 0)
		{
			return JMALAPNFJHF;
		}
		foreach (Transform item in AFCNKFAELJK.IBLHFEPPAHI.DBGAODACANG.transform)
		{
			foreach (Transform item2 in item.transform)
			{
				if (item2 != null && item2.gameObject != null)
				{
					JMALAPNFJHF.Add(JIPOHBMMHEL(item2.gameObject.name));
				}
			}
		}
		return JMALAPNFJHF;
	}

	private void HEGFGEDBGPP(GameObject FAFFBPAHJGJ, GameObject CFGDGCENDIO, bool CBCFEDKKBNL = false)
	{
		if (FAFFBPAHJGJ == null || CFGDGCENDIO == null)
		{
			return;
		}
		LookAtIK component = FAFFBPAHJGJ.GetComponent<LookAtIK>();
		if (component == null)
		{
			return;
		}
		if (!LLEFBDAHIGC.ContainsKey(FAFFBPAHJGJ))
		{
			LLEFBDAHIGC.set_Item(FAFFBPAHJGJ, new EFKAMIONIPN(BMFPPNKEHFL: false, component.solver.IKPosition, component.solver.IKPosition, DAANKGCMKNM()));
		}
		if (FAFFBPAHJGJ == CFGDGCENDIO)
		{
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).NBJLEEGALKL(BMFPPNKEHFL: false);
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).LPHFOGHHBKO();
			return;
		}
		if (CFGDGCENDIO == null)
		{
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).NBJLEEGALKL(BMFPPNKEHFL: false);
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).LPHFOGHHBKO();
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).OAPLLADICPI();
			return;
		}
		Vector3 kPOEMBNNKPI = Vector3.zero;
		if (CFGDGCENDIO.GetComponent<ModelBonesGroup>() != null)
		{
			kPOEMBNNKPI = CFGDGCENDIO.GetComponent<ModelBonesGroup>().Head.transform.position;
		}
		if (CBCFEDKKBNL)
		{
			kPOEMBNNKPI = CFGDGCENDIO.transform.position;
		}
		if (HGNIJEEKBCA.Contains(FAFFBPAHJGJ.name))
		{
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).HGCFNPPBLAP = true;
		}
		if (!LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).HGCFNPPBLAP)
		{
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).PKILCFJLIDB = Vector3.zero;
		}
		else
		{
			LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).PKILCFJLIDB = component.solver.IKPosition;
		}
		HGNIJEEKBCA.Add(FAFFBPAHJGJ.name);
		LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).KPOEMBNNKPI = kPOEMBNNKPI;
		LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).PIIKDLBAMKG = CFGDGCENDIO;
		LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).NBJLEEGALKL(BMFPPNKEHFL: true);
		LLEFBDAHIGC.get_Item(FAFFBPAHJGJ).LPHFOGHHBKO();
		component.enabled = true;
	}

	public GameObject HILGKGABAMI(string EEOJANDGDGI)
	{
		if (engine.IBLHFEPPAHI.MetaData == null)
		{
			return null;
		}
		return engine.IBLHFEPPAHI.MetaData.LEEIOFMCJHH(new NMHEAHMIGMN(EEOJANDGDGI, 0u, null, null, LKAHMMGPCIF: false));
	}

	public void CNEBJGOLNIA(KNBFPKMPLLC PFKJHAGIIGK)
	{
		ADLDDADNHFB = PFKJHAGIIGK;
		if (ADLDDADNHFB == KNBFPKMPLLC.None)
		{
			foreach (GameObject item in PMBENKICBLA())
			{
				GIKNDGHOFPK(item);
			}
			return;
		}
		if (ADLDDADNHFB == KNBFPKMPLLC.LookAtCamera)
		{
			foreach (GameObject item2 in PMBENKICBLA())
			{
				HEGFGEDBGPP(item2, DHGIBNMENKI("Commander", out var _));
			}
			return;
		}
		if (ADLDDADNHFB != KNBFPKMPLLC.LookAtCommander)
		{
			return;
		}
		foreach (GameObject item3 in PMBENKICBLA())
		{
			IEGIKNMLAJB(item3, DHGIBNMENKI("CommanderModel", out var _));
		}
	}

	public void DOGMOJFMGCI(string OAICAFBHBBE, AnimationParam BLBAOLKJKLI, float FIHENINHGGJ, float LDFDKFBCNIF, float MKLGCENPBKL)
	{
		if (!RotateBehaviors.TryGetValue(OAICAFBHBBE, out var value))
		{
			value = new List<IAMNDJBEGHA>();
			RotateBehaviors.Add(OAICAFBHBBE, value);
		}
		GameObject gameObject = engine.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(OAICAFBHBBE);
		if (gameObject == null)
		{
			LoggerHelper.Error("[AVG3D] 没有找到模型: [" + OAICAFBHBBE + "]");
			return;
		}
		GameObject gameObject2 = gameObject.transform.parent.gameObject;
		if (gameObject2.transform.parent.gameObject != engine.IBLHFEPPAHI.DBGAODACANG)
		{
			LoggerHelper.Error("[AVG3D] 模型挂载路径 chrRoot 不正确: [" + gameObject2.DKGODJFHGNL() + "]");
			return;
		}
		IAMNDJBEGHA iAMNDJBEGHA = new IAMNDJBEGHA(gameObject2);
		iAMNDJBEGHA.CJINIBIHACP(LDFDKFBCNIF, FIHENINHGGJ, MKLGCENPBKL);
		value.Add(iAMNDJBEGHA);
		value.Sort((IAMNDJBEGHA a, IAMNDJBEGHA b) => a.MHNLELMDLHI.CompareTo(b.MHNLELMDLHI));
		iAMNDJBEGHA.JPGCFBKOFCH();
	}

	public PlayableDirector CMCLHAEMEFI(string EEOJANDGDGI)
	{
		if (engine.IBLHFEPPAHI.MetaData == null)
		{
			return null;
		}
		return engine.IBLHFEPPAHI.MetaData.LEEIOFMCJHH(EEOJANDGDGI);
	}

	public void JJJIBAJONAA(AVG3DVirtualCameraManager FJODPHHCIHH, GameObject POJBGJMIIPJ)
	{
		if (ADLDDADNHFB == KNBFPKMPLLC.None || ADLDDADNHFB != KNBFPKMPLLC.LookAtCamera)
		{
			return;
		}
		foreach (GameObject item in PMBENKICBLA())
		{
			if (!BNABMEHOIEG.Contains(item.name) && (!LLEFBDAHIGC.ContainsKey(item) || !(LLEFBDAHIGC.get_Item(item).PIIKDLBAMKG == POJBGJMIIPJ)))
			{
				HEGFGEDBGPP(item, DHGIBNMENKI("Commander", out var _));
			}
		}
	}

	public void IGADDKADIDP(string FDPFLMLGKMJ, bool HAMJCPFIONN)
	{
		GameObject gameObject = JIPOHBMMHEL(FDPFLMLGKMJ);
		if (gameObject == null)
		{
			LoggerHelper.Info("AVG3D SetCharacterVisible targetGun == null. " + FDPFLMLGKMJ);
		}
		else
		{
			gameObject.KJKHOEOBEPE(HAMJCPFIONN);
		}
	}

	public GameObject JIPOHBMMHEL(string DCILFHENEEI)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(DCILFHENEEI))
		{
			return null;
		}
		if (this == null || AFCNKFAELJK == null)
		{
			return null;
		}
		DCILFHENEEI = DCILFHENEEI.Replace("(Clone)", "");
		if (LHHHMMOBKLP.ContainsKey(DCILFHENEEI) && LHHHMMOBKLP.get_Item(DCILFHENEEI) != null)
		{
			return LHHHMMOBKLP.get_Item(DCILFHENEEI);
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCharacterManager GetTargetGun engine.DataManager.MetaData == null.");
			return null;
		}
		GameObject gameObject = AFCNKFAELJK.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(DCILFHENEEI);
		if (gameObject != null)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			LHHHMMOBKLP.set_Item(DCILFHENEEI, gameObject);
		}
		return gameObject;
	}

	public CinemachineDollyCart FIACFGCJONI(GameObject DHDMIDDLJAO)
	{
		if (DHDMIDDLJAO == null)
		{
			LoggerHelper.Error("[AVG3D] 角色模型为空，获取 Dolly Cart 失败");
			return null;
		}
		CinemachineDollyCart cinemachineDollyCart = DHDMIDDLJAO.transform.GGIKAPJFCNL<CinemachineDollyCart>();
		EAKNIKOGKIP.Add(cinemachineDollyCart);
		return cinemachineDollyCart;
	}

	public GameObject LLIBLJNJBLB(string EKMKJIALGOJ)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(EKMKJIALGOJ))
		{
			return null;
		}
		BIMHIAPDNGO metaData = AFCNKFAELJK.IBLHFEPPAHI.MetaData;
		if (metaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCharacterManager GetTargetLookAtTarget engine.DataManager.MetaData == null.");
			return null;
		}
		if (metaData.KLOJHPLGENB == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCharacterManager GetTargetLookAtTarget Engine.DataManager.MetaData.Name2LookAtTargetDict == null.");
			return null;
		}
		if (metaData.KLOJHPLGENB.ContainsKey(EKMKJIALGOJ) && metaData.KLOJHPLGENB.get_Item(EKMKJIALGOJ) != null)
		{
			return metaData.KLOJHPLGENB.get_Item(EKMKJIALGOJ);
		}
		return null;
	}

	public void IGJCBKBBKBI()
	{
		EKNIDHCFLNC.Clear();
		foreach (GameObject item in PMBENKICBLA())
		{
			if (!(item == null))
			{
				Animator component = item.GetComponent<Animator>();
				if (component != null)
				{
					EKNIDHCFLNC.set_Item(component, component.applyRootMotion);
					component.applyRootMotion = true;
				}
			}
		}
	}

	public void OECNENIDECO(string EEOJANDGDGI)
	{
		KKADMOGKICK.Remove(EEOJANDGDGI);
	}

	private void Update()
	{
		ENMPJBKFHNA();
		DHEJGCDEICO();
	}

	public void PDPJGAPBJCA()
	{
		foreach (CinemachineDollyCart item in EAKNIKOGKIP)
		{
			if (!(item == null))
			{
				item.enabled = false;
				UnityEngine.Object.Destroy(item);
			}
		}
		KKADMOGKICK.Clear();
		NOCEONBNGDN.Clear();
	}
}
