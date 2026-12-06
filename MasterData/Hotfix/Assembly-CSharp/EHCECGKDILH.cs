using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EHCECGKDILH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum ILNDGBBKANI
	{
		Talent,
		Gift,
		Activity
	}

	[CompilerGenerated]
	private sealed class GDLFIPBJHCC
	{
		public EHCECGKDILH _003C_003E4__this;

		public HJLJHLLOCCF item;

		public GDLFIPBJHCC()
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

		internal void ANIFHIAFODG(object o)
		{
			_003C_003E4__this.EBPOFLJGDIC.JDDIIOKDCEM(_003C_003E4__this.EGOMFPFAKDE, item.IIOABMACGMK, MJCHDMEICGH: true);
		}
	}

	[CompilerGenerated]
	private sealed class KBIOFGNEGEP
	{
		public EHCECGKDILH _003C_003E4__this;

		public HJLJHLLOCCF item;

		internal void BICOMKGPMGH(GameObject go)
		{
			_003C_003E4__this.OLDDGNPDFDF(item);
		}

		public KBIOFGNEGEP()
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

	private List<int> DHLHFGJBIGH = new List<int> { 180104, 180105, 180106 };

	private const int FDNOKPAANMO = 0;

	private int MANIKKNKPGF;

	private List<AGOFPLGPKPD> LDFDPENKMBF = new List<AGOFPLGPKPD>();

	private List<PBABGDFGAPJ> MCKJINHDIDN = new List<PBABGDFGAPJ>();

	private List<PBABGDFGAPJ> GDELAIENCAD = new List<PBABGDFGAPJ>();

	private HashSet<uint> PAMCEHPIBGM = new HashSet<uint>();

	private Dictionary<uint, HJLJHLLOCCF> IBMJJPDIJEG = new Dictionary<uint, HJLJHLLOCCF>();

	private uint LBICBEPCPJF;

	private List<NJHEFILLPKA> AKIMOEKKGKC = new List<NJHEFILLPKA>();

	private List<NPKBCGIDHLG> KKPONJHHKLC = new List<NPKBCGIDHLG>();

	private ComScreenItemV2PublicTalent LJBHMKDBLIM;

	private bool PLAGKLHPFIK;

	private bool GHAIBPEPGIK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text PKFKHBDEMNG;

	private Text ALECGJNLLNK;

	private Text PDBODOOLDOD;

	private Button GDAFPBPJKPG;

	private Component AGPLEHHNMDL;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild KOAOKFEEHHA;

	private ScrollListChild PCIDMFNEHIK;

	private VirtualListEx MJOMKFOGKLP;

	private RectTransform OHKMBHIGNEL;

	private Image MFKJAPBBBAB;

	private RectTransform PLEOELFLJOO;

	private UIRichText BNNDBLPMKPB;

	private TextFit PKEMIBECGKP;

	private RectTransform GJJCMBEKNHA;

	private RectTransform MIKLBKKBLML;

	private Text CAEDCNPAFBM;

	private Text KHLCGPMBFFP;

	private Text FJEAONFIMDO;

	private Text AMFPGGLMNAH;

	private Component DGCBHFJCAIB;

	private Animator KNLOEPNJDIK;

	private RectTransform JGIFNDFNILA;

	private RectTransform OFCBCPLJACP;

	private HIDInputBindMainPage OAPCBFCAPPC;

	private HIDInputBindMainPage AIMGDMHHJLH;

	private RectTransform CDCHOOJGOHO;

	private LuaBindingNew BCMPKEJBCBB;

	private RectTransform EGOMFPFAKDE;

	private RectTransform ODNLPLLIDCF;

	private Button MFLMLIMCNMK;

	private RectTransform CNENHOKHBBE;

	private GFPSNavigableGrid GIILINHNFPP;

	private GFPSNavigableGrid BFCPIBKMEKK;

	[CompilerGenerated]
	private void DLFFKOBGINM()
	{
		if (GHAIBPEPGIK)
		{
			PLAGKLHPFIK = false;
			LCJDDBPEHGD(NMBFAHLNFFF: false);
			if (IBMJJPDIJEG.TryGetValue(LBICBEPCPJF, out var value))
			{
				EBPOFLJGDIC.JDDIIOKDCEM(EGOMFPFAKDE, value.IIOABMACGMK);
			}
			MKKPBOKCMDG();
		}
	}

	private void JFNPNODDOLN()
	{
		Transform transform = ACFMFOBCFFI.transform;
		transform.IDHJKFFKNME(JLDANEKNAAH: false);
		LDFDPENKMBF.Clear();
		for (int i = 0; i < DHLHFGJBIGH.Count; i++)
		{
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD((i < transform.childCount) ? transform.GetChild(i) : ACFMFOBCFFI.GHHMGPGKEBD(), new FADFLBJMJCN
			{
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(DHLHFGJBIGH.get_Item(i)),
				JGHOMMNALCB = i,
				BPNKIHNBAED = MEGMPMMPFOP
			});
			LDFDPENKMBF.Add(aGOFPLGPKPD);
			aGOFPLGPKPD.PJAAFIACCHN().KJKHOEOBEPE(JLDANEKNAAH: true);
			aGOFPLGPKPD.LIFGEAPPCNK(NGADOECMJMP: true);
		}
	}

	private string DDMOCHKDFJL(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById.BCLPJLOHLBP == 0)
		{
			return string.Empty;
		}
		return EOICOPLMKAL.JGDNDCLHBNO(dataById.BCLPJLOHLBP, null, new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L));
	}

	private void MPCNKJNKGOL()
	{
		List<uint> list = Singleton<IPOOJMGOLIE>.Instance.MFLPKCCLKMF;
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true) == null)
			{
				continue;
			}
			NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num, ignoreEmpty: true);
			if (dataById != null && !string.IsNullOrEmpty(dataById.BNPGJJJBJDO.EFBNCCHMFCE) && HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.TalentKey))
			{
				PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.NHAEHLDNCLP(num);
				if (pBABGDFGAPJ == null)
				{
					pBABGDFGAPJ = new PBABGDFGAPJ(0u, num, 0uL, 0uL);
				}
				MCKJINHDIDN.Add(pBABGDFGAPJ);
			}
		}
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in Singleton<IPOOJMGOLIE>.Instance.JIMMPCFMKIA)
		{
			PAMCEHPIBGM.Add(jIMMPCFMKIum.Value.KOKKEMABOMA);
		}
		CPFJHDHAIDM(BFGDLCJNHGK());
	}

	private void MEGMPMMPFOP(int JFDBEBMJNEE)
	{
		if (MANIKKNKPGF < 0 || MANIKKNKPGF >= LDFDPENKMBF.Count)
		{
			LoggerHelper.Error($"当前toggle索引错误：{MANIKKNKPGF} =/=> [0, {LDFDPENKMBF.Count})");
			return;
		}
		GIILINHNFPP.DKLIENKLLPF();
		bool flag = JFDBEBMJNEE != 2;
		LJBHMKDBLIM?.NDDKOMBIPDE((JFDBEBMJNEE != 2) ? 1 : 2);
		if (!flag)
		{
			LJBHMKDBLIM?.EELEKGMLAGP();
		}
		LDFDPENKMBF.get_Item(MANIKKNKPGF)?.LIFGEAPPCNK(NGADOECMJMP: true);
		MANIKKNKPGF = JFDBEBMJNEE;
		LDFDPENKMBF.get_Item(MANIKKNKPGF)?.LIFGEAPPCNK(NGADOECMJMP: false);
		List<PBABGDFGAPJ> jPFCMHEDDEJ = BFGDLCJNHGK();
		LBICBEPCPJF = 0u;
		CPFJHDHAIDM(jPFCMHEDDEJ);
		CJFBAGCEKPA(jPFCMHEDDEJ);
		KIJJFAIKLHJ();
		EBPOFLJGDIC.JDDIIOKDCEM(BFCPIBKMEKK.transform, LDFDPENKMBF.get_Item(MANIKKNKPGF)?.IEOCONCPBGK()?.transform);
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		HJLJHLLOCCF hJLJHLLOCCF = new HJLJHLLOCCF(FAALMOIFKAC.transform, FAALMOIFKAC, BGPKAAKBCGP: false, BJFFNIJMPHH: false);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = hJLJHLLOCCF.GKFHOGCPLLG.gameObject,
			DMLAAAJAFLL = hJLJHLLOCCF
		};
	}

	[CompilerGenerated]
	private void LMDLOANMMII()
	{
		EKIPGDPIIJE(JMIBAFKJDJF: true);
	}

	private void MKKPBOKCMDG()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(CDCHOOJGOHO, GHAIBPEPGIK);
		HNPDKPBBNJF.EJIOKCJNFOL(CDCHOOJGOHO.GetComponent<GFPSHintContainer>()?.HFMJBAMEBMN, GHAIBPEPGIK);
		bool jLDANEKNAAH = GHAIBPEPGIK && PLAGKLHPFIK;
		HNPDKPBBNJF.EJIOKCJNFOL(ODNLPLLIDCF, jLDANEKNAAH);
		HNPDKPBBNJF.EJIOKCJNFOL(ODNLPLLIDCF.GetComponent<GFPSHintContainer>()?.HFMJBAMEBMN, jLDANEKNAAH);
		HNPDKPBBNJF.EJIOKCJNFOL(CNENHOKHBBE.GetComponent<GFPSHintContainer>()?.HFMJBAMEBMN, JLDANEKNAAH: true);
	}

	private void KIJJFAIKLHJ()
	{
		for (int i = 0; i < LDFDPENKMBF.Count; i++)
		{
			AGOFPLGPKPD aGOFPLGPKPD = LDFDPENKMBF.get_Item(i);
			if (i != 0)
			{
				_ = 1;
			}
			aGOFPLGPKPD.OHCIPMJEGKO(KGLHBNLBMMA: false);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF EFAKEPODPEA)
	{
		KBIOFGNEGEP CS_0024_003C_003E8__locals11 = new KBIOFGNEGEP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		PBABGDFGAPJ pBABGDFGAPJ = GDELAIENCAD.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals11.item = EFAKEPODPEA.DMLAAAJAFLL as HJLJHLLOCCF;
		MHCKECCEIAH.DCCGIKDBLPO(EFAKEPODPEA.DNGMPHCIJAM.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.OLDDGNPDFDF(CS_0024_003C_003E8__locals11.item);
		};
		CS_0024_003C_003E8__locals11.item.PKBKGFGNFBL(pBABGDFGAPJ, AODAJENKGLL.Public, 0u, OFCHLPFBJHJ: false, EFJOANLKDBF: true);
		CS_0024_003C_003E8__locals11.item.NKKEJDKGIKJ(BLMAOJBOADE: false);
		uint num = Singleton<IPOOJMGOLIE>.Instance.ABOBFNEFJHG(pBABGDFGAPJ.KOKKEMABOMA);
		if (num == 34 || num == 35)
		{
			CS_0024_003C_003E8__locals11.item.NEKENOLFAJM(!CBIGFBPPIJF(pBABGDFGAPJ.KOKKEMABOMA));
		}
		else
		{
			CS_0024_003C_003E8__locals11.item.NEKENOLFAJM(!CBIGFBPPIJF(pBABGDFGAPJ.KOKKEMABOMA) && !Singleton<IPOOJMGOLIE>.Instance.NMHCDCIANIJ(pBABGDFGAPJ.KOKKEMABOMA));
		}
		CS_0024_003C_003E8__locals11.item.MKHOMKGKKHK(JMIBAFKJDJF: false);
		IBMJJPDIJEG.set_Item(pBABGDFGAPJ.KOKKEMABOMA, CS_0024_003C_003E8__locals11.item);
		CS_0024_003C_003E8__locals11.item.ABDBEGAKMLM(BLMAOJBOADE: false);
		if (LBICBEPCPJF == 0)
		{
			if (GDELAIENCAD.Count > 0 && IBMJJPDIJEG.TryGetValue(GDELAIENCAD.get_Item(0).KOKKEMABOMA, out var value))
			{
				OLDDGNPDFDF(value);
			}
		}
		else if (pBABGDFGAPJ.KOKKEMABOMA == LBICBEPCPJF)
		{
			OLDDGNPDFDF(LBICBEPCPJF);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AIMGDMHHJLH.IBNJIPPNIJI(HFAKLOGEFPC);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		NADJMOMPCGA();
		MPCNKJNKGOL();
		JFNPNODDOLN();
		BNKLBBOHALA();
		NHGANGHNBGP();
		MEGMPMMPFOP(0);
	}

	private void NHGANGHNBGP()
	{
		EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			if (GHAIBPEPGIK)
			{
				PLAGKLHPFIK = true;
				LCJDDBPEHGD(NMBFAHLNFFF: true);
				BCMPKEJBCBB.DHNDPMHPEJB(PCIDMFNEHIK.transform);
				BCMPKEJBCBB.KNLHDKELCAF(PCIDMFNEHIK.transform);
				MKKPBOKCMDG();
			}
		});
		BCMPKEJBCBB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_0003: Read out of bounds.*/;
		});
		BCMPKEJBCBB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_0003: Read out of bounds.*/;
		}, PPMBNIEFEDN.Common_Circle);
	}

	private void EKIPGDPIIJE(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(MLLNNPOCEDM.transform);
		}
		else
		{
			EBPOFLJGDIC.LOBPLAJMABN(MLLNNPOCEDM.transform);
		}
	}

	private void BNKLBBOHALA()
	{
		Transform transform = KOAOKFEEHHA.transform;
		AKIMOEKKGKC.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			child.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKIMOEKKGKC.Add(new NJHEFILLPKA(child));
		}
	}

	private void CALFKFGPOJI()
	{
		CAEDCNPAFBM.text = HOMJKCMHFCE.OEFJKLGKDEC(180108);
		KHLCGPMBFFP.text = HOMJKCMHFCE.OEFJKLGKDEC(180109);
	}

	private void PGNILOLMILN()
	{
		CPFJHDHAIDM(LJBHMKDBLIM.FNOOFEDENDP() as List<PBABGDFGAPJ>);
	}

	private List<PBABGDFGAPJ> BFGDLCJNHGK()
	{
		GDELAIENCAD.Clear();
		uint num = 0u;
		switch ((ILNDGBBKANI)MANIKKNKPGF)
		{
		case ILNDGBBKANI.Talent:
			num = 34u;
			break;
		case ILNDGBBKANI.Gift:
			num = 35u;
			break;
		}
		foreach (PBABGDFGAPJ item in MCKJINHDIDN)
		{
			uint num2 = Singleton<IPOOJMGOLIE>.Instance.ABOBFNEFJHG(item.KOKKEMABOMA);
			if (num2 == uint.MaxValue)
			{
				if (num == 0)
				{
					GDELAIENCAD.Add(item);
				}
			}
			else if (num2 == num)
			{
				GDELAIENCAD.Add(item);
			}
			else if (num == 0 && num2 != 34 && num2 != 35)
			{
				GDELAIENCAD.Add(item);
			}
		}
		if (LJBHMKDBLIM == null)
		{
			LJBHMKDBLIM = Singleton<NNHAJKKJGGJ>.Instance.HKKPKGAOKJH(EIOLKJPFNDD.gameObject, GDELAIENCAD, PGNILOLMILN);
			LJBHMKDBLIM.GFAECFADMHI(() =>
			{
				EKIPGDPIIJE(JMIBAFKJDJF: true);
			});
			LJBHMKDBLIM.LNIMLDKACDE(() =>
			{
				EKIPGDPIIJE(JMIBAFKJDJF: false);
			});
			LJBHMKDBLIM.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			bool flag = MANIKKNKPGF != 2;
			LJBHMKDBLIM.NDDKOMBIPDE((MANIKKNKPGF != 2) ? 1 : 2);
			if (!flag)
			{
				LJBHMKDBLIM.EELEKGMLAGP();
			}
		}
		else
		{
			LJBHMKDBLIM.ELJBEGGFCNM(GDELAIENCAD);
		}
		LJBHMKDBLIM.LGCNDICBEGJ();
		LJBHMKDBLIM.KJKHOEOBEPE(GDELAIENCAD.Count > 0);
		return LJBHMKDBLIM.FNOOFEDENDP() as List<PBABGDFGAPJ>;
	}

	[CompilerGenerated]
	private void IMBJGHEGNDI(HIDInputActionBinding PEGKPGKABMP)
	{
		if (GHAIBPEPGIK)
		{
			PLAGKLHPFIK = true;
			LCJDDBPEHGD(NMBFAHLNFFF: true);
			BCMPKEJBCBB.DHNDPMHPEJB(PCIDMFNEHIK.transform);
			BCMPKEJBCBB.KNLHDKELCAF(PCIDMFNEHIK.transform);
			MKKPBOKCMDG();
		}
	}

	private void OLDDGNPDFDF(HJLJHLLOCCF OIAPNLFMIFI, bool OLIOONLPCGF = false)
	{
		GDLFIPBJHCC CS_0024_003C_003E8__locals8 = new GDLFIPBJHCC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		if (CS_0024_003C_003E8__locals8.item != null)
		{
			if (IBMJJPDIJEG.TryGetValue(LBICBEPCPJF, out var value))
			{
				value.NKKEJDKGIKJ(BLMAOJBOADE: false);
			}
			LBICBEPCPJF = CS_0024_003C_003E8__locals8.item.EANMONEKEFL.KOKKEMABOMA;
			CS_0024_003C_003E8__locals8.item.NKKEJDKGIKJ(BLMAOJBOADE: true);
			JNHAAKFHFAK(OLIOONLPCGF);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.EBPOFLJGDIC.JDDIIOKDCEM(CS_0024_003C_003E8__locals8._003C_003E4__this.EGOMFPFAKDE, CS_0024_003C_003E8__locals8.item.IIOABMACGMK, MJCHDMEICGH: true);
			});
			Singleton<IPOOJMGOLIE>.Instance.INOKEFJKBOA(LBICBEPCPJF);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
			KIJJFAIKLHJ();
		}
	}

	[CompilerGenerated]
	private void FACJMLEFOFA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JNHAAKFHFAK(bool OLIOONLPCGF = false)
	{
		if (LBICBEPCPJF == 0)
		{
			OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: true);
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LBICBEPCPJF);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LBICBEPCPJF);
		if (dataById != null && dataById2 != null)
		{
			DCLHIBHKHKB.text = (string.IsNullOrEmpty(dataById.BNPGJJJBJDO.EFBNCCHMFCE) ? "[-]" : dataById.BNPGJJJBJDO.EFBNCCHMFCE);
			POLLHGLNHMB.text = dataById?.HMBHHBPCHIP?.EFBNCCHMFCE ?? "";
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById2.IILPPJKCLIO);
			NLLBCCCCKIL(dataById.NJAPFKJDJBP);
			bool flag = false;
			string text = DDMOCHKDFJL(LBICBEPCPJF);
			bool flag2 = !MFOJJCADFLK.FNGCCMMKDEK(text);
			BNNDBLPMKPB.text = text;
			BNNDBLPMKPB.KJKHOEOBEPE(flag2);
			flag = flag2;
			bool flag3 = false;
			PKEMIBECGKP.KJKHOEOBEPE(flag3);
			flag |= flag3;
			OFCBCPLJACP.KJKHOEOBEPE(flag);
			uint num = Singleton<IPOOJMGOLIE>.Instance.ABOBFNEFJHG(LBICBEPCPJF);
			bool flag4 = Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(LBICBEPCPJF);
			if (num == 34 || num == 35)
			{
				GJJCMBEKNHA.KJKHOEOBEPE(!flag4);
				MIKLBKKBLML.KJKHOEOBEPE(flag4);
			}
			else
			{
				GJJCMBEKNHA.KJKHOEOBEPE(JLDANEKNAAH: false);
				MIKLBKKBLML.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			FBKFCKFGMKK(dataById2, !flag4);
			if (!OLIOONLPCGF)
			{
				KNLOEPNJDIK.SetTrigger("Switch");
			}
			MKKPBOKCMDG();
		}
	}

	private void CJFBAGCEKPA(List<PBABGDFGAPJ> JPFCMHEDDEJ)
	{
		int count = JPFCMHEDDEJ.Count;
		int num = 0;
		string empty = string.Empty;
		bool flag = MANIKKNKPGF == HNPDKPBBNJF.PKJPHFKJKFG(ILNDGBBKANI.Activity);
		for (int i = 0; i < count; i++)
		{
			if (CBIGFBPPIJF(JPFCMHEDDEJ.get_Item(i).KOKKEMABOMA) || (flag && Singleton<IPOOJMGOLIE>.Instance.NMHCDCIANIJ(JPFCMHEDDEJ.get_Item(i).KOKKEMABOMA)))
			{
				num++;
			}
		}
		empty = ((!flag) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(180111), num.ToString(), count.ToString()) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(180113), $"{num}/{count}"));
		AMFPGGLMNAH.text = empty;
	}

	private void CPFJHDHAIDM(List<PBABGDFGAPJ> JPFCMHEDDEJ)
	{
		bool flag = JPFCMHEDDEJ.Count == 0;
		FJEAONFIMDO.KJKHOEOBEPE(flag);
		AMFPGGLMNAH.KJKHOEOBEPE(!flag);
		OHKMBHIGNEL.KJKHOEOBEPE(!flag);
		MJOMKFOGKLP.ABEOKLHACPO = IMEGMNLEKDE;
		MJOMKFOGKLP.PLPAJEHLGFB = IBKHNIKNMJB;
		MJOMKFOGKLP.NDHGHLJMJKB = JPFCMHEDDEJ.Count;
		MJOMKFOGKLP.OOBMAFNFHCM();
		MJOMKFOGKLP.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJOMKFOGKLP.KJKHOEOBEPE(JLDANEKNAAH: true);
		GBLMPMMILEK(1, CGHPPHEPHGK: false);
	}

	private void NLLBCCCCKIL(uint DJNFPLOFLIE)
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.None);
		int num2 = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.AllEnd);
		int num3 = 0;
		for (int i = num; i < num2; i++)
		{
			DevelopProperty developProperty = (DevelopProperty)i;
			if (developProperty == DevelopProperty.None)
			{
				continue;
			}
			int num4 = DHCBOKOAOOE.DBCGCFFKLEO(DJNFPLOFLIE, developProperty);
			if (num4 <= 0)
			{
				continue;
			}
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
			if (dOJMNCEFIOO != null)
			{
				string lOFOELMBDBM = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE;
				double num5 = num4;
				string iMBDBDFDNLH = "";
				if (dOJMNCEFIOO.LHDBHFGNLEJ == 2)
				{
					num5 /= 10.0;
					iMBDBDFDNLH = math.floor(num5 * 10.0 + 0.5) / 10.0 + "%";
				}
				NJHEFILLPKA nJHEFILLPKA;
				if (num3 < AKIMOEKKGKC.Count)
				{
					nJHEFILLPKA = AKIMOEKKGKC.get_Item(num3);
				}
				else
				{
					nJHEFILLPKA = new NJHEFILLPKA(KOAOKFEEHHA.GHHMGPGKEBD());
					AKIMOEKKGKC.Add(nJHEFILLPKA);
				}
				nJHEFILLPKA.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
				nJHEFILLPKA.FJCKNDEFDKB(lOFOELMBDBM, iMBDBDFDNLH);
				nJHEFILLPKA.FCHGPGONDMM(KGLHBNLBMMA: true);
				num3++;
			}
		}
		for (int j = num3; j < AKIMOEKKGKC.Count; j++)
		{
			AKIMOEKKGKC.get_Item(j).IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (AKIMOEKKGKC.Count == 1)
		{
			AKIMOEKKGKC.get_Item(0).GEDICHJCIBN(KGLHBNLBMMA: true);
			return;
		}
		for (int k = 0; k < num3; k++)
		{
			AKIMOEKKGKC.get_Item(k).GEDICHJCIBN(k != num3 - 1);
		}
	}

	private void OLDDGNPDFDF(uint EGKGCKCLHHJ)
	{
		if (IBMJJPDIJEG.TryGetValue(EGKGCKCLHHJ, out var value))
		{
			OLDDGNPDFDF(value, LBICBEPCPJF == EGKGCKCLHHJ);
		}
		else
		{
			LoggerHelper.Error($"没有找到列表数据: talentId[{EGKGCKCLHHJ}]");
		}
	}

	private bool CBIGFBPPIJF(uint LHGKAOAFCJL)
	{
		return PAMCEHPIBGM.Contains(LHGKAOAFCJL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AGPLEHHNMDL = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Content");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		PCIDMFNEHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAccessList");
		MJOMKFOGKLP = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualList_GrpChrList");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
		BNNDBLPMKPB = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Skill");
		PKEMIBECGKP = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_DutyDescribe");
		GJJCMBEKNHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotOwned");
		MIKLBKKBLML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Owned");
		CAEDCNPAFBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NotOwned");
		KHLCGPMBFFP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Owned");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<Component>("mAutoScrollFade_Content");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JGIFNDFNILA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAccess");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		OAPCBFCAPPC = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_ChrTalentSetDialog");
		AIMGDMHHJLH = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_GrpAccess");
		CDCHOOJGOHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSAccess");
		BCMPKEJBCBB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_GrpAccess");
		EGOMFPFAKDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrList");
		ODNLPLLIDCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSGoto");
		MFLMLIMCNMK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PSAccess");
		CNENHOKHBBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSClose");
		GIILINHNFPP = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpChrList");
		BFCPIBKMEKK = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpTopTab");
	}

	private void GBLMPMMILEK(int JFDBEBMJNEE, bool CGHPPHEPHGK)
	{
		RectTransform component = FAALMOIFKAC.GetComponent<RectTransform>();
		GridLayoutGroup component2 = component.transform.GetComponent<GridLayoutGroup>();
		float num = (component2.spacing.y + component2.cellSize.y) * (((float)JFDBEBMJNEE - 1f) / 5f);
		MJOMKFOGKLP.velocity = Vector2.zero;
		if (CGHPPHEPHGK)
		{
			FLDPHCBCHLC.HEJEFEKHGNE(component, num, 0.5f);
		}
		else
		{
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, num);
		}
	}

	private void NADJMOMPCGA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GBLMPMMILEK(1, CGHPPHEPHGK: false);
		IBMJJPDIJEG.Clear();
		foreach (NJHEFILLPKA item in AKIMOEKKGKC)
		{
			item.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		AKIMOEKKGKC.Clear();
		for (int i = 0; i < KKPONJHHKLC.Count; i++)
		{
			KKPONJHHKLC.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		KKPONJHHKLC.Clear();
		if (LJBHMKDBLIM != null)
		{
			LJBHMKDBLIM.MHEEICBDOEE();
			LJBHMKDBLIM = null;
		}
		BFCPIBKMEKK.EBIKHOOHOCH();
	}

	[CompilerGenerated]
	private void LMLEGCLAGNH(HIDInputActionBinding PEGKPGKABMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void OANGMJAGJDN()
	{
		EKIPGDPIIJE(JMIBAFKJDJF: false);
	}

	private void LCJDDBPEHGD(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			AIMGDMHHJLH.LOBPLAJMABN();
		}
		else
		{
			EIDPDFOLFJB();
		}
		MKKPBOKCMDG();
	}

	[CompilerGenerated]
	private void INDAICMMOKC(HIDInputActionBinding PEGKPGKABMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void FBKFCKFGMKK(OIJFLKHENML OEDJAIAEONJ, bool IIIHNICNCIB = true)
	{
		GHAIBPEPGIK = false;
		if (!IIIHNICNCIB || OEDJAIAEONJ.OANPEGLCBNJ == "")
		{
			JGIFNDFNILA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		JGIFNDFNILA.KJKHOEOBEPE(JLDANEKNAAH: true);
		int num = 0;
		string[] array = OEDJAIAEONJ.OANPEGLCBNJ.Split(',');
		foreach (string text in array)
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				continue;
			}
			int.TryParse(text, out var result);
			EBGLLDNOAOO dataById = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(result);
			if (dataById == null)
			{
				continue;
			}
			uint.TryParse(dataById.EAHFEBDIEJH, out var result2);
			JIPGEIIMFKB dataById2 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(result2, ignoreEmpty: true);
			string text2 = string.Empty;
			bool flag = false;
			if (MANIKKNKPGF == 1 && (dataById2?.MEEEPLDGHBJ ?? 0) == 1310 && uint.TryParse(dataById2?.FJOHFBDLKDH ?? "", out var result3))
			{
				uint num2 = Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(result3);
				PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num2);
				if (dataById3 != null)
				{
					text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(180114), dataById3.LOFOELMBDBM.EFBNCCHMFCE);
					flag = num2 != result3;
				}
			}
			if (MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				text2 = dataById.FGEANDDHBBM.EFBNCCHMFCE;
			}
			DLCGAOGPOJO bLBAOLKJKLI = new DLCGAOGPOJO(text2, dataById.PAPJDGEPNMB, dataById, OEDJAIAEONJ, null);
			NPKBCGIDHLG nPKBCGIDHLG;
			if (num >= KKPONJHHKLC.Count)
			{
				nPKBCGIDHLG = new NPKBCGIDHLG(PCIDMFNEHIK.GHHMGPGKEBD());
				KKPONJHHKLC.Add(nPKBCGIDHLG);
			}
			else
			{
				nPKBCGIDHLG = KKPONJHHKLC.get_Item(num);
			}
			nPKBCGIDHLG.PKBKGFGNFBL(bLBAOLKJKLI, IOACOOONPAD: false);
			if (flag)
			{
				nPKBCGIDHLG.MOBOAFFKKIN(new Dictionary<uint, uint> { { 1u, 1u } });
			}
			else
			{
				nPKBCGIDHLG.MOBOAFFKKIN(null);
			}
			if (nPKBCGIDHLG.KEAPCLHIBFO)
			{
				GHAIBPEPGIK = true;
				nPKBCGIDHLG.NHGANGHNBGP();
			}
			else
			{
				nPKBCGIDHLG.KHICNFFGEAK();
			}
			num++;
		}
	}

	[CompilerGenerated]
	private void ONOHPDMOEHF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public EHCECGKDILH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
