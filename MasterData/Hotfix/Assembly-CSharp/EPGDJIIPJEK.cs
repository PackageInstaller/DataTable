using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPGDJIIPJEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum DICDLPBBPDC
	{
		Normal,
		Sort
	}

	[CompilerGenerated]
	private sealed class AMOGFAPNAON
	{
		public KeyValuePair<uint, int> VARIABLE;

		public EPGDJIIPJEK _003C_003E4__this;

		public AMOGFAPNAON()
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

		internal void LCKOOIGPJKJ()
		{
			_003C_003E4__this.MDKIBJBPKHA((OCIEHHIFJED)VARIABLE.Key);
		}
	}

	[CompilerGenerated]
	private sealed class JDGKPKHNEOD
	{
		public EPGDJIIPJEK _003C_003E4__this;

		public int dailyTarget;

		public JDGKPKHNEOD()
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

		internal void MFKKADINLAI(object o)
		{
			foreach (OCIEHHIFJED value in Enum.GetValues(typeof(OCIEHHIFJED)))
			{
				if (_003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value) < _003C_003E4__this.GAPCPHNBJAB.get_Item(8u))
				{
					_003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value)++;
				}
			}
			_003C_003E4__this.GAPCPHNBJAB.set_Item(8u, 0);
			foreach (OCIEHHIFJED value2 in Enum.GetValues(typeof(OCIEHHIFJED)))
			{
				if (_003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2) > _003C_003E4__this.GAPCPHNBJAB.get_Item(11u) && _003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2) <= dailyTarget)
				{
					_003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2)--;
				}
			}
			_003C_003E4__this.GAPCPHNBJAB.set_Item(11u, dailyTarget);
			_003C_003E4__this.OOHPNPGEFJL();
		}
	}

	public bool KAKLDOEMKAD;

	private OCIEHHIFJED APOFIKHCBNC;

	private Dictionary<uint, MMHACEFCJHH> CLJAHAOIOFA = new Dictionary<uint, MMHACEFCJHH>();

	private List<EJFAGBGLCJM> KFPIMDGINID = new List<EJFAGBGLCJM>();

	public Dictionary<uint, int> GAPCPHNBJAB = new Dictionary<uint, int>();

	public OCIEHHIFJED HJPAABGGOED = OCIEHHIFJED.GuildBattle;

	public LFCOCHEGOEO NCLDLBPIJCC;

	public RectTransform HOMHLAIGOBG;

	public RectTransform KMEGHNNMAPJ;

	private AJKNCHEJGEA DIDKOCFPCGN;

	private CDPMDHEOPBE KABLDDEAHKM;

	public DICDLPBBPDC GDOKHMHOCKH;

	public static uint BKMFHPOLGJC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild JOMGGNPBPCD;

	private GFButton ONGDFPDLFLL;

	private Animator NDNDALONPLA;

	private RectTransform ILDEEONDMNK;

	private RectTransform JGFPAGKFFCH;

	private RectTransform JAFAELEEDPN;

	private RectTransform FMIBCOKHEJP;

	private RectTransform OPINJKOAELG;

	private RectTransform LHIHPKHKEDI;

	private GFButton LKCDBAIEFKO;

	private ScrollListChild CJKFCLJNFFN;

	private UIBlockHepler PAMKBDNPNBC;

	private RectTransform JEDCPFPIGPG;

	private Animator EOBHELMIIEL;

	private RectTransform GGGNLGAECKM;

	private GFButton HNKCBFJHELO;

	private RectTransform DCNABIDBBEB;

	private GFButton EGPKKGNBLHH;

	private ScrollRect ENCKNBNFCGK;

	private RectTransform EKAACGLFOFC;

	private RectTransform GIBAILPGKNA;

	private GridLayoutGroup MGPNGPJMNEM;

	private RectTransform BFECPJNJCBO;

	private RectTransform PHBPMPDPPFI;

	private RectTransform OMIEBCJKBJE;

	private RectTransform BFOKNKIIIAJ;

	public HBINEAKOOGO AMNLAPCHKLM => Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(HJPAABGGOED);

	public PBPLEOGBFDJ AIJJBOECABH => Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE(HJPAABGGOED);

	public EPNAAAKLIGB BHDGNIJPHHJ => LKPKEOCIFAI.OFBEMNHEFDJ.GetDataById((long)HJPAABGGOED);

	private void FIDNEEDLGFB()
	{
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		foreach (KeyValuePair<uint, int> item in GAPCPHNBJAB)
		{
			IGPFNNLGMIN.GLKMFILFADO.Add(item.Key);
		}
		IGPFNNLGMIN.GLKMFILFADO.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) => GAPCPHNBJAB.get_Item(ACCGGGPIHAM) - GAPCPHNBJAB.get_Item(FMDHHEJLPML));
		for (int num = 0; num < IGPFNNLGMIN.GLKMFILFADO.Count; num++)
		{
			uint num2 = IGPFNNLGMIN.GLKMFILFADO.get_Item(num);
			if (CLJAHAOIOFA.get_Item(num2).CALAGKJPPDG.DDFOJMHHHLA(out var _))
			{
				MDKIBJBPKHA((OCIEHHIFJED)num2, PKMOINEKCNC: true);
				break;
			}
		}
	}

	protected override void HEKGDJBHLCE()
	{
		CPJBEGADIPP();
	}

	protected string BBBKLGLJFPA()
	{
		return "AFK_Dialog_Start_Tip";
	}

	protected void MNNHBLLJDMB()
	{
		PGCDLFJOLEL.IAJOODHADFC(MHEMHBBDEPI(), LEGFHIILCJH());
	}

	protected override void LKOLLIOIEBI()
	{
		if (!KAKLDOEMKAD || !RectTransformUtility.ScreenPointToWorldPointInRectangle(EANLGNOHIBE.GetComponent<RectTransform>(), GFInput.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var worldPoint))
		{
			return;
		}
		MMHACEFCJHH mMHACEFCJHH = CLJAHAOIOFA.get_Item((uint)APOFIKHCBNC);
		Vector3 localPosition = mMHACEFCJHH.IIOABMACGMK.localPosition;
		mMHACEFCJHH.IIOABMACGMK.position = worldPoint;
		localPosition.y = mMHACEFCJHH.IIOABMACGMK.localPosition.y + 29f;
		mMHACEFCJHH.IIOABMACGMK.localPosition = localPosition;
		int value = (-(int)localPosition.y - 46) / 96;
		value = Mathf.Clamp(value, 0, CLJAHAOIOFA.Count - 1);
		if (GAPCPHNBJAB.get_Item((uint)APOFIKHCBNC) != value)
		{
			foreach (KeyValuePair<uint, int> item in GAPCPHNBJAB)
			{
				if (item.Value == value)
				{
					GAPCPHNBJAB.set_Item(item.Key, GAPCPHNBJAB.get_Item((uint)APOFIKHCBNC));
					CLJAHAOIOFA.get_Item(item.Key).PDPOEGBNICF(GAPCPHNBJAB.get_Item((uint)APOFIKHCBNC));
					break;
				}
			}
			GAPCPHNBJAB.set_Item((uint)APOFIKHCBNC, value);
		}
		if (localPosition.y + EKAACGLFOFC.anchoredPosition.y > -46f)
		{
			Vector2 anchoredPosition = EKAACGLFOFC.anchoredPosition;
			anchoredPosition.y = Mathf.Max(0f, anchoredPosition.y - 5f);
			EKAACGLFOFC.anchoredPosition = anchoredPosition;
			ENCKNBNFCGK.enabled = true;
		}
		else if (localPosition.y + EKAACGLFOFC.anchoredPosition.y < 0f - GIBAILPGKNA.rect.height + 40f)
		{
			Vector2 anchoredPosition2 = EKAACGLFOFC.anchoredPosition;
			anchoredPosition2.y = Mathf.Min(EKAACGLFOFC.sizeDelta.y, anchoredPosition2.y + 5f);
			EKAACGLFOFC.anchoredPosition = anchoredPosition2;
			ENCKNBNFCGK.enabled = true;
		}
		else
		{
			ENCKNBNFCGK.enabled = false;
		}
	}

	protected override void CADMIGPKNIM()
	{
		LCHNIKMGDPN(null);
		CPJBEGADIPP();
	}

	private void HOOLKOJNGNG(GameObject PJIBLJBPEAO)
	{
		bool flag = false;
		foreach (KeyValuePair<uint, MMHACEFCJHH> item in CLJAHAOIOFA)
		{
			PBPLEOGBFDJ pBPLEOGBFDJ = item.Value.CALAGKJPPDG;
			if (pBPLEOGBFDJ.KEOHCGODJBM().PMKKMFLEAFD && pBPLEOGBFDJ.IJMABHHNHPM())
			{
				flag = true;
				if (!pBPLEOGBFDJ.ADFNOFJCACP())
				{
					return;
				}
			}
		}
		if (!flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(360012));
		}
		else if (Singleton<ELCLECKEIGP>.Instance.MAEHBIDPLCO && ABMEEIKPFLC())
		{
			string empty = string.Empty;
			if (Singleton<ELCLECKEIGP>.Instance.KPDDEOFPLFA)
			{
				empty = (Singleton<ELCLECKEIGP>.Instance.JINCGHEACFE ? HOMJKCMHFCE.OEFJKLGKDEC(360087) : HOMJKCMHFCE.OEFJKLGKDEC(360089));
			}
			else
			{
				empty = HOMJKCMHFCE.OEFJKLGKDEC(360088);
			}
			JBJDAHEKFPF.GEAMGMBIHOP gEAMGMBIHOP = new JBJDAHEKFPF.GEAMGMBIHOP(empty, "", NJOJMPFJLDH, null, EIEFPGOLEPL: true, "", 64, KOOODOBOGBA.OFPKOLFGBEM.Default, null, MNNHBLLJDMB);
			gEAMGMBIHOP.MGLPIINHLCP = HOMJKCMHFCE.OEFJKLGKDEC(103079);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, gEAMGMBIHOP);
		}
		else if (CPPNAIMLFBC())
		{
			JBJDAHEKFPF.GEAMGMBIHOP gEAMGMBIHOP2 = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(360011), "", NJOJMPFJLDH, null, EIEFPGOLEPL: true, "", 64, KOOODOBOGBA.OFPKOLFGBEM.Default, null, EIKPCKDDJJE);
			gEAMGMBIHOP2.MGLPIINHLCP = HOMJKCMHFCE.OEFJKLGKDEC(901016);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, gEAMGMBIHOP2);
		}
		else
		{
			NJOJMPFJLDH();
		}
	}

	private void JDACCCJNNIL(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE(HJPAABGGOED).AFFJPPPMDLD(out var NOEFMOIEJAD))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NOEFMOIEJAD);
			return;
		}
		AMNLAPCHKLM.PMKKMFLEAFD = !AMNLAPCHKLM.PMKKMFLEAFD;
		Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
		CPJBEGADIPP();
	}

	public void BONEDDNPILJ(OCIEHHIFJED PAPJDGEPNMB)
	{
		KAKLDOEMKAD = true;
		APOFIKHCBNC = PAPJDGEPNMB;
		CLJAHAOIOFA.get_Item((uint)PAPJDGEPNMB).IIOABMACGMK.SetAsLastSibling();
		ENCKNBNFCGK.enabled = false;
	}

	private void OOHPNPGEFJL(object BPHHALPPCME = null)
	{
		Singleton<CPODIFCBKBB>.Instance.FBELAEMEIKM(GAPCPHNBJAB, (int FBALCCPOKGO) =>
		{
			GDOKHMHOCKH = DICDLPBBPDC.Normal;
			CPJBEGADIPP();
		});
	}

	public void CPJBEGADIPP()
	{
		AGJAEHJDOFL();
		POBAJJPELLC();
		EOBHELMIIEL.SetBool("Switch", GDOKHMHOCKH == DICDLPBBPDC.Sort);
		HNKCBFJHELO.KJKHOEOBEPE(GDOKHMHOCKH == DICDLPBBPDC.Normal);
		LKCDBAIEFKO.KJKHOEOBEPE(GDOKHMHOCKH == DICDLPBBPDC.Normal);
		EGPKKGNBLHH.KJKHOEOBEPE(GDOKHMHOCKH == DICDLPBBPDC.Sort);
		MKFMPMFFOLA.KJKHOEOBEPE(GDOKHMHOCKH == DICDLPBBPDC.Normal);
		KABLDDEAHKM.AGHHMENBCAK(GDOKHMHOCKH == DICDLPBBPDC.Normal && Singleton<BMBOLPLPHGK>.Instance.ONDEGGJDBLH());
	}

	[CompilerGenerated]
	private void ONMJMGKDFAA()
	{
		POBAJJPELLC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<MessageSystemEx>.Instance.AddListener(1416u, EGFOGNEEFHB);
		AIKOOBOIANL();
		DIDKOCFPCGN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, LCHNIKMGDPN, null, -1);
		NCLDLBPIJCC = new LFCOCHEGOEO(CJKFCLJNFFN, PAMKBDNPNBC);
		HOMHLAIGOBG = CJKFCLJNFFN.transform.GetComponent<RectTransform>();
		KMEGHNNMAPJ = JEDCPFPIGPG;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(ONGDFPDLFLL).onClick = JDACCCJNNIL;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = HOOLKOJNGNG;
		MHCKECCEIAH.DCCGIKDBLPO(HNKCBFJHELO).onClick = GNDIEAPFLMD;
		MHCKECCEIAH.DCCGIKDBLPO(EGPKKGNBLHH).onClick = BOBBDFFKNOD;
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		KABLDDEAHKM = new CDPMDHEOPBE(GGGNLGAECKM);
		KFPIMDGINID.Add(new HKNPKAFOFGP(ILDEEONDMNK));
		KFPIMDGINID.Add(new KDOABDEHDJC(BFECPJNJCBO));
		KFPIMDGINID.Add(new JMLMBLCBKME(JGFPAGKFFCH));
		KFPIMDGINID.Add(new AMJMJJBDGHD(JAFAELEEDPN));
		KFPIMDGINID.Add(new EHAPLDGKHJE(FMIBCOKHEJP));
		KFPIMDGINID.Add(new AFBDPLDDLMA(OPINJKOAELG));
		KFPIMDGINID.Add(new DEICMNMFPHG(PHBPMPDPPFI));
		KFPIMDGINID.Add(new IEDEEOEFHCO(OMIEBCJKBJE));
		KFPIMDGINID.Add(new JOLDPJNCBDO(LHIHPKHKEDI));
		KFPIMDGINID.Add(new EPDDIANHPNI(BFOKNKIIIAJ));
		foreach (EJFAGBGLCJM item in KFPIMDGINID)
		{
			item.CDGBJPIFIIN(this);
		}
		using (Dictionary<uint, int>.Enumerator enumerator2 = GAPCPHNBJAB.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				AMOGFAPNAON CS_0024_003C_003E8__locals6 = new AMOGFAPNAON();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.VARIABLE = enumerator2.Current;
				MMHACEFCJHH mMHACEFCJHH = new MMHACEFCJHH(JOMGGNPBPCD.GHHMGPGKEBD(), this);
				CLJAHAOIOFA.Add(CS_0024_003C_003E8__locals6.VARIABLE.Key, mMHACEFCJHH);
				mMHACEFCJHH.CEJLOKCKGEN((OCIEHHIFJED)CS_0024_003C_003E8__locals6.VARIABLE.Key, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.MDKIBJBPKHA((OCIEHHIFJED)CS_0024_003C_003E8__locals6.VARIABLE.Key);
				});
			}
		}
		MGPNGPJMNEM.enabled = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(EKAACGLFOFC);
		MGPNGPJMNEM.enabled = false;
		Vector2 sizeDelta = EKAACGLFOFC.sizeDelta;
		Rect rect = GIBAILPGKNA.rect;
		sizeDelta.y = (float)(GAPCPHNBJAB.Count * 80 + (GAPCPHNBJAB.Count - 1) * 16 + 12) - rect.height;
		EKAACGLFOFC.sizeDelta = sizeDelta;
		if (BKMFHPOLGJC != 0 && CLJAHAOIOFA.get_Item(BKMFHPOLGJC).CALAGKJPPDG.DDFOJMHHHLA(out var _))
		{
			MDKIBJBPKHA((OCIEHHIFJED)BKMFHPOLGJC, PKMOINEKCNC: true);
		}
		else
		{
			FIDNEEDLGFB();
		}
	}

	private void BOBBDFFKNOD(GameObject PJIBLJBPEAO)
	{
		JDGKPKHNEOD CS_0024_003C_003E8__locals17 = new JDGKPKHNEOD();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		bool flag = GAPCPHNBJAB.get_Item(8u) != 0;
		CS_0024_003C_003E8__locals17.dailyTarget = 0;
		foreach (KeyValuePair<uint, int> item in GAPCPHNBJAB)
		{
			OCIEHHIFJED key = (OCIEHHIFJED)item.Key;
			if (Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE(key).DDFOJMHHHLA(out var _))
			{
				CS_0024_003C_003E8__locals17.dailyTarget = Mathf.Max(item.Value, CS_0024_003C_003E8__locals17.dailyTarget);
			}
		}
		bool flag2 = GAPCPHNBJAB.get_Item(11u) < CS_0024_003C_003E8__locals17.dailyTarget;
		if (flag | flag2)
		{
			string fCMKJABEDAA = string.Empty;
			if (flag & flag2)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(360072);
			}
			else if (flag)
			{
				fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(360081), LKPKEOCIFAI.OFBEMNHEFDJ.GetDataById(8L).ADDOEFIDCLO.EFBNCCHMFCE);
			}
			else if (flag2)
			{
				fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(360081), LKPKEOCIFAI.OFBEMNHEFDJ.GetDataById(11L).ADDOEFIDCLO.EFBNCCHMFCE);
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object o) =>
			{
				foreach (OCIEHHIFJED value in Enum.GetValues(typeof(OCIEHHIFJED)))
				{
					if (CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value) < CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item(8u))
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value)++;
					}
				}
				CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.set_Item(8u, 0);
				foreach (OCIEHHIFJED value2 in Enum.GetValues(typeof(OCIEHHIFJED)))
				{
					if (CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2) > CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item(11u) && CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2) <= CS_0024_003C_003E8__locals17.dailyTarget)
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.get_Item((uint)value2)--;
					}
				}
				CS_0024_003C_003E8__locals17._003C_003E4__this.GAPCPHNBJAB.set_Item(11u, CS_0024_003C_003E8__locals17.dailyTarget);
				CS_0024_003C_003E8__locals17._003C_003E4__this.OOHPNPGEFJL();
			}, OOHPNPGEFJL);
		}
		else
		{
			OOHPNPGEFJL();
		}
	}

	protected string LEGFHIILCJH()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return dateTime.Year + "_" + dateTime.Month + "_" + dateTime.Day;
	}

	private void NJOJMPFJLDH()
	{
		Singleton<KIENJEIHOOM>.Instance.NLHHPINCFEO();
	}

	private void MDKIBJBPKHA(OCIEHHIFJED PAPJDGEPNMB, bool PKMOINEKCNC = false)
	{
		PBPLEOGBFDJ pBPLEOGBFDJ = Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE(PAPJDGEPNMB);
		if (!pBPLEOGBFDJ.DDFOJMHHHLA(out var NOEFMOIEJAD))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NOEFMOIEJAD);
			return;
		}
		BKMFHPOLGJC = (uint)PAPJDGEPNMB;
		if (!PKMOINEKCNC)
		{
			EOBHELMIIEL.SetTrigger("TabFadeIn");
		}
		NCLDLBPIJCC.AKKFHGCDFIO();
		HJPAABGGOED = PAPJDGEPNMB;
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(pBPLEOGBFDJ.OBOLJHGFFJL().FGOJAPFIHAG);
		CPJBEGADIPP();
	}

	private void GNDIEAPFLMD(GameObject PJIBLJBPEAO)
	{
		GDOKHMHOCKH = DICDLPBBPDC.Sort;
		CPJBEGADIPP();
	}

	protected bool CPPNAIMLFBC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BBBKLGLJFPA()) == 0;
	}

	public void POBAJJPELLC()
	{
		NDNDALONPLA.SetBool("Bool", AMNLAPCHKLM.PMKKMFLEAFD && AIJJBOECABH.AFFJPPPMDLD(out var _));
		foreach (EJFAGBGLCJM item in KFPIMDGINID)
		{
			item.DBBPPHOCLEC();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		JOMGGNPBPCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_TabList");
		ONGDFPDLFLL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Joined");
		NDNDALONPLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Joined");
		ILDEEONDMNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentTitle");
		JGFPAGKFFCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentTarget");
		JAFAELEEDPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentPVPChr");
		FMIBCOKHEJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentSetting");
		OPINJKOAELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentEnemyList");
		LHIHPKHKEDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentRewardList");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		CJKFCLJNFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ScreenList");
		PAMKBDNPNBC = EBPOFLJGDIC.GMBACJEEACH<UIBlockHepler>("mUIBlockHepler_ScreenList");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GGGNLGAECKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMeal");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sort");
		DCNABIDBBEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopLeftBtn");
		EGPKKGNBLHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ConfirmSort");
		ENCKNBNFCGK = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpTabList");
		EKAACGLFOFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabContent");
		GIBAILPGKNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabViewport");
		MGPNGPJMNEM = EBPOFLJGDIC.GMBACJEEACH<GridLayoutGroup>("mGridLayoutGroup_Content");
		BFECPJNJCBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentTopTitle");
		PHBPMPDPPFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentResourceCollection");
		OMIEBCJKBJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DispatchReward");
		BFOKNKIIIAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VowReward");
	}

	protected void EIKPCKDDJJE()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BBBKLGLJFPA(), 1);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1416u, EGFOGNEEFHB);
		foreach (EJFAGBGLCJM item in KFPIMDGINID)
		{
			item.MHEEICBDOEE();
		}
		DIDKOCFPCGN?.OFCHJEBIIKP();
		DIDKOCFPCGN = null;
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private int ODAPLAEIMLP(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		return GAPCPHNBJAB.get_Item(ACCGGGPIHAM) - GAPCPHNBJAB.get_Item(FMDHHEJLPML);
	}

	public void DIHJNMIPNJM()
	{
		KAKLDOEMKAD = false;
		ENCKNBNFCGK.enabled = true;
		CLJAHAOIOFA.get_Item((uint)APOFIKHCBNC).PDPOEGBNICF(GAPCPHNBJAB.get_Item((uint)APOFIKHCBNC));
	}

	private void EGFOGNEEFHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KIENJEIHOOM.BIDJHJEJAKC(() =>
		{
			POBAJJPELLC();
		});
	}

	public EPGDJIIPJEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void LCHNIKMGDPN(object BPHHALPPCME)
	{
		if (GDOKHMHOCKH != DICDLPBBPDC.Sort)
		{
			AGJAEHJDOFL();
			MapField<uint, JDEJMJAMGAI> mapField = Singleton<CPODIFCBKBB>.Instance.EGAJHCPILKF();
			if ((!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ && mapField != null && mapField.Count > 0) || Singleton<KIENJEIHOOM>.Instance.KOHILINLAGE)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantSummaryDialog);
			}
			Singleton<KIENJEIHOOM>.Instance.KOHILINLAGE = false;
		}
	}

	protected bool ABMEEIKPFLC()
	{
		return PGCDLFJOLEL.IEHPKLPNECJ(MHEMHBBDEPI()) != LEGFHIILCJH();
	}

	protected string MHEMHBBDEPI()
	{
		return "AFK_Dialog_Start_Tip_Today";
	}

	[CompilerGenerated]
	private void MBMFBBGOABB(int FBALCCPOKGO)
	{
		GDOKHMHOCKH = DICDLPBBPDC.Normal;
		CPJBEGADIPP();
	}

	public void AGJAEHJDOFL()
	{
		foreach (KeyValuePair<uint, MMHACEFCJHH> item in CLJAHAOIOFA)
		{
			item.Value.IPPHGLHMOEI();
			if (item.Key == (uint)HJPAABGGOED && !item.Value.CALAGKJPPDG.DDFOJMHHHLA(out var _))
			{
				FIDNEEDLGFB();
			}
		}
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (GDOKHMHOCKH == DICDLPBBPDC.Sort)
		{
			BOBBDFFKNOD(PJIBLJBPEAO);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	public void AIKOOBOIANL()
	{
		GAPCPHNBJAB.Clear();
		List<EPNAAAKLIGB> list = Singleton<CPODIFCBKBB>.Instance.IIKBEJBFINI();
		for (int i = 0; i < list.Count; i++)
		{
			GAPCPHNBJAB.Add(list.get_Item(i).IHCHOJFOAAJ, i);
		}
	}
}
