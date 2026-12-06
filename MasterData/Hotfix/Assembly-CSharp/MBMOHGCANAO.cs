using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBMOHGCANAO : AAKMOBMEIBK
{
	public class KNCFCPHOOKD
	{
		public HFOFEMKPFAI ICDIKACCIFE;

		public Action OBCBPFPFOEO;

		public Action GABHIJJKEOE;

		public KNCFCPHOOKD()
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
	private sealed class AFKAAKDOKGE
	{
		public uint enemyId;

		public MBMOHGCANAO _003C_003E4__this;

		public AFKAAKDOKGE()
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

		internal void OJPHCKOMKAA(GameObject go)
		{
			_003C_003E4__this.CEEEJPLHKLN((int)enemyId);
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text PKHFNDMGJKP;

	private Text KOLPBKGEELB;

	private Text DCLHIBHKHKB;

	private Text CFAHHLIKDNA;

	private ScrollListChild ALBGHPPMMEJ;

	private Button LKCDBAIEFKO;

	private Image GBPKIOJKBPO;

	private ScrollListChild MJJGCJAKOHO;

	private Button CIHFBGGPHIF;

	private Button IAAHLIGHBJF;

	private Button MENPFLNEIDJ;

	private Transform MNFLDAFOILG;

	private Text FEMAGKGKDOJ;

	private Button NPNOCLGCOHC;

	private Button CIOLMJPAECM;

	private Animator KNLOEPNJDIK;

	private KFJIBJKLGMP JCCKGPCDANN;

	private Color HLPGAJJPCLI;

	private Color MBIOOMEIIGF;

	private Text HIJDGDOKJEB;

	private KNCFCPHOOKD JKDLNFGCMHA;

	private HFOFEMKPFAI LHHEHDAGBID;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private List<AAMIONOAJFP> CFHFDPAOPNH;

	private static readonly int MOMJPJODJGC = Animator.StringToHash("Selected");

	private bool PJCPDPBONMD;

	public override void JCIPJPLKGPA()
	{
		base.JCIPJPLKGPA();
		EHMDAPFLGFH();
	}

	private void EGFMAMKMNEM()
	{
		HFOFEMKPFAI lHHEHDAGBID = LHHEHDAGBID;
		if (lHHEHDAGBID != null)
		{
			uint lCOENBNFJBE = lHHEHDAGBID.LCOENBNFJBE;
			GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE);
			CFEAMNMAPBE dataById = LKPKEOCIFAI.HBOKCIPFMGE.GetDataById(gCKIFJJBDKO.IHAAMANEKNM);
			MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			if (lHHEHDAGBID.GOABFOMAKED != 0)
			{
				HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(lHHEHDAGBID.GOABFOMAKED);
				PKHFNDMGJKP.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				KOLPBKGEELB.text = dataById2.NBJGJHLOPNJ.EFBNCCHMFCE;
			}
			else
			{
				PKHFNDMGJKP.text = dataById.BIIJHILKHBA.EFBNCCHMFCE;
				KOLPBKGEELB.text = dataById.FAPCGGKKIFA.EFBNCCHMFCE;
			}
			uint num = IKNJDCOHGPN.GMBACJEEACH().GKOCPPCFGLO.GBAHOHHICCB.MMDABBJGEAC;
			MJABPNIMNFJ dataById3 = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(num);
			GBPKIOJKBPO.DMDCAAIMKDO(MCMDOCNFDEG.PDMBPMDNLJI(dataById3.LCOCDNFBOOB));
		}
	}

	private void EPPDILBOIKJ()
	{
		KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
		if (kFBGFGGEFOE.FJBGECHODDB(LHHEHDAGBID.LCOENBNFJBE).GKEMKIKHKPO)
		{
			uint lCOENBNFJBE = LHHEHDAGBID.LCOENBNFJBE;
			if (kFBGFGGEFOE.JNLDNECLMAO != lCOENBNFJBE)
			{
				JCCKGPCDANN.NPNNNBHOOLA(lCOENBNFJBE);
			}
		}
		else
		{
			if (PJCPDPBONMD)
			{
				return;
			}
			PJCPDPBONMD = true;
			JCCKGPCDANN.HPCNEBHCHAP(LHHEHDAGBID.LCOENBNFJBE);
			OKPECGKGFLA.AEEFAFNFDEG(LHHEHDAGBID.LCOENBNFJBE, (int BPHHALPPCME) =>
			{
				PJCPDPBONMD = false;
				if (BPHHALPPCME == -1000001)
				{
					uint lCOENBNFJBE2 = LHHEHDAGBID.LCOENBNFJBE;
					JCCKGPCDANN.NPNNNBHOOLA(lCOENBNFJBE2);
				}
			});
		}
	}

	private void NDNKFBJNGBJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2DifficultyHardDialog, false);
	}

	private HHJMIOFNAOC JPIBJONFMDH()
	{
		return LKPKEOCIFAI.EKAILJAPOFG.GetDataById(LHHEHDAGBID.GOABFOMAKED);
	}

	private void CABFAEFNFJI()
	{
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		Transform transform = component.JBJILGPFMHJ();
		EBPOFLJGDIC = transform.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PKHFNDMGJKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NodeName");
		KOLPBKGEELB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NodeDes");
		ALBGHPPMMEJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_Enemy");
		MJJGCJAKOHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_Reward");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		IAAHLIGHBJF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RewardList");
		CIHFBGGPHIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_EnemyList");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		MNFLDAFOILG = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_SkipBattle");
		NPNOCLGCOHC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BuffList");
		CIOLMJPAECM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DifficultList");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CFAHHLIKDNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficult");
		FEMAGKGKDOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkipBattle");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void EHMDAPFLGFH()
	{
		KNLOEPNJDIK.NPLHKJDDACM("FadeOut");
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.NodeDetail, JLDANEKNAAH: false);
		});
	}

	private void BHFFJOCEHCB()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2BuffEffectDialog);
	}

	private void MCEHNCIACHA()
	{
		bool flag = !MJJGCJAKOHO.gameObject.activeInHierarchy;
		MJJGCJAKOHO.gameObject.KJKHOEOBEPE(flag);
		IAAHLIGHBJF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !flag);
	}

	private void LKJBFABCCFD()
	{
		HFOFEMKPFAI lHHEHDAGBID = LHHEHDAGBID;
		if (lHHEHDAGBID == null)
		{
			return;
		}
		bool flag = lHHEHDAGBID.GOABFOMAKED != 0;
		CIHFBGGPHIF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !ALBGHPPMMEJ.gameObject.activeSelf);
		IAAHLIGHBJF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !MJJGCJAKOHO.gameObject.activeSelf);
		FPNPPHIPMGF(CIHFBGGPHIF.transform.parent, flag);
		FPNPPHIPMGF(IAAHLIGHBJF.transform.parent, flag);
		FPNPPHIPMGF(CIOLMJPAECM.transform, flag);
		FPNPPHIPMGF(NPNOCLGCOHC.transform, flag && IEIPJMHMLFD());
		if (flag)
		{
			try
			{
				IFIICBLNEDC();
				EGCOOILNEIC();
			}
			catch (Exception)
			{
				ICGIBJMKKJL.HCACLDKOOCC("stage的enemy配置有问题，策划检查一下");
			}
		}
		uint num = IKNJDCOHGPN.GMBACJEEACH().DOBPJKAEKBP.IFOIIEDEGLE();
		CIOLMJPAECM.KJKHOEOBEPE(flag && num != 0);
		CFAHHLIKDNA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382124), num);
	}

	private void IMIICIBNJIM()
	{
		bool flag = !ALBGHPPMMEJ.gameObject.activeInHierarchy;
		ALBGHPPMMEJ.gameObject.KJKHOEOBEPE(flag);
		CIHFBGGPHIF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !flag);
	}

	private void FPNPPHIPMGF(Transform PPJGFEAOAKE, bool ECACABAAFDJ)
	{
		PPJGFEAOAKE.KJKHOEOBEPE(ECACABAAFDJ);
	}

	[CompilerGenerated]
	private void LMPPDCELBIP(int BPHHALPPCME)
	{
		PJCPDPBONMD = false;
		if (BPHHALPPCME == -1000001)
		{
			uint lCOENBNFJBE = LHHEHDAGBID.LCOENBNFJBE;
			JCCKGPCDANN.NPNNNBHOOLA(lCOENBNFJBE);
		}
	}

	private bool IEIPJMHMLFD()
	{
		return IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.MPDDLCLCFPD().Count > 0;
	}

	private void CEEEJPLHKLN(int MHNEDBJJAJC)
	{
		HNOIJIAPLAD hNOIJIAPLAD = AFEFBLCNOHI();
		KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(MHNEDBJJAJC, FHJLLIHHFIA: true);
		if (kIGIFPPMDJM != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE(MHNEDBJJAJC, (int)(hNOIJIAPLAD.BDJMJJMOJBK + kIGIFPPMDJM.DNODFMAFGGN), (int)hNOIJIAPLAD.IHCHOJFOAAJ);
			return;
		}
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNEDBJJAJC);
		if (dataById != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)dataById.IHCHOJFOAAJ, (int)(hNOIJIAPLAD.BDJMJJMOJBK + dataById.DNODFMAFGGN));
		}
	}

	[CompilerGenerated]
	private void NFKLBFLLBMA(object BPHHALPPCME)
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.NodeDetail, JLDANEKNAAH: false);
	}

	private void LCBKBBDHOLF()
	{
		HFOFEMKPFAI lHHEHDAGBID = LHHEHDAGBID;
		if (lHHEHDAGBID != null)
		{
			uint lCOENBNFJBE = lHHEHDAGBID.LCOENBNFJBE;
			MNFLDAFOILG.KJKHOEOBEPE(lHHEHDAGBID.DAIEIPFMLCA != 0);
			if (lHHEHDAGBID.DAIEIPFMLCA == -1)
			{
				FEMAGKGKDOJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382152), HOMJKCMHFCE.OEFJKLGKDEC(382142));
			}
			else
			{
				string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382094), lHHEHDAGBID.DAIEIPFMLCA);
				FEMAGKGKDOJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382152), arg);
			}
			if (LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(lCOENBNFJBE) != null)
			{
				bool flag = lHHEHDAGBID.GOABFOMAKED != 0;
				DCLHIBHKHKB.text = ((!flag) ? LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381079L).NHIJNFCHPLL.EFBNCCHMFCE : LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381030L).NHIJNFCHPLL.EFBNCCHMFCE);
			}
		}
	}

	protected override void KEINKKPOJNL()
	{
		try
		{
			KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
			_ = IKNJDCOHGPN.GMBACJEEACH().GKOCPPCFGLO.GBAHOHHICCB.MMDABBJGEAC;
			GCKIFJJBDKO gCKIFJJBDKO = kFBGFGGEFOE.FJBGECHODDB(LHHEHDAGBID.LCOENBNFJBE);
			LKPKEOCIFAI.HBOKCIPFMGE.GetDataById(gCKIFJJBDKO.IHAAMANEKNM);
			IGGJIGCDGHA?.CMDIPCEEPHO();
			EGFMAMKMNEM();
			LKJBFABCCFD();
			LCBKBBDHOLF();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	protected override void INBCAKGPCNG()
	{
		CABFAEFNFJI();
		LKCDBAIEFKO.ABKMCKCGHPF(EPPDILBOIKJ);
		CIHFBGGPHIF.ABKMCKCGHPF(IMIICIBNJIM);
		IAAHLIGHBJF.ABKMCKCGHPF(MCEHNCIACHA);
		CIOLMJPAECM.ABKMCKCGHPF(NDNKFBJNGBJ);
		NPNOCLGCOHC.ABKMCKCGHPF(BHFFJOCEHCB);
	}

	private void EGCOOILNEIC()
	{
		HOIMOEGODPK dataById = LKPKEOCIFAI.BICPFBEPEJF.GetDataById(LHHEHDAGBID.GOABFOMAKED);
		MJJGCJAKOHO.PNIJEOPHBEE();
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BAJFFCLNGAF)
		{
			OBKLGLIOFCP dataById2 = LKPKEOCIFAI.FJLIOHGMDDJ.GetDataById(item);
			LuaBindingNew component = MJJGCJAKOHO.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Des");
			Image image = component.GMBACJEEACH<Image>("mImg_Rank");
			text.text = dataById2.NEGHKNBMFOD.EFBNCCHMFCE;
			image.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById2.CPNDIOJHFHB);
		}
	}

	public MBMOHGCANAO(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private void IFIICBLNEDC()
	{
		if (CFHFDPAOPNH == null)
		{
			CFHFDPAOPNH = new List<AAMIONOAJFP>();
		}
		if (CFHFDPAOPNH.Count > 0)
		{
			ALBGHPPMMEJ.PNIJEOPHBEE();
			CFHFDPAOPNH.Clear();
		}
		HNOIJIAPLAD hNOIJIAPLAD = AFEFBLCNOHI();
		HHJMIOFNAOC hHJMIOFNAOC = JPIBJONFMDH();
		if (hHJMIOFNAOC == null)
		{
			return;
		}
		HHJMIOFNAOC hHJMIOFNAOC2 = hHJMIOFNAOC;
		IList<uint> list = null;
		bool flag = false;
		foreach (uint item in hHJMIOFNAOC2.CJMNKOPNMGO)
		{
			if (LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(item, ignoreEmpty: true) != null)
			{
				flag = true;
				break;
			}
		}
		list = ((!flag && hHJMIOFNAOC2.CJMNKOPNMGO.Count != 0) ? HOMJKCMHFCE.NOILIBKKKNN(hHJMIOFNAOC2.CJMNKOPNMGO) : hHJMIOFNAOC2.CJMNKOPNMGO);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			AFKAAKDOKGE CS_0024_003C_003E8__locals6 = new AFKAAKDOKGE();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.enemyId = list.get_Item(i);
			KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(CS_0024_003C_003E8__locals6.enemyId, FHJLLIHHFIA: true);
			AAMIONOAJFP aAMIONOAJFP;
			if (CFHFDPAOPNH.Count > num)
			{
				aAMIONOAJFP = CFHFDPAOPNH.get_Item(num);
			}
			else
			{
				Transform transform = ALBGHPPMMEJ.JBJILGPFMHJ();
				transform.SetParent(ALBGHPPMMEJ.transform.parent);
				transform.SetParent(ALBGHPPMMEJ.transform);
				aAMIONOAJFP = new AAMIONOAJFP(transform);
				num++;
				CFHFDPAOPNH.Add(aAMIONOAJFP);
			}
			ButtonEventTriggerListener.GMBACJEEACH(aAMIONOAJFP.BBKNIHEPGBA.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.CEEEJPLHKLN((int)CS_0024_003C_003E8__locals6.enemyId);
			};
			if (kIGIFPPMDJM != null)
			{
				aAMIONOAJFP.PKBKGFGNFBL(kIGIFPPMDJM, (int)hNOIJIAPLAD.BDJMJJMOJBK);
				continue;
			}
			MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(CS_0024_003C_003E8__locals6.enemyId);
			aAMIONOAJFP.IAEGMKBHCBB(dataById, (int)hNOIJIAPLAD.BDJMJJMOJBK);
			if (dataById.CJHIJCCJMJG.Count <= 0)
			{
				continue;
			}
			for (int num2 = 0; num2 < dataById.CJHIJCCJMJG.Count; num2++)
			{
				HLNADPBABED dataById2 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(dataById.CJHIJCCJMJG[num2]);
				if (dataById2 != null && dataById2.HCDCPELLODK)
				{
					AAMIONOAJFP aAMIONOAJFP2;
					if (CFHFDPAOPNH.Count > num)
					{
						aAMIONOAJFP2 = CFHFDPAOPNH.get_Item(num);
					}
					else
					{
						Transform transform2 = ALBGHPPMMEJ.JBJILGPFMHJ();
						transform2.SetParent(ALBGHPPMMEJ.transform.parent);
						transform2.SetParent(ALBGHPPMMEJ.transform);
						aAMIONOAJFP2 = new AAMIONOAJFP(transform2);
						num++;
						CFHFDPAOPNH.Add(aAMIONOAJFP2);
					}
					aAMIONOAJFP2.CBFCACNNALP(dataById2, (int)hNOIJIAPLAD.BDJMJJMOJBK, hNOIJIAPLAD, (int)dataById.IHCHOJFOAAJ);
				}
			}
		}
	}

	public override void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		LHHEHDAGBID = BLBAOLKJKLI as HFOFEMKPFAI;
		base.OHIGNNNJNEK(BLBAOLKJKLI);
		KNLOEPNJDIK.Rebind();
	}

	private HNOIJIAPLAD AFEFBLCNOHI()
	{
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(LHHEHDAGBID.GOABFOMAKED);
	}
}
