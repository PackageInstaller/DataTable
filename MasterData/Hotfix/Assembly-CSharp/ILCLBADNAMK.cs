using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FloatingTextSystem;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILCLBADNAMK : global::ANCBEFNHEDD<NBEHPCMFCMC>, AGJEOIJMICO, EFLHNFKDIHH
{
	private struct PMEDJAPENIH
	{
		public Vector3 FMGBEOFMIDM;

		public string ODABMLGKIBL;
	}

	private class PAHJPFPOLLG
	{
		public Queue<PMEDJAPENIH> DONLLKHALPK = new Queue<PMEDJAPENIH>();

		public float POAHLKBNEBJ;
	}

	private class JHHFFKIGHEN
	{
		public Transform BBIPLPPPFFN;

		public float MMBJPNLJEAN;

		public JHHFFKIGHEN()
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
	private sealed class GJCKLKLDKFM
	{
		public ILCLBADNAMK _003C_003E4__this;

		public uint id;

		public JBOKEIEKIDD hudItem;

		public GJCKLKLDKFM()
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

		internal void KCPKINMBCIE()
		{
			_003C_003E4__this.IAJMEGLLBCB.Remove(id);
			_003C_003E4__this.MLJCKEFCMDI.Enqueue(hudItem);
			hudItem.GCOIBHGFMOC();
			_003C_003E4__this.COMGPEDLBOF();
		}
	}

	[CompilerGenerated]
	private sealed class NBMKCHKACLO
	{
		public int version;

		public ScrollListChild pool;

		public Transform obj;

		public ILCLBADNAMK _003C_003E4__this;

		public NBMKCHKACLO()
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

		internal void ECAOCJHNEAP(object o)
		{
			if (version == _003C_003E4__this.MIOIFDBODHG && pool != null && obj != null)
			{
				pool.HPHCNHJIOMP(obj.transform);
			}
		}
	}

	private const string FGKEGIMLNLH = "Assets/Config/Darkov/FloatingTextConfig/FloatingTextConfig.asset";

	private const float NINFNDAPDGM = 0.7f;

	private const float JMOCHMCLILG = 0.8f;

	private readonly Dictionary<KPNIDJECOML, string> EHEIIMACDOD = new Dictionary<KPNIDJECOML, string>(6)
	{
		{
			KPNIDJECOML.Hp,
			"Icon_ESAttribute_Type_Hp"
		},
		{
			KPNIDJECOML.UnitHeat,
			"Icon_ESAttribute_Type_Heat"
		},
		{
			KPNIDJECOML.UnitDur,
			"Icon_ESAttribute_Type_Dur"
		},
		{
			KPNIDJECOML.UnitSignal,
			"Icon_ESAttribute_Type_Signal"
		},
		{
			KPNIDJECOML.Energy,
			"Icon_ESAttribute_Type_Energy"
		},
		{
			KPNIDJECOML.SheildCurrent,
			"Icon_ESAttribute_Type_Armor"
		}
	};

	private FloatingTextConfig BMHCEJAPPFH;

	private Dictionary<string, FloatingTextPreset> NAOKFIBBMAN = new Dictionary<string, FloatingTextPreset>();

	private Queue<JBOKEIEKIDD> MLJCKEFCMDI = new Queue<JBOKEIEKIDD>();

	private Dictionary<uint, JBOKEIEKIDD> IAJMEGLLBCB = new Dictionary<uint, JBOKEIEKIDD>();

	private Queue<PJKBNEEDKMH> DGHGCCMMGPG = new Queue<PJKBNEEDKMH>();

	private HashSet<PJKBNEEDKMH> NAHAEJDOODF = new HashSet<PJKBNEEDKMH>();

	private HashSet<PJKBNEEDKMH> BMPEEOGNBIB = new HashSet<PJKBNEEDKMH>();

	private Queue<BCLDOGMDLGF> LBEPBHALBLM = new Queue<BCLDOGMDLGF>();

	private HashSet<BCLDOGMDLGF> BDLFAPPHEHC = new HashSet<BCLDOGMDLGF>();

	private HashSet<BCLDOGMDLGF> INPDIMNHLPI = new HashSet<BCLDOGMDLGF>();

	private Dictionary<BIDGEDHFFJD, PAHJPFPOLLG> PJEPDMALFBE = new Dictionary<BIDGEDHFFJD, PAHJPFPOLLG>();

	private List<BIDGEDHFFJD> LJGENOPDOAC = new List<BIDGEDHFFJD>();

	private GGDAHCLOLLD IBOHFBHDMHE;

	private bool BEGHGFIKOBP;

	private List<NOIBENINIII> LFMGDFFMGFG = new List<NOIBENINIII>();

	private HashSet<JHHFFKIGHEN> NMEAJKDDENF = new HashSet<JHHFFKIGHEN>();

	private HashSet<JHHFFKIGHEN> NHFGJKMIICE = new HashSet<JHHFFKIGHEN>();

	private ScrollListChild GDPEJEIGDFJ;

	private Transform FHCLDHIMCBI;

	private uint MMHFNHJAOCC;

	private string OCACHGJLLOC;

	private int MIOIFDBODHG;

	private bool IJNPNPBCMBP;

	private NOIBENINIII EPCKINPAMOC;

	private void PMHDNAEKJHG(uint IHCHOJFOAAJ, BIDGEDHFFJD EIKBPCDDPBM)
	{
		GJCKLKLDKFM CS_0024_003C_003E8__locals11 = new GJCKLKLDKFM();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.id = IHCHOJFOAAJ;
		if (EIKBPCDDPBM != null)
		{
			PJEPDMALFBE.Remove(EIKBPCDDPBM);
			EIKBPCDDPBM.IOKIINNDOFB?.MODICEEOPPK(IDIOKADDIDB);
			EIKBPCDDPBM.HJNHCMJALHE?.MODICEEOPPK(IMMOKPNBNPC);
			EIKBPCDDPBM.NKGEGIIPFAD?.MODICEEOPPK(PNNFAOMLFAN);
			if (EIKBPCDDPBM.JMOLKKOFLPL)
			{
				if (IBOHFBHDMHE != null)
				{
					IBOHFBHDMHE.FCJDEAAHIDN();
				}
				return;
			}
		}
		if (IAJMEGLLBCB.TryGetValue(CS_0024_003C_003E8__locals11.id, out CS_0024_003C_003E8__locals11.hudItem))
		{
			CS_0024_003C_003E8__locals11.hudItem.FCJDEAAHIDN(() =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.IAJMEGLLBCB.Remove(CS_0024_003C_003E8__locals11.id);
				CS_0024_003C_003E8__locals11._003C_003E4__this.MLJCKEFCMDI.Enqueue(CS_0024_003C_003E8__locals11.hudItem);
				CS_0024_003C_003E8__locals11.hudItem.GCOIBHGFMOC();
				CS_0024_003C_003E8__locals11._003C_003E4__this.COMGPEDLBOF();
			});
		}
	}

	private void LCNMNFAFIMD()
	{
		ScrollListChild gIJKLFADOAM = AJEIKDPGGEK.GIJKLFADOAM;
		if (gIJKLFADOAM == null)
		{
			return;
		}
		if (GDPEJEIGDFJ != gIJKLFADOAM)
		{
			IFDGIOAFLEK();
			GDPEJEIGDFJ = gIJKLFADOAM;
			FHCLDHIMCBI = gIJKLFADOAM.childItem;
		}
		uint num = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.BDFOCHGIHLA?.KLEOLNBFPKC ?? 0;
		if (IJNPNPBCMBP && MMHFNHJAOCC == num)
		{
			return;
		}
		IJNPNPBCMBP = true;
		MMHFNHJAOCC = num;
		JCICGIFPLCL();
		if (num == 0)
		{
			return;
		}
		KMFHNLHHFJK dataById = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(num, ignoreEmpty: true);
		if (dataById != null && !string.IsNullOrEmpty(dataById.HKFPGJNHKPJ))
		{
			string text = Singleton<JIHMNDGPNMF>.Instance.FEKFJIFCGEG(dataById.HKFPGJNHKPJ);
			GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
			if (gameObject == null)
			{
				PBBDCHLHEGL.DEAGFOOGAHP(text);
				return;
			}
			OCACHGJLLOC = text;
			gIJKLFADOAM.childItem = gameObject.transform;
		}
	}

	private void LCLPMFJFMPE(NOIBENINIII IEELGIJIDAL, bool DFOHHLDOJHC, bool JAEMMAMECAP, bool LHONLGLADFD)
	{
		if (IEELGIJIDAL == null || IEELGIJIDAL.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity)
		{
			return;
		}
		if (DFOHHLDOJHC)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(9705003);
		}
		else
		{
			CGBMGEDJEOK.HOJGFFBKCPA(9705002);
		}
		if (!JAEMMAMECAP)
		{
			return;
		}
		NBMKCHKACLO CS_0024_003C_003E8__locals15 = new NBMKCHKACLO();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		LCNMNFAFIMD();
		CS_0024_003C_003E8__locals15.pool = GDPEJEIGDFJ;
		if (CS_0024_003C_003E8__locals15.pool == null || CS_0024_003C_003E8__locals15.pool.childItem == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals15.obj = CS_0024_003C_003E8__locals15.pool.JBJILGPFMHJ();
		if (CS_0024_003C_003E8__locals15.obj == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals15.obj.transform.position = AJEIKDPGGEK.MNMEJDLPJMH(IEELGIJIDAL.MNBPAODDDJG.AEDJMLFFOEH.position);
		CS_0024_003C_003E8__locals15.version = MIOIFDBODHG;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.6f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals15.version == CS_0024_003C_003E8__locals15._003C_003E4__this.MIOIFDBODHG && CS_0024_003C_003E8__locals15.pool != null && CS_0024_003C_003E8__locals15.obj != null)
			{
				CS_0024_003C_003E8__locals15.pool.HPHCNHJIOMP(CS_0024_003C_003E8__locals15.obj.transform);
			}
		});
	}

	private void BGICHLFDOKF()
	{
		if (!BEGHGFIKOBP)
		{
			FGBKLDGJDIJ.ADKHCFAPJPD.BKLNOBHICGJ(FLIBPHLPPHE);
			FGBKLDGJDIJ.MMEHPMAGGFH.BKLNOBHICGJ(DIIAMIMGOEO);
			FGBKLDGJDIJ.FFCJICPOAHM.BKLNOBHICGJ(LPJIEGCBCAN);
			BEGHGFIKOBP = true;
		}
	}

	private void KHMKFDIOOMJ(uint IHCHOJFOAAJ, BIDGEDHFFJD EIKBPCDDPBM)
	{
		EIKBPCDDPBM.IOKIINNDOFB.MODICEEOPPK(IDIOKADDIDB);
		EIKBPCDDPBM.IOKIINNDOFB.BKLNOBHICGJ(IDIOKADDIDB);
		EIKBPCDDPBM.HJNHCMJALHE.MODICEEOPPK(IMMOKPNBNPC);
		EIKBPCDDPBM.HJNHCMJALHE.BKLNOBHICGJ(IMMOKPNBNPC);
		EIKBPCDDPBM.NKGEGIIPFAD.MODICEEOPPK(PNNFAOMLFAN);
		EIKBPCDDPBM.NKGEGIIPFAD.BKLNOBHICGJ(PNNFAOMLFAN);
		if (EIKBPCDDPBM.JMOLKKOFLPL)
		{
			if (IBOHFBHDMHE.KKGEHCPMFDC != null && IBOHFBHDMHE.KKGEHCPMFDC == EIKBPCDDPBM)
			{
				IBOHFBHDMHE.GNPBBHMMAKN();
			}
			else
			{
				IBOHFBHDMHE.MLCBIPNBJLE(EIKBPCDDPBM);
			}
			return;
		}
		if (EIKBPCDDPBM.BINOPALHLCI)
		{
			EIKBPCDDPBM.KGGNHBPOJLJ.MODICEEOPPK(JOIHIAFPGKG);
			EIKBPCDDPBM.KGGNHBPOJLJ.BKLNOBHICGJ(JOIHIAFPGKG);
		}
		if (IAJMEGLLBCB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.GNPBBHMMAKN();
			COMGPEDLBOF();
			return;
		}
		if (MLJCKEFCMDI.Count == 0)
		{
			Transform transform = AJEIKDPGGEK.KLLLNFCOKNE.JBJILGPFMHJ();
			transform.gameObject.SetActive(value: false);
			value = new JBOKEIEKIDD(transform);
			value.DIGBPALPCIE = AJEIKDPGGEK.MNMEJDLPJMH;
		}
		else
		{
			value = MLJCKEFCMDI.Dequeue();
		}
		value.MLLNNPOCEDM.transform.SetParent(AJEIKDPGGEK.NFJPHPICLCK);
		value.MLCBIPNBJLE(EIKBPCDDPBM);
		IAJMEGLLBCB.Add(IHCHOJFOAAJ, value);
		COMGPEDLBOF();
	}

	private void JOIHIAFPGKG(KPNIDJECOML PAPJDGEPNMB, int IMBDBDFDNLH)
	{
		if (!(AJEIKDPGGEK.CDEPHDAIPGN == null))
		{
			JHHFFKIGHEN jHHFFKIGHEN = new JHHFFKIGHEN
			{
				BBIPLPPPFFN = AJEIKDPGGEK.CDEPHDAIPGN.JBJILGPFMHJ(),
				MMBJPNLJEAN = 0.8f
			};
			NMEAJKDDENF.Add(jHHFFKIGHEN);
			jHHFFKIGHEN.BBIPLPPPFFN.localPosition = Vector3.zero;
			LuaBindingNew component = jHHFFKIGHEN.BBIPLPPPFFN.GetComponent<LuaBindingNew>();
			if (component.DEEGNNPPAOH<Image>("mImg_Icon", out var LFMBGFBHEBI) && EHEIIMACDOD.TryGetValue(PAPJDGEPNMB, out var value))
			{
				LFMBGFBHEBI.sprite = APCFNMEIDEM.GPGMEIDMOBK(value);
			}
			if (component.DEEGNNPPAOH<Text>("mText_Value", out var LFMBGFBHEBI2))
			{
				LFMBGFBHEBI2.text = "+" + MHJIIPMGNOD.CBLFCCPEIII(PAPJDGEPNMB, IMBDBDFDNLH);
			}
		}
	}

	private void OGIAADAHGDL()
	{
		NGCNBDFBNOF();
		if (IBOHFBHDMHE?.KKGEHCPMFDC != null)
		{
			IBOHFBHDMHE.IONPFMPNALK();
		}
		foreach (JBOKEIEKIDD value in IAJMEGLLBCB.Values)
		{
			value.IONPFMPNALK();
		}
		COMGPEDLBOF();
	}

	public override void OONPKLNIDAK()
	{
		EPCKINPAMOC?.ENGDCHEGLNE?.NLMEFONGDNL.MODICEEOPPK(LCLPMFJFMPE);
		EPCKINPAMOC = null;
		IFDGIOAFLEK();
		APHMDAHPPBH();
		PJEPDMALFBE.Clear();
		LJGENOPDOAC.Clear();
		if (BMHCEJAPPFH != null)
		{
			DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP("Assets/Config/Darkov/FloatingTextConfig/FloatingTextConfig.asset");
			BMHCEJAPPFH = null;
		}
		PMOPOAMOAHO.KKEFBKJAOGA<IPMMOEODDHL>().KGLEJPHFOLN = null;
		PMOPOAMOAHO.KKEFBKJAOGA<IPMMOEODDHL>().MFLODJAMFOI = null;
		while (MLJCKEFCMDI.Count > 0)
		{
			MLJCKEFCMDI.Dequeue().BGEOHDGJPOC();
		}
		foreach (JBOKEIEKIDD value in IAJMEGLLBCB.Values)
		{
			value.BGEOHDGJPOC();
		}
		IAJMEGLLBCB.Clear();
		base.OONPKLNIDAK();
	}

	private JBOKEIEKIDD PDIHNJMPICI()
	{
		Transform transform = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.DIMLPEDMIBI?.FMFKPIGFEJD;
		Vector3 vector = ((transform != null) ? transform.position : Vector3.zero);
		bool flag = transform != null;
		JBOKEIEKIDD jBOKEIEKIDD = null;
		float num = float.MaxValue;
		foreach (JBOKEIEKIDD value in IAJMEGLLBCB.Values)
		{
			if (value.IDEMKHLLBAF && value.KKGEHCPMFDC != null)
			{
				float num2 = (flag ? (value.KKGEHCPMFDC.PKGABAEELAA - vector).sqrMagnitude : 0f);
				if (jBOKEIEKIDD == null || num2 < num || (num2 == num && value.KKGEHCPMFDC.BJHIGAPDGBP < jBOKEIEKIDD.KKGEHCPMFDC.BJHIGAPDGBP))
				{
					jBOKEIEKIDD = value;
					num = num2;
				}
			}
		}
		return jBOKEIEKIDD;
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		EPCKINPAMOC = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL;
		LCNMNFAFIMD();
		BGICHLFDOKF();
		if (IBOHFBHDMHE == null)
		{
			AJEIKDPGGEK.PCBFGCCOLPC.PNIJEOPHBEE();
			Transform transform = AJEIKDPGGEK.PCBFGCCOLPC.JBJILGPFMHJ();
			IBOHFBHDMHE = new GGDAHCLOLLD(transform.transform);
			IBOHFBHDMHE.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		IPMMOEODDHL iPMMOEODDHL = PMOPOAMOAHO.KKEFBKJAOGA<IPMMOEODDHL>();
		iPMMOEODDHL.KGLEJPHFOLN = KHMKFDIOOMJ;
		iPMMOEODDHL.MFLODJAMFOI = PMHDNAEKJHG;
		Dictionary<uint, BIDGEDHFFJD> dictionary = iPMMOEODDHL.PEBJGCEMAOH();
		if (dictionary.Count > 0)
		{
			foreach (KeyValuePair<uint, BIDGEDHFFJD> item in dictionary)
			{
				KHMKFDIOOMJ(item.Key, item.Value);
			}
		}
		NGCNBDFBNOF();
		EPCKINPAMOC?.ENGDCHEGLNE?.NLMEFONGDNL.MODICEEOPPK(LCLPMFJFMPE);
		EPCKINPAMOC?.ENGDCHEGLNE?.NLMEFONGDNL.BKLNOBHICGJ(LCLPMFJFMPE);
		if (!(BMHCEJAPPFH == null))
		{
			return;
		}
		BMHCEJAPPFH = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<FloatingTextConfig>("Assets/Config/Darkov/FloatingTextConfig/FloatingTextConfig.asset");
		if (!(BMHCEJAPPFH != null))
		{
			return;
		}
		foreach (FloatingTextPreset preset in BMHCEJAPPFH.presets)
		{
			NAOKFIBBMAN.Add(preset.id, preset);
		}
	}

	private bool EAAJJGEMLMA(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL, bool GLBFHOBIALD, out FloatingTextPreset AIHIBIFENJL, out FloatingTextEmitter LJOMPOBEGII)
	{
		AIHIBIFENJL = null;
		LJOMPOBEGII = null;
		int num = (int)PAPJDGEPNMB;
		if (!PCLIMCJOOKL)
		{
			num = 6;
		}
		if (num >= 0 && num < BMHCEJAPPFH.presets.Count)
		{
			AIHIBIFENJL = BMHCEJAPPFH.presets.get_Item(num);
		}
		int num2 = (GLBFHOBIALD ? 3 : (HKEFFPBCFLD ? 1 : 0));
		if (num2 < BMHCEJAPPFH.emitters.Count)
		{
			LJOMPOBEGII = BMHCEJAPPFH.emitters.get_Item(num2);
		}
		if (AIHIBIFENJL == null)
		{
			return LJOMPOBEGII != null;
		}
		return true;
	}

	private void MPNEMGINFOO()
	{
		foreach (KeyValuePair<BIDGEDHFFJD, PAHJPFPOLLG> item in PJEPDMALFBE)
		{
			PAHJPFPOLLG value = item.Value;
			LIAPDCCLLLM(item.Key, value);
			if (value.DONLLKHALPK.Count == 0 && Time.time >= value.POAHLKBNEBJ)
			{
				LJGENOPDOAC.Add(item.Key);
			}
		}
		foreach (BIDGEDHFFJD item2 in LJGENOPDOAC)
		{
			PJEPDMALFBE.Remove(item2);
		}
		LJGENOPDOAC.Clear();
	}

	private PJKBNEEDKMH DMNHHGEGGAB()
	{
		PJKBNEEDKMH pJKBNEEDKMH;
		if (DGHGCCMMGPG.Count == 0)
		{
			pJKBNEEDKMH = new PJKBNEEDKMH(AJEIKDPGGEK.MJFEHBLLHNN.JBJILGPFMHJ());
			pJKBNEEDKMH.DIGBPALPCIE = AJEIKDPGGEK.MNMEJDLPJMH;
		}
		else
		{
			pJKBNEEDKMH = DGHGCCMMGPG.Dequeue();
		}
		pJKBNEEDKMH.MLLNNPOCEDM.transform.SetParent(AJEIKDPGGEK.CMAOMALHALD);
		pJKBNEEDKMH.MLLNNPOCEDM.SetActive(value: true);
		return pJKBNEEDKMH;
	}

	private void NGCNBDFBNOF()
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL != null)
		{
			LFMGDFFMGFG.Clear();
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref LFMGDFFMGFG);
			for (int i = 0; i < LFMGDFFMGFG.Count; i++)
			{
				LFMGDFFMGFG.get_Item(i)?.DIMLPEDMIBI?.BGKHMNBJOPK?.IIIIHLBEIOB();
			}
			LFMGDFFMGFG.Clear();
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref LFMGDFFMGFG);
			for (int j = 0; j < LFMGDFFMGFG.Count; j++)
			{
				LFMGDFFMGFG.get_Item(j)?.DIMLPEDMIBI?.BGKHMNBJOPK?.IIIIHLBEIOB();
			}
		}
	}

	private void IDIOKADDIDB(Vector3 PLBJLNMMDCI, int FGJOEJOGNPM, int JKJFFNKCNIF, bool DFOHHLDOJHC, bool PCLIMCJOOKL, bool GLBFHOBIALD)
	{
		PJKBNEEDKMH pJKBNEEDKMH = DMNHHGEGGAB();
		OKJIPEJAAGI(JKJFFNKCNIF, DFOHHLDOJHC, PCLIMCJOOKL, GLBFHOBIALD, out var AIHIBIFENJL, out var LJOMPOBEGII);
		pJKBNEEDKMH.HEFNMPNECFI(FGJOEJOGNPM, DFOHHLDOJHC, GLBFHOBIALD, AIHIBIFENJL, LJOMPOBEGII);
		pJKBNEEDKMH.PADJHECFOCO(PLBJLNMMDCI);
		NAHAEJDOODF.Add(pJKBNEEDKMH);
	}

	private void APHMDAHPPBH()
	{
		if (BEGHGFIKOBP)
		{
			FGBKLDGJDIJ.ADKHCFAPJPD.MODICEEOPPK(FLIBPHLPPHE);
			FGBKLDGJDIJ.MMEHPMAGGFH.MODICEEOPPK(DIIAMIMGOEO);
			FGBKLDGJDIJ.FFCJICPOAHM.MODICEEOPPK(LPJIEGCBCAN);
			BEGHGFIKOBP = false;
		}
	}

	private void JCICGIFPLCL()
	{
		MIOIFDBODHG++;
		if (GDPEJEIGDFJ != null)
		{
			if (GDPEJEIGDFJ.childItem != null)
			{
				GDPEJEIGDFJ.GCOIBHGFMOC();
			}
			GDPEJEIGDFJ.childItem = FHCLDHIMCBI;
		}
		if (!string.IsNullOrEmpty(OCACHGJLLOC))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(OCACHGJLLOC);
			OCACHGJLLOC = null;
			AJEIKDPGGEK.GIJKLFADOAM.childItem = FHCLDHIMCBI;
		}
	}

	private void OKJIPEJAAGI(int JKJFFNKCNIF, bool DFOHHLDOJHC, bool PCLIMCJOOKL, bool GLBFHOBIALD, out FloatingTextPreset AIHIBIFENJL, out FloatingTextEmitter LJOMPOBEGII)
	{
		AIHIBIFENJL = null;
		LJOMPOBEGII = null;
		EAAJJGEMLMA((CNDMOGMHCOI)JKJFFNKCNIF, DFOHHLDOJHC, PCLIMCJOOKL, GLBFHOBIALD, out AIHIBIFENJL, out LJOMPOBEGII);
		if (AIHIBIFENJL == null)
		{
			AIHIBIFENJL = new FloatingTextPreset();
		}
		if (LJOMPOBEGII == null)
		{
			LJOMPOBEGII = new FloatingTextEmitter();
			LJOMPOBEGII.emitRange.type = IGDGPOBHPPE.Rectangle;
			LJOMPOBEGII.emitRange.size = Vector3.one;
			ParabolaEmitMode parabolaEmitMode = new ParabolaEmitMode();
			parabolaEmitMode.Angle = 45f;
			parabolaEmitMode.SpeedRange = new Vector2(100f, 150f);
			parabolaEmitMode.Gravity = -98f;
			LJOMPOBEGII.emitMode = parabolaEmitMode;
		}
	}

	public void IFEOEGOLKAI()
	{
		try
		{
			if (PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.MNBPAODDDJG?.AEDJMLFFOEH != null && AJEIKDPGGEK.CDEPHDAIPGN != null)
			{
				AJEIKDPGGEK.CDEPHDAIPGN.transform.position = AJEIKDPGGEK.MNMEJDLPJMH(PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MNBPAODDDJG.AEDJMLFFOEH.position);
			}
			if (NHFGJKMIICE.Count > 0)
			{
				foreach (JHHFFKIGHEN item in NHFGJKMIICE)
				{
					NMEAJKDDENF.Remove(item);
					item.BBIPLPPPFFN.gameObject.SetActive(value: false);
					AJEIKDPGGEK.CDEPHDAIPGN.HPHCNHJIOMP(item.BBIPLPPPFFN);
				}
				NHFGJKMIICE.Clear();
			}
			float deltaTime = Time.deltaTime;
			COMGPEDLBOF();
			if (IBOHFBHDMHE.KKGEHCPMFDC != null && IBOHFBHDMHE.MLLNNPOCEDM.activeSelf)
			{
				IBOHFBHDMHE.LKOLLIOIEBI(deltaTime);
			}
			foreach (JBOKEIEKIDD value in IAJMEGLLBCB.Values)
			{
				value.LKOLLIOIEBI(deltaTime);
			}
			foreach (PJKBNEEDKMH item2 in NAHAEJDOODF)
			{
				item2.LKOLLIOIEBI(deltaTime);
				if (item2.OCMKMMFMIAG)
				{
					BMPEEOGNBIB.Add(item2);
				}
			}
			if (BMPEEOGNBIB.Count > 0)
			{
				foreach (PJKBNEEDKMH item3 in BMPEEOGNBIB)
				{
					NAHAEJDOODF.Remove(item3);
					DGHGCCMMGPG.Enqueue(item3);
					item3.MLLNNPOCEDM?.SetActive(value: false);
				}
				BMPEEOGNBIB.Clear();
			}
			foreach (BCLDOGMDLGF item4 in BDLFAPPHEHC)
			{
				item4.LKOLLIOIEBI(deltaTime);
				if (item4.OCMKMMFMIAG)
				{
					INPDIMNHLPI.Add(item4);
				}
			}
			if (INPDIMNHLPI.Count > 0)
			{
				foreach (BCLDOGMDLGF item5 in INPDIMNHLPI)
				{
					BDLFAPPHEHC.Remove(item5);
					LBEPBHALBLM.Enqueue(item5);
					item5.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				INPDIMNHLPI.Clear();
			}
			MPNEMGINFOO();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	private void COMGPEDLBOF()
	{
		JBOKEIEKIDD jBOKEIEKIDD = PDIHNJMPICI();
		foreach (JBOKEIEKIDD value in IAJMEGLLBCB.Values)
		{
			value.GFFFNANFJHM(value == jBOKEIEKIDD);
		}
	}

	private void DIIAMIMGOEO(uint DONIJOKCEHD, PABGMDOBDPM DCNCKLOKFJM)
	{
		OGIAADAHGDL();
	}

	private void IMMOKPNBNPC(BIDGEDHFFJD IMJEPJKHLDA, Vector3 OPADFCOKLIM, string EFAOABPGIJN)
	{
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		if (!IMJEPJKHLDA.EAMCGBNDKHH)
		{
			PJEPDMALFBE.Remove(IMJEPJKHLDA);
		}
		else if (!string.IsNullOrEmpty(EFAOABPGIJN))
		{
			if (!PJEPDMALFBE.TryGetValue(IMJEPJKHLDA, out var value))
			{
				value = new PAHJPFPOLLG();
				PJEPDMALFBE.Add(IMJEPJKHLDA, value);
			}
			value.DONLLKHALPK.Enqueue(new PMEDJAPENIH
			{
				FMGBEOFMIDM = OPADFCOKLIM,
				ODABMLGKIBL = EFAOABPGIJN
			});
			LIAPDCCLLLM(IMJEPJKHLDA, value);
		}
	}

	private void LIAPDCCLLLM(BIDGEDHFFJD IMJEPJKHLDA, PAHJPFPOLLG HKAOAFCKCIP)
	{
		if (IMJEPJKHLDA == null || !IMJEPJKHLDA.EAMCGBNDKHH)
		{
			HKAOAFCKCIP.DONLLKHALPK.Clear();
			HKAOAFCKCIP.POAHLKBNEBJ = 0f;
		}
		else if (HKAOAFCKCIP.DONLLKHALPK.Count != 0 && !(Time.time < HKAOAFCKCIP.POAHLKBNEBJ))
		{
			PMEDJAPENIH pMEDJAPENIH = HKAOAFCKCIP.DONLLKHALPK.Dequeue();
			BCLDOGMDLGF bCLDOGMDLGF;
			if (LBEPBHALBLM.Count == 0)
			{
				bCLDOGMDLGF = new BCLDOGMDLGF(AJEIKDPGGEK.DAIKJLHPJCL.JBJILGPFMHJ());
				bCLDOGMDLGF.DIGBPALPCIE = AJEIKDPGGEK.MNMEJDLPJMH;
			}
			else
			{
				bCLDOGMDLGF = LBEPBHALBLM.Dequeue();
			}
			bCLDOGMDLGF.MLLNNPOCEDM.transform.SetParent(AJEIKDPGGEK.CMAOMALHALD);
			bCLDOGMDLGF.MLLNNPOCEDM.SetActive(value: true);
			MEIOHNFJFJJ(out var AIHIBIFENJL, out var LJOMPOBEGII);
			bCLDOGMDLGF.HEFNMPNECFI(pMEDJAPENIH.ODABMLGKIBL, AIHIBIFENJL, LJOMPOBEGII);
			bCLDOGMDLGF.PADJHECFOCO(pMEDJAPENIH.FMGBEOFMIDM);
			BDLFAPPHEHC.Add(bCLDOGMDLGF);
			HKAOAFCKCIP.POAHLKBNEBJ = Time.time + 0.7f;
		}
	}

	private void FLIBPHLPPHE()
	{
		OGIAADAHGDL();
	}

	private void PNNFAOMLFAN(Vector3 OPADFCOKLIM)
	{
		string eFAOABPGIJN = HOMJKCMHFCE.OEFJKLGKDEC(2003025);
		PJKBNEEDKMH pJKBNEEDKMH = DMNHHGEGGAB();
		OKJIPEJAAGI(0, DFOHHLDOJHC: false, PCLIMCJOOKL: false, GLBFHOBIALD: false, out var AIHIBIFENJL, out var LJOMPOBEGII);
		pJKBNEEDKMH.MEGBENKDIPG(eFAOABPGIJN, AIHIBIFENJL, LJOMPOBEGII);
		pJKBNEEDKMH.PADJHECFOCO(OPADFCOKLIM);
		NAHAEJDOODF.Add(pJKBNEEDKMH);
	}

	private void LPJIEGCBCAN(uint DONIJOKCEHD, uint MDGKPNMCALN)
	{
		OGIAADAHGDL();
	}

	private void IFDGIOAFLEK()
	{
		JCICGIFPLCL();
		IJNPNPBCMBP = false;
		MMHFNHJAOCC = 0u;
		GDPEJEIGDFJ = null;
		FHCLDHIMCBI = null;
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		foreach (JHHFFKIGHEN item in NMEAJKDDENF)
		{
			item.MMBJPNLJEAN -= PHLIBECGKMO;
			if (item.MMBJPNLJEAN <= 0f)
			{
				NHFGJKMIICE.Add(item);
			}
		}
	}

	private void MEIOHNFJFJJ(out FloatingTextPreset AIHIBIFENJL, out FloatingTextEmitter LJOMPOBEGII)
	{
		AIHIBIFENJL = null;
		LJOMPOBEGII = null;
		int num = 7;
		if (num >= 0 && num < BMHCEJAPPFH.presets.Count)
		{
			AIHIBIFENJL = BMHCEJAPPFH.presets.get_Item(num);
		}
		int num2 = 2;
		if (num2 < BMHCEJAPPFH.emitters.Count)
		{
			LJOMPOBEGII = BMHCEJAPPFH.emitters.get_Item(num2);
		}
		if (AIHIBIFENJL == null)
		{
			AIHIBIFENJL = new FloatingTextPreset();
		}
		if (LJOMPOBEGII == null)
		{
			LJOMPOBEGII = new FloatingTextEmitter();
			LJOMPOBEGII.emitRange.type = IGDGPOBHPPE.Rectangle;
			LJOMPOBEGII.emitRange.size = Vector3.one;
			ParabolaEmitMode parabolaEmitMode = new ParabolaEmitMode();
			parabolaEmitMode.Angle = 45f;
			parabolaEmitMode.SpeedRange = new Vector2(100f, 150f);
			parabolaEmitMode.Gravity = -98f;
			LJOMPOBEGII.emitMode = parabolaEmitMode;
		}
	}
}
