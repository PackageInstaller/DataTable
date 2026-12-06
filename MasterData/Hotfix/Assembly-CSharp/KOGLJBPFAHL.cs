using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Animancer;
using GF.DarKov;
using UnityEngine;

public class KOGLJBPFAHL : BOKNLBMHDEO, JCMIIHNGEBA, KHGLMFEDMKD
{
	private sealed class BEEGHNKBLCH
	{
		public int NCPLFLNMNFD;

		public int KMIFOEEJEJI;

		public bool AJBOBEGKBAA;

		public BEEGHNKBLCH()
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
	private sealed class HEOHIJGNOBJ
	{
		public KOGLJBPFAHL _003C_003E4__this;

		public DLNOAAOKMDC slot;

		internal void FEHKHEHEMHH()
		{
			_003C_003E4__this.NDBMGLCHJDE(slot);
		}

		public HEOHIJGNOBJ()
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
	private sealed class MEANGACCFDE
	{
		public int token;

		public KOGLJBPFAHL _003C_003E4__this;

		public int playOnStandLayerIndex;

		public Action onEnd;

		public MEANGACCFDE()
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

		internal void LDFBADOOKDG()
		{
			if (token == _003C_003E4__this.DECKOIAFMIA)
			{
				_003C_003E4__this.IMKDADMAAFJ(playOnStandLayerIndex, 0f, _003C_003E4__this.LOIMGECCOHP);
				_003C_003E4__this.OLONOJLFKNH(playOnStandLayerIndex, LAOEMGDJNJG: true);
				onEnd?.Invoke();
			}
		}
	}

	private Dictionary<int, DLNOAAOKMDC> EJGJHFFEOMB = new Dictionary<int, DLNOAAOKMDC>();

	private global::GENBBHIBOKB<EADPGMDHEOC> NMEAGIIDMOE = new global::GENBBHIBOKB<EADPGMDHEOC>();

	private readonly Dictionary<int, BEEGHNKBLCH> BGPCLHCGJGM = new Dictionary<int, BEEGHNKBLCH>();

	private readonly Dictionary<int, int> NEFLLNKILNG = new Dictionary<int, int>();

	private bool NPJLLDJKAJE;

	private readonly List<int> ELEBKMDNKII = new List<int>();

	private int DECKOIAFMIA;

	private float LOIMGECCOHP = 0.1f;

	private List<DLNOAAOKMDC> IPAAKBHLPJC;

	private readonly IGODJLDHEJD LOBDBIIBCOG = new IGODJLDHEJD();

	public static Action<NOIBENINIII, string, string, int, bool> FILIEDPEIFD;

	public static Action<NOIBENINIII, int, float, float> FINHBOFMBKJ;

	private readonly Dictionary<int, float> IDINBGCJNKO = new Dictionary<int, float>();

	private readonly Dictionary<string, (Transform target, float weight, int priority)> JIGICNHAFFP = new Dictionary<string, (Transform, float, int)>();

	private bool DCDLKHFECLA;

	private float CCKHCDELPPB;

	private float CNFMFHGKNAO;

	private float NHCCJBPMDAI;

	private float AKBCKHNLFBN;

	private Transform ENJIGGLGEBO;

	private bool IFBEEAKALCD;

	public float LDJMHOLPGHF()
	{
		return DNCPDCJEAIG?.KEKHHLLMHOM?.LDJMHOLPGHF() ?? 90f;
	}

	private void PNPGAEMFCKN()
	{
		if (BGPCLHCGJGM.Count == 0)
		{
			return;
		}
		ELEBKMDNKII.Clear();
		foreach (int key in BGPCLHCGJGM.Keys)
		{
			ELEBKMDNKII.Add(key);
		}
		foreach (int item in ELEBKMDNKII)
		{
			OLONOJLFKNH(item, LAOEMGDJNJG: false);
		}
		ELEBKMDNKII.Clear();
		NEFLLNKILNG.Clear();
	}

	private void NOLOHKKKDAO(float PHLIBECGKMO)
	{
		DNCPDCJEAIG.KEKHHLLMHOM?.NOLOHKKKDAO(PHLIBECGKMO);
	}

	public AnimancerState DHFCMGIEMFE(int DBCJOJGIAGB)
	{
		if (!EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value) || value == null)
		{
			return null;
		}
		return value.KBMLLCBMLHJ;
	}

