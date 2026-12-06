using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFCBOHICOCA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AMBPIHBALCL> KCGMCLIFOAI = new List<AMBPIHBALCL>();

	private List<ELEDCBFONGL> JDKNLEMEMIP = new List<ELEDCBFONGL>();

	private DANBANMBJHL DPOJDKCOLCA;

	private MAILIGGMICF IOMJJOIODFH;

	private AJKNCHEJGEA POMJAFHMFNI;

	private long JCFDAMEPHAE;

	private ELEDCBFONGL EKFEKPBBOFK;

	private bool FFLOBPPFHPI;

	private AJKNCHEJGEA MJEMPNMDHPN;

	private List<uint> DOFDIMPANLJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform IFGBHFMBHJO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text BENCIODCELI;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Button JEDHGJHKJFH;

	private Button GHINPAFHJAJ;

	private Button LKCDBAIEFKO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private SuperGridScrollerController NJDEOPFIAEJ;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform LAOIBEMHFKD;

	private Text PDPBKBJGDEM;

	private Animator JHFAECMLBJF;

	private Image JLAOPHIJGLJ;

	private GFButton EHEHFLOKMCG;

	private GFButton EALNDELFOFN;

	private void KGABHEDEIKG()
	{
		NJDEOPFIAEJ.NDHGHLJMJKB = DOFDIMPANLJ.Count;
		NJDEOPFIAEJ.FFBODONHIOJ();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (FFLOBPPFHPI)
		{
			return;
		}
		RepeatedField<uint> repeatedField = DPOJDKCOLCA.MMDABBJGEAC;
		for (int num = repeatedField.Count - 1; num >= 0; num--)
		{
			CAGJJEPHEDN cAGJJEPHEDN = Singleton<BMDIPEFJKEB>.Instance.HAMLDOFDENP(repeatedField[num]);
			if (cAGJJEPHEDN != null && cAGJJEPHEDN.IDHNKHMOEHN)
			{
				GLNKAJAEFPA(JDKNLEMEMIP.get_Item(num).NPCEDOIIEKP().BJHIGAPDGBP, JDKNLEMEMIP.get_Item(num));
				break;
			}
		}
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		int num = Singleton<BMDIPEFJKEB>.Instance.BMFNMPIDAIE();
		if (num != 0)
		{
			JBHMEOLFPDG dataById = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(num);
			Singleton<BMDIPEFJKEB>.Instance.HCLPMONNGHN(0);
			if (dataById != null)
			{
				Color dEMILDDLMBN = Color.black;
				switch (num)
				{
				case 1:
					dEMILDDLMBN = OGHFECDKBND.EKGLBEDEPMM;
					break;
				case 2:
					dEMILDDLMBN = OGHFECDKBND.ICDHMBGENPO;
					break;
				case 3:
					dEMILDDLMBN = OGHFECDKBND.KHHGKLHNJPF;
					break;
				}
				PDOCNHDPILG.HDPHPAADLHB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(460004), dataById.MOLMKCBPIAH.EFBNCCHMFCE), dEMILDDLMBN);
			}
		}
		if (EKFEKPBBOFK != null)
		{
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: true);
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: false);
		}
	}

	public void GIPDDCMJMBA()
	{
		RepeatedField<uint> repeatedField = DPOJDKCOLCA.MMDABBJGEAC;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			ELEDCBFONGL eLEDCBFONGL = null;
			if (i >= JDKNLEMEMIP.Count)
			{
				eLEDCBFONGL = new ELEDCBFONGL(EMDFAECEFCL.GHHMGPGKEBD());
				JDKNLEMEMIP.Add(eLEDCBFONGL);
			}
			else
			{
				eLEDCBFONGL = JDKNLEMEMIP.get_Item(i);
			}
			eLEDCBFONGL.PKBKGFGNFBL(repeatedField[i], GLNKAJAEFPA, i);
		}
	}

	private void MAIFJPCNBGP()
	{
		if (IFGBHFMBHJO != null)
		{
			IFGBHFMBHJO.parent.KJKHOEOBEPE(Singleton<BMDIPEFJKEB>.Instance.KCNIJFGPIBM());
		}
		if (HCCCMKBBEIF != null)
		{
			HCCCMKBBEIF.parent.KJKHOEOBEPE(Singleton<BMDIPEFJKEB>.Instance.POBHCHIHGAI());
		}
	}

	private void CIBHKKGJLFC()
	{
		DCLHIBHKHKB.text = DPOJDKCOLCA.KHPIPKEKHGN.EFBNCCHMFCE;
		AEAEMNGPIFA.text = "";
		BENCIODCELI.text = DPOJDKCOLCA.JCCADHNHNNC.EFBNCCHMFCE;
		PCIKKIOHMNI();
		KGABHEDEIKG();
		GIPDDCMJMBA();
	}

	private void HFCGHBKBIIH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRewardDialog, Singleton<BMDIPEFJKEB>.Instance.CNOHJEEMEFI);
	}

	public HFCBOHICOCA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void GBHFHPMBEPE(object BPNAMLNEDMJ)
	{
		if (EKFEKPBBOFK != null)
		{
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: true);
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: false);
		}
	}

	private void LGACODJMIEK(GameObject PJIBLJBPEAO)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(DPOJDKCOLCA.LHNKFCFEPCO)?.BJHIGAPDGBP;
		int num = -1;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(repeatedField[i]).OGMGGKHICJH != 0)
				{
					num = i;
					break;
				}
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootSkillDialog, num);
	}

	private unsafe void IGFIOIKFKEO()
	{
		DOFDIMPANLJ = ((IEnumerable<uint>)DPOJDKCOLCA.GBLNDGCCJJJ).OrderByDescending((Func<uint, bool>)((uint o) =>
		{
			if (6uL != 660157236uL)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ != /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0011: Stack underflow*/ = /*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: Invalid branch target*/;
		})).ToList();
	}

	private void KFFLGAFACJG(long HAKHMKADMOO)
	{
		JCFDAMEPHAE = HAKHMKADMOO;
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		int num = (int)(HAKHMKADMOO - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		POMJAFHMFNI = JMNKAHAFJKC(1f, ACKJIDDEADG, HAKHMKADMOO, num + 1);
	}

	private void PCIKKIOHMNI()
	{
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41314u, JGPPPDCNMEA);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as DJINJDPMHFF).PKBKGFGNFBL(JFDBEBMJNEE, DOFDIMPANLJ.get_Item(JFDBEBMJNEE), LNFDMFPNLHI);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < JDKNLEMEMIP.Count; i++)
		{
			JDKNLEMEMIP.get_Item(i).MHEEICBDOEE();
		}
		JDKNLEMEMIP.Clear();
		for (int j = 0; j < KCGMCLIFOAI.Count; j++)
		{
			KCGMCLIFOAI.get_Item(j).MHEEICBDOEE();
		}
		KCGMCLIFOAI.Clear();
		FFLOBPPFHPI = false;
		MODICEEOPPK();
	}

	private void GMEFNBIMCGK(LoopGridViewItem FJBGLHBOJJI)
	{
		DJINJDPMHFF iMBDBDFDNLH = new DJINJDPMHFF(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void EKDBNFGOFHG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootChrSelPanel);
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		IFGBHFMBHJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint0");
		JOPOBCPDHCB();
		DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(BMDIPEFJKEB.HALKIJFLACK);
		IGFIOIKFKEO();
		NJDEOPFIAEJ.FNDPOPNPFMI = GMEFNBIMCGK;
		NJDEOPFIAEJ.PLPAJEHLGFB = LONFKADMIAH;
		CIBHKKGJLFC();
		BKLNOBHICGJ();
	}

	private void JGPPPDCNMEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IGFIOIKFKEO();
		KGABHEDEIKG();
		GIPDDCMJMBA();
		RepeatedField<uint> repeatedField = DPOJDKCOLCA.MMDABBJGEAC;
		for (int num = repeatedField.Count - 1; num >= 0; num--)
		{
			CAGJJEPHEDN cAGJJEPHEDN = Singleton<BMDIPEFJKEB>.Instance.HAMLDOFDENP(repeatedField[num]);
			if (cAGJJEPHEDN != null && cAGJJEPHEDN.IDHNKHMOEHN)
			{
				GLNKAJAEFPA(JDKNLEMEMIP.get_Item(num).NPCEDOIIEKP().BJHIGAPDGBP, JDKNLEMEMIP.get_Item(num));
				break;
			}
		}
	}

	private unsafe void CBFDECDAMON(GameObject PJIBLJBPEAO)
	{
		if (APINDAPFNOF.JFOFLEACLHM())
		{
			APINDAPFNOF.LBKGEJBOKOA();
			Singleton<BFCFEOIOHLE>.Instance.JFMDIINDDKD(1u, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK.RankGun, null, (int code3) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and F4
				if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0001: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_0010: Stack underflow*/ >= 0.00043269445f)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/] = *(float*)(nint)/*Error near IL_0013: Stack underflow*/;
				if (/*Error near IL_001b: Stack underflow*/ >= /*Error near IL_0014: ldarg 57 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error near IL_001e: Unknown opcode: 0xE1*/;
			});
		}
		else
		{
			DFPNANHHJIJ lCHDHKPOFMB = new DFPNANHHJIJ
			{
				NCOMDIFMKLO = KMAGFDJFJOP.LobbyShootspace,
				BEBCKBIEIDE = Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRankDialog, lCHDHKPOFMB);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if ((EKFEKPBBOFK != null && Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI != EKFEKPBBOFK.DPOHOKKBOOK.BJHIGAPDGBP) || FFLOBPPFHPI)
		{
			for (int i = 0; i < JDKNLEMEMIP.Count; i++)
			{
				if (JDKNLEMEMIP.get_Item(i).DPOHOKKBOOK.IHCHOJFOAAJ == Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI)
				{
					GLNKAJAEFPA(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, JDKNLEMEMIP.get_Item(i));
					break;
				}
			}
		}
		FFLOBPPFHPI = false;
		if (EKFEKPBBOFK != null)
		{
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: true);
			EKFEKPBBOFK.GHFBIPNAGJM(JJBLGHEKMCD: false);
		}
		MAIFJPCNBGP();
		bool flag = DPOJDKCOLCA.PEPIMFCFBBO > 0;
		LAOIBEMHFKD.gameObject.JMHGAPHAOEO(flag);
		if (flag)
		{
			PDPBKBJGDEM.text = JPKBLHJDOAI.MEKONCAOKFG(DPOJDKCOLCA.HIMJPDMDOHB);
			bool value = Singleton<BMDIPEFJKEB>.Instance.NEEDLCDBOKB();
			JHFAECMLBJF.SetBool("Bool", value);
			LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DPOJDKCOLCA.PEPIMFCFBBO);
			MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(DPOJDKCOLCA.PEPIMFCFBBO);
			if (dataById != null)
			{
				JLAOPHIJGLJ.sprite = APCFNMEIDEM.ICELCMNAENC(dataById.BBMNEBPFMPL);
			}
		}
	}

	private void HNPMFJJKBCP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootSkillDialog, -1);
	}

	private void ACKJIDDEADG(object BPNAMLNEDMJ)
	{
		long num = (long)BPNAMLNEDMJ;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), NJLJGIPKOMP.DPNHHMCGAOC(num));
		}
		else
		{
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), "0" + HOMJKCMHFCE.OEFJKLGKDEC(50));
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object d) =>
			{
				Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41314u, JGPPPDCNMEA);
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
		Singleton<MessageSystemEx>.Instance.SendMessage(41605u, null);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		CIBHKKGJLFC();
		FFLOBPPFHPI = true;
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(JEDHGJHKJFH).onClick = HNPMFJJKBCP;
		MHCKECCEIAH.DCCGIKDBLPO(GHINPAFHJAJ).onClick = HFCGHBKBIIH;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = EKDBNFGOFHG;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = CBFDECDAMON;
		MHCKECCEIAH.DCCGIKDBLPO(EALNDELFOFN).onClick = LGACODJMIEK;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
	}

	private void GLNKAJAEFPA(uint CNIAKPFKFJF, ELEDCBFONGL EJPHMBMDPEG)
	{
		if (CNIAKPFKFJF > DPOJDKCOLCA.MMDABBJGEAC[0])
		{
			Singleton<BMDIPEFJKEB>.Instance.LGGKHPABJAB.TryGetValue(CNIAKPFKFJF - 1, out var value);
			if (value == null || !value.IDHNKHMOEHN)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800008));
				return;
			}
		}
		Singleton<BMDIPEFJKEB>.Instance.LGGKHPABJAB.TryGetValue(CNIAKPFKFJF, out var value2);
		if (value2 == null)
		{
			return;
		}
		if (!value2.IDHNKHMOEHN)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootBuyDialog, new PGBHGMCMELG
			{
				BJHIGAPDGBP = CNIAKPFKFJF,
				JPGEEKBDADE = ENPFCNDIMII.Chapter,
				JGHOMMNALCB = EJPHMBMDPEG.JGHOMMNALCB
			});
			return;
		}
		EKFEKPBBOFK = EJPHMBMDPEG;
		Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI = CNIAKPFKFJF;
		for (int i = 0; i < JDKNLEMEMIP.Count; i++)
		{
			JDKNLEMEMIP.get_Item(i).GHFBIPNAGJM(JJBLGHEKMCD: true);
		}
		EJPHMBMDPEG.GHFBIPNAGJM(JJBLGHEKMCD: false);
		MJEMPNMDHPN = JMNKAHAFJKC(OMMJIBKJKGE.ABLHBPMGCNO, GBHFHPMBEPE);
		ALECGJNLLNK.text = value2.DHJGDEJOFCP.ToString();
		MIFDJNKHAEC.text = value2.JPHBINHCMEL.ToString();
	}

	private void LNFDMFPNLHI(uint GLMHFKJLMDP, bool NICMJKNHLGO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootBuyDialog, new PGBHGMCMELG
		{
			BJHIGAPDGBP = GLMHFKJLMDP,
			JPGEEKBDADE = ENPFCNDIMII.Gun,
			OBIJECNIPDF = NICMJKNHLGO
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		JEDHGJHKJFH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuff");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NJDEOPFIAEJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSGS_chr");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		LAOIBEMHFKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpChrUp");
		PDPBKBJGDEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrUp");
		JHFAECMLBJF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimaChrUp");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
		EALNDELFOFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrUp");
	}
}
