using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DefaultNamespace;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class HFGECEDBIFI : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class MLKIDMOIGOH
	{
		public HFGECEDBIFI _003C_003E4__this;

		public int revision;

		public bool cameraApplied;

		public bool entrancePending;

		public int entranceIndex;

		public uint entranceGunId;

		public MLKIDMOIGOH()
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
	private sealed class DJCCPGJAOAA
	{
		public int index;

		public DNKJAAMJPIM appearanceData;

		public MLKIDMOIGOH CS_0024_003C_003E8__locals1;

		public DJCCPGJAOAA()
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

		internal void BNNFNADNFEI(GameObject go)
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.OMIFEEPKDAK(CS_0024_003C_003E8__locals1.revision, index, appearanceData) && !(go == null))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.FDPCDDIFMGF(go, index);
				CS_0024_003C_003E8__locals1._003C_003E4__this.CMGBOCKLANJ(index, CS_0024_003C_003E8__locals1._003C_003E4__this.DKMMEDKGDIG < 0 || CS_0024_003C_003E8__locals1._003C_003E4__this.DKMMEDKGDIG == index);
			}
		}

		internal void KBOHHNPNGLP(IKHCOCMKLJO model)
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.OMIFEEPKDAK(CS_0024_003C_003E8__locals1.revision, index, appearanceData) && model != null && !(model.LLJMDMEOLKJ == null))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.MFMJFNIFCPE(model, index, CS_0024_003C_003E8__locals1.cameraApplied);
				CS_0024_003C_003E8__locals1._003C_003E4__this.PECKJNGBDAG(model, index);
				if (CS_0024_003C_003E8__locals1.entrancePending && CS_0024_003C_003E8__locals1._003C_003E4__this.HPPGPABCIPA[index] && index == CS_0024_003C_003E8__locals1.entranceIndex && appearanceData.OMPKIALFHKL == CS_0024_003C_003E8__locals1.entranceGunId && CS_0024_003C_003E8__locals1._003C_003E4__this.MHPLFAGDHJF == CS_0024_003C_003E8__locals1.entranceIndex && CS_0024_003C_003E8__locals1._003C_003E4__this.EENDEIOJACJ == CS_0024_003C_003E8__locals1.entranceGunId)
				{
					CS_0024_003C_003E8__locals1.entrancePending = false;
					CS_0024_003C_003E8__locals1._003C_003E4__this.COLPPPIBKFM();
					model.CIAEDPEJOJI("Entrance");
				}
				if (CS_0024_003C_003E8__locals1.cameraApplied && CS_0024_003C_003E8__locals1._003C_003E4__this.JGNKCCLDEPN != HKNPDLOGGMM.Overview && index == CS_0024_003C_003E8__locals1._003C_003E4__this.PABFBMGALCN)
				{
					bool mMBMHNJLFFH = CS_0024_003C_003E8__locals1._003C_003E4__this.JGNKCCLDEPN == HKNPDLOGGMM.OffsetCloseUp;
					CS_0024_003C_003E8__locals1._003C_003E4__this.OKCIGDAPKMO?.CPHKJGGJCAK(appearanceData.OMPKIALFHKL, index, mMBMHNJLFFH);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class KLHJDBAHGDB
	{
		public Action<IKHCOCMKLJO> modelLoaded;

		public KLHJDBAHGDB()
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

		internal void OPIOCDDBAEJ(PAKFDMOIIFN model)
		{
			modelLoaded?.Invoke(model as IKHCOCMKLJO);
		}
	}

	public const int CAAMIKAAEPI = 3;

	private const string IDHPGKLIOHF = "Entrance";

	private const string PEJJMGEJIAE = "__FormationCharacterClickProxy";

	private const float MFPIAEMMDDK = 0.12f;

	private const float EKIGANFCADB = 0.18f;

	private const float DMOKCAJPDMP = 0.94f;

	private const float IMPLFKHLIIP = 0.25f;

	private const int NJHDNNDPILF = 0;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	public Light PKNAHFFHCKO;

	private GameObject IAMFIMKNFHI;

	private Transform HBIKOJEGCAE;

	private GameObject KHMMNDBLOPH;

	private Animator OFBEGKFEBAA;

	private Vector3 IIMHLNKKHFA;

	private Quaternion EBLOJLDOODG = Quaternion.identity;

	private Vector3 EPNLJIJCNPF;

	private Quaternion PLAGFMNIJCO = Quaternion.identity;

	private bool HDMOBBMNCIA;

	private bool CLCKPGNGDIL;

	private bool IDFEHEALNII;

	private bool KOEJBPLGMFG;

	private bool JGPAIEIFDGK;

	private bool FCDOMKAMOHN;

	private bool IKBDOCEDNCM;

	private bool OICKOOEBIKL;

	private int FHKOHPHBIHO;

	private int AFKCBALGENH;

	private int NLJBJBODPCL = -1;

	private int MLFMLIJLBBF = -1;

	private HKNPDLOGGMM MMMNPKBJJCH;

	private Vector3 BKPJFIMIIMN;

	private Quaternion KELIBCNDMLK = Quaternion.identity;

	private Vector3 MABKMMFKKDG;

	private Quaternion FIFNBDFGKGE = Quaternion.identity;

	private float DFNBIAFGILM;

	[CompilerGenerated]
	private Volume IINGMJBLHHL__BackingField;

	private SceneGaussianBlur JDCGLENBKDM;

	private Vector3 DHHOJJLJIHK;

	private Vector3 GNCIEGGBKNL;

	[CompilerGenerated]
	private SerializedLightProbes JCBBLDAGNGL__BackingField;

	[CompilerGenerated]
	private ESDarkZoneTeamCameraCtrl GGPLFEAKIHC__BackingField;

	private MCKKOICHNAD FABDDFLCAPB;

	private Action<int> POAGBOJNCBO;

	private readonly Dictionary<GameObject, int> COOMMOMIMHO = new Dictionary<GameObject, int>();

	private PhysicsRaycaster OADNGEBENDM;

	private bool ELINENBKKND;

	private bool OLNELCGIBEL;

	private LayerMask NDBPNKMKGGE;

	private GameObject BOLJNANAMIJ;

	private readonly bool[] HPPGPABCIPA = new bool[3];

	private readonly DNKJAAMJPIM[] HJENJBJJPGK = new DNKJAAMJPIM[3];

	private readonly bool[] DPDMNLHEDKD = new bool[3];

	private readonly Vector3[] FFJBPLEPFPO = new Vector3[3];

	private readonly Vector3[] KKHCDNNOPKA = new Vector3[3];

	private int BENNCGJHFOD;

	private int MHPLFAGDHJF = -1;

	private uint EENDEIOJACJ;

	private int LDONPMOBFNG;

	private int IAMNOFBNJEI;

	private int PABFBMGALCN;

	private int DKMMEDKGDIG = -1;

	private HKNPDLOGGMM JGNKCCLDEPN;

	private Animator JIAELPEGCGG;

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public Volume EHMDIDANIGG
	{
		[CompilerGenerated]
		get
		{
			return IINGMJBLHHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IINGMJBLHHL__BackingField = value;
		}
	}

	public SerializedLightProbes MEELODAOFLK
	{
		[CompilerGenerated]
		get
		{
			return JCBBLDAGNGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBBLDAGNGL__BackingField = value;
		}
	}

	private ESDarkZoneTeamCameraCtrl OKCIGDAPKMO
	{
		[CompilerGenerated]
		get
		{
			return GGPLFEAKIHC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GGPLFEAKIHC__BackingField = value;
		}
	}

	private MCKKOICHNAD DCCHDIJCDLI => FABDDFLCAPB;

	public GameObject CMPJKPJFDBN => BOLJNANAMIJ;

	private void DMLIMDDBCOK()
	{
		OPLLFMHHDCO();
		KOEJBPLGMFG = false;
		JGPAIEIFDGK = false;
		IKBDOCEDNCM = false;
		OICKOOEBIKL = false;
		AFKCBALGENH = 0;
		NLJBJBODPCL = -1;
		MLFMLIJLBBF = -1;
		MMMNPKBJJCH = HKNPDLOGGMM.Overview;
		BKPJFIMIIMN = Vector3.zero;
		KELIBCNDMLK = Quaternion.identity;
		MABKMMFKKDG = Vector3.zero;
		FIFNBDFGKGE = Quaternion.identity;
		DFNBIAFGILM = 0f;
	}

	private int CHHJOHMJOOL()
	{
		for (int i = 0; i < 3; i++)
		{
			if (HJENJBJJPGK[i] == null)
			{
				return i;
			}
		}
		return 0;
	}

	public void IIBCIEHBJHG()
	{
		DCCHDIJCDLI.NFAHIIFNOLK(ECACABAAFDJ: true);
	}

	private void LNNLACAAPLM(IList<EOICOPLMKAL> PENBKGDBKDB, int JLAFCEBKOPH)
	{
		if (!DJIHAACDEHI(JLAFCEBKOPH))
		{
			if (EENDEIOJACJ != 0 && PENBKGDBKDB != null)
			{
				for (int i = 0; i < PENBKGDBKDB.Count && i < 3; i++)
				{
					EOICOPLMKAL eOICOPLMKAL = PENBKGDBKDB.get_Item(i);
					if (eOICOPLMKAL != null && eOICOPLMKAL.ABJMLBBDLJF == (int)EENDEIOJACJ)
					{
						MHPLFAGDHJF = i;
						return;
					}
				}
			}
			COLPPPIBKFM();
			return;
		}
		uint num = (uint)(((PENBKGDBKDB != null && JLAFCEBKOPH < PENBKGDBKDB.Count) ? PENBKGDBKDB.get_Item(JLAFCEBKOPH) : null)?.ABJMLBBDLJF ?? 0);
		if (num == 0)
		{
			COLPPPIBKFM();
			return;
		}
		bool flag = false;
		for (int j = 0; j < HJENJBJJPGK.Length; j++)
		{
			DNKJAAMJPIM obj = HJENJBJJPGK[j];
			if (obj != null && obj.OMPKIALFHKL == num)
			{
				flag = true;
				break;
			}
		}
		if (!flag || EENDEIOJACJ == num)
		{
			MHPLFAGDHJF = JLAFCEBKOPH;
			EENDEIOJACJ = num;
		}
		else
		{
			COLPPPIBKFM();
		}
	}

	public bool FPCNPCENOCF(int JFDBEBMJNEE, EOICOPLMKAL KHPNDKKKENF)
	{
		if (!DJIHAACDEHI(JFDBEBMJNEE) || !ECPMKKOIPBB())
		{
			return false;
		}
		HJENJBJJPGK[JFDBEBMJNEE] = PLLLOEIFMGO((uint)(KHPNDKKKENF?.ABJMLBBDLJF ?? 0));
		LDONPMOBFNG = (JFDBEBMJNEE + 1) % 3;
		ICELKEDDPBJ();
		return true;
	}

	private void MNDIODGJAHM(Vector3 AIKBEILBMJH, Quaternion AELNFPKJPCK)
	{
		if (!KOEJBPLGMFG || HBIKOJEGCAE == null)
		{
			return;
		}
		BKPJFIMIIMN = HBIKOJEGCAE.position;
		KELIBCNDMLK = HBIKOJEGCAE.rotation;
		MABKMMFKKDG = AIKBEILBMJH;
		FIFNBDFGKGE = AELNFPKJPCK;
		JGPAIEIFDGK = true;
		if (IKBDOCEDNCM)
		{
			HMCIPIIFMLP();
			return;
		}
		if (OKCIGDAPKMO != null && OKCIGDAPKMO.JEPAALBBHOC(out var DEFOAMHMDLH))
		{
			DFNBIAFGILM = DEFOAMHMDLH;
		}
		else
		{
			CinemachineBrain cinemachineBrain = ((OKCIGDAPKMO == null) ? null : OKCIGDAPKMO.JHBDGLAFCGC);
			CinemachineBlend cinemachineBlend = ((cinemachineBrain == null || !OICKOOEBIKL) ? null : cinemachineBrain.ActiveBlend);
			DFNBIAFGILM = ((cinemachineBlend == null) ? 0f : Mathf.Clamp01(cinemachineBlend.BlendWeight));
		}
		if (DFNBIAFGILM >= 1f)
		{
			HMCIPIIFMLP();
		}
		else
		{
			AMAJNEJNMMM();
		}
	}

	private static void HBDBLGMJJEK(Transform NHLFLPKNAHG, Bounds NHIFFHODDDI, ref Bounds JJNLKOAEMFB, ref bool PFKPIFEAADB)
	{
		Vector3 min = NHIFFHODDDI.min;
		Vector3 max = NHIFFHODDDI.max;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					Vector3 position = new Vector3((i == 0) ? min.x : max.x, (j == 0) ? min.y : max.y, (k == 0) ? min.z : max.z);
					Vector3 vector = NHLFLPKNAHG.InverseTransformPoint(position);
					if (!PFKPIFEAADB)
					{
						JJNLKOAEMFB = new Bounds(vector, Vector3.zero);
						PFKPIFEAADB = true;
					}
					else
					{
						JJNLKOAEMFB.Encapsulate(vector);
					}
				}
			}
		}
	}

	private bool OMIFEEPKDAK(int CGPDPNMJNGG, int JFDBEBMJNEE, DNKJAAMJPIM OCKNBKOCOBI)
	{
		if (CGPDPNMJNGG == BENNCGJHFOD && DJIHAACDEHI(JFDBEBMJNEE))
		{
			return HJENJBJJPGK[JFDBEBMJNEE] == OCKNBKOCOBI;
		}
		return false;
	}

	private void OMDGLMPDDAC()
	{
		if (!(KHMMNDBLOPH == null))
		{
			KHMMNDBLOPH.transform.Find("Directional Light (1)").KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public static DNKJAAMJPIM PLLLOEIFMGO(uint GLMHFKJLMDP)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ >= 3)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xE1*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void DFEBECEAPDN()
	{
		if (ECPMKKOIPBB())
		{
			Array.Clear(HJENJBJJPGK, 0, HJENJBJJPGK.Length);
			Array.Clear(DPDMNLHEDKD, 0, DPDMNLHEDKD.Length);
			LDONPMOBFNG = 0;
			ICELKEDDPBJ();
		}
	}

	public void BJBIEMMKHAA(int JFDBEBMJNEE)
	{
		if (DJIHAACDEHI(JFDBEBMJNEE))
		{
			DPDMNLHEDKD[JFDBEBMJNEE] = false;
			DNKJAAMJPIM dNKJAAMJPIM = HJENJBJJPGK[JFDBEBMJNEE];
			IKHCOCMKLJO iKHCOCMKLJO = ((dNKJAAMJPIM == null) ? null : NPJFPBAGALH(dNKJAAMJPIM.OMPKIALFHKL));
			if (iKHCOCMKLJO != null)
			{
				MFMJFNIFCPE(iKHCOCMKLJO, JFDBEBMJNEE);
			}
		}
	}

	public bool POPMPEIKNMN(IList<EOICOPLMKAL> PENBKGDBKDB, HKNPDLOGGMM MPAEEPBKAFK, int JFDBEBMJNEE, bool MOLCMEBFGKM, bool HPMKKJHLDFO, bool HLOCENLOGOJ, uint CCFOMEHOKNA = 0u)
	{
		if (MPAEEPBKAFK != HKNPDLOGGMM.Overview && !DJIHAACDEHI(JFDBEBMJNEE))
		{
			return false;
		}
		HKNPDLOGGMM jGNKCCLDEPN = JGNKCCLDEPN;
		int pABFBMGALCN = PABFBMGALCN;
		JGNKCCLDEPN = MPAEEPBKAFK;
		PABFBMGALCN = ((MPAEEPBKAFK != HKNPDLOGGMM.Overview) ? JFDBEBMJNEE : 0);
		IAMNOFBNJEI = (PABFBMGALCN + 1) % 3;
		return HFCEEFIEOLM(PENBKGDBKDB, MOLCMEBFGKM, HPMKKJHLDFO, jGNKCCLDEPN, pABFBMGALCN, HLOCENLOGOJ ? JFDBEBMJNEE : (-1), CCFOMEHOKNA);
	}

	protected override void GDFIIIIBNKO()
	{
		IIMHLNKKHFA = Vector3.zero;
		EBLOJLDOODG = Quaternion.identity;
		EPNLJIJCNPF = Vector3.zero;
		PLAGFMNIJCO = Quaternion.identity;
		HDMOBBMNCIA = false;
		CLCKPGNGDIL = false;
		IDFEHEALNII = false;
		FHKOHPHBIHO = 0;
		DMLIMDDBCOK();
		HBIKOJEGCAE = null;
		KHMMNDBLOPH = null;
		OFBEGKFEBAA = null;
		COLPPPIBKFM();
		Array.Clear(HPPGPABCIPA, 0, HPPGPABCIPA.Length);
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		FABDDFLCAPB = new MCKKOICHNAD("DarKovShowSceneTeamModels");
		SceneManager.MoveGameObjectToScene(DCCHDIJCDLI.GGFFAOOEBIO.gameObject, GAIJCGKOOKH);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
				GCMJDPMOHGA = gameObject;
				DHHOJJLJIHK = GCMJDPMOHGA.transform.position;
				MEELODAOFLK = GCMJDPMOHGA.GetComponent<SerializedLightProbes>();
				if (MEELODAOFLK != null)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			case "_LightSetting":
			{
				MHHHJGPHONL = gameObject;
				GNCIEGGBKNL = MHHHJGPHONL.transform.position;
				Transform transform = MHHHJGPHONL.transform.Find("_PostEffect");
				if (transform != null)
				{
					IAMFIMKNFHI = transform.gameObject;
					Volume volume = (EHMDIDANIGG = IAMFIMKNFHI.GetComponent<Volume>());
					if (volume != null)
					{
						foreach (VolumeComponent component2 in volume.profile.components)
						{
							if (component2 is SceneGaussianBlur jDCGLENBKDM)
							{
								JDCGLENBKDM = jDCGLENBKDM;
							}
						}
					}
				}
				HBIKOJEGCAE = MHHHJGPHONL.transform.Find("Light_Group_01");
				KHMMNDBLOPH = MHHHJGPHONL.transform.Find("_Light_ESDarkZone_Weapon")?.gameObject;
				OMDGLMPDDAC();
				OFBEGKFEBAA = ((HBIKOJEGCAE == null) ? null : HBIKOJEGCAE.GetComponent<Animator>());
				KNNJILNLKHB();
				break;
			}
			}
		}
		_ = MHHHJGPHONL != null;
		GDGJDDOJAAO();
	}

	private void NFBDLLJFBJH(CinemachineBrain KPOAKJLILBO)
	{
		if (OKCIGDAPKMO == null || KPOAKJLILBO == null || KPOAKJLILBO != OKCIGDAPKMO.JHBDGLAFCGC)
		{
			return;
		}
		if (!KOEJBPLGMFG || HBIKOJEGCAE == null || !KOJAKBNMBHB(NLJBJBODPCL))
		{
			HJPHIKDDJJP();
			return;
		}
		OICKOOEBIKL = true;
		if (OKCIGDAPKMO.JEPAALBBHOC(out var DEFOAMHMDLH))
		{
			PIJCMJCLIGL(DEFOAMHMDLH);
			return;
		}
		CinemachineBlend activeBlend = KPOAKJLILBO.ActiveBlend;
		if (activeBlend == null || !activeBlend.IsValid || activeBlend.IsComplete)
		{
			IKBDOCEDNCM = true;
			if (JGPAIEIFDGK)
			{
				HMCIPIIFMLP();
			}
			else
			{
				OPLLFMHHDCO();
			}
			return;
		}
		float num = Mathf.Clamp01(activeBlend.BlendWeight);
		if (num >= 1f)
		{
			IKBDOCEDNCM = true;
			if (JGPAIEIFDGK)
			{
				HMCIPIIFMLP();
			}
			else
			{
				OPLLFMHHDCO();
			}
		}
		else if (JGPAIEIFDGK)
		{
			PIJCMJCLIGL(num);
		}
	}

	private static void MMCDJDOBDBP(Transform NHLFLPKNAHG, CapsuleCollider IGCACJKANMP)
	{
		Bounds JJNLKOAEMFB = default;
		bool PFKPIFEAADB = false;
		Collider[] componentsInChildren = NHLFLPKNAHG.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (!(collider == null) && !(collider == IGCACJKANMP) && collider.enabled && !(collider.bounds.size.sqrMagnitude <= Mathf.Epsilon))
			{
				HBDBLGMJJEK(NHLFLPKNAHG, collider.bounds, ref JJNLKOAEMFB, ref PFKPIFEAADB);
			}
		}
		if (!PFKPIFEAADB)
		{
			SkinnedMeshRenderer[] componentsInChildren2 = NHLFLPKNAHG.GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
			{
				if (!(skinnedMeshRenderer == null) && skinnedMeshRenderer.enabled && !(skinnedMeshRenderer.bounds.size.sqrMagnitude <= Mathf.Epsilon))
				{
					HBDBLGMJJEK(NHLFLPKNAHG, skinnedMeshRenderer.bounds, ref JJNLKOAEMFB, ref PFKPIFEAADB);
				}
			}
		}
		if (!PFKPIFEAADB)
		{
			JJNLKOAEMFB = new Bounds(Vector3.up, new Vector3(1.2f, 2.2f, 0.8f));
		}
		float num = Mathf.Max(JJNLKOAEMFB.size.y, 0.01f);
		float min = num * 0.12f;
		float max = num * 0.18f;
		float num2 = Mathf.Clamp(Mathf.Min(JJNLKOAEMFB.extents.x, JJNLKOAEMFB.extents.z), min, max);
		Vector3 center = JJNLKOAEMFB.center;
		float num3 = num2 * 0.25f;
		center.x = Mathf.Clamp(center.x, 0f - num3, num3);
		center.z = Mathf.Clamp(center.z, 0f - num3, num3);
		IGCACJKANMP.direction = 1;
		IGCACJKANMP.center = center;
		IGCACJKANMP.radius = num2;
		IGCACJKANMP.height = Mathf.Max(num * 0.94f, num2 * 2f);
		IGCACJKANMP.isTrigger = true;
		IGCACJKANMP.enabled = true;
	}

	public void CBMCAILKABF()
	{
		OKCIGDAPKMO?.CBMCAILKABF();
	}

	private void HJPHIKDDJJP()
	{
		DMLIMDDBCOK();
	}

	private void LMKMFODHPJB()
	{
		if (!(OADNGEBENDM == null))
		{
			if (ELINENBKKND)
			{
				OADNGEBENDM.enabled = false;
				return;
			}
			OADNGEBENDM.eventMask = NDBPNKMKGGE;
			OADNGEBENDM.enabled = OLNELCGIBEL;
		}
	}

	private void HMCIPIIFMLP()
	{
		if (KOEJBPLGMFG && JGPAIEIFDGK)
		{
			POODLPHLDMK(MABKMMFKKDG, FIFNBDFGKGE);
		}
		DMLIMDDBCOK();
	}

	public void AIFJJKOPINP(CCLIEPEBJPB GCJKPDLBMCJ, UIWeaponModelParameters OIPNMIIEPGM, bool HOOEMEJEBBK = true, bool HJLGCBDDHKM = false, bool DMDLDAAANGE = false, bool BDPDMJCOIMM = false, bool MADMKBNOLPB = false)
	{
		OKCIGDAPKMO?.AIFJJKOPINP(GCJKPDLBMCJ, OIPNMIIEPGM, HOOEMEJEBBK, HJLGCBDDHKM, DMDLDAAANGE, BDPDMJCOIMM, MADMKBNOLPB);
	}

	private static bool LPLPNFKDKIC(int JFDBEBMJNEE, out Vector3 OPADFCOKLIM, out Vector3 LLKOLAIIBDB)
	{
		OPADFCOKLIM = Vector3.zero;
		LLKOLAIIBDB = Vector3.zero;
		GDACGAEBKJM gDACGAEBKJM = LPLGCAKLPIB();
		if (gDACGAEBKJM == null)
		{
			return false;
		}
		RepeatedField<double> repeatedField;
		RepeatedField<double> repeatedField2;
		switch (JFDBEBMJNEE)
		{
		case 0:
			repeatedField = gDACGAEBKJM.CAMIFDMCFPP;
			repeatedField2 = gDACGAEBKJM.KPDECFCGDNL;
			break;
		case 1:
			repeatedField = gDACGAEBKJM.FJFHEGAJBCL;
			repeatedField2 = gDACGAEBKJM.ADKBAPAMGNP;
			break;
		case 2:
			repeatedField = gDACGAEBKJM.PFFEIKBKBPM;
			repeatedField2 = gDACGAEBKJM.HJNDFNPDIKP;
			break;
		default:
			return false;
		}
		if (repeatedField == null || repeatedField2 == null || repeatedField.Count < 3 || repeatedField2.Count < 3)
		{
			return false;
		}
		OPADFCOKLIM = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
		LLKOLAIIBDB = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
		return true;
	}

	private void GGJEJBHDOFH()
	{
		HBIKOJEGCAE.KJKHOEOBEPE(JLDANEKNAAH: true);
		KHMMNDBLOPH.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCFJEKBKHDJ(DAADCIPNGAP: false);
	}

	private void MBCCMFNIEOE(IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		if (JGNKCCLDEPN == HKNPDLOGGMM.Overview || JFDBEBMJNEE != PABFBMGALCN)
		{
			return;
		}
		if (!OPCKMPGJKDI(JGNKCCLDEPN, FPGEFLMBLHH, JFDBEBMJNEE, out var NOLEGEBOAOF, out var GDEDLNMOADP))
		{
			if (FPGEFLMBLHH != null && FPGEFLMBLHH.LLJMDMEOLKJ != null)
			{
				LoggerHelper.ErrorFormat("DarKovShowScene formation light target is unavailable: Scene '{0}', slot {1}, revision {2}.", GAIJCGKOOKH.name, JFDBEBMJNEE + 1, BENNCGJHFOD);
			}
		}
		else if (KOJAKBNMBHB(JFDBEBMJNEE))
		{
			MNDIODGJAHM(NOLEGEBOAOF, GDEDLNMOADP);
		}
		else
		{
			POODLPHLDMK(NOLEGEBOAOF, GDEDLNMOADP);
		}
	}

	private void PECKJNGBDAG(IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		if (POAGBOJNCBO != null && FPGEFLMBLHH != null && !(FPGEFLMBLHH.LLJMDMEOLKJ == null) && DJIHAACDEHI(JFDBEBMJNEE))
		{
			GameObject gameObject = ADABPHMPALO(FPGEFLMBLHH.LLJMDMEOLKJ);
			if (!(gameObject == null))
			{
				COOMMOMIMHO.set_Item(gameObject, JFDBEBMJNEE);
				EventTriggerListener eventTriggerListener = EventTriggerListener.GMBACJEEACH(gameObject);
				eventTriggerListener.onClick = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(eventTriggerListener.onClick, new EventTriggerListener.ADAEIOBCAMB(OKHDFLLFJPC));
				eventTriggerListener.onClick = (EventTriggerListener.ADAEIOBCAMB)Delegate.Combine(eventTriggerListener.onClick, new EventTriggerListener.ADAEIOBCAMB(OKHDFLLFJPC));
				gameObject.SetActive(value: true);
			}
		}
	}

	public int PBAMBOPHDDP(EOICOPLMKAL KHPNDKKKENF)
	{
		int lDONPMOBFNG = LDONPMOBFNG;
		if (!FPCNPCENOCF(lDONPMOBFNG, KHPNDKKKENF))
		{
			return -1;
		}
		return lDONPMOBFNG;
	}

	private bool ECPMKKOIPBB()
	{
		KNNJILNLKHB();
		FCHGPGONDMM(KGLHBNLBMMA: true);
		if (OKCIGDAPKMO == null || !OKCIGDAPKMO.NPDMGKJOMDO())
		{
			HJPHIKDDJJP();
			LoggerHelper.Error("DarKovShowScene编队展示初始化失败：相机控制器不可用。");
			return false;
		}
		NODKDPDFPGD(ECACABAAFDJ: false);
		return true;
	}

	private bool KOJAKBNMBHB(int JFDBEBMJNEE)
	{
		if (KOEJBPLGMFG && AFKCBALGENH != 0 && MMMNPKBJJCH != HKNPDLOGGMM.Overview && NLJBJBODPCL == JFDBEBMJNEE && MLFMLIJLBBF == BENNCGJHFOD && JGNKCCLDEPN != HKNPDLOGGMM.Overview)
		{
			return PABFBMGALCN == JFDBEBMJNEE;
		}
		return false;
	}

	private void PNCHHLELOBF()
	{
		Camera camera = OKCIGDAPKMO?.EKOCDFKIDLJ;
		if (camera == null)
		{
			return;
		}
		if (OADNGEBENDM == null)
		{
			OADNGEBENDM = camera.GetComponent<PhysicsRaycaster>();
			ELINENBKKND = OADNGEBENDM == null;
			if (ELINENBKKND)
			{
				OADNGEBENDM = camera.gameObject.AddComponent<PhysicsRaycaster>();
			}
			else
			{
				OLNELCGIBEL = OADNGEBENDM.enabled;
				NDBPNKMKGGE = OADNGEBENDM.eventMask;
			}
		}
		int num = 1 << KBEBLHEANKM.HAPHCEENDBO;
		OADNGEBENDM.eventMask = ((ELINENBKKND || !OLNELCGIBEL) ? num : (NDBPNKMKGGE.value | num));
		OADNGEBENDM.enabled = true;
	}

	public bool NMHHAIKKICJ(HKNPDLOGGMM MPAEEPBKAFK, int JFDBEBMJNEE = 0, bool HPMKKJHLDFO = true)
	{
		if (MPAEEPBKAFK != HKNPDLOGGMM.Overview && !DJIHAACDEHI(JFDBEBMJNEE))
		{
			return false;
		}
		HKNPDLOGGMM jGNKCCLDEPN = JGNKCCLDEPN;
		int pABFBMGALCN = PABFBMGALCN;
		JGNKCCLDEPN = MPAEEPBKAFK;
		PABFBMGALCN = ((MPAEEPBKAFK != HKNPDLOGGMM.Overview) ? JFDBEBMJNEE : 0);
		IAMNOFBNJEI = (PABFBMGALCN + 1) % 3;
		return NOBOAJJJMON(HPMKKJHLDFO, jGNKCCLDEPN, pABFBMGALCN);
	}

	public void ANGBPAOJLPO()
	{
		OKCIGDAPKMO?.ANGBPAOJLPO();
	}

	public void PFICLEPBOCG(bool HPMKKJHLDFO = false)
	{
		OKCIGDAPKMO?.PFICLEPBOCG(HPMKKJHLDFO);
	}

	public bool AGNHEEFDGPP(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0 && DCCHDIJCDLI != null)
		{
			return DCCHDIJCDLI.AGHAMPBJEKP(GLMHFKJLMDP);
		}
		return false;
	}

	public void DOAECJEGDCP(uint GLMHFKJLMDP, int EGMNGJHACHK)
	{
		NPJFPBAGALH(GLMHFKJLMDP)?.EHOILLBDKKK(EGMNGJHACHK);
	}

	public bool FDPEGNDMBKL(uint CLEJHENANDK)
	{
		if (OKCIGDAPKMO != null)
		{
			return OKCIGDAPKMO.FDPEGNDMBKL(CLEJHENANDK);
		}
		return false;
	}

	private void MFMJFNIFCPE(IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE, bool EOINBFJGBCL = true)
	{
		if (FPGEFLMBLHH != null && !(FPGEFLMBLHH.LLJMDMEOLKJ == null) && DJIHAACDEHI(JFDBEBMJNEE))
		{
			Vector3 OPADFCOKLIM;
			Vector3 LLKOLAIIBDB;
			if (DPDMNLHEDKD[JFDBEBMJNEE])
			{
				OPADFCOKLIM = FFJBPLEPFPO[JFDBEBMJNEE];
				LLKOLAIIBDB = KKHCDNNOPKA[JFDBEBMJNEE];
			}
			else if (!LPLPNFKDKIC(JFDBEBMJNEE, out OPADFCOKLIM, out LLKOLAIIBDB))
			{
				LoggerHelper.ErrorFormat("暗区编队人物站位配置不存在, gunId:{0}, index:{1}", FPGEFLMBLHH.GHOANJEJADK, JFDBEBMJNEE);
				return;
			}
			FPGEFLMBLHH.JGHOMMNALCB = JFDBEBMJNEE;
			FPGEFLMBLHH.PPJGFEAOAKE.SetParent(null);
			if (GAIJCGKOOKH.IsValid() && FPGEFLMBLHH.LLJMDMEOLKJ.scene != GAIJCGKOOKH)
			{
				SceneManager.MoveGameObjectToScene(FPGEFLMBLHH.LLJMDMEOLKJ, GAIJCGKOOKH);
			}
			FPGEFLMBLHH.PPJGFEAOAKE.localScale = Vector3.one;
			FPGEFLMBLHH.PPJGFEAOAKE.position = OPADFCOKLIM;
			FPGEFLMBLHH.PPJGFEAOAKE.localEulerAngles = LLKOLAIIBDB;
			KBEBLHEANKM.CKHENGIOEJI(FPGEFLMBLHH.PPJGFEAOAKE, LayerMask.NameToLayer("Friend"));
			FPGEFLMBLHH.FJCKNDEFDKB(KGLHBNLBMMA: true);
			HPPGPABCIPA[JFDBEBMJNEE] = true;
			if (EOINBFJGBCL)
			{
				MBCCMFNIEOE(FPGEFLMBLHH, JFDBEBMJNEE);
			}
		}
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		bool flag = MHHHJGPHONL != null && MHHHJGPHONL.activeSelf;
		if (!KGLHBNLBMMA)
		{
			HJPHIKDDJJP();
		}
		base.FCHGPGONDMM(KGLHBNLBMMA);
		PMFNECIJEEK(GCMJDPMOHGA, DHHOJJLJIHK, KGLHBNLBMMA);
		PMFNECIJEEK(MHHHJGPHONL, GNCIEGGBKNL, KGLHBNLBMMA);
		if (KGLHBNLBMMA && !flag)
		{
			PCKKGCGLMOC();
		}
		GCMJDPMOHGA?.SetActive(KGLHBNLBMMA);
		MHHHJGPHONL?.SetActive(KGLHBNLBMMA);
		BOLJNANAMIJ?.SetActive(KGLHBNLBMMA);
		if (!KGLHBNLBMMA)
		{
			PCKKGCGLMOC();
			DCCHDIJCDLI.NFAHIIFNOLK(ECACABAAFDJ: false);
		}
		if (KGLHBNLBMMA && GAIJCGKOOKH.IsValid())
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
	}

	private bool OPCKMPGJKDI(HKNPDLOGGMM MPAEEPBKAFK, IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE, out Vector3 NOLEGEBOAOF, out Quaternion GDEDLNMOADP)
	{
		NOLEGEBOAOF = Vector3.zero;
		GDEDLNMOADP = Quaternion.identity;
		if (HBIKOJEGCAE == null)
		{
			return false;
		}
		if (MPAEEPBKAFK == HKNPDLOGGMM.Overview)
		{
			if (!CLCKPGNGDIL)
			{
				return false;
			}
			NOLEGEBOAOF = IIMHLNKKHFA;
			GDEDLNMOADP = EBLOJLDOODG;
			return true;
		}
		if (!IDFEHEALNII || FPGEFLMBLHH == null || FPGEFLMBLHH.LLJMDMEOLKJ == null || !DJIHAACDEHI(JFDBEBMJNEE) || !HPPGPABCIPA[JFDBEBMJNEE] || FPGEFLMBLHH.JGHOMMNALCB != JFDBEBMJNEE)
		{
			return false;
		}
		Transform transform = FPGEFLMBLHH.PPJGFEAOAKE;
		NOLEGEBOAOF = transform.TransformPoint(EPNLJIJCNPF);
		GDEDLNMOADP = transform.rotation * PLAGFMNIJCO;
		return true;
	}

	public int DGBMEINIOMF(HKNPDLOGGMM MPAEEPBKAFK, bool HPMKKJHLDFO = true)
	{
		if (MPAEEPBKAFK == HKNPDLOGGMM.Overview)
		{
			if (!NMHHAIKKICJ(MPAEEPBKAFK, 0, HPMKKJHLDFO))
			{
				return -1;
			}
			return 0;
		}
		int iAMNOFBNJEI = IAMNOFBNJEI;
		if (!NMHHAIKKICJ(MPAEEPBKAFK, iAMNOFBNJEI, HPMKKJHLDFO))
		{
			return -1;
		}
		return iAMNOFBNJEI;
	}

	private void DCFJEKBKHDJ(bool DAADCIPNGAP)
	{
		if (!(OFBEGKFEBAA == null) && OFBEGKFEBAA.GetBool("Light") != DAADCIPNGAP)
		{
			OFBEGKFEBAA.SetBool("Light", DAADCIPNGAP);
		}
	}

	private void PCKKGCGLMOC()
	{
		KNNJILNLKHB();
		if (JGNKCCLDEPN == HKNPDLOGGMM.Overview)
		{
			DJLGNIEDNMI();
			GGJEJBHDOFH();
			return;
		}
		MOCEPMHPDKF();
		int pABFBMGALCN = PABFBMGALCN;
		if (DJIHAACDEHI(pABFBMGALCN))
		{
			DNKJAAMJPIM dNKJAAMJPIM = HJENJBJJPGK[pABFBMGALCN];
			IKHCOCMKLJO fPGEFLMBLHH = ((dNKJAAMJPIM == null) ? null : NPJFPBAGALH(dNKJAAMJPIM.OMPKIALFHKL));
			if (OPCKMPGJKDI(JGNKCCLDEPN, fPGEFLMBLHH, pABFBMGALCN, out var NOLEGEBOAOF, out var GDEDLNMOADP))
			{
				POODLPHLDMK(NOLEGEBOAOF, GDEDLNMOADP);
			}
		}
	}

	private void ICELKEDDPBJ(bool PHDFOMDGGNG, HKNPDLOGGMM KPGDDAOHJHK, int AFHNEIGEBCC, int DFPJBGBJDEE, uint EACPANJDABK, uint CCFOMEHOKNA)
	{
		MLKIDMOIGOH mLKIDMOIGOH = new MLKIDMOIGOH();
		mLKIDMOIGOH._003C_003E4__this = this;
		mLKIDMOIGOH.entranceIndex = DFPJBGBJDEE;
		mLKIDMOIGOH.entranceGunId = EACPANJDABK;
		mLKIDMOIGOH.revision = ++BENNCGJHFOD;
		mLKIDMOIGOH.entrancePending = DJIHAACDEHI(mLKIDMOIGOH.entranceIndex) && mLKIDMOIGOH.entranceGunId != 0;
		Animator animator = ACBICJNLLDJ(CCFOMEHOKNA);
		bool keepAnimatorControllerStateOnDisable = animator != null && animator.keepAnimatorControllerStateOnDisable;
		if (animator != null)
		{
			animator.keepAnimatorControllerStateOnDisable = true;
		}
		Array.Clear(HPPGPABCIPA, 0, HPPGPABCIPA.Length);
		IKFAAGMKKHG();
		FNFDOINDIGE();
		mLKIDMOIGOH.cameraApplied = false;
		OKCIGDAPKMO?.OGNDKDLMOJC();
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int i = 0; i < 3; i++)
		{
			repeatedField.Add(HJENJBJJPGK[i]?.OMPKIALFHKL ?? 0);
		}
		DNEJEBHBLIO(repeatedField);
		for (int j = 0; j < 3; j++)
		{
			DJCCPGJAOAA CS_0024_003C_003E8__locals47 = new DJCCPGJAOAA();
			CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1 = mLKIDMOIGOH;
			CS_0024_003C_003E8__locals47.appearanceData = HJENJBJJPGK[j];
			if (CS_0024_003C_003E8__locals47.appearanceData == null)
			{
				continue;
			}
			CS_0024_003C_003E8__locals47.index = j;
			GMAKPHGKMNN(CS_0024_003C_003E8__locals47.appearanceData, CS_0024_003C_003E8__locals47.index, (IKHCOCMKLJO model) =>
			{
				if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.OMIFEEPKDAK(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.revision, CS_0024_003C_003E8__locals47.index, CS_0024_003C_003E8__locals47.appearanceData) && model != null && !(model.LLJMDMEOLKJ == null))
				{
					CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.MFMJFNIFCPE(model, CS_0024_003C_003E8__locals47.index, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.cameraApplied);
					CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.PECKJNGBDAG(model, CS_0024_003C_003E8__locals47.index);
					if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entrancePending && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.HPPGPABCIPA[CS_0024_003C_003E8__locals47.index] && CS_0024_003C_003E8__locals47.index == CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entranceIndex && CS_0024_003C_003E8__locals47.appearanceData.OMPKIALFHKL == CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entranceGunId && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.MHPLFAGDHJF == CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entranceIndex && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.EENDEIOJACJ == CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entranceGunId)
					{
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.entrancePending = false;
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.COLPPPIBKFM();
						model.CIAEDPEJOJI("Entrance");
					}
					if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.cameraApplied && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.JGNKCCLDEPN != HKNPDLOGGMM.Overview && CS_0024_003C_003E8__locals47.index == CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.PABFBMGALCN)
					{
						bool mMBMHNJLFFH = CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.JGNKCCLDEPN == HKNPDLOGGMM.OffsetCloseUp;
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.OKCIGDAPKMO?.CPHKJGGJCAK(CS_0024_003C_003E8__locals47.appearanceData.OMPKIALFHKL, CS_0024_003C_003E8__locals47.index, mMBMHNJLFFH);
					}
				}
			}, (GameObject go) =>
			{
				if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.OMIFEEPKDAK(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.revision, CS_0024_003C_003E8__locals47.index, CS_0024_003C_003E8__locals47.appearanceData) && !(go == null))
				{
					CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.FDPCDDIFMGF(go, CS_0024_003C_003E8__locals47.index);
					CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CMGBOCKLANJ(CS_0024_003C_003E8__locals47.index, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.DKMMEDKGDIG < 0 || CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.DKMMEDKGDIG == CS_0024_003C_003E8__locals47.index);
				}
			});
		}
		NOBOAJJJMON(PHDFOMDGGNG, KPGDDAOHJHK, AFHNEIGEBCC);
		mLKIDMOIGOH.cameraApplied = true;
		if (animator != null)
		{
			animator.keepAnimatorControllerStateOnDisable = keepAnimatorControllerStateOnDisable;
		}
	}

	private static void PMFNECIJEEK(GameObject IIHMKDNGOAA, Vector3 LGHLBLCPNJM, bool KGLHBNLBMMA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			IIHMKDNGOAA.transform.position = (KGLHBNLBMMA ? new Vector3(LGHLBLCPNJM.x, 0f, LGHLBLCPNJM.z) : LGHLBLCPNJM);
		}
	}

	protected override void MHEEICBDOEE()
	{
		HMBIEJIEJHO(null);
		HJPHIKDDJJP();
		OKCIGDAPKMO?.cameraBlendFinished?.RemoveAllListeners();
		OKCIGDAPKMO?.ANGBPAOJLPO();
		OKCIGDAPKMO?.LDKOOJIPNPH();
		OKCIGDAPKMO = null;
		BENNCGJHFOD++;
		COLPPPIBKFM();
		Array.Clear(HJENJBJJPGK, 0, HJENJBJJPGK.Length);
		Array.Clear(HPPGPABCIPA, 0, HPPGPABCIPA.Length);
		Array.Clear(DPDMNLHEDKD, 0, DPDMNLHEDKD.Length);
		LDONPMOBFNG = 0;
		IAMNOFBNJEI = 0;
		PABFBMGALCN = 0;
		DKMMEDKGDIG = -1;
		JGNKCCLDEPN = HKNPDLOGGMM.Overview;
		DCCHDIJCDLI?.GCOIBHGFMOC();
		FABDDFLCAPB = null;
		if (BOLJNANAMIJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BOLJNANAMIJ);
			BOLJNANAMIJ = null;
		}
		GAIJCGKOOKH = default;
		GCMJDPMOHGA = null;
		MHHHJGPHONL = null;
		HBIKOJEGCAE = null;
		KHMMNDBLOPH = null;
		OFBEGKFEBAA = null;
		IIMHLNKKHFA = Vector3.zero;
		EBLOJLDOODG = Quaternion.identity;
		EPNLJIJCNPF = Vector3.zero;
		PLAGFMNIJCO = Quaternion.identity;
		HDMOBBMNCIA = false;
		CLCKPGNGDIL = false;
		IDFEHEALNII = false;
		FHKOHPHBIHO = 0;
		PKNAHFFHCKO = null;
		EHMDIDANIGG = null;
		IAMFIMKNFHI = null;
		JDCGLENBKDM = null;
		MEELODAOFLK = null;
		OADNGEBENDM = null;
		ELINENBKKND = false;
		base.MHEEICBDOEE();
	}

	private static GameObject ADABPHMPALO(GameObject NHLFLPKNAHG)
	{
		if (NHLFLPKNAHG == null)
		{
			return null;
		}
		Transform transform = NHLFLPKNAHG.transform;
		Transform transform2 = transform.Find("__FormationCharacterClickProxy");
		GameObject gameObject;
		if (transform2 == null)
		{
			gameObject = new GameObject("__FormationCharacterClickProxy");
			transform2 = gameObject.transform;
			transform2.SetParent(transform, worldPositionStays: false);
		}
		else
		{
			gameObject = transform2.gameObject;
		}
		gameObject.SetActive(value: false);
		transform2.localPosition = Vector3.zero;
		transform2.localRotation = Quaternion.identity;
		transform2.localScale = Vector3.one;
		gameObject.layer = KBEBLHEANKM.HAPHCEENDBO;
		Collider[] components = gameObject.GetComponents<Collider>();
		foreach (Collider collider in components)
		{
			if (!(collider is CapsuleCollider))
			{
				collider.enabled = false;
				UnityEngine.Object.Destroy(collider);
			}
		}
		CapsuleCollider capsuleCollider = gameObject.GetComponent<CapsuleCollider>();
		if (capsuleCollider == null)
		{
			capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
		}
		MMCDJDOBDBP(transform, capsuleCollider);
		return gameObject;
	}

	public bool GDODOBDOAOC(RepeatedField<uint> MJBCLIGOCKL, uint LDDIIAAJJFN = 0u)
	{
		if (!ECPMKKOIPBB())
		{
			return false;
		}
		DNEJEBHBLIO(MJBCLIGOCKL);
		if (LDDIIAAJJFN == 0 && MJBCLIGOCKL != null)
		{
			for (int i = 0; i < MJBCLIGOCKL.Count; i++)
			{
				if (MJBCLIGOCKL[i] != 0)
				{
					LDDIIAAJJFN = MJBCLIGOCKL[i];
					break;
				}
			}
		}
		OKCIGDAPKMO.PKMCADKMLAF(LDDIIAAJJFN, FDHHFHFDMNC.TeamPanel, null, HPMKKJHLDFO: false);
		return true;
	}

	public IKHCOCMKLJO NPJFPBAGALH(uint GLMHFKJLMDP)
	{
		return DCCHDIJCDLI.JHKPHGIPHAL(GLMHFKJLMDP);
	}

	public void JDPLNDMKEBB(bool HPMKKJHLDFO = false)
	{
		NOBOAJJJMON(HPMKKJHLDFO, JGNKCCLDEPN, PABFBMGALCN);
	}

	public void CMGBOCKLANJ(int JFDBEBMJNEE, bool CJKGLABBHBE)
	{
		OKCIGDAPKMO?.PMLHPOMFPFA(JFDBEBMJNEE, CJKGLABBHBE);
	}

	private void COLPPPIBKFM()
	{
		MHPLFAGDHJF = -1;
		EENDEIOJACJ = 0u;
	}

	private Animator ACBICJNLLDJ(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return null;
		}
		DNKJAAMJPIM dNKJAAMJPIM = null;
		for (int i = 0; i < HJENJBJJPGK.Length; i++)
		{
			DNKJAAMJPIM obj = HJENJBJJPGK[i];
			if (obj != null && obj.OMPKIALFHKL == GLMHFKJLMDP)
			{
				dNKJAAMJPIM = HJENJBJJPGK[i];
				break;
			}
		}
		IKHCOCMKLJO iKHCOCMKLJO = NPJFPBAGALH(GLMHFKJLMDP);
		if (dNKJAAMJPIM == null || iKHCOCMKLJO == null || iKHCOCMKLJO.LLJMDMEOLKJ == null || !iKHCOCMKLJO.LLJMDMEOLKJ.activeInHierarchy || !iKHCOCMKLJO.PKDGCLHIGJO(dNKJAAMJPIM))
		{
			return null;
		}
		Animator component = iKHCOCMKLJO.LLJMDMEOLKJ.GetComponent<Animator>();
		if (!(component != null) || !component.isActiveAndEnabled)
		{
			return null;
		}
		return component;
	}

	public void FDPCDDIFMGF(GameObject FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		OKCIGDAPKMO?.FBDHCJNKKOB(FPGEFLMBLHH, JFDBEBMJNEE);
	}

	public void FNFDOINDIGE()
	{
		DCCHDIJCDLI.NFAHIIFNOLK(ECACABAAFDJ: false);
	}

	private bool NOBOAJJJMON(bool HPMKKJHLDFO, HKNPDLOGGMM KPGDDAOHJHK, int AFHNEIGEBCC)
	{
		if (!ECPMKKOIPBB())
		{
			return false;
		}
		if (JGNKCCLDEPN == HKNPDLOGGMM.Overview)
		{
			HJPHIKDDJJP();
			DJLGNIEDNMI();
			uint gLMHFKJLMDP = NEBDNABKKGH();
			GGJEJBHDOFH();
			OKCIGDAPKMO.PKMCADKMLAF(gLMHFKJLMDP, FDHHFHFDMNC.TeamPanel, null, HPMKKJHLDFO: false);
			return true;
		}
		int pABFBMGALCN = PABFBMGALCN;
		if (!DJIHAACDEHI(pABFBMGALCN))
		{
			HJPHIKDDJJP();
			return false;
		}
		uint num = HJENJBJJPGK[pABFBMGALCN]?.OMPKIALFHKL ?? 0;
		IKHCOCMKLJO iKHCOCMKLJO = ((num == 0) ? null : NPJFPBAGALH(num));
		FDHHFHFDMNC pAPJDGEPNMB = (FDHHFHFDMNC)(2 + pABFBMGALCN);
		bool mMBMHNJLFFH = JGNKCCLDEPN == HKNPDLOGGMM.OffsetCloseUp;
		bool flag = KPGDDAOHJHK == HKNPDLOGGMM.Overview || !DJIHAACDEHI(AFHNEIGEBCC) || AFHNEIGEBCC != pABFBMGALCN;
		bool num2 = HPMKKJHLDFO & flag;
		bool flag2 = !flag && KOJAKBNMBHB(pABFBMGALCN);
		MOCEPMHPDKF();
		if (num2)
		{
			FGOOIKKMIBF(iKHCOCMKLJO, pABFBMGALCN);
		}
		else if (flag2)
		{
			MMMNPKBJJCH = JGNKCCLDEPN;
		}
		else
		{
			HJPHIKDDJJP();
			MBCCMFNIEOE(iKHCOCMKLJO, pABFBMGALCN);
		}
		OKCIGDAPKMO.PKMCADKMLAF(num, pAPJDGEPNMB, iKHCOCMKLJO?.LLJMDMEOLKJ, HPMKKJHLDFO, mMBMHNJLFFH);
		if (num2)
		{
			NCLLJHCDIKA();
		}
		return true;
	}

	public void KKBDPIGBNAH(string ADFAFGDMBLM)
	{
		if (!(JIAELPEGCGG == null))
		{
			JIAELPEGCGG.SetTrigger(ADFAFGDMBLM);
		}
	}

	public void HDLFDPAOPMF()
	{
		DKMMEDKGDIG = -1;
		OKCIGDAPKMO?.JBIPKAJILCK();
	}

	public void PKMCADKMLAF(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, GameObject FPGEFLMBLHH, bool HPMKKJHLDFO = true)
	{
		OKCIGDAPKMO?.PKMCADKMLAF(GLMHFKJLMDP, PAPJDGEPNMB, FPGEFLMBLHH, HPMKKJHLDFO);
	}

	public void HMBIEJIEJHO(Action<int> JJKNCOLEFOO)
	{
		POAGBOJNCBO = JJKNCOLEFOO;
		IKFAAGMKKHG();
		if (JJKNCOLEFOO == null)
		{
			LMKMFODHPJB();
			return;
		}
		PNCHHLELOBF();
		for (int i = 0; i < 3; i++)
		{
			DNKJAAMJPIM dNKJAAMJPIM = HJENJBJJPGK[i];
			IKHCOCMKLJO fPGEFLMBLHH = ((dNKJAAMJPIM == null) ? null : NPJFPBAGALH(dNKJAAMJPIM.OMPKIALFHKL));
			PECKJNGBDAG(fPGEFLMBLHH, i);
		}
	}

	public void PEHHIPCODFL()
	{
		DCCHDIJCDLI.GPCBOPEEPIM();
	}

	public void NODKDPDFPGD(bool ECACABAAFDJ)
	{
		KHMMNDBLOPH.KJKHOEOBEPE(ECACABAAFDJ);
		if (ECACABAAFDJ)
		{
			OMDGLMPDDAC();
		}
		HBIKOJEGCAE.KJKHOEOBEPE(!ECACABAAFDJ);
	}

	private void AMAJNEJNMMM()
	{
		if (!FCDOMKAMOHN && CinemachineCore.CameraUpdatedEvent != null)
		{
			CinemachineCore.CameraUpdatedEvent.AddListener(NFBDLLJFBJH);
			FCDOMKAMOHN = true;
		}
	}

	public void GJINABGLBKD(int JFDBEBMJNEE)
	{
		DKMMEDKGDIG = JFDBEBMJNEE;
		OKCIGDAPKMO?.MJLBJEAIBEP(JFDBEBMJNEE);
	}

	private void ICELKEDDPBJ(bool PHDFOMDGGNG = false)
	{
		COLPPPIBKFM();
		ICELKEDDPBJ(PHDFOMDGGNG, JGNKCCLDEPN, PABFBMGALCN, -1, 0u, 0u);
	}

	private void DJLGNIEDNMI()
	{
		if (OPCKMPGJKDI(HKNPDLOGGMM.Overview, null, 0, out var NOLEGEBOAOF, out var GDEDLNMOADP))
		{
			POODLPHLDMK(NOLEGEBOAOF, GDEDLNMOADP);
		}
	}

	private static GDACGAEBKJM LPLGCAKLPIB()
	{
		uint num = LKPKEOCIFAI.JAFAGPANAJJ.NMNOIKMOOOB;
		return LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(num);
	}

	public void EMNENMJDMDH()
	{
		OKCIGDAPKMO?.EMNENMJDMDH();
	}

	public void IFPPPPHFMBE()
	{
		OKCIGDAPKMO?.IFPPPPHFMBE();
	}

	private bool HFCEEFIEOLM(IList<EOICOPLMKAL> PENBKGDBKDB, bool MOLCMEBFGKM, bool PHDFOMDGGNG, HKNPDLOGGMM KPGDDAOHJHK, int AFHNEIGEBCC, int IBFMADBMDPN, uint CCFOMEHOKNA)
	{
		if (!ECPMKKOIPBB())
		{
			return false;
		}
		LNNLACAAPLM(PENBKGDBKDB, IBFMADBMDPN);
		for (int i = 0; i < 3; i++)
		{
			EOICOPLMKAL obj = ((PENBKGDBKDB != null && i < PENBKGDBKDB.Count) ? PENBKGDBKDB.get_Item(i) : null);
			HJENJBJJPGK[i] = PLLLOEIFMGO((uint)(obj?.ABJMLBBDLJF ?? 0));
			if (MOLCMEBFGKM)
			{
				DPDMNLHEDKD[i] = false;
			}
		}
		LDONPMOBFNG = CHHJOHMJOOL();
		ICELKEDDPBJ(PHDFOMDGGNG, KPGDDAOHJHK, AFHNEIGEBCC, MHPLFAGDHJF, EENDEIOJACJ, CCFOMEHOKNA);
		return true;
	}

	public void BEFIIJOIKCD(bool IKAEMNDBEFF)
	{
		OKCIGDAPKMO?.BEFIIJOIKCD(IKAEMNDBEFF);
	}

	private void KNNJILNLKHB()
	{
		if (HDMOBBMNCIA)
		{
			return;
		}
		HDMOBBMNCIA = true;
		CLCKPGNGDIL = false;
		IDFEHEALNII = false;
		if (HBIKOJEGCAE == null)
		{
			LoggerHelper.ErrorFormat("DarKovShowScene formation light initialization failed: Scene '{0}' has no _LightSetting/Light_Group_01.", GAIJCGKOOKH.name);
			return;
		}
		IIMHLNKKHFA = HBIKOJEGCAE.position;
		EBLOJLDOODG = HBIKOJEGCAE.rotation;
		CLCKPGNGDIL = true;
		if (OFBEGKFEBAA == null)
		{
			LoggerHelper.ErrorFormat("DarKovShowScene formation light initialization failed: Scene '{0}' Light_Group_01 has no Animator.", GAIJCGKOOKH.name);
		}
		if (!LPLPNFKDKIC(0, out var OPADFCOKLIM, out var LLKOLAIIBDB))
		{
			uint num = LKPKEOCIFAI.JAFAGPANAJJ.NMNOIKMOOOB;
			LoggerHelper.ErrorFormat("DarKovShowScene formation light initialization failed: Scene '{0}', camera config {1}, slot 1 position/rotation is invalid.", GAIJCGKOOKH.name, num);
		}
		else
		{
			Quaternion quaternion = Quaternion.Inverse(Quaternion.Euler(LLKOLAIIBDB));
			EPNLJIJCNPF = quaternion * (IIMHLNKKHFA - OPADFCOKLIM);
			PLAGFMNIJCO = quaternion * EBLOJLDOODG;
			IDFEHEALNII = true;
		}
	}

	public void DNEJEBHBLIO(RepeatedField<uint> MJBCLIGOCKL)
	{
		DCCHDIJCDLI.AMCFDINFLLL = MJBCLIGOCKL;
		if (OKCIGDAPKMO != null)
		{
			OKCIGDAPKMO.gunList = MJBCLIGOCKL;
		}
	}

	public void GMAKPHGKMNN(DNKJAAMJPIM OCKNBKOCOBI, int JFDBEBMJNEE, Action<IKHCOCMKLJO> KPIGNBLMBEK, Action<GameObject> DJBLIMGOPIA)
	{
		KLHJDBAHGDB CS_0024_003C_003E8__locals2 = new KLHJDBAHGDB();
		CS_0024_003C_003E8__locals2.modelLoaded = KPIGNBLMBEK;
		if (OCKNBKOCOBI != null)
		{
			DCCHDIJCDLI.CNNDFBJMMFH(OCKNBKOCOBI, JFDBEBMJNEE, BFANDOFGJBP: true, (PAKFDMOIIFN model) =>
			{
				CS_0024_003C_003E8__locals2.modelLoaded?.Invoke(model as IKHCOCMKLJO);
			}, DJBLIMGOPIA);
		}
	}

	public bool BNNBJBICBJD(int JFDBEBMJNEE, Vector3 OPADFCOKLIM, Vector3 LLKOLAIIBDB)
	{
		if (!DJIHAACDEHI(JFDBEBMJNEE))
		{
			return false;
		}
		DPDMNLHEDKD[JFDBEBMJNEE] = true;
		FFJBPLEPFPO[JFDBEBMJNEE] = OPADFCOKLIM;
		KKHCDNNOPKA[JFDBEBMJNEE] = LLKOLAIIBDB;
		DNKJAAMJPIM dNKJAAMJPIM = HJENJBJJPGK[JFDBEBMJNEE];
		if (dNKJAAMJPIM != null)
		{
			IKHCOCMKLJO iKHCOCMKLJO = NPJFPBAGALH(dNKJAAMJPIM.OMPKIALFHKL);
			if (iKHCOCMKLJO != null)
			{
				MFMJFNIFCPE(iKHCOCMKLJO, JFDBEBMJNEE);
			}
		}
		return true;
	}

	public bool POPMPEIKNMN(IList<EOICOPLMKAL> PENBKGDBKDB, HKNPDLOGGMM MPAEEPBKAFK, int JFDBEBMJNEE = 0, bool MOLCMEBFGKM = false, bool HPMKKJHLDFO = true)
	{
		return POPMPEIKNMN(PENBKGDBKDB, MPAEEPBKAFK, JFDBEBMJNEE, MOLCMEBFGKM, HPMKKJHLDFO, HLOCENLOGOJ: false);
	}

	private void IKFAAGMKKHG()
	{
		foreach (GameObject key in COOMMOMIMHO.Keys)
		{
			if (!(key == null))
			{
				EventTriggerListener component = key.GetComponent<EventTriggerListener>();
				if (component != null)
				{
					component.onClick = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(component.onClick, new EventTriggerListener.ADAEIOBCAMB(OKHDFLLFJPC));
				}
				key.SetActive(value: false);
			}
		}
		COOMMOMIMHO.Clear();
	}

	private void FGOOIKKMIBF(IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		HJPHIKDDJJP();
		if (!(HBIKOJEGCAE == null))
		{
			KOEJBPLGMFG = true;
			AFKCBALGENH = ++FHKOHPHBIHO;
			MMMNPKBJJCH = JGNKCCLDEPN;
			NLJBJBODPCL = JFDBEBMJNEE;
			MLFMLIJLBBF = BENNCGJHFOD;
			BKPJFIMIIMN = HBIKOJEGCAE.position;
			KELIBCNDMLK = HBIKOJEGCAE.rotation;
			DFNBIAFGILM = 0f;
			if (OPCKMPGJKDI(JGNKCCLDEPN, FPGEFLMBLHH, JFDBEBMJNEE, out var NOLEGEBOAOF, out var GDEDLNMOADP))
			{
				MABKMMFKKDG = NOLEGEBOAOF;
				FIFNBDFGKGE = GDEDLNMOADP;
				JGPAIEIFDGK = true;
			}
		}
	}

	private void OKHDFLLFJPC(GameObject BNNFJGJCJED)
	{
		if (GFInput.GetMouseButtonUp(0) && POAGBOJNCBO != null && BNNFJGJCJED != null && COOMMOMIMHO.TryGetValue(BNNFJGJCJED, out var value))
		{
			POAGBOJNCBO(value);
		}
	}

	private void GDGJDDOJAAO()
	{
		BOLJNANAMIJ = Singleton<JIHMNDGPNMF>.Instance.ADFMNCLBGPH("ESDarkZoneTeamCharacterCanvas");
		if (BOLJNANAMIJ == null)
		{
			LoggerHelper.Error("DarKovShowScene初始化失败：加载展示Canvas Prefab失败。");
			return;
		}
		BOLJNANAMIJ.name = "ESDarkZoneTeamCharacterCanvas";
		SceneManager.MoveGameObjectToScene(BOLJNANAMIJ, GAIJCGKOOKH);
		OKCIGDAPKMO = BOLJNANAMIJ.GetComponentInChildren<ESDarkZoneTeamCameraCtrl>(includeInactive: true);
		if (OKCIGDAPKMO == null)
		{
			LoggerHelper.Error("DarKovShowScene初始化失败：展示Canvas中没有ESDarkZoneTeamCameraCtrl。");
			return;
		}
		OKCIGDAPKMO.PLEIAOICELC(DCCHDIJCDLI);
		if (!OKCIGDAPKMO.NPDMGKJOMDO())
		{
			LoggerHelper.Error("DarKovShowScene初始化失败：ES镜头控制器初始化失败。");
			return;
		}
		Camera camera = BOLJNANAMIJ.GetComponentsInChildren<Camera>(includeInactive: true).FirstOrDefault((Camera camera2) => camera2.name == "UICharacterCamera");
		if (camera != null)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			universalAdditionalCameraData.renderPostProcessing = true;
			universalAdditionalCameraData.requiresDepthTexture = true;
			universalAdditionalCameraData.needAlpha = false;
		}
		if (MHHHJGPHONL != null)
		{
			PKNAHFFHCKO = MHHHJGPHONL.GetComponentsInChildren<Light>(includeInactive: true).FirstOrDefault((Light light) => light.name.Equals("Main Light", StringComparison.OrdinalIgnoreCase) || light.name.Equals("main_light", StringComparison.OrdinalIgnoreCase));
			if (PKNAHFFHCKO != null)
			{
				OKCIGDAPKMO.KAIDPLLIMEO(PKNAHFFHCKO);
			}
		}
		JIAELPEGCGG = OKCIGDAPKMO.prepareCamera.GetComponent<Animator>();
	}

	private void NCLLJHCDIKA()
	{
		if (KOEJBPLGMFG)
		{
			if (OKCIGDAPKMO != null && OKCIGDAPKMO.JEPAALBBHOC(out var DEFOAMHMDLH))
			{
				DFNBIAFGILM = DEFOAMHMDLH;
			}
			AMAJNEJNMMM();
		}
	}

	public void LDKOOJIPNPH()
	{
		OKCIGDAPKMO?.LDKOOJIPNPH();
	}

	public void MKLPAIIGEHM(UnityAction<CinemachineVirtualCameraBase> JJKNCOLEFOO)
	{
		OKCIGDAPKMO?.cameraBlendFinished?.AddListener(JJKNCOLEFOO);
	}

	public void BHDLLEIILGN()
	{
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			DNKJAAMJPIM dNKJAAMJPIM = PLLLOEIFMGO((HJENJBJJPGK[i] != null) ? HJENJBJJPGK[i].OMPKIALFHKL : 0u);
			uint num = ((HJENJBJJPGK[i] != null) ? HJENJBJJPGK[i].BJBBGOFLBJE : 0);
			uint num2 = dNKJAAMJPIM?.BJBBGOFLBJE ?? 0;
			if (num != num2)
			{
				HJENJBJJPGK[i] = dNKJAAMJPIM;
				flag = true;
			}
		}
		if (flag)
		{
			ICELKEDDPBJ();
		}
	}

	public bool GGOJELJOFDP(IList<EOICOPLMKAL> PENBKGDBKDB, bool MOLCMEBFGKM = false, bool PHDFOMDGGNG = false, uint CCFOMEHOKNA = 0u)
	{
		return HFCEEFIEOLM(PENBKGDBKDB, MOLCMEBFGKM, PHDFOMDGGNG, JGNKCCLDEPN, PABFBMGALCN, -1, CCFOMEHOKNA);
	}

	public void LPOBNDNJIND()
	{
		COLPPPIBKFM();
	}

	public void GCHNGCCDNDI(Action HKAHEKBJCAI, Action ECEEOMFCHKE)
	{
		OKCIGDAPKMO?.GCHNGCCDNDI(HKAHEKBJCAI, ECEEOMFCHKE);
	}

	private void PIJCMJCLIGL(float GHFOKKPMMAE)
	{
		if (JGPAIEIFDGK)
		{
			float t = Mathf.InverseLerp(DFNBIAFGILM, 1f, Mathf.Clamp01(GHFOKKPMMAE));
			Vector3 nOLEGEBOAOF = Vector3.Lerp(BKPJFIMIIMN, MABKMMFKKDG, t);
			Quaternion gDEDLNMOADP = Quaternion.Slerp(KELIBCNDMLK, FIFNBDFGKGE, t);
			POODLPHLDMK(nOLEGEBOAOF, gDEDLNMOADP);
		}
	}

	private uint NEBDNABKKGH()
	{
		for (int i = 0; i < 3; i++)
		{
			if (HJENJBJJPGK[i] != null)
			{
				return HJENJBJJPGK[i].OMPKIALFHKL;
			}
		}
		return 0u;
	}

	public void JLEAHLJEMLC()
	{
		OKCIGDAPKMO?.cameraBlendFinished?.RemoveAllListeners();
	}

	private static bool DJIHAACDEHI(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0)
		{
			return JFDBEBMJNEE < 3;
		}
		return false;
	}

	private void OPLLFMHHDCO()
	{
		if (FCDOMKAMOHN)
		{
			CinemachineCore.CameraUpdatedEvent?.RemoveListener(NFBDLLJFBJH);
			FCDOMKAMOHN = false;
		}
	}

	private void POODLPHLDMK(Vector3 NOLEGEBOAOF, Quaternion GDEDLNMOADP)
	{
		HBIKOJEGCAE?.SetPositionAndRotation(NOLEGEBOAOF, GDEDLNMOADP);
	}

	private void MOCEPMHPDKF()
	{
		HBIKOJEGCAE.KJKHOEOBEPE(JLDANEKNAAH: true);
		KHMMNDBLOPH.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCFJEKBKHDJ(DAADCIPNGAP: true);
	}
}