	private void AMAPEKOIFOG(float MKLGCENPBKL = 0f)
	{
		BAGDELDIAIK bAGDELDIAIK = DNCPDCJEAIG.KEKHHLLMHOM;
		if (IHCADKBODMB())
		{
			DCDLKHFECLA = false;
			bAGDELDIAIK?.EOGLJOCOBFI(null, 0f);
			return;
		}
		if (JIGICNHAFFP.Count == 0)
		{
			if (MKLGCENPBKL == 0f || NMEAGIIDMOE.PKHLIKAKGGE())
			{
				DCDLKHFECLA = false;
				bAGDELDIAIK?.EOGLJOCOBFI(null, 0f);
				return;
			}
			DCDLKHFECLA = true;
			AKBCKHNLFBN = 0f;
			CCKHCDELPPB = MKLGCENPBKL;
			CNFMFHGKNAO = bAGDELDIAIK?.CMDIACBBIOE() ?? 0f;
			NHCCJBPMDAI = 0f;
			ENJIGGLGEBO = null;
			return;
		}
		int num = int.MinValue;
		float num2 = 0f;
		Transform transform = null;
		foreach (var value in JIGICNHAFFP.Values)
		{
			if (value.priority > num || (value.priority == num && value.weight > num2))
			{
				num = value.priority;
				num2 = value.weight;
				(transform, _, _) = value;
			}
		}
		if (MKLGCENPBKL == 0f || NMEAGIIDMOE.PKHLIKAKGGE())
		{
			DCDLKHFECLA = false;
			bAGDELDIAIK?.EOGLJOCOBFI(transform, num2);
			return;
		}
		DCDLKHFECLA = true;
		AKBCKHNLFBN = 0f;
		CCKHCDELPPB = MKLGCENPBKL;
		CNFMFHGKNAO = bAGDELDIAIK?.CMDIACBBIOE() ?? 0f;
		NHCCJBPMDAI = num2;
		if (bAGDELDIAIK?.AGBACAFLFOM() == null)
		{
			bAGDELDIAIK?.DGAKLECOLCM(transform);
		}
		ENJIGGLGEBO = transform;
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		AMAPEKOIFOG();
		LOBDBIIBCOG.IDCLDOIEKIK(IPAAKBHLPJC?.Count ?? (-1));
		NPJLLDJKAJE = true;
		try
		{
			CBEMDIBLIEL(IPAAKBHLPJC, DBCBPJJJOCI: true);
			MMHHBGFPHOE();
		}
		finally
		{
			NPJLLDJKAJE = false;
		}
		IPAAKBHLPJC = null;
	}

