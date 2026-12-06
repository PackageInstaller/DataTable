using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLDEJLAJDDI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GMHGDOJBHKI
	{
		public int JONOLPJOCKG;

		public int CBJNDIILHBB;

		public Action<int> JJKNCOLEFOO;

		public GMHGDOJBHKI()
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
	private sealed class MGNAFHOLDDO
	{
		public uint currSupportId;

		internal int JAEHDIOPDIO(uint a, uint b)
		{
			if (currSupportId == a)
			{
				return -1;
			}
			if (currSupportId == b)
			{
				return 1;
			}
			bool flag = Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(a);
			bool flag2 = Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(b);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			return (int)(a - b);
		}

		public MGNAFHOLDDO()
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

	private GMHGDOJBHKI EOCIILCPCDB;

	public int ONGAKDPNHLO;

	public uint DFMPKEEHBFP;

	public int JONOLPJOCKG;

	private List<IGAIIELBGPF> MJOAOPGOOHM = new List<IGAIIELBGPF>();

	private List<uint> BAPHNLKJGIF;

	private GKOIOCCLJFK GMHFIJFNMFF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild KAJIADBBMCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text BOAPBPOJHII;

	private Text DCLHIBHKHKB;

	private Image IADMKAFIEEL;

	private Text KGMMMCNIDNE;

	private Image HCOOBKNJIJD;

	private Text CDPGIPFGCHG;

	private GFButton FBHCEEKDOJG;

	private Image GCLAMIDCKEG;

	private Text MOEDAPCIJMG;

	private Text GAPBBEOBNKF;

	private UIRichText LLKDAGHDLCL;

	private Button MHEFLNCCLNO;

	private Button BLJOMMMLNOP;

	private RectTransform MJOIFPDIKIN;

	private RectTransform FHBPKMJHJPA;

	private ScrollListChild FOMHCFEPFPJ;

	public ALFOOBAFOFO FCGMIKMDMCE => Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(JONOLPJOCKG);

	private void DPEFEOABKOG()
	{
		for (int i = 1; i <= 3; i++)
		{
			MJOAOPGOOHM.get_Item(i - 1).BFGDLCJNHGK();
			MJOAOPGOOHM.get_Item(i - 1).NKKEJDKGIKJ(ONGAKDPNHLO == i);
		}
	}

	public void DLJNLGFJHMH(int CBJNDIILHBB)
	{
		ONGAKDPNHLO = CBJNDIILHBB;
		IBCGDOGDNGM dataById = LKPKEOCIFAI.MICCMIPOELM.GetDataById(ONGAKDPNHLO);
		BAPHNLKJGIF = new List<uint>();
		if (dataById != null)
		{
			MGNAFHOLDDO CS_0024_003C_003E8__locals3 = new MGNAFHOLDDO();
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (LKPKEOCIFAI.BOABFBBLJKB.GetDataById(item).KJBIJECCEMK == 1)
				{
					BAPHNLKJGIF.Add(item);
				}
			}
			CS_0024_003C_003E8__locals3.currSupportId = FCGMIKMDMCE.GBAGPFHFPKB(ONGAKDPNHLO).HMLOCELPAKD;
			BAPHNLKJGIF.Sort((uint a, uint b) =>
			{
				if (CS_0024_003C_003E8__locals3.currSupportId == a)
				{
					return -1;
				}
				if (CS_0024_003C_003E8__locals3.currSupportId == b)
				{
					return 1;
				}
				bool flag = Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(a);
				bool flag2 = Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(b);
				return (flag != flag2) ? ((!flag) ? 1 : (-1)) : ((int)(a - b));
			});
		}
		CMKMNMPAKDE.NDHGHLJMJKB = BAPHNLKJGIF.Count;
		if (BAPHNLKJGIF.Count > 0)
		{
			DFMPKEEHBFP = BAPHNLKJGIF.get_Item(0);
		}
		else
		{
			DFMPKEEHBFP = 0u;
		}
		CMKMNMPAKDE.FFBODONHIOJ();
		BPFPMBCIJIF();
		DPEFEOABKOG();
	}

	private void KIFBFNMOKOA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(DFMPKEEHBFP))
		{
			CCCHMHFGHGM.BCBOHOOPFEC bCBOHOOPFEC = new CCCHMHFGHGM.BCBOHOOPFEC();
			bCBOHOOPFEC.HBIGNDNBHNG = PGHELPOPBDP.BNDAEIADJFA.Support;
			bCBOHOOPFEC.EHPLAJHEOLA = CCCHMHFGHGM.JLFGADKBLFL.ShowCondition;
			bCBOHOOPFEC.CABMHIFLLGP = DFMPKEEHBFP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponSkinConditionCheckDialog, bCBOHOOPFEC);
			return;
		}
		uint num = FCGMIKMDMCE.GBAGPFHFPKB(ONGAKDPNHLO).HMLOCELPAKD;
		if (num == 0)
		{
			Singleton<CHBCOICEBKF>.Instance.NMNFGPPIJIH((uint)JONOLPJOCKG, (uint)ONGAKDPNHLO, DFMPKEEHBFP);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823048));
		}
		else if (num == DFMPKEEHBFP)
		{
			Singleton<CHBCOICEBKF>.Instance.NMNFGPPIJIH((uint)JONOLPJOCKG, (uint)ONGAKDPNHLO, 0u);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823050));
		}
		else
		{
			Singleton<CHBCOICEBKF>.Instance.NMNFGPPIJIH((uint)JONOLPJOCKG, (uint)ONGAKDPNHLO, DFMPKEEHBFP);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823049));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		BOAPBPOJHII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weapon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IADMKAFIEEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconType1");
		KGMMMCNIDNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type1");
		HCOOBKNJIJD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconType2");
		CDPGIPFGCHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type2");
		FBHCEEKDOJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buff");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		LLKDAGHDLCL = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Text_Describe");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInfo");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChange");
		MJOIFPDIKIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag1");
		FHBPKMJHJPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag2");
		FOMHCFEPFPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeInfo");
	}

	public KLDEJLAJDDI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EOCIILCPCDB = BLBAOLKJKLI.CEGOMBCLFEM as GMHGDOJBHKI;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		JONOLPJOCKG = EOCIILCPCDB.JONOLPJOCKG;
		ONGAKDPNHLO = EOCIILCPCDB.CBJNDIILHBB;
		DFMPKEEHBFP = FCGMIKMDMCE.GBAGPFHFPKB(ONGAKDPNHLO).HMLOCELPAKD;
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		NEGLCAPJJMC iMBDBDFDNLH = new NEGLCAPJJMC(BPNAMLNEDMJ.transform, this);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BPFPMBCIJIF()
	{
		if (DFMPKEEHBFP == 0)
		{
			BOAPBPOJHII.text = "-";
			DCLHIBHKHKB.text = "-";
			MOEDAPCIJMG.text = "-";
			GAPBBEOBNKF.text = "LV.-";
			GCLAMIDCKEG.sprite = null;
			MJOIFPDIKIN.KJKHOEOBEPE(JLDANEKNAAH: false);
			FHBPKMJHJPA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LLKDAGHDLCL.text = "-";
			MHEFLNCCLNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			BLJOMMMLNOP.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MHEFLNCCLNO.KJKHOEOBEPE(JLDANEKNAAH: true);
		BLJOMMMLNOP.KJKHOEOBEPE(JLDANEKNAAH: true);
		Text component = BLJOMMMLNOP.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>();
		if (!Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(DFMPKEEHBFP))
		{
			component.text = HOMJKCMHFCE.OEFJKLGKDEC(820032);
		}
		else
		{
			uint num = FCGMIKMDMCE.GBAGPFHFPKB(ONGAKDPNHLO).HMLOCELPAKD;
			if (num == 0)
			{
				component.text = HOMJKCMHFCE.OEFJKLGKDEC(820028);
			}
			else if (num == DFMPKEEHBFP)
			{
				component.text = HOMJKCMHFCE.OEFJKLGKDEC(820030);
			}
			else
			{
				component.text = HOMJKCMHFCE.OEFJKLGKDEC(820029);
			}
		}
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(DFMPKEEHBFP);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.NKJEENJHGMG);
		BOAPBPOJHII.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.KPMHCKIOANI);
		MJOIFPDIKIN.KJKHOEOBEPE(dataById.OLPILAKGFEE.Count > 0);
		FHBPKMJHJPA.KJKHOEOBEPE(dataById.OLPILAKGFEE.Count > 1);
		if (MJOIFPDIKIN.gameObject.activeSelf)
		{
			LFAMKCIBPJF dataById2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(dataById.OLPILAKGFEE[0]);
			KGMMMCNIDNE.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
			IADMKAFIEEL.sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById2.HJANMMINPGN);
		}
		if (FHBPKMJHJPA.gameObject.activeSelf)
		{
			LFAMKCIBPJF dataById3 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(dataById.OLPILAKGFEE[1]);
			CDPGIPFGCHG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LOFOELMBDBM);
			HCOOBKNJIJD.sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById3.HJANMMINPGN);
		}
		BGEEAGJOFJG bGEEAGJOFJG = JONIBEDEPFB();
		if (bGEEAGJOFJG != null)
		{
			GCBPHKHPKBE dataById4 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(bGEEAGJOFJG.KLIKBGJAFLB);
			MOEDAPCIJMG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById4.MOLMKCBPIAH);
			GAPBBEOBNKF.text = "LV." + bGEEAGJOFJG.GMKDHNNCNDB;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById4.HJANMMINPGN);
			LLKDAGHDLCL.text = EOICOPLMKAL.JGDNDCLHBNO(bGEEAGJOFJG.KLIKBGJAFLB);
		}
		else
		{
			LoggerHelper.Error(DFMPKEEHBFP + "支援单位没有可用的支援技能,检查配置");
		}
		Singleton<KPAPOJAFCEN>.Instance.KHMJPPBGPMK(DFMPKEEHBFP, !Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(DFMPKEEHBFP));
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
	}

	protected override void CADMIGPKNIM()
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) as PLDJEJPNAMB)?.FCHGPGONDMM(KGLHBNLBMMA: true, PLDJEJPNAMB.KEFDPJLHFCE.Support);
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	public BGEEAGJOFJG JONIBEDEPFB()
	{
		if (!Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP.Contains(DFMPKEEHBFP))
		{
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(DFMPKEEHBFP, ignoreEmpty: true);
			if (dataById != null)
			{
				BGEEAGJOFJG result = null;
				JOMGLNKKGBO dataById2 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA);
				if (dataById2 == null)
				{
					LoggerHelper.Error("配置或者数据错误,不存在技能组" + dataById.AALAACBPIGA);
					return null;
				}
				{
					foreach (uint item in dataById2.BJHIGAPDGBP)
					{
						BGEEAGJOFJG dataById3 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
						if (dataById3.GMKDHNNCNDB == 1)
						{
							return dataById3;
						}
					}
					return result;
				}
			}
		}
		return FCGMIKMDMCE.OIFPOFOGNOK(DFMPKEEHBFP);
	}

	protected override void HEIOIBOCHLK()
	{
		PJOKPBJCEIJ.AGLCFCFLHEA();
		GMHFIJFNMFF.PKBKGFGNFBL(FCGMIKMDMCE);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		for (int i = 1; i <= 3; i++)
		{
			MJOAOPGOOHM.Add(new IGAIIELBGPF(KAJIADBBMCL.GHHMGPGKEBD(), i, this));
		}
		DPEFEOABKOG();
		DLJNLGFJHMH(ONGAKDPNHLO);
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, BFHCPLDPELO);
		MHCKECCEIAH.DCCGIKDBLPO(MHEFLNCCLNO).onClick = FJIBCINGEMN;
		MHCKECCEIAH.DCCGIKDBLPO(FBHCEEKDOJG).onClick = FJIBCINGEMN;
		MHCKECCEIAH.DCCGIKDBLPO(BLJOMMMLNOP).onClick = KIFBFNMOKOA;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GMHFIJFNMFF = new GKOIOCCLJFK(FOMHCFEPFPJ.GHHMGPGKEBD());
	}

	public void HNJHBHPNAMD(uint CABMHIFLLGP)
	{
		DFMPKEEHBFP = CABMHIFLLGP;
		CMKMNMPAKDE.OOBMAFNFHCM();
		BPFPMBCIJIF();
		DPEFEOABKOG();
	}

	private void BFHCPLDPELO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLJNLGFJHMH(ONGAKDPNHLO);
	}

	[CompilerGenerated]
	private void LGEOKGLHMLM(GameObject BPHHALPPCME)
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

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as NEGLCAPJJMC).PKBKGFGNFBL(BAPHNLKJGIF.get_Item(AJHOHMNKFJH), FCGMIKMDMCE.GBAGPFHFPKB(ONGAKDPNHLO).HMLOCELPAKD == BAPHNLKJGIF.get_Item(AJHOHMNKFJH));
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29103u, BFHCPLDPELO);
		EOCIILCPCDB.JJKNCOLEFOO?.Invoke(ONGAKDPNHLO);
		base.FALCDMCOLAO();
		foreach (uint item in Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP)
		{
			if (PGCDLFJOLEL.OOCOIBFDPPE(Singleton<CHBCOICEBKF>.Instance.CKMOOLIJCEI(item)) == 1)
			{
				PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CHBCOICEBKF>.Instance.CKMOOLIJCEI(item));
			}
		}
	}

	private void FJIBCINGEMN(GameObject PJIBLJBPEAO)
	{
		JONIBEDEPFB();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkillInfoDialog, new CFAIHGELHLH.JKHJANAKHBA
		{
			IGEBAODHBFN = FCGMIKMDMCE,
			CABMHIFLLGP = DFMPKEEHBFP
		});
	}
}
