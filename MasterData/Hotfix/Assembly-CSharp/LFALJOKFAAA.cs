using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class LFALJOKFAAA
{
	[CompilerGenerated]
	private sealed class HLJKLIAOKBI
	{
		public GameObject toDelete;

		internal void BNHFNBILFGJ(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(toDelete);
		}

		public HLJKLIAOKBI()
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
	private sealed class LFGKDOPNCIH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LFALJOKFAAA _003C_003E4__this;

		public JMONJFCHFJH task;

		public EmbattleCameraController helper;

		public HNOIJIAPLAD stageData;

		public Vector3 start;

		public int angle;

		private GameObject _003CtempDzBlendCamera_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
			}
		}

		[DebuggerHidden]
		public LFGKDOPNCIH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LFALJOKFAAA lFALJOKFAAA = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CtempDzBlendCamera_003E5__2 = lFALJOKFAAA.MJNABBIINCN();
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!task.CHBHOPHEGHL())
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			CinemachineBlendDefinition iPGIMKCPADG = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseIn, 2f);
			helper.EJJEANEGLFD(stageData, start, iPGIMKCPADG, angle);
			UnityEngine.Object.Destroy(_003CtempDzBlendCamera_003E5__2, 3f);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private bool NPPCIOMIIEH;

	private List<uint> OLHKKLJFIEB = new List<uint>();

	[CompilerGenerated]
	private int GIOEGONGHJI__BackingField;

	private GameObject EIPHOHCHLOB;

	private bool KKOOLBIPHMA;

	private const string MHEKCJDLEIH = "GridSfx/GridBattle";

	private const string BJKKFAOCEGE = "GridSfx/GridBattleRobot";

	private const string JCNIAAKJFCL = "GridSfx/GridBattleForce";

	private const string BCFMLCMBDIH = "GridSfx/GridEnemy_01";

	private const string BFLFLEMJGNH = "GridSfx/GridBattle_Bondage";

	private const string CHJGCGJHOAI = "GuideArea";

	private const string EHABAIMHOOE = "AllyArea";

	private const string MLELPBDOCBJ = "SLGInteraction/SLGInteraction";

	private Dictionary<uint, GameObject> IPOOADJFCNO = new Dictionary<uint, GameObject>();

	private List<GameObject> LJBOPEGDPFM = new List<GameObject>();

	private List<GameObject> IKNLDJGMNMO = new List<GameObject>();

	private uint EMCNNELOGLF;

	private bool PBEEHNOEOGD;

	public Dictionary<uint, int> IDEADKDGEDG = new Dictionary<uint, int>();

	private LODPNJFOIBN KIPIAOAKBAF = LODPNJFOIBN.UIEmbattlePanel;

	private LODPNJFOIBN IFNECFPHBAB = LODPNJFOIBN.UIEmbattlePanel;

	public const float BDPIPGGIJJF = 2f;

	public bool DEDJKCHOPBB => NPPCIOMIIEH;

	public bool KCNMODIOBNO => PBEEHNOEOGD;

	public int GEDMBFDNFHK
	{
		[CompilerGenerated]
		get
		{
			return GIOEGONGHJI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIOEGONGHJI__BackingField = value;
		}
	}

	public List<uint> CBINCLPDCMI => OLHKKLJFIEB;

	private void CHFPDEHMAFL(HNOIJIAPLAD PLIAKPIMEOB, IReadOnlyList<LMCGCNEBIEH> NLBFKLCLEBJ, string JOKHGFMKLHL, string FCDPJFNINNP, string GJAOIJKFMEC, string KHEONKACGPO, int DHGMFPJDFNG, uint MMFBNLFIBAC = 0u)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		if (PLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA.Length != 0)
		{
			NAFDJLFBKBI[] pFOPKNPOBIA = PLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA;
			for (int i = 0; i < pFOPKNPOBIA.Length; i++)
			{
				NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nAFDJLFBKBI.GLMHFKJLMDP);
				if (nAFDJLFBKBI.BPCOPLDPNMF > 0)
				{
					hashSet2.Add(nAFDJLFBKBI.ADGAEJOCILH);
				}
				else if (eOICOPLMKAL != null || (nAFDJLFBKBI.KPJGNNOMFAE == 1 && !PLIAKPIMEOB.NGDDOMMHHAA))
				{
					hashSet.Add(nAFDJLFBKBI.ADGAEJOCILH);
				}
			}
		}
		Vector3 zero = Vector3.zero;
		zero.y = 0.05f;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int j = 0; j < NLBFKLCLEBJ.Count; j++)
		{
			if (!hashSet.Contains(NLBFKLCLEBJ.get_Item(j).OGCDMPENHOI))
			{
				uint oGCDMPENHOI = (uint)NLBFKLCLEBJ.get_Item(j).OGCDMPENHOI;
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(oGCDMPENHOI);
				}
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(oGCDMPENHOI);
				GameObject gameObject = null;
				if (hashSet2.Contains(NLBFKLCLEBJ.get_Item(j).OGCDMPENHOI))
				{
					gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(GJAOIJKFMEC);
				}
				else if (!NLBFKLCLEBJ.get_Item(j).NMNMANOJHAG)
				{
					gameObject = ((!NLBFKLCLEBJ.get_Item(j).NLFHNHPEALH) ? ((GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(JOKHGFMKLHL)) : ((GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(KHEONKACGPO)));
				}
				else
				{
					gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(FCDPJFNINNP);
					gameObject.transform.Find("StatusLock").gameObject.SetActive(value: false);
				}
				IPOOADJFCNO.Add(nCNLJOAEJGK.GPNEDNDNELJ, gameObject);
				gameObject.transform.position = nCNLJOAEJGK.DNDDFBCEICN + zero;
			}
		}
		Singleton<MessageSystemEx>.Instance.AddListener(101068u, PAMMLGKOFFF);
		FFGOAINLEIO(DHGMFPJDFNG);
	}

	private void FFGOAINLEIO(float DHGMFPJDFNG)
	{
		DHGMFPJDFNG = AJOOKCLJMAP.FEPGEJACMBK(DHGMFPJDFNG);
		Quaternion rotation;
		if (-45f < DHGMFPJDFNG && DHGMFPJDFNG <= 45f)
		{
			rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		else if (-135f < DHGMFPJDFNG && DHGMFPJDFNG <= -45f)
		{
			rotation = Quaternion.Euler(0f, -90f, 0f);
		}
		else
		{
			rotation = ((!(45f < DHGMFPJDFNG) || !(DHGMFPJDFNG <= 135f)) ? Quaternion.Euler(0f, -180f, 0f) : Quaternion.Euler(0f, 90f, 0f));
		}
		foreach (GameObject value in IPOOADJFCNO.Values)
		{
			value.transform.rotation = rotation;
		}
	}

	public static List<uint> JIMGBELMIDJ()
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.ADCCMFADMAP.ForcePreLoadAll();
		List<RolePublicCmdData> list2 = Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true);
		foreach (FCJGIPPGDAH item in LKPKEOCIFAI.ADCCMFADMAP.GetList())
		{
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item.AJKJLCIDBCL) || list2.Count < item.PCOOGILJFCO)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void LJMNIJDDACK(string ILNNHDBMNMF)
	{
		DLFFGNNPLHF();
	}

	private EmbattleCameraController EJJEANEGLFD()
	{
		if (EIPHOHCHLOB == null)
		{
			if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB == null)
			{
				EIPHOHCHLOB = new GameObject();
				EIPHOHCHLOB.name = "EmbattleCameraController";
			}
			else
			{
				EIPHOHCHLOB = MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.gameObject;
				EIPHOHCHLOB.name = "EmbattleCameraController";
			}
		}
		return EIPHOHCHLOB.GGIKAPJFCNL<EmbattleCameraController>();
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101068u, PAMMLGKOFFF);
		Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN((int)KIPIAOAKBAF, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
		{
			UnityEngine.Object.Destroy(MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.gameObject, 5f);
		}
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.HBCDNDLIGBA();
		foreach (KeyValuePair<uint, GameObject> item in IPOOADJFCNO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		IPOOADJFCNO.Clear();
		foreach (GameObject item2 in IKNLDJGMNMO)
		{
			KBEBLHEANKM.BGEOHDGJPOC(item2);
		}
		IKNLDJGMNMO.Clear();
		foreach (GameObject item3 in LJBOPEGDPFM)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3);
		}
		LJBOPEGDPFM.Clear();
		Camera main = Camera.main;
		if (main != null)
		{
			main.orthographic = false;
		}
		EIPHOHCHLOB = null;
	}

	public void MANBHFHNOFD()
	{
		foreach (KeyValuePair<uint, GameObject> item in IPOOADJFCNO)
		{
			HLJKLIAOKBI CS_0024_003C_003E8__locals2 = new HLJKLIAOKBI();
			item.Value.GetComponent<GridBattleFadeController>().fadeIn = false;
			CS_0024_003C_003E8__locals2.toDelete = item.Value;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals2.toDelete);
			});
		}
	}

	private void KIHLFILFPCG(IReadOnlyList<LMCGCNEBIEH> NLBFKLCLEBJ, string JOKHGFMKLHL, int DHGMFPJDFNG)
	{
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < NLBFKLCLEBJ.Count; i++)
		{
			uint oGCDMPENHOI = (uint)NLBFKLCLEBJ.get_Item(i).OGCDMPENHOI;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(oGCDMPENHOI);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(oGCDMPENHOI);
			GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(JOKHGFMKLHL);
			IPOOADJFCNO.Add(nCNLJOAEJGK.GPNEDNDNELJ, gameObject);
			gameObject.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
		}
		FFGOAINLEIO(DHGMFPJDFNG);
	}

	public void FIPCMNMDGAD(HNOIJIAPLAD PLIAKPIMEOB, HHJMIOFNAOC GGOAFPJADHM, string LKHIEDHIINA, uint DHIALHLNLFH, bool HNJIBCAJCLP, bool GHBDNKCBAMD)
	{
		string[] array = LKHIEDHIINA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<LMCGCNEBIEH> list = new List<LMCGCNEBIEH>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(new LMCGCNEBIEH(array[i], ODKFHPHOPCH: true));
		}
		int num = ((PLIAKPIMEOB.IMBIMBAHBLL.Count > 1) ? PLIAKPIMEOB.IMBIMBAHBLL[1] : 180);
		uint oGCDMPENHOI = (uint)list.get_Item(0).OGCDMPENHOI;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(oGCDMPENHOI);
		EJJEANEGLFD().EJJEANEGLFD(PLIAKPIMEOB, pJMCJFAEDFP.EFNOKNLJFLE(oGCDMPENHOI).DNDDFBCEICN, num, IDMBFMDOMAH: true);
		KIHLFILFPCG(pJMCJFAEDFP.EHHKJHOGEEC, "GridSfx/GridEnemy_01", -num);
		int pNMBNOEAHLI = 0;
		int num2 = 0;
		uint num3 = 0u;
		if (PLIAKPIMEOB.NLCEOGLCJCH == 30)
		{
			LFEPPEKACGB dataById = LKPKEOCIFAI.EPCHCJNLCCM.GetDataById(DHIALHLNLFH);
			pNMBNOEAHLI = (int)dataById.IOPEJFALPDJ;
			num2 = 3;
			if (dataById.IBBBEDJLKKJ == 1)
			{
				num2 = 0;
			}
			num3 = dataById.KLCNAEHBMCP;
		}
		EMCNNELOGLF = num3;
		CHFPDEHMAFL(PLIAKPIMEOB, list, "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num, num3);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(IFNECFPHBAB, new BJPOMMIICHJ
		{
			JFENADMJAHN = this,
			PLIAKPIMEOB = PLIAKPIMEOB,
			GGOAFPJADHM = FNFBNOHEJAI.GCNMOLHGIEC(GGOAFPJADHM, null),
			KBEGIMBKPDA = true,
			HEEEHILNFCA = DHIALHLNLFH,
			HNJIBCAJCLP = HNJIBCAJCLP,
			LHOCMAKAKIC = (num2 > 0),
			PNMBNOEAHLI = pNMBNOEAHLI,
			KBGELBGGHNB = num2,
			MMFBNLFIBAC = num3,
			PEFMJPKCAOO = !PLIAKPIMEOB.FHKBAMLPNOG,
			HDMBMMMJEOP = GHBDNKCBAMD
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		KKOOLBIPHMA = true;
	}

	public static object MMDJOKCJAKF(OCMHIFBHOMD.ACELKAKFCMK COMOPPJNCBP)
	{
		switch (COMOPPJNCBP)
		{
		case OCMHIFBHOMD.ACELKAKFCMK.HeroMode:
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC)
			{
				return Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.HeroChapter.HLGOBEKGCCA;
			}
			return null;
		case OCMHIFBHOMD.ACELKAKFCMK.GuildBoss:
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI?.Guild != null)
			{
				OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO bHNKNDMLJFO2 = default;
				bHNKNDMLJFO2.LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>();
				uint num = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.Guild.MCECGOJNAPA;
				uint mCECGOJNAPA = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num).HHOBOAGDALE;
				bHNKNDMLJFO2.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
				{
					MCECGOJNAPA = mCECGOJNAPA
				});
				return bHNKNDMLJFO2;
			}
			return null;
		case OCMHIFBHOMD.ACELKAKFCMK.SpecialBuff:
		{
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			if (hNOIJIAPLAD.BMEACNGCOKB.Count > 0)
			{
				OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO bHNKNDMLJFO3 = new OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO
				{
					LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>()
				};
				for (int i = 0; i < hNOIJIAPLAD.BMEACNGCOKB.Count; i++)
				{
					bHNKNDMLJFO3.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
					{
						MCECGOJNAPA = hNOIJIAPLAD.BMEACNGCOKB[i]
					});
				}
				return bHNKNDMLJFO3;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.BPGBGHNBPBI?.WorldBoss != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is HILDLPDJJJN hILDLPDJJJN)
			{
				uint num2 = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss.PHFCPKNENHD;
				OOKDHKGILDA dataById2 = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(num2);
				OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO bHNKNDMLJFO4 = default;
				RepeatedField<uint> repeatedField = dataById2.MCECGOJNAPA;
				if (repeatedField.Count > 0)
				{
					bHNKNDMLJFO4.LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>();
					bHNKNDMLJFO4.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
					{
						MCECGOJNAPA = repeatedField[0]
					});
					bHNKNDMLJFO4.AADKNEJCGLH = true;
				}
				if (hILDLPDJJJN.OMPKIALFHKL != 0)
				{
					uint num3 = HFKAEGCLGKO.ONBIKANFAGH(hILDLPDJJJN.NEHAAJCANMG, hILDLPDJJJN.OMPKIALFHKL);
					if (num3 != 0)
					{
						bHNKNDMLJFO4.NNDDOJDIHDG = true;
						bHNKNDMLJFO4.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
						{
							MCECGOJNAPA = num3,
							KPPJEELNIEO = hILDLPDJJJN.OMPKIALFHKL
						});
					}
				}
				return bHNKNDMLJFO4;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE { PHFCPKNENHD: var num4 })
			{
				OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO bHNKNDMLJFO5 = new OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO
				{
					LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>()
				};
				OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num4);
				if (dataById3 != null)
				{
					foreach (uint item in dataById3.MCECGOJNAPA)
					{
						JIIGNACHKIA dataById4 = LKPKEOCIFAI.JNMJICEHCMD.GetDataById(item);
						if (dataById4 == null)
						{
							continue;
						}
						foreach (KeyValuePair<uint, uint> item2 in dataById4.OEHBJHOIKDN)
						{
							bHNKNDMLJFO5.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
							{
								MCECGOJNAPA = item2.Key
							});
						}
					}
				}
				return bHNKNDMLJFO5;
			}
			return null;
		}
		case OCMHIFBHOMD.ACELKAKFCMK.SupportBuff:
		{
			List<BHFJJNGJIPC> list = new List<BHFJJNGJIPC>();
			if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
			{
				Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.DOOJCKAHGFE(list);
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA != null)
			{
				foreach (uint item3 in Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA.HBNGMJMFBAL)
				{
					DJLMPMPJEBI dataById = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item3);
					if (dataById != null)
					{
						BHFJJNGJIPC bHFJJNGJIPC = new BHFJJNGJIPC();
						bHFJJNGJIPC.ANPBEKLNDJJ = dataById.BOEJKPDMCBH;
						bHFJJNGJIPC.PNMOFIJNKME = dataById.GFIJHLCFOMD + 1;
						list.Add(bHFJJNGJIPC);
					}
				}
			}
			OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO bHNKNDMLJFO = new OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO
			{
				LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>()
			};
			foreach (BHFJJNGJIPC item4 in list)
			{
				bHNKNDMLJFO.LNACJKKBFCK.Add(new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
				{
					MCECGOJNAPA = item4.ANPBEKLNDJJ,
					CBLHHMLLKCE = item4.PNMOFIJNKME
				});
			}
			return bHNKNDMLJFO;
		}
		default:
			return null;
		}
	}

	private static bool EPHODNLCHGK(int FHHHHHIMABG, IBMPOAHPLKA MLGBOOKEGMG, OCMHIFBHOMD.ACELKAKFCMK COMOPPJNCBP)
	{
		if (FHHHHHIMABG == 50)
		{
			return !MCIBBIEGLAJ(COMOPPJNCBP);
		}
		if (MLGBOOKEGMG.BDOACHPHOKE == 1)
		{
			return !MCIBBIEGLAJ(COMOPPJNCBP);
		}
		return false;
	}

	public static void FIMMNIMFFHG(int FHHHHHIMABG)
	{
		new List<uint>();
		NGHFEFOMBCH dataById = LKPKEOCIFAI.BGOHJKDEHBL.GetDataById(FHHHHHIMABG, ignoreEmpty: true);
		if (dataById == null)
		{
			dataById = LKPKEOCIFAI.BGOHJKDEHBL.GetDataById(999L);
		}
		OCMHIFBHOMD.IIIFEDDCEPK iIIFEDDCEPK = new OCMHIFBHOMD.IIIFEDDCEPK();
		iIIFEDDCEPK.HAMLNLPHDEN = new List<OCMHIFBHOMD.CDOFBNAEOPG>();
		foreach (uint item2 in dataById.COAHHEFIFAA.ToList())
		{
			OCMHIFBHOMD.CDOFBNAEOPG item = default;
			IBMPOAHPLKA dataById2 = LKPKEOCIFAI.ENBOLGPHAPK.GetDataById(item2);
			item.NFFKJPBFJEF = (OCMHIFBHOMD.ACELKAKFCMK)item2;
			item.JGELOAILFMB = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			item.EPHODNLCHGK = EPHODNLCHGK(FHHHHHIMABG, dataById2, item.NFFKJPBFJEF);
			item.CEGOMBCLFEM = MMDJOKCJAKF(item.NFFKJPBFJEF);
			iIIFEDDCEPK.HAMLNLPHDEN.Add(item);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatBuffDialog, iIIFEDDCEPK, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void KKMKPNPOMCG(HNOIJIAPLAD PLIAKPIMEOB, HHJMIOFNAOC GGOAFPJADHM, HLACNAGOBOE BKAAJALFCPE, List<PMLJBCEJODO> DGENDJHBAOM, AIFHJFOPFIN AIFHJFOPFIN)
	{
		IReadOnlyList<LMCGCNEBIEH> readOnlyList = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL.EHHKJHOGEEC;
		int num = Singleton<OGNDAJIEOHA>.Instance.KHCGLGNNPJK;
		EJJEANEGLFD().EJJEANEGLFD(PLIAKPIMEOB, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)readOnlyList.get_Item(0).OGCDMPENHOI).DNDDFBCEICN, num);
		LFEPPEKACGB dataById = LKPKEOCIFAI.EPCHCJNLCCM.GetDataById(AIFHJFOPFIN.DIKFDNMMGGD);
		int pNMBNOEAHLI = (int)dataById.IOPEJFALPDJ;
		int num2 = 3;
		if (dataById.IBBBEDJLKKJ == 1)
		{
			num2 = 0;
		}
		PBEEHNOEOGD = AIFHJFOPFIN.HMDCJDJBCCK;
		EMCNNELOGLF = dataById.KLCNAEHBMCP;
		CHFPDEHMAFL(PLIAKPIMEOB, readOnlyList, "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num, dataById.KLCNAEHBMCP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(IFNECFPHBAB, new BJPOMMIICHJ
		{
			JFENADMJAHN = this,
			PLIAKPIMEOB = PLIAKPIMEOB,
			GGOAFPJADHM = FNFBNOHEJAI.GCNMOLHGIEC(GGOAFPJADHM, null),
			KBEGIMBKPDA = false,
			CFOJDPFLEFO = BKAAJALFCPE,
			LPOOBBNMKNE = DGENDJHBAOM,
			HEEEHILNFCA = AIFHJFOPFIN.DIKFDNMMGGD,
			LHOCMAKAKIC = (num2 > 0),
			PNMBNOEAHLI = pNMBNOEAHLI,
			KBGELBGGHNB = num2,
			MMFBNLFIBAC = dataById.KLCNAEHBMCP,
			PEFMJPKCAOO = !PLIAKPIMEOB.FHKBAMLPNOG
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		KKOOLBIPHMA = true;
	}

	public void KBJEEOMGKAI()
	{
		if (KKOOLBIPHMA)
		{
			if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.DCPOKIOEPFN = (int)MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.NBHMLKEGHED;
			}
			GCOIBHGFMOC();
		}
	}

	public GameObject MFLGGGPIADC(uint ADGAEJOCILH)
	{
		if (IPOOADJFCNO.TryGetValue(ADGAEJOCILH, out var value))
		{
			return value;
		}
		return null;
	}

	private void MABNMMHJKGE(HNOIJIAPLAD PLIAKPIMEOB)
	{
		Singleton<APJIDFBGOHG>.Instance.DEBDBCBOPLA(PLIAKPIMEOB.PAPJDGEPNMB, PLIAKPIMEOB.IHCHOJFOAAJ);
	}

	public void BPIGNNOPBEM(HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF HBPIDIGCCAA, HHJMIOFNAOC GGOAFPJADHM, HLACNAGOBOE BKAAJALFCPE, bool MELHJAGDAJC)
	{
		List<LMCGCNEBIEH> list = new List<LMCGCNEBIEH>();
		list.AddRange(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL.EHHKJHOGEEC);
		int num = Singleton<OGNDAJIEOHA>.Instance.KHCGLGNNPJK;
		EJJEANEGLFD().EJJEANEGLFD(PLIAKPIMEOB, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)list.get_Item(0).OGCDMPENHOI).DNDDFBCEICN, num);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			KIPIAOAKBAF = LODPNJFOIBN.UIOfflineEmbattlePanelNew;
		}
		if (PLIAKPIMEOB.GAFOCGPFANB == 1)
		{
			string[] array = GGOAFPJADHM.PGFLNFJDDEB.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(new LMCGCNEBIEH(array[i], ODKFHPHOPCH: false, OJHDNPCFBLE: true));
			}
		}
		_ = PLIAKPIMEOB.GAFOCGPFANB;
		_ = 1;
		if (MELHJAGDAJC)
		{
			CHFPDEHMAFL(PLIAKPIMEOB, list, "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num);
		}
		else
		{
			CHFPDEHMAFL(PLIAKPIMEOB, new List<LMCGCNEBIEH>(), "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num);
		}
		List<HHJMIOFNAOC> dOEOFKMOPMA = FOPLKIKKCGG.FECHKNEADCD(PLIAKPIMEOB.IHCHOJFOAAJ);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(KIPIAOAKBAF, new BJPOMMIICHJ
		{
			JFENADMJAHN = this,
			PLIAKPIMEOB = PLIAKPIMEOB,
			HBPIDIGCCAA = HBPIDIGCCAA,
			GGOAFPJADHM = FNFBNOHEJAI.GCNMOLHGIEC(GGOAFPJADHM, dOEOFKMOPMA),
			KBEGIMBKPDA = false,
			CFOJDPFLEFO = BKAAJALFCPE,
			MELHJAGDAJC = MELHJAGDAJC,
			LHOCMAKAKIC = (PLIAKPIMEOB.KHBPIGJBKIP == 1),
			PNMBNOEAHLI = PLIAKPIMEOB.AOLKCFLGJCI,
			PEFMJPKCAOO = !PLIAKPIMEOB.FHKBAMLPNOG
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		KKOOLBIPHMA = true;
	}

	public void DLFFGNNPLHF()
	{
		foreach (KeyValuePair<uint, GameObject> item in IPOOADJFCNO)
		{
			item.Value.SetActive(value: true);
			GridBattleFadeController component = item.Value.GetComponent<GridBattleFadeController>();
			component.MOJIPCBHAIF(0f);
			component.fadeIn = true;
		}
	}

	private void CHFPDEHMAFL(LMCGCNEBIEH[] NLBFKLCLEBJ, Color DEMILDDLMBN)
	{
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>(NLBFKLCLEBJ.Length);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < NLBFKLCLEBJ.Length; i++)
		{
			uint oGCDMPENHOI = (uint)NLBFKLCLEBJ[i].OGCDMPENHOI;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(oGCDMPENHOI);
			}
			NCNLJOAEJGK item = pJMCJFAEDFP.EFNOKNLJFLE(oGCDMPENHOI);
			list.Add(item);
		}
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.CHFPDEHMAFL(list, DEMILDDLMBN, GCHPJJOIIPB: false);
	}

	public static bool MCIBBIEGLAJ(OCMHIFBHOMD.ACELKAKFCMK COMOPPJNCBP)
	{
		switch (COMOPPJNCBP)
		{
		case OCMHIFBHOMD.ACELKAKFCMK.None:
			return false;
		case OCMHIFBHOMD.ACELKAKFCMK.Lobby:
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
		case OCMHIFBHOMD.ACELKAKFCMK.Weather:
			return Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.EMGACOIJGDC();
		case OCMHIFBHOMD.ACELKAKFCMK.Expand:
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI && !bOMIGPKFMMI.JLHKKAIANMG())
			{
				return false;
			}
			return true;
		case OCMHIFBHOMD.ACELKAKFCMK.HeroMode:
			return Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC;
		case OCMHIFBHOMD.ACELKAKFCMK.SupportBuff:
		{
			NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			if (nLJMIDDLAFP == null)
			{
				return false;
			}
			return nLJMIDDLAFP.PLIAKPIMEOB?.JGIFIEKGKOG > 0;
		}
		default:
			return true;
		}
	}

	public void FMINIDIOMMM(HNOIJIAPLAD PLIAKPIMEOB, string LKHIEDHIINA, string OMCKADBJBMN, Action JJKNCOLEFOO)
	{
		string[] array = LKHIEDHIINA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<LMCGCNEBIEH> list = new List<LMCGCNEBIEH>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(new LMCGCNEBIEH(array[i], ODKFHPHOPCH: true));
		}
		MANBHFHNOFD();
		array = OMCKADBJBMN.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<LMCGCNEBIEH> list2 = new List<LMCGCNEBIEH>(array.Length);
		for (int j = 0; j < array.Length; j++)
		{
			list2.Add(new LMCGCNEBIEH(array[j]));
		}
		IPOOADJFCNO.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(101068u, PAMMLGKOFFF);
		int num = ((PLIAKPIMEOB.IMBIMBAHBLL.Count > 1) ? PLIAKPIMEOB.IMBIMBAHBLL[1] : 180);
		GameObject.Find("EmbattleCameraController").GetComponent<EmbattleCameraController>().JEDMLNAMCIJ(PLIAKPIMEOB, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)list.get_Item(0).OGCDMPENHOI).DNDDFBCEICN, num, (string ILNNHDBMNMF) =>
		{
			DLFFGNNPLHF();
		}, JJKNCOLEFOO);
		CHFPDEHMAFL(PLIAKPIMEOB, list, "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num, EMCNNELOGLF);
		KIHLFILFPCG(list2, "GridSfx/GridEnemy_01", -num);
		foreach (KeyValuePair<uint, GameObject> item in IPOOADJFCNO)
		{
			item.Value.SetActive(value: false);
		}
	}

	private void PAMMLGKOFFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		float num = (float)IHIJNGMLPPK.NGKDJOAJPGD;
		FFGOAINLEIO(0f - num);
	}

	public void EMONLOFACGH(uint ADGAEJOCILH)
	{
		if (IPOOADJFCNO.TryGetValue(ADGAEJOCILH, out var value))
		{
			Transform transform = value.transform.Find("GridBattle/normal");
			Transform transform2 = value.transform.Find("GridBattle/normal02");
			transform?.gameObject.SetActive(value: false);
			transform2?.gameObject.SetActive(value: true);
		}
	}

	public uint HDMCPNJFPGA(GameObject JCMPGFFGENB)
	{
		foreach (KeyValuePair<uint, GameObject> item in IPOOADJFCNO)
		{
			if (item.Value != null && item.Value == JCMPGFFGENB)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public void JLAFDOJILFM(HNOIJIAPLAD PLIAKPIMEOB, HHJMIOFNAOC GGOAFPJADHM)
	{
		OLHKKLJFIEB.Clear();
		NPPCIOMIIEH = false;
		foreach (uint item in GGOAFPJADHM.DKHBAMEPIEI)
		{
			ELCJBMGILCA eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA(item);
			if (eLCJBMGILCA != null && eLCJBMGILCA.IJBEOCDCMFB)
			{
				OLHKKLJFIEB.Add(item);
			}
			if (eLCJBMGILCA != null && eLCJBMGILCA.JMEBDAEDDAG)
			{
				NPPCIOMIIEH = true;
			}
		}
		MABNMMHJKGE(PLIAKPIMEOB);
	}

	[IteratorStateMachine(typeof(LFGKDOPNCIH))]
	private IEnumerator FFGIHBLPKIL(JMONJFCHFJH CALAGKJPPDG, EmbattleCameraController JFENADMJAHN, HNOIJIAPLAD PLIAKPIMEOB, Vector3 CONEILLICCH, int DHGMFPJDFNG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LFGKDOPNCIH(0)
		{
			_003C_003E4__this = this,
			task = CALAGKJPPDG,
			helper = JFENADMJAHN,
			stageData = PLIAKPIMEOB,
			start = CONEILLICCH,
			angle = DHGMFPJDFNG
		};
	}

	public void NGPPLKNONPN(uint ADGAEJOCILH)
	{
		if (IPOOADJFCNO.TryGetValue(ADGAEJOCILH, out var value))
		{
			Transform transform = value.transform.Find("GridBattle/normal");
			Transform transform2 = value.transform.Find("GridBattle/normal02");
			transform?.gameObject.SetActive(value: true);
			transform2?.gameObject.SetActive(value: false);
		}
	}

	public void JPFANPLMPAI(HNOIJIAPLAD PLIAKPIMEOB, HHJMIOFNAOC GGOAFPJADHM, HLACNAGOBOE BKAAJALFCPE, List<PMLJBCEJODO> DGENDJHBAOM, AIFHJFOPFIN AIFHJFOPFIN)
	{
		IReadOnlyList<LMCGCNEBIEH> readOnlyList = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL.EHHKJHOGEEC;
		int num = Singleton<OGNDAJIEOHA>.Instance.KHCGLGNNPJK;
		EJJEANEGLFD().EJJEANEGLFD(PLIAKPIMEOB, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)readOnlyList.get_Item(0).OGCDMPENHOI).DNDDFBCEICN, num);
		int pNMBNOEAHLI = 0;
		int num2 = 0;
		uint num3 = 0u;
		if (PLIAKPIMEOB.NLCEOGLCJCH == 30)
		{
			LFEPPEKACGB dataById = LKPKEOCIFAI.EPCHCJNLCCM.GetDataById(AIFHJFOPFIN.DIKFDNMMGGD);
			pNMBNOEAHLI = (int)dataById.IOPEJFALPDJ;
			num2 = 3;
			if (dataById.IBBBEDJLKKJ == 1)
			{
				num2 = 0;
			}
			num3 = dataById.KLCNAEHBMCP;
		}
		PBEEHNOEOGD = AIFHJFOPFIN.HMDCJDJBCCK;
		EMCNNELOGLF = num3;
		CHFPDEHMAFL(PLIAKPIMEOB, readOnlyList, "GridSfx/GridBattle", "GridSfx/GridBattleRobot", "GridSfx/GridBattleForce", "GridSfx/GridBattle_Bondage", -num, num3);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(IFNECFPHBAB, new BJPOMMIICHJ
		{
			JFENADMJAHN = this,
			PLIAKPIMEOB = PLIAKPIMEOB,
			GGOAFPJADHM = FNFBNOHEJAI.GCNMOLHGIEC(GGOAFPJADHM, null),
			KBEGIMBKPDA = false,
			CFOJDPFLEFO = BKAAJALFCPE,
			LPOOBBNMKNE = DGENDJHBAOM,
			HEEEHILNFCA = AIFHJFOPFIN.DIKFDNMMGGD,
			LHOCMAKAKIC = (num2 > 0),
			PNMBNOEAHLI = pNMBNOEAHLI,
			KBGELBGGHNB = num2,
			MMFBNLFIBAC = num3,
			PEFMJPKCAOO = !PLIAKPIMEOB.FHKBAMLPNOG
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		KKOOLBIPHMA = true;
	}

	public static bool MNAHPINELIA(int FHHHHHIMABG)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Buff))
		{
			return false;
		}
		NGHFEFOMBCH dataById = LKPKEOCIFAI.BGOHJKDEHBL.GetDataById(FHHHHHIMABG, ignoreEmpty: true);
		if (dataById == null)
		{
			dataById = LKPKEOCIFAI.BGOHJKDEHBL.GetDataById(999L);
		}
		foreach (uint item in dataById.COAHHEFIFAA)
		{
			if (MCIBBIEGLAJ((OCMHIFBHOMD.ACELKAKFCMK)item))
			{
				return true;
			}
		}
		return false;
	}

	public void ECDANKFGJBL(Vector3 OAIDLDDMEKA)
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(OAIDLDDMEKA);
		if (IPOOADJFCNO.TryGetValue(nCNLJOAEJGK.GPNEDNDNELJ, out var value))
		{
			Animator componentInChildren = value.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger("Play");
			}
		}
	}

	public void PABOFCGHKCI(HNOIJIAPLAD PLIAKPIMEOB, MICJOAPKCJA EOIBBLGHGIA, HLACNAGOBOE BKAAJALFCPE)
	{
		IReadOnlyList<LMCGCNEBIEH> readOnlyList = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL.EHHKJHOGEEC;
		Singleton<OGNDAJIEOHA>.Instance.DCPOKIOEPFN = 0;
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH) || FPBFKNMHPJF.HJDOGMMOIGF == null)
		{
			return;
		}
		List<PHKICOOEBGF> list = new List<PHKICOOEBGF>();
		int num = 0;
		foreach (KeyValuePair<uint, JFDMGCFOLLO> item in ((IEnumerable<KeyValuePair<uint, JFDMGCFOLLO>>)FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF).OrderBy((Func<KeyValuePair<uint, JFDMGCFOLLO>, int>)((KeyValuePair<uint, JFDMGCFOLLO> x) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: ldloc 138 (out-of-bounds)*/;
			/*Error near IL_0009: Not a type handle*/;
		})))
		{
			if (item.Key != 0 && item.Value.NDLCNIDOGAJ > 0)
			{
				uint oGCDMPENHOI = (uint)readOnlyList.get_Item(num).OGCDMPENHOI;
				PHKICOOEBGF pHKICOOEBGF = new PHKICOOEBGF();
				pHKICOOEBGF.KOPEKKOAHAD = item.Key;
				pHKICOOEBGF.ALHBKKJKIEO = oGCDMPENHOI;
				pHKICOOEBGF.FJLPDJOIEAI = 0uL;
				list.Add(pHKICOOEBGF);
				num++;
			}
		}
		iIOGOAAHIJH.GFBJDEKKDBF.DJIOFOCGBIM(list, null);
		UnityEngine.Object.Destroy(MJNABBIINCN(), 10f);
	}

	private GameObject MJNABBIINCN()
	{
		GameObject gameObject = new GameObject("TempDzCamera");
		CinemachineVirtualCamera cinemachineVirtualCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
		Transform transform = NKKIJGDCLGA.NKAPEHMHMDB.transform;
		Transform transform2 = cinemachineVirtualCamera.transform;
		transform2.position = transform.position;
		transform2.rotation = transform.rotation;
		cinemachineVirtualCamera.Priority = 0;
		return gameObject;
	}
}