	public AnimancerState PADJHECFOCO(string LOFOELMBDBM, int DBCJOJGIAGB, float IKALFBEIPAJ, Action AAFICHJBFAP, NNPGLAJLNAD AGFOOEIJDHF = null, float GMLNMKJCLGK = 1f, bool LNHDGAIDPAK = false)
	{
		HEOHIJGNOBJ CS_0024_003C_003E8__locals6 = new HEOHIJGNOBJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (DBCJOJGIAGB == 0 && LOFOELMBDBM != "Idle")
		{
			IODPEIJDMJP();
		}
		BAGDELDIAIK bAGDELDIAIK = DNCPDCJEAIG.KEKHHLLMHOM;
		if (bAGDELDIAIK == null)
		{
			LOBDBIIBCOG.PFILAKBBOHH(LOFOELMBDBM);
			AAFICHJBFAP?.Invoke();
			if (IAFIIOHONGP.MKAAGLIIIPI(string.Concat(new object[4]
			{
				"AnimancerComp.CtrlNull:",
				DNCPDCJEAIG.MAOHHLJACDI.EOOGFICNNAN,
				":",
				LOFOELMBDBM
			})))
			{
				Debug.LogWarning($"AnimancerCtrl is null, Entity:{DNCPDCJEAIG.MAOHHLJACDI.EOOGFICNNAN},{DNCPDCJEAIG.MAOHHLJACDI.DECAHODEMEC}, tag:{LOFOELMBDBM}");
			}
			return null;
		}
		AnimancerState animancerState = bAGDELDIAIK.EFLNMFNCJEM(LOFOELMBDBM, DBCJOJGIAGB);
		if (animancerState == null)
		{
			AAFICHJBFAP?.Invoke();
			return null;
		}
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value) && value != null)
		{
			value.OFELCHAIOGD = null;
			value.LCLHGKHENJM = true;
		}
		if (!LNHDGAIDPAK && (DBCJOJGIAGB != JAGPOLBBEMD() || IKALFBEIPAJ <= 0f))
		{
			IKALFBEIPAJ = bAGDELDIAIK.EPKAICDLDAG(value?.MOLMKCBPIAH ?? string.Empty, LOFOELMBDBM, DBCJOJGIAGB);
		}
		DJAOPEJKEAC dJAOPEJKEAC = AGFOOEIJDHF as DJAOPEJKEAC;
		AnimancerState animancerState2 = DLFOGCDKEJC(value, LOFOELMBDBM, dJAOPEJKEAC, DBCJOJGIAGB, IKALFBEIPAJ, animancerState);
		bool num = animancerState2 != null && dJAOPEJKEAC.OEOKDJBPJEO == animancerState && animancerState.Layer == animancerState2.Layer && animancerState.IsPlaying && animancerState.EffectiveWeight > 0f && animancerState.TargetWeight == 0f;
		AnimancerState animancerState3 = bAGDELDIAIK.PADJHECFOCO(animancerState, DBCJOJGIAGB, IKALFBEIPAJ);
		bAGDELDIAIK.OPLJPAHDFBI(DBCJOJGIAGB, LOFOELMBDBM, animancerState3);
		if (!(num & (animancerState3 == animancerState)))
		{
			animancerState3.Time = 0f;
		}
		if (dJAOPEJKEAC != null && DBCJOJGIAGB == 0)
		{
			dJAOPEJKEAC.OEOKDJBPJEO = animancerState2;
		}
		animancerState3.Speed = GMLNMKJCLGK;
		CS_0024_003C_003E8__locals6.slot = new DLNOAAOKMDC
		{
			MOLMKCBPIAH = LOFOELMBDBM,
			OBELIANFOBH = DBCJOJGIAGB,
			KBMLLCBMLHJ = animancerState3,
			OFELCHAIOGD = AAFICHJBFAP,
			JENMMJFKBCO = GMLNMKJCLGK,
			NIKGCPNDMIK = false,
			HKBKMKOIBMD = 1f,
			GIHKAGKCKEL = AGFOOEIJDHF,
			LCLHGKHENJM = false,
			DOOJEEHMCAA = animancerState3.IsLooping,
			MMADCEGHFOK = animancerState3.Length,
			IEFDKAJHLFM = 0f
		};
		EJGJHFFEOMB.set_Item(DBCJOJGIAGB, CS_0024_003C_003E8__locals6.slot);
		FCLJMIFJFJG(DBCJOJGIAGB, LOFOELMBDBM, NPJLLDJKAJE);
		if (CS_0024_003C_003E8__locals6.slot.DOOJEEHMCAA)
		{
			if (AAFICHJBFAP != null)
			{
				if (IAFIIOHONGP.MKAAGLIIIPI("AnimancerComp.LoopOnEnd:" + LOFOELMBDBM + ":" + AGFOOEIJDHF?.GetType().Name))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[AnimancerComp] 循环动画 {LOFOELMBDBM} 传入了 OnEnd 回调,回调永远不会触发,请检查业务逻辑。layer={DBCJOJGIAGB} owner={AGFOOEIJDHF?.GetType().Name}");
				}
				AAFICHJBFAP();
			}
		}
		else
		{
			animancerState3.Events.OnEnd = () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.NDBMGLCHJDE(CS_0024_003C_003E8__locals6.slot);
			};
		}
		return animancerState3;
	}

	public AnimancerState EFLNMFNCJEM(string LOFOELMBDBM, int DBCJOJGIAGB = 0)
	{
		return DNCPDCJEAIG.KEKHHLLMHOM?.EFLNMFNCJEM(LOFOELMBDBM, DBCJOJGIAGB);
	}

	private void EIACHAEDMIJ(int CNDABLFPLBP)
	{
		if (CNDABLFPLBP != 0 && !KLBNPHNIILP())
		{
			if (CNDABLFPLBP == -1)
			{
				CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(CNDABLFPLBP, JHHBAAEDGIG());
			}
		}
	}

	public void CBEMDIBLIEL(List<DLNOAAOKMDC> AEHOBKJIEPP, bool DBCBPJJJOCI = false)
	{
		if (AEHOBKJIEPP == null)
		{
			return;
		}
		bool flag = false;
		foreach (DLNOAAOKMDC item in AEHOBKJIEPP)
		{
			if ((item.GIHKAGKCKEL != null && !item.GIHKAGKCKEL.DEKFDKHELHK) || item.HKBKMKOIBMD == 0f || (DBCBPJJJOCI && EJGJHFFEOMB.ContainsKey(item.OBELIANFOBH)))
			{
				continue;
			}
			Action aAFICHJBFAP = (item.LCLHGKHENJM ? null : item.OFELCHAIOGD);
			if (PADJHECFOCO(item.MOLMKCBPIAH, item.OBELIANFOBH, 0f, aAFICHJBFAP, item.GIHKAGKCKEL, 1f, LNHDGAIDPAK: true) != null)
			{
				CAHHANAPPPC(item.FJGEBJEBPJG, item.OBELIANFOBH);
				BOCLKFPEKMF(item.JENMMJFKBCO, item.OBELIANFOBH);
				if (item.NIKGCPNDMIK)
				{
					CJINIBIHACP(item.ENNINBPAAFH, item.CGCICPBMEFE, item.OBELIANFOBH);
				}
				KIEMPIFANIN(item.OBELIANFOBH, item.HKBKMKOIBMD);
				flag = true;
			}
		}
		if (flag)
		{
			NOLOHKKKDAO(0f);
		}
	}

	private GameObject JHHBAAEDGIG()
	{
		return DNCPDCJEAIG?.KEKHHLLMHOM?.PHFPEFBMCHL();
	}

	private void CAHHANAPPPC(float LMPKNNDBFFF, int DBCJOJGIAGB = 0)
	{
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			value.KBMLLCBMLHJ.Time = LMPKNNDBFFF;
		}
	}

	private void OHDFHLGHBKB(float PHLIBECGKMO)
	{
		if (ANONFFFAHIH.EJCBMNDMHIE || EJGJHFFEOMB.Count == 0)
		{
			return;
		}
		ELEBKMDNKII.Clear();
		foreach (KeyValuePair<int, DLNOAAOKMDC> item in EJGJHFFEOMB)
		{
			DLNOAAOKMDC value = item.Value;
			if (value != null && !value.LCLHGKHENJM && !value.DOOJEEHMCAA && value.KBMLLCBMLHJ != null)
			{
				value.IEFDKAJHLFM += PHLIBECGKMO;
				bool flag = value.KBMLLCBMLHJ.NormalizedTime >= 1f;
				bool flag2 = value.HKBKMKOIBMD <= 0.001f && value.MMADCEGHFOK > 0f && value.IEFDKAJHLFM >= value.MMADCEGHFOK;
				bool flag3 = value.MMADCEGHFOK > 0f && value.IEFDKAJHLFM > value.MMADCEGHFOK * 2f + 0.5f;
				if (flag | flag2 | flag3)
				{
					ELEBKMDNKII.Add(item.Key);
				}
			}
		}
		for (int i = 0; i < ELEBKMDNKII.Count; i++)
		{
			if (EJGJHFFEOMB.TryGetValue(ELEBKMDNKII.get_Item(i), out var value2) && value2 != null && !value2.LCLHGKHENJM)
			{
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AnimFallback))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[AnimancerComp] 兜底派发 OnEnd: clip={value2.MOLMKCBPIAH} layer={value2.OBELIANFOBH} elapsed={value2.IEFDKAJHLFM:F2} expected={value2.MMADCEGHFOK:F2} weight={value2.HKBKMKOIBMD:F2} normalizedTime={((value2.KBMLLCBMLHJ != null) ? value2.KBMLLCBMLHJ.NormalizedTime : (-1f)):F2}");
				}
				NDBMGLCHJDE(value2);
			}
		}
	}

	public List<DLNOAAOKMDC> NJJELEDJDEP()
	{
		List<DLNOAAOKMDC> list = new List<DLNOAAOKMDC>();
		foreach (KeyValuePair<int, DLNOAAOKMDC> item in EJGJHFFEOMB)
		{
			DLNOAAOKMDC value = item.Value;
			if (value.HKBKMKOIBMD != 0f && value.KBMLLCBMLHJ != null)
			{
				value.FJGEBJEBPJG = value.KBMLLCBMLHJ.Time;
				list.Add(value);
			}
		}
		return list;
	}

	public override void LPGHBBNLIFA()
	{
	}

	public string IMDILDAHFMA(int DBCJOJGIAGB)
	{
		if (!EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			return null;
		}
		return value.MOLMKCBPIAH;
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		bool flag = IHCADKBODMB();
		if (flag != IFBEEAKALCD)
		{
			IFBEEAKALCD = flag;
			AMAPEKOIFOG();
		}
		if (DCDLKHFECLA)
		{
			AKBCKHNLFBN += PHLIBECGKMO;
			float hKBKMKOIBMD = Mathf.Lerp(CNFMFHGKNAO, NHCCJBPMDAI, AKBCKHNLFBN / CCKHCDELPPB);
			BAGDELDIAIK bAGDELDIAIK = DNCPDCJEAIG.KEKHHLLMHOM;
			bAGDELDIAIK.NLELBNMIHBO(hKBKMKOIBMD);
			if (AKBCKHNLFBN > CCKHCDELPPB)
			{
				DCDLKHFECLA = false;
				bAGDELDIAIK.DGAKLECOLCM(ENJIGGLGEBO);
			}
		}
		OHDFHLGHBKB(PHLIBECGKMO);
		LOBDBIIBCOG.OKLKJLAPMGP(this, DNCPDCJEAIG, PHLIBECGKMO);
	}

	private void MMHHBGFPHOE()
	{
		if (!EJGJHFFEOMB.ContainsKey(0))
		{
			AnimancerClipsConfig animancerClipsConfig = DNCPDCJEAIG.KEKHHLLMHOM?.LCDCAKOGPLK;
			if (!(animancerClipsConfig == null) && animancerClipsConfig.HBILGNGBCIP("Idle", out var PLDNADKNAIA) && PLDNADKNAIA != null && PADJHECFOCO("Idle", 0, 0f, null, null, 1f, LNHDGAIDPAK: true) != null)
			{
				NOLOHKKKDAO(0f);
			}
		}
	}

	private void KABOPCLELPM(int DBCJOJGIAGB, float MBBDJOCMEHA)
	{
		float num = (IDINBGCJNKO.TryGetValue(DBCJOJGIAGB, out var value) ? value : 0f);
		IDINBGCJNKO.set_Item(DBCJOJGIAGB, MBBDJOCMEHA);
		if (!Mathf.Approximately(num, MBBDJOCMEHA))
		{
			FINHBOFMBKJ?.Invoke(DNCPDCJEAIG?.MAOHHLJACDI, DBCJOJGIAGB, num, MBBDJOCMEHA);
		}
	}

	public bool NBAAPJNMLMN(string LOFOELMBDBM, float MCHCBNJDIDL = 0.05f, float LECKKOBJBPK = 0.1f, Action AAFICHJBFAP = null, NNPGLAJLNAD AGFOOEIJDHF = null)
	{
		MEANGACCFDE CS_0024_003C_003E8__locals14 = new MEANGACCFDE();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.onEnd = AAFICHJBFAP;
		if (NMEAGIIDMOE.PKHLIKAKGGE() || !PMOKEKCOPBE("Idle"))
		{
			return false;
		}
		CS_0024_003C_003E8__locals14.playOnStandLayerIndex = JAGPOLBBEMD();
		CS_0024_003C_003E8__locals14.token = ++DECKOIAFMIA;
		LOIMGECCOHP = Mathf.Max(0f, LECKKOBJBPK);
		AnimancerState animancerState = PADJHECFOCO(LOFOELMBDBM, CS_0024_003C_003E8__locals14.playOnStandLayerIndex, Mathf.Max(0f, MCHCBNJDIDL), () =>
		{
			if (CS_0024_003C_003E8__locals14.token == CS_0024_003C_003E8__locals14._003C_003E4__this.DECKOIAFMIA)
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.IMKDADMAAFJ(CS_0024_003C_003E8__locals14.playOnStandLayerIndex, 0f, CS_0024_003C_003E8__locals14._003C_003E4__this.LOIMGECCOHP);
				CS_0024_003C_003E8__locals14._003C_003E4__this.OLONOJLFKNH(CS_0024_003C_003E8__locals14.playOnStandLayerIndex, LAOEMGDJNJG: true);
				CS_0024_003C_003E8__locals14.onEnd?.Invoke();
			}
		}, AGFOOEIJDHF);
		if (animancerState == null || animancerState.IsLooping)
		{
			IODPEIJDMJP(EGJMJPGDGIL: true);
			return false;
		}
		IMKDADMAAFJ(CS_0024_003C_003E8__locals14.playOnStandLayerIndex, 1f, Mathf.Max(0f, MCHCBNJDIDL));
		return true;
	}

	public void CJINIBIHACP(AnimancerState DCNCKLOKFJM, float EHEKDAOOAGP, float HGMIDAMLHCH = 0f)
	{
		if (DCNCKLOKFJM == null)
		{
			return;
		}
		foreach (DLNOAAOKMDC value in EJGJHFFEOMB.Values)
		{
			if (value.KBMLLCBMLHJ == DCNCKLOKFJM)
			{
				value.NIKGCPNDMIK = true;
				value.ENNINBPAAFH = EHEKDAOOAGP;
				value.CGCICPBMEFE = HGMIDAMLHCH;
				if (DCNCKLOKFJM is MixerState<float> mixerState)
				{
					mixerState.Parameter = EHEKDAOOAGP;
				}
				else if (DCNCKLOKFJM is MixerState<Vector2> mixerState2)
				{
					mixerState2.Parameter = new Vector2(EHEKDAOOAGP, HGMIDAMLHCH);
				}
				break;
			}
		}
	}

	public void CFGJOCOGOOL(EADPGMDHEOC BEBCEMLEODP)
	{
		NMEAGIIDMOE.HHMAJHLPDKB(BEBCEMLEODP);
		IODPEIJDMJP(EGJMJPGDGIL: true);
		foreach (KeyValuePair<int, DLNOAAOKMDC> item in EJGJHFFEOMB)
		{
			if (item.Key != 0)
			{
				KIEMPIFANIN(item.Key, 0f);
				item.Value.HKBKMKOIBMD = 0f;
			}
		}
		DCDLKHFECLA = false;
		AMAPEKOIFOG();
	}

	public void IMKDADMAAFJ(int DBCJOJGIAGB, float HKBKMKOIBMD, float IKALFBEIPAJ)
	{
		if (NMEAGIIDMOE.PKHLIKAKGGE())
		{
			KIEMPIFANIN(DBCJOJGIAGB, HKBKMKOIBMD);
			return;
		}
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			value.HKBKMKOIBMD = HKBKMKOIBMD;
		}
		DNCPDCJEAIG.KEKHHLLMHOM?.IMKDADMAAFJ(DBCJOJGIAGB, HKBKMKOIBMD, IKALFBEIPAJ);
		KABOPCLELPM(DBCJOJGIAGB, HKBKMKOIBMD);
	}

	public void CCJBKIFNNGC(EADPGMDHEOC BEBCEMLEODP)
	{
		NMEAGIIDMOE.DDFFPKBKAHM(BEBCEMLEODP);
		AMAPEKOIFOG();
	}

	public void CLLKJOLDFEE(string JJHIEGJDPCP, float MKLGCENPBKL = 0f)
	{
		if (JIGICNHAFFP.Remove(JJHIEGJDPCP))
		{
			AMAPEKOIFOG(MKLGCENPBKL);
		}
	}

	public void DGDOKEJAEMN(string JJHIEGJDPCP, Transform IEELGIJIDAL, float HKBKMKOIBMD, float MKLGCENPBKL = 0f, int OFEAMDIDEMG = 0)
	{
		if (IEELGIJIDAL == null)
		{
			CLLKJOLDFEE(JJHIEGJDPCP, MKLGCENPBKL);
			return;
		}
		if (HKBKMKOIBMD <= 0f && OFEAMDIDEMG <= 0)
		{
			CLLKJOLDFEE(JJHIEGJDPCP, MKLGCENPBKL);
			return;
		}
		JIGICNHAFFP.set_Item(JJHIEGJDPCP, (IEELGIJIDAL, HKBKMKOIBMD, OFEAMDIDEMG));
		AMAPEKOIFOG(MKLGCENPBKL);
	}

	public void CJINIBIHACP(float EHEKDAOOAGP, float HGMIDAMLHCH, int DBCJOJGIAGB)
	{
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			value.NIKGCPNDMIK = true;
			value.ENNINBPAAFH = EHEKDAOOAGP;
			value.CGCICPBMEFE = HGMIDAMLHCH;
			AnimancerState kBMLLCBMLHJ = value.KBMLLCBMLHJ;
			if (kBMLLCBMLHJ is MixerState<float> mixerState)
			{
				mixerState.Parameter = EHEKDAOOAGP;
			}
			else if (kBMLLCBMLHJ is MixerState<Vector2> mixerState2)
			{
				mixerState2.Parameter = new Vector2(EHEKDAOOAGP, HGMIDAMLHCH);
			}
		}
	}

	private bool KLBNPHNIILP()
	{
		KLEJAKJNEKA dNCPDCJEAIG = DNCPDCJEAIG;
		if (dNCPDCJEAIG == null)
		{
			return false;
		}
		return dNCPDCJEAIG.KEKHHLLMHOM?.OGBOMMBNFME() == true;
	}

	private void BBJIOOGGCGO(BEEGHNKBLCH GPFGOBALKKM)
	{
		if (GPFGOBALKKM.NCPLFLNMNFD == -1)
		{
			EIACHAEDMIJ(GPFGOBALKKM.NCPLFLNMNFD);
		}
		else if (GPFGOBALKKM.NCPLFLNMNFD > 0 && !KLBNPHNIILP())
		{
			if (NEFLLNKILNG.TryGetValue(GPFGOBALKKM.NCPLFLNMNFD, out var value))
			{
				NEFLLNKILNG.set_Item(GPFGOBALKKM.NCPLFLNMNFD, value + 1);
			}
			else
			{
				NEFLLNKILNG.set_Item(GPFGOBALKKM.NCPLFLNMNFD, 1);
				CGBMGEDJEOK.GIHGGCIHBLK(GPFGOBALKKM.NCPLFLNMNFD, JHHBAAEDGIG());
			}
			GPFGOBALKKM.AJBOBEGKBAA = true;
		}
	}

	private void FCLJMIFJFJG(int DBCJOJGIAGB, string BJJOMCGHLOM, bool JEAMADAEBLG)
	{
		OLONOJLFKNH(DBCJOJGIAGB, !JEAMADAEBLG);
		BAGDELDIAIK bAGDELDIAIK = DNCPDCJEAIG?.KEKHHLLMHOM;
		if (bAGDELDIAIK != null && bAGDELDIAIK.LMOAPHHMOAK(BJJOMCGHLOM, out var KFLOCINDAAA) && KFLOCINDAAA != null)
		{
			BEEGHNKBLCH bEEGHNKBLCH = new BEEGHNKBLCH
			{
				NCPLFLNMNFD = KFLOCINDAAA.LoopAudioID,
				KMIFOEEJEJI = KFLOCINDAAA.ExitAudioID
			};
			BGPCLHCGJGM.set_Item(DBCJOJGIAGB, bEEGHNKBLCH);
			if (!JEAMADAEBLG)
			{
				EIACHAEDMIJ(KFLOCINDAAA.EnterAudioID);
			}
			BBJIOOGGCGO(bEEGHNKBLCH);
		}
	}

	public float BGEGKEHMHHO()
	{
		return DNCPDCJEAIG?.KEKHHLLMHOM?.BGEGKEHMHHO() ?? 90f;
	}

	public void BOCLKFPEKMF(float GMLNMKJCLGK, int DBCJOJGIAGB = 0)
	{
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			value.JENMMJFKBCO = GMLNMKJCLGK;
			value.KBMLLCBMLHJ.Speed = GMLNMKJCLGK;
		}
	}

	private void NDBMGLCHJDE(DLNOAAOKMDC LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG != null && !LIIAEDJDEMG.LCLHGKHENJM)
		{
			LIIAEDJDEMG.LCLHGKHENJM = true;
			Action oFELCHAIOGD = LIIAEDJDEMG.OFELCHAIOGD;
			LIIAEDJDEMG.OFELCHAIOGD = null;
			string text = ((LIIAEDJDEMG.GIHKAGKCKEL != null) ? LIIAEDJDEMG.GIHKAGKCKEL.GetType().Name : null);
			try
			{
				oFELCHAIOGD?.Invoke();
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[AnimancerComp] OnEnd 回调异常: action={text} clip={LIIAEDJDEMG.MOLMKCBPIAH} layer={LIIAEDJDEMG.OBELIANFOBH} ex={ex}");
			}
			FILIEDPEIFD?.Invoke(DNCPDCJEAIG?.MAOHHLJACDI, text, LIIAEDJDEMG.MOLMKCBPIAH, LIIAEDJDEMG.OBELIANFOBH, arg5: true);
		}
	}

	public float AMBHEKNMBLJ(string LOFOELMBDBM)
	{
		return DNCPDCJEAIG.KEKHHLLMHOM?.AMBHEKNMBLJ(LOFOELMBDBM) ?? 0f;
	}

	private AnimancerState DLFOGCDKEJC(DLNOAAOKMDC AEPJJGGOCLM, string IFDEAIIDBKG, DJAOPEJKEAC AGFOOEIJDHF, int MOOIAKONNFG, float IKALFBEIPAJ, AnimancerState IEELGIJIDAL)
	{
		if (MOOIAKONNFG != 0 || IKALFBEIPAJ <= 0f || NPJLLDJKAJE || AGFOOEIJDHF == null || AEPJJGGOCLM == null || AEPJJGGOCLM.GIHKAGKCKEL != AGFOOEIJDHF || !DNCPDCJEAIG.MAOHHLJACDI.BINOPALHLCI || !DNCPDCJEAIG.MAOHHLJACDI.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("IsMove"))
		{
			return null;
		}
		bool num = (AEPJJGGOCLM.MOLMKCBPIAH == "HipWalk" && IFDEAIIDBKG == "SlowlyWalk") || (AEPJJGGOCLM.MOLMKCBPIAH == "SlowlyWalk" && IFDEAIIDBKG == "HipWalk");
		AnimancerState kBMLLCBMLHJ = AEPJJGGOCLM.KBMLLCBMLHJ;
		if (!num || !(kBMLLCBMLHJ is MixerState<Vector2>) || !(IEELGIJIDAL is MixerState<Vector2>) || !kBMLLCBMLHJ.IsValid || !IEELGIJIDAL.IsValid || !kBMLLCBMLHJ.IsPlaying || kBMLLCBMLHJ.Layer?.CurrentState != kBMLLCBMLHJ || !kBMLLCBMLHJ.IsLooping || !IEELGIJIDAL.IsLooping)
		{
			return null;
		}
		return kBMLLCBMLHJ;
	}

	private bool PMOKEKCOPBE(string MCIGEDGMPKK)
	{
		if (EJGJHFFEOMB.TryGetValue(0, out var value) && value != null)
		{
			return value.MOLMKCBPIAH == MCIGEDGMPKK;
		}
		return false;
	}

	public void BOCLKFPEKMF(AnimancerState DCNCKLOKFJM, float GMLNMKJCLGK)
	{
		if (DCNCKLOKFJM == null)
		{
			return;
		}
		foreach (DLNOAAOKMDC value in EJGJHFFEOMB.Values)
		{
			if (value.KBMLLCBMLHJ == DCNCKLOKFJM)
			{
				value.JENMMJFKBCO = GMLNMKJCLGK;
				value.KBMLLCBMLHJ.Speed = GMLNMKJCLGK;
				break;
			}
		}
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		PNPGAEMFCKN();
		DCDLKHFECLA = false;
		DNCPDCJEAIG.KEKHHLLMHOM?.EOGLJOCOBFI(null, 0f);
		IODPEIJDMJP(EGJMJPGDGIL: true);
		ELEBKMDNKII.Clear();
		foreach (KeyValuePair<int, DLNOAAOKMDC> item in EJGJHFFEOMB)
		{
			ELEBKMDNKII.Add(item.Key);
		}
		foreach (int item2 in ELEBKMDNKII)
		{
			if (EJGJHFFEOMB.TryGetValue(item2, out var value) && value != null && !value.LCLHGKHENJM)
			{
				NDBMGLCHJDE(value);
			}
		}
		IPAAKBHLPJC = NJJELEDJDEP();
		LOBDBIIBCOG.GACDMHLOJED(IPAAKBHLPJC.Count);
		foreach (KeyValuePair<int, DLNOAAOKMDC> item3 in EJGJHFFEOMB)
		{
			AnimancerState animancerState = item3.Value?.KBMLLCBMLHJ;
			if (animancerState != null && animancerState.HasEvents)
			{
				animancerState.Events.OnEnd = null;
			}
		}
		ELEBKMDNKII.Clear();
		EJGJHFFEOMB.Clear();
		IDINBGCJNKO.Clear();
	}

	public int JAGPOLBBEMD()
	{
		return DNCPDCJEAIG?.KEKHHLLMHOM?.JAGPOLBBEMD() ?? 3;
	}

	public float GFLIIJJKJKH(int DBCJOJGIAGB)
	{
		if (!IDINBGCJNKO.TryGetValue(DBCJOJGIAGB, out var value))
		{
			return 0f;
		}
		return value;
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void GMHDPHPADKK(BEEGHNKBLCH GPFGOBALKKM)
	{
		if (!GPFGOBALKKM.AJBOBEGKBAA || GPFGOBALKKM.NCPLFLNMNFD <= 0)
		{
			return;
		}
		GPFGOBALKKM.AJBOBEGKBAA = false;
		if (!NEFLLNKILNG.TryGetValue(GPFGOBALKKM.NCPLFLNMNFD, out var value) || value <= 1)
		{
			NEFLLNKILNG.Remove(GPFGOBALKKM.NCPLFLNMNFD);
			if (CGBMGEDJEOK.BIGFBIMBBLH(GPFGOBALKKM.NCPLFLNMNFD, out var HEBLKCKHGKI, out var _, JJILELKKDLH: false))
			{
				CGBMGEDJEOK.MIIEONNGKPC(HEBLKCKHGKI, JHHBAAEDGIG());
			}
		}
		else
		{
			NEFLLNKILNG.set_Item(GPFGOBALKKM.NCPLFLNMNFD, value - 1);
		}
	}

	private bool IHCADKBODMB()
	{
		return (DNCPDCJEAIG?.MAOHHLJACDI?.JOHAFKBDFPB)?.LBIIOCDFILL() ?? false;
	}

	public string LEPJIOBAONH(int DBCJOJGIAGB)
	{
		if (!EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value) || value == null)
		{
			return null;
		}
		AnimancerState kBMLLCBMLHJ = value.KBMLLCBMLHJ;
		float num = kBMLLCBMLHJ?.Speed ?? 0f;
		float num2 = kBMLLCBMLHJ?.NormalizedTime ?? 0f;
		float num3 = kBMLLCBMLHJ?.Length ?? 0f;
		return "clip=" + value.MOLMKCBPIAH + " spd=" + num.ToString("F2") + "/" + value.JENMMJFKBCO.ToString("F2") + " nt=" + num2.ToString("F2") + " len=" + num3.ToString("F2") + " loop=" + (value.DOOJEEHMCAA ? 1 : 0) + " cb=" + ((!value.LCLHGKHENJM && value.OFELCHAIOGD != null) ? 1 : 0);
	}

	private void IODPEIJDMJP(bool EGJMJPGDGIL = false)
	{
		DECKOIAFMIA++;
		int dBCJOJGIAGB = JAGPOLBBEMD();
		if (EGJMJPGDGIL)
		{
			KIEMPIFANIN(dBCJOJGIAGB, 0f);
		}
		else
		{
			IMKDADMAAFJ(dBCJOJGIAGB, 0f, LOIMGECCOHP);
		}
		OLONOJLFKNH(dBCJOJGIAGB, LAOEMGDJNJG: true);
	}

	private void OLONOJLFKNH(int DBCJOJGIAGB, bool LAOEMGDJNJG)
	{
		if (BGPCLHCGJGM.TryGetValue(DBCJOJGIAGB, out var value) && value != null)
		{
			BGPCLHCGJGM.Remove(DBCJOJGIAGB);
			if (LAOEMGDJNJG)
			{
				EIACHAEDMIJ(value.KMIFOEEJEJI);
			}
			GMHDPHPADKK(value);
		}
	}

	public void KIEMPIFANIN(int DBCJOJGIAGB, float HKBKMKOIBMD)
	{
		if (EJGJHFFEOMB.TryGetValue(DBCJOJGIAGB, out var value))
		{
			value.HKBKMKOIBMD = HKBKMKOIBMD;
		}
		DNCPDCJEAIG.KEKHHLLMHOM?.KIEMPIFANIN(DBCJOJGIAGB, HKBKMKOIBMD);
		KABOPCLELPM(DBCJOJGIAGB, HKBKMKOIBMD);
	}
}
