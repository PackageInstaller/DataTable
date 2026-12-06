using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GGAJILOBEHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MDBDIHECAFK
	{
		public EHHFGOOMNOP ICDIKACCIFE;

		public Action OBCBPFPFOEO;

		public Action GABHIJJKEOE;

		public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM;

		public MDBDIHECAFK()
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

	public class GGPHFGCKBCB
	{
		private Transform IIHMKDNGOAA;

		private Image JACADCHOLAN;

		private Text BALPIFAECBK;

		public GGPHFGCKBCB(Transform IIHMKDNGOAA)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			JACADCHOLAN = component.GMBACJEEACH<Image>("mImg_Rank");
			BALPIFAECBK = component.GMBACJEEACH<Text>("mText_Des");
		}

		public void PKBKGFGNFBL(OBKLGLIOFCP BNKPBKBMPIL)
		{
			JACADCHOLAN.color = APCFNMEIDEM.ONJGAEDNGAH((int)BNKPBKBMPIL.CPNDIOJHFHB);
			BALPIFAECBK.text = BNKPBKBMPIL.JMDNDOGAFAL.EFBNCCHMFCE;
		}
	}

	[CompilerGenerated]
	private sealed class CKHIILDGJEN
	{
		public uint enemyId;

		public GGAJILOBEHF _003C_003E4__this;

		internal void OJPHCKOMKAA(GameObject go)
		{
			_003C_003E4__this.CEEEJPLHKLN((int)enemyId);
		}

		public CKHIILDGJEN()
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
	private sealed class KEFIBLMHLKA
	{
		public FPJNGMHIONI chapter;

		internal void NKOGAOGOIIB()
		{
			BBAHHKGOAOP.JFPAFKOMEHO(chapter.MLLNNPOCEDM, HJEDLAKFEPN: true);
		}

		public KEFIBLMHLKA()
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

	private Color HLPGAJJPCLI;

	private Color MBIOOMEIIGF;

	private Text HIJDGDOKJEB;

	private MDBDIHECAFK JKDLNFGCMHA;

	private EHHFGOOMNOP ICDIKACCIFE;

	private List<AAMIONOAJFP> CFHFDPAOPNH;

	private readonly List<MJHJCPICCOD> MOLLBAIAKEA = new List<MJHJCPICCOD>();

	private static readonly int MOMJPJODJGC = Animator.StringToHash("Selected");

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text PKHFNDMGJKP;

	private Text KOLPBKGEELB;

	private ScrollListChild ALBGHPPMMEJ;

	private Button LKCDBAIEFKO;

	private Text NNPJPNINPGD;

	private Image GBPKIOJKBPO;

	private ScrollListChild MJJGCJAKOHO;

	private Button CIHFBGGPHIF;

	private Button IAAHLIGHBJF;

	private Button MENPFLNEIDJ;

	private Transform MNFLDAFOILG;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, OONPCFFJLGJ);
	}

	protected override void CGECMKLPJAO()
	{
		try
		{
			EGFMAMKMNEM();
			LKJBFABCCFD();
			LCBKBBDHOLF();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public void OOBMAFNFHCM(MDBDIHECAFK BLBAOLKJKLI)
	{
		JKDLNFGCMHA = BLBAOLKJKLI;
		ICDIKACCIFE = JKDLNFGCMHA.ICDIKACCIFE;
		CGECMKLPJAO();
	}

	private void IMIICIBNJIM()
	{
		bool flag = !ALBGHPPMMEJ.gameObject.activeInHierarchy;
		ALBGHPPMMEJ.gameObject.KJKHOEOBEPE(flag);
		CIHFBGGPHIF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !flag);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	private void EGFMAMKMNEM()
	{
		EHHFGOOMNOP iCDIKACCIFE = ICDIKACCIFE;
		if (iCDIKACCIFE != null)
		{
			Sprite iFECOKPIPNB = iCDIKACCIFE.PECCFNKAMBA();
			GBPKIOJKBPO.DMDCAAIMKDO(iFECOKPIPNB);
			MDPHBEDHNFI.text = iCDIKACCIFE.EMBLPBIDCMJ();
			uint num = iCDIKACCIFE.GOPPCOKMIDN();
			DPIALEGEHPC dataById = LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(num);
			NNBCMBBBJCL dataById2 = LKPKEOCIFAI.CBKEKGMEDHP.GetDataById(dataById.IFBNBJDBGCH);
			DHLGEJBCGCF dataById3 = LKPKEOCIFAI.GPHGMNIJMFG.GetDataById(dataById2.MEOBLINMHAE);
			if (dataById3 != null)
			{
				PKHFNDMGJKP.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
			}
			KOLPBKGEELB.text = iCDIKACCIFE.MCKNADGBMFK();
		}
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

	public GGAJILOBEHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JKDLNFGCMHA = (MDBDIHECAFK)BLBAOLKJKLI.CEGOMBCLFEM;
		ICDIKACCIFE = JKDLNFGCMHA.ICDIKACCIFE;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		base.FALCDMCOLAO();
	}

	private void LCBKBBDHOLF()
	{
		EHHFGOOMNOP iCDIKACCIFE = ICDIKACCIFE;
		if (iCDIKACCIFE == null)
		{
			return;
		}
		uint num = iCDIKACCIFE.GOPPCOKMIDN();
		DPIALEGEHPC dataById = LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(num);
		MNFLDAFOILG.KJKHOEOBEPE(iCDIKACCIFE.ICMHBKMAGJK());
		NNBCMBBBJCL dataById2 = LKPKEOCIFAI.CBKEKGMEDHP.GetDataById(dataById.IFBNBJDBGCH);
		if (dataById2 != null)
		{
			if (dataById2.MEOBLINMHAE == 5 || dataById2.MEOBLINMHAE == 6 || dataById2.MEOBLINMHAE == 9 || dataById2.MEOBLINMHAE == 7)
			{
				NNPJPNINPGD.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381079L).NHIJNFCHPLL.EFBNCCHMFCE;
			}
			else
			{
				NNPJPNINPGD.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381030L).NHIJNFCHPLL.EFBNCCHMFCE;
			}
		}
	}

	private void FPNPPHIPMGF(GameObject BPHHALPPCME, bool ECACABAAFDJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	private void MCEHNCIACHA()
	{
		bool flag = !MJJGCJAKOHO.gameObject.activeInHierarchy;
		MJJGCJAKOHO.gameObject.KJKHOEOBEPE(flag);
		IAAHLIGHBJF.GetComponent<Animator>().SetBool(MOMJPJODJGC, !flag);
	}

	private List<uint> NIPHBMMBNAJ()
	{
		return new List<uint>();
	}

	private HNOIJIAPLAD AFEFBLCNOHI()
	{
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(ICDIKACCIFE.KNEHOELGBIH());
	}

	private void OONPCFFJLGJ()
	{
		JKDLNFGCMHA.GABHIJJKEOE?.Invoke();
	}

	private HHJMIOFNAOC JPIBJONFMDH()
	{
		return LKPKEOCIFAI.EKAILJAPOFG.GetDataById(ICDIKACCIFE.KNEHOELGBIH());
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		CABFAEFNFJI();
		LKCDBAIEFKO.onClick.AddListener(EPPDILBOIKJ);
		CIHFBGGPHIF.onClick.AddListener(IMIICIBNJIM);
		IAAHLIGHBJF.onClick.AddListener(MCEHNCIACHA);
	}

	private void EPPDILBOIKJ()
	{
		KEFIBLMHLKA CS_0024_003C_003E8__locals3 = new KEFIBLMHLKA();
		CS_0024_003C_003E8__locals3.chapter = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		BBAHHKGOAOP.JFPAFKOMEHO(CS_0024_003C_003E8__locals3.chapter.MLLNNPOCEDM, HJEDLAKFEPN: false);
		ICDIKACCIFE.DPPLMCHMJPC(() =>
		{
			BBAHHKGOAOP.JFPAFKOMEHO(CS_0024_003C_003E8__locals3.chapter.MLLNNPOCEDM, HJEDLAKFEPN: true);
		});
		JKDLNFGCMHA.OBCBPFPFOEO?.Invoke();
	}

	private void EAIPKOIFPAA()
	{
		MJJGCJAKOHO.PNIJEOPHBEE();
		NIPHBMMBNAJ();
		uint num = JKDLNFGCMHA.ICDIKACCIFE.KNEHOELGBIH();
		ANECIPABHOK dataById = LKPKEOCIFAI.DDFAGLLMAJB.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有配置对应的掉落显示数据, NodeId:{0}, 对应StageId:{1}", JKDLNFGCMHA.ICDIKACCIFE.GOPPCOKMIDN(), num);
			return;
		}
		RepeatedField<uint> repeatedField = dataById.NPHBMKNGMID;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return;
		}
		foreach (uint item in repeatedField)
		{
			OBKLGLIOFCP dataById2 = LKPKEOCIFAI.FJLIOHGMDDJ.GetDataById(item);
			new GGPHFGCKBCB(MJJGCJAKOHO.JBJILGPFMHJ()).PKBKGFGNFBL(dataById2);
		}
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
		list = ((!flag) ? HOMJKCMHFCE.NOILIBKKKNN(hHJMIOFNAOC2.CJMNKOPNMGO) : hHJMIOFNAOC2.CJMNKOPNMGO);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			CKHIILDGJEN CS_0024_003C_003E8__locals6 = new CKHIILDGJEN();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PKHFNDMGJKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NodeName");
		KOLPBKGEELB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NodeDes");
		ALBGHPPMMEJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_Enemy");
		MJJGCJAKOHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_Reward");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		IAAHLIGHBJF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RewardList");
		CIHFBGGPHIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_EnemyList");
		NNPJPNINPGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Start");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		MNFLDAFOILG = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_SkipBattle");
	}

	private void FPNPPHIPMGF(Transform PPJGFEAOAKE, bool ECACABAAFDJ)
	{
		PPJGFEAOAKE.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void LKJBFABCCFD()
	{
		EHHFGOOMNOP iCDIKACCIFE = ICDIKACCIFE;
		if (iCDIKACCIFE != null)
		{
			bool flag = iCDIKACCIFE.OKNHGMDIDIJ();
			bool flag2 = iCDIKACCIFE.GHDOACPKKLL();
			FPNPPHIPMGF(CIHFBGGPHIF.transform.parent, flag);
			FPNPPHIPMGF(IAAHLIGHBJF.transform.parent, flag2);
			CIHFBGGPHIF.GetComponent<Animator>().SetBool(MOMJPJODJGC, value: false);
			IAAHLIGHBJF.GetComponent<Animator>().SetBool(MOMJPJODJGC, value: false);
			if (flag)
			{
				IFIICBLNEDC();
			}
			if (flag2)
			{
				EAIPKOIFPAA();
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JKDLNFGCMHA.MLMFBAEMDBM?.Invoke(this);
		CGECMKLPJAO();
	}
}
