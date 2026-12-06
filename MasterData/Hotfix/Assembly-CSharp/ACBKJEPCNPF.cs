using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACBKJEPCNPF : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public struct HDBEEBHNFFH
	{
		public List<KLFLJLFKEHA> JMOKFMGKNBP;

		public int MIABBHBOEIL;

		public List<int> JOFNNFPFIBI;

		public Action<int> FLENMJFHPKK;

		public Action AAPJHJEGNOB;

		public bool NILDNDGPNGG;
	}

	[CompilerGenerated]
	private sealed class CDGEGOCJFMG
	{
		public ACBKJEPCNPF _003C_003E4__this;

		public AutoScrollFade[] autoScrollFades;

		public CDGEGOCJFMG()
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
	private sealed class DNBGPEFEHMA
	{
		public Action<IReadOnlyList<LoopListViewItem2ForChat>> handler;

		public CDGEGOCJFMG CS_0024_003C_003E8__locals1;

		public DNBGPEFEHMA()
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

		internal void EFFMAMDOKJF(IReadOnlyList<LoopListViewItem2ForChat> items)
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.DBDLODDKFJC != null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.DBDLODDKFJC.PJLNOJGLAJF -= handler;
			}
			AutoScrollFade[] array = CS_0024_003C_003E8__locals1.autoScrollFades;
			foreach (AutoScrollFade autoScrollFade in array)
			{
				if (autoScrollFade != null)
				{
					autoScrollFade.enabled = true;
				}
			}
		}
	}

	[CompilerGenerated]
	private readonly bool NGBFICMNKMC__BackingField;

	private HDBEEBHNFFH PENPPFHAHML;

	private List<KLFLJLFKEHA> EIABONJGCMD;

	private KLFLJLFKEHA ONGEHAHFHKJ;

	private List<KBIDLMILKFJ> LCAAPOEGOCM = new List<KBIDLMILKFJ>();

	private List<LFJPDPLMBMF> HGIIIEHBBOA = new List<LFJPDPLMBMF>();

	private SuperGridScrollerController MKNLGIBGCPA;

	private SuperChatScrollerController DBDLODDKFJC;

	private Button DFENJNAFPHN;

	private Transform JPILKHHMAJK;

	private Button JEEADLNBLAP;

	private Button CKOJACELIFI;

	private int DEDNIFIPNNO;

	private int GBKNNMIKHGD;

	private List<BHFJJNGJIPC> ELIAGAHLHMH = new List<BHFJJNGJIPC>();

	private GFButton LDCBEMGDEOC;

	private const string DFODAEJODHH = "Bool";

	private Animator DMFIMLMOCGD;

	private Transform JEOMCCPLDIF;

	private Transform HIFOCOMNPCO;

	private Transform PNKPLKCOHCF;

	private Text MLCIMJICDAH;

	private Text BPIJLNKJOEA;

	private Transform CCIAKDDBDOA;

	private TextImgColorList LJIJHLMFLJJ;

	public override bool LIDLINKOLDF
	{
		[CompilerGenerated]
		get
		{
			return NGBFICMNKMC__BackingField;
		}
	}

	private void AKINGBMCEKH(LoopGridViewItem OIAPNLFMIFI)
	{
		KBIDLMILKFJ iMBDBDFDNLH = new KBIDLMILKFJ(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void MDBBIDLBFKC()
	{
		KLFLJLFKEHA kLFLJLFKEHA = null;
		foreach (KLFLJLFKEHA item in EIABONJGCMD)
		{
			if (item.IMPMINEBNEM == PENPPFHAHML.MIABBHBOEIL)
			{
				kLFLJLFKEHA = item;
				break;
			}
		}
		if (kLFLJLFKEHA == null && EIABONJGCMD.Count > 0)
		{
			kLFLJLFKEHA = EIABONJGCMD.get_Item(0);
		}
		if (kLFLJLFKEHA != null)
		{
			KNPGKEOJFHB(kLFLJLFKEHA);
			DEDNIFIPNNO = kLFLJLFKEHA.IMPMINEBNEM;
			GBKNNMIKHGD = kLFLJLFKEHA.IMPMINEBNEM;
		}
	}

	private void HEPLFDHMLPC(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as LFJPDPLMBMF).PKBKGFGNFBL(ELIAGAHLHMH.get_Item(JFDBEBMJNEE), PENPPFHAHML.JOFNNFPFIBI);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FNBIKEGNNHI();
	}

	private void JGJEJFFELAL(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KBIDLMILKFJ obj = OIAPNLFMIFI.DMLAAAJAFLL as KBIDLMILKFJ;
		KLFLJLFKEHA kLFLJLFKEHA = EIABONJGCMD.get_Item(JFDBEBMJNEE);
		obj.PKBKGFGNFBL(kLFLJLFKEHA, JFDBEBMJNEE, PENPPFHAHML.JOFNNFPFIBI);
		obj.ELBJIDEIINJ(kLFLJLFKEHA.IMPMINEBNEM == DEDNIFIPNNO);
		obj.NKKEJDKGIKJ(kLFLJLFKEHA.IMPMINEBNEM == GBKNNMIKHGD);
		obj.MCEHGOBJDIK = KFOFOJBKEHI;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		SuperGridScrollerController mKNLGIBGCPA = MKNLGIBGCPA;
		mKNLGIBGCPA.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(mKNLGIBGCPA.FNDPOPNPFMI, new Action<LoopGridViewItem>(AKINGBMCEKH));
		SuperGridScrollerController mKNLGIBGCPA2 = MKNLGIBGCPA;
		mKNLGIBGCPA2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(mKNLGIBGCPA2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(JGJEJFFELAL));
		MKNLGIBGCPA.NBMOCKPCHGI();
		SuperChatScrollerController dBDLODDKFJC = DBDLODDKFJC;
		dBDLODDKFJC.FNDPOPNPFMI = (Action<LoopListViewItem2ForChat>)Delegate.Remove(dBDLODDKFJC.FNDPOPNPFMI, new Action<LoopListViewItem2ForChat>(MMOFPIEJBJE));
		SuperChatScrollerController dBDLODDKFJC2 = DBDLODDKFJC;
		dBDLODDKFJC2.PLPAJEHLGFB = (Action<int, LoopListViewItem2ForChat>)Delegate.Remove(dBDLODDKFJC2.PLPAJEHLGFB, new Action<int, LoopListViewItem2ForChat>(HEPLFDHMLPC));
	}

	private void MAGLKBECAFO()
	{
		Singleton<GNFEOOODKEA>.Instance.EMLMHKLDGCM = !Singleton<GNFEOOODKEA>.Instance.EMLMHKLDGCM;
		MJJGCGONCCF();
	}

	public ACBKJEPCNPF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void LONJFMMHMNP(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		PENPPFHAHML.AAPJHJEGNOB?.Invoke();
	}

	private void FNBIKEGNNHI()
	{
		if (!PENPPFHAHML.NILDNDGPNGG)
		{
			uint num = 1u;
			foreach (ALFOOBAFOFO item in Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE)
			{
				foreach (KLFLJLFKEHA item2 in EIABONJGCMD)
				{
					if (item2.IMPMINEBNEM == num)
					{
						item2.CLBAKAEHAHF(item.Clone());
						item2.EJAFMJBCBCP();
					}
				}
				num++;
			}
		}
		MKNLGIBGCPA.OOBMAFNFHCM();
		KNPGKEOJFHB(ONGEHAHFHKJ);
		LDCBEMGDEOC.KJKHOEOBEPE(PENPPFHAHML.NILDNDGPNGG && ONGEHAHFHKJ.MKBACBHADCP());
	}

	protected override void FAGHHFMMNLH()
	{
		EBJFCANJLLO = false;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		MKNLGIBGCPA = component.GMBACJEEACH<SuperGridScrollerController>("mGrpFormationList");
		DBDLODDKFJC = component.GMBACJEEACH<SuperChatScrollerController>("mGrpSkillDesList");
		HIFOCOMNPCO = component.GMBACJEEACH<Transform>("mTransPreDesc");
		PNKPLKCOHCF = component.GMBACJEEACH<Transform>("mTransNorlmolDesc");
		MLCIMJICDAH = component.GMBACJEEACH<Text>("mDescForId");
		BPIJLNKJOEA = component.GMBACJEEACH<Text>("mDescForName");
		CCIAKDDBDOA = component.GMBACJEEACH<Transform>("mTransSkillEmpty");
		LJIJHLMFLJJ = component.GMBACJEEACH<TextImgColorList>("mImgColor");
		PENPPFHAHML = (HDBEEBHNFFH)MDOEPDEILIN;
		SuperGridScrollerController mKNLGIBGCPA = MKNLGIBGCPA;
		mKNLGIBGCPA.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(mKNLGIBGCPA.FNDPOPNPFMI, new Action<LoopGridViewItem>(AKINGBMCEKH));
		SuperGridScrollerController mKNLGIBGCPA2 = MKNLGIBGCPA;
		mKNLGIBGCPA2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(mKNLGIBGCPA2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(JGJEJFFELAL));
		SuperChatScrollerController dBDLODDKFJC = DBDLODDKFJC;
		dBDLODDKFJC.FNDPOPNPFMI = (Action<LoopListViewItem2ForChat>)Delegate.Combine(dBDLODDKFJC.FNDPOPNPFMI, new Action<LoopListViewItem2ForChat>(MMOFPIEJBJE));
		SuperChatScrollerController dBDLODDKFJC2 = DBDLODDKFJC;
		dBDLODDKFJC2.PLPAJEHLGFB = (Action<int, LoopListViewItem2ForChat>)Delegate.Combine(dBDLODDKFJC2.PLPAJEHLGFB, new Action<int, LoopListViewItem2ForChat>(HEPLFDHMLPC));
		if (PENPPFHAHML.NILDNDGPNGG)
		{
			EIABONJGCMD = PENPPFHAHML.JMOKFMGKNBP;
		}
		else
		{
			EIABONJGCMD = new List<KLFLJLFKEHA>();
			int num = 1;
			foreach (ALFOOBAFOFO item in Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE)
			{
				KLFLJLFKEHA kLFLJLFKEHA = new KLFLJLFKEHA(item);
				kLFLJLFKEHA.EJAFMJBCBCP();
				kLFLJLFKEHA.IMPMINEBNEM = num;
				EIABONJGCMD.Add(kLFLJLFKEHA);
				num++;
			}
		}
		JDLCJPLPNLE();
		DFENJNAFPHN = component.GMBACJEEACH<Transform>("mBtnBack").GetComponent<UIContainer>().BAELAHFIHKD();
		JEEADLNBLAP = component.GMBACJEEACH<Transform>("mBtnAdjust").GetComponent<UIContainer>().BAELAHFIHKD();
		CKOJACELIFI = component.GMBACJEEACH<Transform>("mBtnChange").GetComponent<UIContainer>().BAELAHFIHKD();
		LDCBEMGDEOC = component.GMBACJEEACH<GFButton>("mTransSync");
		DMFIMLMOCGD = LDCBEMGDEOC.GetComponent<Animator>();
		DMFIMLMOCGD.keepAnimatorControllerStateOnDisable = true;
		MHCKECCEIAH.DCCGIKDBLPO(DFENJNAFPHN).onClick = LONJFMMHMNP;
		MHCKECCEIAH.DCCGIKDBLPO(JEEADLNBLAP).onClick = EGKCOGDBOJL;
		DFENJNAFPHN.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(CKOJACELIFI).onClick = EBPEENFPNNM;
		component.GMBACJEEACH<Transform>("mBtnHome").KJKHOEOBEPE(JLDANEKNAAH: false);
		LDCBEMGDEOC.KJKHOEOBEPE(PENPPFHAHML.NILDNDGPNGG);
		MDBBIDLBFKC();
		LDCBEMGDEOC.OFGHPEHAJFA(MAGLKBECAFO);
		MJJGCGONCCF();
	}

	private void JDLCJPLPNLE()
	{
		EIABONJGCMD.Sort((KLFLJLFKEHA a, KLFLJLFKEHA b) =>
		{
			int num = a.LBPJFICJPJO.CompareTo(b.LBPJFICJPJO) * -1;
			return (num != 0) ? num : a.IMPMINEBNEM.CompareTo(b.IMPMINEBNEM);
		});
	}

	protected override void HEKGDJBHLCE()
	{
		CDGEGOCJFMG cDGEGOCJFMG = new CDGEGOCJFMG();
		cDGEGOCJFMG._003C_003E4__this = this;
		base.HEKGDJBHLCE();
		cDGEGOCJFMG.autoScrollFades = ((DBDLODDKFJC != null) ? DBDLODDKFJC.GetComponentsInChildren<AutoScrollFade>(includeInactive: true) : null);
		if (cDGEGOCJFMG.autoScrollFades != null)
		{
			AutoScrollFade[] array = cDGEGOCJFMG.autoScrollFades;
			foreach (AutoScrollFade autoScrollFade in array)
			{
				if (autoScrollFade != null)
				{
					autoScrollFade.enabled = false;
				}
			}
		}
		FNBIKEGNNHI();
		if (cDGEGOCJFMG.autoScrollFades == null || cDGEGOCJFMG.autoScrollFades.Length == 0)
		{
			return;
		}
		DNBGPEFEHMA CS_0024_003C_003E8__locals8 = new DNBGPEFEHMA();
		CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = cDGEGOCJFMG;
		CS_0024_003C_003E8__locals8.handler = null;
		CS_0024_003C_003E8__locals8.handler = (IReadOnlyList<LoopListViewItem2ForChat> items) =>
		{
			if (CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.DBDLODDKFJC != null)
			{
				CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.DBDLODDKFJC.PJLNOJGLAJF -= CS_0024_003C_003E8__locals8.handler;
			}
			AutoScrollFade[] array2 = CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.autoScrollFades;
			foreach (AutoScrollFade autoScrollFade2 in array2)
			{
				if (autoScrollFade2 != null)
				{
					autoScrollFade2.enabled = true;
				}
			}
		};
		DBDLODDKFJC.PJLNOJGLAJF += CS_0024_003C_003E8__locals8.handler;
	}

	private void EBPEENFPNNM(GameObject BPHHALPPCME)
	{
		if (ONGEHAHFHKJ.FNIIHBAGMKJ.EPHBNLKMEBI() != 0)
		{
			PDOCNHDPILG.MEHAAEBGLAJ(6082);
		}
		PENPPFHAHML.FLENMJFHPKK?.Invoke(GBKNNMIKHGD);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KNPGKEOJFHB(KLFLJLFKEHA GBHGCBDFLID)
	{
		LJIJHLMFLJJ.JPMGGLICMPB((GBHGCBDFLID.IMPMINEBNEM > 0) ? 1 : 0);
		ONGEHAHFHKJ = GBHGCBDFLID;
		LDCBEMGDEOC.KJKHOEOBEPE(PENPPFHAHML.NILDNDGPNGG && ONGEHAHFHKJ.MKBACBHADCP());
		JEEADLNBLAP.KJKHOEOBEPE(GBHGCBDFLID.LBPJFICJPJO == CAJHINBCBEJ.None);
		HIFOCOMNPCO.KJKHOEOBEPE(GBHGCBDFLID.LBPJFICJPJO != CAJHINBCBEJ.None);
		PNKPLKCOHCF.KJKHOEOBEPE(GBHGCBDFLID.LBPJFICJPJO == CAJHINBCBEJ.None);
		MLCIMJICDAH.text = GBHGCBDFLID.IMPMINEBNEM.ToString();
		BPIJLNKJOEA.text = GBHGCBDFLID.FNIIHBAGMKJ.NFOHNMBCPAM(GBHGCBDFLID.IMPMINEBNEM);
		ELIAGAHLHMH.Clear();
		GBHGCBDFLID.AOHGKABJCAN(ELIAGAHLHMH);
		DBDLODDKFJC.NDHGHLJMJKB = ELIAGAHLHMH.Count;
		DBDLODDKFJC.OOBMAFNFHCM();
		CCIAKDDBDOA.KJKHOEOBEPE(ELIAGAHLHMH.Count == 0);
	}

	private void EGKCOGDBOJL(GameObject BPHHALPPCME)
	{
		if (PENPPFHAHML.NILDNDGPNGG)
		{
			PMNIEFFBKBI.MNFGKEBDIIH mNFGKEBDIIH = new PMNIEFFBKBI.MNFGKEBDIIH
			{
				OMKMEFEFCGA = ONGEHAHFHKJ,
				NECDAFCDKAK = PENPPFHAHML.JOFNNFPFIBI,
				HEGGCIIMBKK = new List<KLFLJLFKEHA>()
			};
			foreach (KLFLJLFKEHA item in Singleton<GNFEOOODKEA>.Instance.HOABIFCHGBK)
			{
				if (item.LBPJFICJPJO == CAJHINBCBEJ.None)
				{
					mNFGKEBDIIH.HEGGCIIMBKK.Add(item);
				}
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationSupportAdjustDialog, mNFGKEBDIIH, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			FCBGDDIAMML.FHFIFPCCOBI fHFIFPCCOBI = new FCBGDDIAMML.FHFIFPCCOBI();
			fHFIFPCCOBI.DKGDABDJMHG = ONGEHAHFHKJ.IMPMINEBNEM;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(42029, fHFIFPCCOBI);
		}
	}

	private void MMOFPIEJBJE(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		LFJPDPLMBMF iMBDBDFDNLH = new LFJPDPLMBMF(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void HEIOIBOCHLK()
	{
		MKNLGIBGCPA.NDHGHLJMJKB = EIABONJGCMD.Count;
		MKNLGIBGCPA.OOBMAFNFHCM();
		LDCBEMGDEOC.KJKHOEOBEPE(PENPPFHAHML.NILDNDGPNGG && ONGEHAHFHKJ.MKBACBHADCP());
	}

	private void KFOFOJBKEHI(int JFDBEBMJNEE)
	{
		KLFLJLFKEHA kLFLJLFKEHA = EIABONJGCMD.get_Item(JFDBEBMJNEE);
		GBKNNMIKHGD = kLFLJLFKEHA.IMPMINEBNEM;
		MKNLGIBGCPA.OOBMAFNFHCM();
		KNPGKEOJFHB(kLFLJLFKEHA);
	}

	private void MJJGCGONCCF()
	{
		DMFIMLMOCGD.SetBool("Bool", Singleton<GNFEOOODKEA>.Instance.EMLMHKLDGCM);
	}
}
