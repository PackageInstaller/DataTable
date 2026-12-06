using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDDOMEKGAPC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint BBADBPKMNDA = 9001u;

	private List<AMBPIHBALCL> KCGMCLIFOAI = new List<AMBPIHBALCL>();

	private List<BIKFMJEAFAJ> JDKNLEMEMIP = new List<BIKFMJEAFAJ>();

	private DALANANJKPD DDBKPCHLJDC;

	private KCGABDGICPG LCKIJLBGJKO;

	private FIIHKPPPKLA LLKBPDMLDIB;

	private DANBANMBJHL DPOJDKCOLCA;

	private MAILIGGMICF IOMJJOIODFH;

	private AJKNCHEJGEA POMJAFHMFNI;

	private long JCFDAMEPHAE;

	private BIKFMJEAFAJ EKFEKPBBOFK;

	private bool FFLOBPPFHPI;

	private MFNFLIEADHP AIEEOHNGEGG;

	private AJKNCHEJGEA MJEMPNMDHPN;

	private RectTransform BACIJIDBBMP;

	private RectTransform IDKMKGEBCHJ;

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

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform LAOIBEMHFKD;

	private Text PDPBKBJGDEM;

	private Animator JHFAECMLBJF;

	private Image JLAOPHIJGLJ;

	private GFButton EHEHFLOKMCG;

	private GFButton EALNDELFOFN;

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
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		LAOIBEMHFKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpChrUp");
		PDPBKBJGDEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrUp");
		JHFAECMLBJF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimaChrUp");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
		EALNDELFOFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrUp");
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
	}

	public LDDOMEKGAPC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void GBHFHPMBEPE(object BPNAMLNEDMJ)
	{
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
			BIKFMJEAFAJ bIKFMJEAFAJ = null;
			if (i >= JDKNLEMEMIP.Count)
			{
				bIKFMJEAFAJ = new BIKFMJEAFAJ(EMDFAECEFCL.GHHMGPGKEBD());
				JDKNLEMEMIP.Add(bIKFMJEAFAJ);
			}
			else
			{
				bIKFMJEAFAJ = JDKNLEMEMIP.get_Item(i);
			}
			bIKFMJEAFAJ.PKBKGFGNFBL(repeatedField[i], GLNKAJAEFPA, i);
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		if (Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(Singleton<BDFHNBHCONP>.Instance.DFEOIGMPEBP, 21004u, out var _, out var _))
		{
			Singleton<BDFHNBHCONP>.Instance.BGCAEAAMFGH(Singleton<BDFHNBHCONP>.Instance.DFEOIGMPEBP, PHLDJPJEFPJ);
		}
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

	private void PHLDJPJEFPJ(int MKMECBCAONH)
	{
		if (MKMECBCAONH != -1000001)
		{
			return;
		}
		CIBHKKGJLFC();
		for (int i = 0; i < JDKNLEMEMIP.Count; i++)
		{
			if (JDKNLEMEMIP.get_Item(i).DPOHOKKBOOK.IHCHOJFOAAJ == Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI)
			{
				GLNKAJAEFPA(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, JDKNLEMEMIP.get_Item(i));
				break;
			}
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
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootSkillDialog, num);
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
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	private void EKDBNFGOFHG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootChrSelPanel);
	}

	private void PCIKKIOHMNI()
	{
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	public void BJKPFFICHJI(uint CCHKHABFNNM, AMBPIHBALCL LCBIKJLIHFI)
	{
		MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(CCHKHABFNNM);
		IOMJJOIODFH = dataById;
	}

	private void GLNKAJAEFPA(uint CNIAKPFKFJF, BIKFMJEAFAJ EJPHMBMDPEG)
	{
		CAGJJEPHEDN cAGJJEPHEDN = Singleton<BDFHNBHCONP>.Instance.HAMLDOFDENP(CNIAKPFKFJF);
		JBHMEOLFPDG dataById = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(CNIAKPFKFJF);
		JBHMEOLFPDG dataById2 = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(CNIAKPFKFJF - 1, ignoreEmpty: true);
		if (cAGJJEPHEDN == null || !cAGJJEPHEDN.IDHNKHMOEHN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(460020), dataById2.MOLMKCBPIAH.EFBNCCHMFCE, dataById.IDHNKHMOEHN));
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
		ALECGJNLLNK.text = cAGJJEPHEDN.DHJGDEJOFCP.ToString();
		MIFDJNKHAEC.text = cAGJJEPHEDN.JPHBINHCMEL.ToString();
	}

	private void MAIFJPCNBGP()
	{
		if (BACIJIDBBMP != null)
		{
			BACIJIDBBMP.KJKHOEOBEPE(Singleton<BDFHNBHCONP>.Instance.KCNIJFGPIBM());
		}
		if (IDKMKGEBCHJ != null)
		{
			IDKMKGEBCHJ.KJKHOEOBEPE(Singleton<BDFHNBHCONP>.Instance.POBHCHIHGAI());
		}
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

	private void CBFDECDAMON(GameObject PJIBLJBPEAO)
	{
		if (KLKFOEPLCKJ.JFOFLEACLHM())
		{
			KLKFOEPLCKJ.LBKGEJBOKOA();
			Singleton<BDFHNBHCONP>.Instance.IMEGHNEPCDK(PMFHCFENMKK.DKCFJJKBLNO.KHGNPCLMOCH.RankFriend, (int code1) =>
			{
				if (code1 == -1000001)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
					{
						Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
						Singleton<BDFHNBHCONP>.Instance.IMEGHNEPCDK(PMFHCFENMKK.DKCFJJKBLNO.KHGNPCLMOCH.RankGuild, (int num) =>
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootRankDialog);
						});
					}
					else
					{
						if (Singleton<BDFHNBHCONP>.Instance.HDMOJMJNJHN.ContainsKey(DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild))
						{
							Singleton<BDFHNBHCONP>.Instance.HDMOJMJNJHN.Remove(DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild);
						}
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootRankDialog);
					}
				}
			});
		}
		else
		{
			if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
			{
				Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
			}
			else if (Singleton<BDFHNBHCONP>.Instance.HDMOJMJNJHN.ContainsKey(DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild))
			{
				Singleton<BDFHNBHCONP>.Instance.HDMOJMJNJHN.Remove(DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootRankDialog);
		}
	}

	private void HFCGHBKBIIH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootRewardDialog);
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
			bool value = Singleton<BDFHNBHCONP>.Instance.NEEDLCDBOKB();
			JHFAECMLBJF.SetBool("Bool", value);
			LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DPOJDKCOLCA.PEPIMFCFBBO);
			MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(DPOJDKCOLCA.PEPIMFCFBBO);
			if (dataById != null)
			{
				JLAOPHIJGLJ.sprite = APCFNMEIDEM.ICELCMNAENC(dataById.BBMNEBPFMPL);
			}
		}
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		int num = Singleton<BDFHNBHCONP>.Instance.BMFNMPIDAIE();
		if (num != 0)
		{
			JBHMEOLFPDG dataById = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(num);
			Singleton<BDFHNBHCONP>.Instance.HCLPMONNGHN(0);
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
			if (Singleton<BDFHNBHCONP>.Instance.OCBPJDFGEAP.TryGetValue(repeatedField[num], out var value) && value.IDHNKHMOEHN)
			{
				GLNKAJAEFPA(JDKNLEMEMIP.get_Item(num).NPCEDOIIEKP().BJHIGAPDGBP, JDKNLEMEMIP.get_Item(num));
				break;
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			AGEJJEAHINA.BGHHJMKEFMD bGHHJMKEFMD = MMCIMBBDCPD.CEGOMBCLFEM as AGEJJEAHINA.BGHHJMKEFMD;
			BBADBPKMNDA = bGHHJMKEFMD.DJNFMGONDPM;
			Singleton<BDFHNBHCONP>.Instance.HADLJHNHFNC = BBADBPKMNDA;
			Singleton<BDFHNBHCONP>.Instance.DFEOIGMPEBP = bGHHJMKEFMD.KDABBICNPDJ;
		}
		DDBKPCHLJDC = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		LCKIJLBGJKO = (LCKIJLBGJKO = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(Singleton<BDFHNBHCONP>.Instance.DFEOIGMPEBP));
		if (LCKIJLBGJKO != null)
		{
			AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
			MapField<uint, uint> mapField = AIEEOHNGEGG.HOADMGEFGNP;
			OABCBKACBDC key = OABCBKACBDC.ActivityShootspace;
			uint value = LCKIJLBGJKO.PFINJNBFBFG;
			mapField.TryGetValue((uint)key, out value);
			LLKBPDMLDIB = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value);
			if (LLKBPDMLDIB == null)
			{
				return;
			}
			AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue((uint)key, out var value2);
			if (value2 != 0)
			{
				Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK = value2;
			}
			Singleton<BDFHNBHCONP>.Instance.PFAOIOFDNDI = LLKBPDMLDIB;
			Singleton<BDFHNBHCONP>.Instance.MBANGKMBHKJ = AIEEOHNGEGG;
		}
		DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK);
		BACIJIDBBMP = GHINPAFHJAJ.transform.Find("Trans_RedPoint") as RectTransform;
		IDKMKGEBCHJ = JEDHGJHKJFH.transform.Find("Trans_RedPoint") as RectTransform;
		CIBHKKGJLFC();
	}

	private void CIBHKKGJLFC()
	{
		DCLHIBHKHKB.text = DPOJDKCOLCA.KHPIPKEKHGN.EFBNCCHMFCE;
		AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), NJLJGIPKOMP.DPNHHMCGAOC(LLKBPDMLDIB.DPNEGCDHJHI));
		BENCIODCELI.text = DPOJDKCOLCA.JCCADHNHNNC.EFBNCCHMFCE;
		PCIKKIOHMNI();
		KFFLGAFACJG(LLKBPDMLDIB.DPNEGCDHJHI);
		KGABHEDEIKG();
		GIPDDCMJMBA();
	}

	private void KGABHEDEIKG()
	{
		RepeatedField<uint> repeatedField = DPOJDKCOLCA.GBLNDGCCJJJ;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			AMBPIHBALCL aMBPIHBALCL = null;
			if (KCGMCLIFOAI.Count > i)
			{
				aMBPIHBALCL = KCGMCLIFOAI.get_Item(i);
			}
			else
			{
				aMBPIHBALCL = new AMBPIHBALCL(FAALMOIFKAC.childItem, FAALMOIFKAC.transform);
				KCGMCLIFOAI.Add(aMBPIHBALCL);
			}
			aMBPIHBALCL.FFAFHIPONJA(repeatedField[i], BJKPFFICHJI);
		}
	}

	private void HNPMFJJKBCP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootSkillDialog, -1);
	}
}
