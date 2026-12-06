using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOBONANLNCL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OPIEENNHMIG
	{
		public JOBONANLNCL _003C_003E4__this;

		public OBNDPEFMLBD simCombatData;

		public int suitId;

		public HNOIJIAPLAD stageData;

		public OPIEENNHMIG()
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

		internal void HKDKOMOHKEM(int code)
		{
			if (code != -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
				return;
			}
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{simCombatData.ADJBNPIFEKD}", suitId);
			Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(stageData.IHCHOJFOAAJ, _003C_003E4__this.NCJIMHLOBKB, _003C_003E4__this.MCFJNBGPFNG);
		}
	}

	private Color NDLAGPIBJPA;

	private DOLPMHKEJOG MDDEKHOLIJJ;

	private uint NNCIKMCJNKN;

	private uint AKKLNFBFMHH;

	private uint NCJIMHLOBKB;

	private int MIKJJAENCKE;

	private ALDKDNFEOAP MFPBEBKEAEA;

	private List<MJHJCPICCOD> FEDBDKKLNEB = new List<MJHJCPICCOD>();

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private List<GameObject> BBAHFDKGJML = new List<GameObject>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private RectTransform ONAHKCACMHK;

	private RectTransform HIOPHBGNIJC;

	private Button HLBCLDBCECP;

	private Button OMBLGEKENFA;

	private Button EKLHLCICAGO;

	private Button MFOACPGPPMN;

	private Text OIEFHCGAAOA;

	private Image GCLAMIDCKEG;

	private Text EHJJHDDOCPM;

	private Button DODANKLOPFJ;

	private Slider CLABLAFDPMP;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button MEINNPALLAK;

	private Animator BCEOKEGFEPC;

	private RectTransform PIMPKDBDMIC;

	private RectTransform MHNPHIAOFEN;

	private Text JDMHKFMEBOP;

	private Button EBKJPOHGDOK;

	private RectTransform JLOFBLJMDFB;

	private GFButton GKPHONOOMAP;

	private RectTransform DFADEODHLAC;

	private void EJHOIGDHNOI()
	{
		OIEFHCGAAOA.text = NCJIMHLOBKB.ToString();
	}

	private void JHBAJHILPLI()
	{
		int num = NKFHBCLMAIN();
		int num2 = Mathf.FloorToInt(HOMJKCMHFCE.JFPKFJBPMFL(101u) / MDDEKHOLIJJ.BLEDKJHAPGF);
		if (num < 0)
		{
			NNCIKMCJNKN = (uint)num2;
		}
		else
		{
			NNCIKMCJNKN = (uint)Mathf.Min(num2, num);
		}
		AKKLNFBFMHH = ((NNCIKMCJNKN >= 1) ? 1u : 0u);
		EKLHLCICAGO.interactable = true;
		CLABLAFDPMP.minValue = AKKLNFBFMHH;
		CLABLAFDPMP.maxValue = NNCIKMCJNKN;
		CLABLAFDPMP.value = AKKLNFBFMHH;
		IEPKCLBBHAJ.text = AKKLNFBFMHH.ToString();
		NMOACOHKBKM.text = NNCIKMCJNKN.ToString();
		NCJIMHLOBKB = AKKLNFBFMHH;
		MIKJJAENCKE = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(MDDEKHOLIJJ.BFJLACHNEHM, KAFGHMIAFED: true, 0L);
		CLABLAFDPMP.onValueChanged.AddListener(KIHFBEBELMJ);
		IHJMGINJPHL();
		KALBBNKJAAN(0);
	}

	private void IHJMGINJPHL()
	{
		bool flag = MDDEKHOLIJJ.BFJLACHNEHM != 0 && MDDEKHOLIJJ.BLEDKJHAPGF != 0;
		GCLAMIDCKEG.transform.parent.gameObject.SetActive(flag);
		if (flag)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(MDDEKHOLIJJ.BFJLACHNEHM);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void LBBFKLNJCMD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void LFLKLKFGHEG(GameObject PJIBLJBPEAO)
	{
		if (NCJIMHLOBKB >= NNCIKMCJNKN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
		}
		else
		{
			KALBBNKJAAN(1);
		}
	}

	public JOBONANLNCL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			MDDEKHOLIJJ = (DOLPMHKEJOG)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int num = BBAHFDKGJML.Count - 1; num >= 0; num--)
		{
			Object.Destroy(BBAHFDKGJML.get_Item(num));
		}
		BBAHFDKGJML.Clear();
		EHJJHDDOCPM.color = NDLAGPIBJPA;
		CLABLAFDPMP.onValueChanged.RemoveListener(KIHFBEBELMJ);
		MFPBEBKEAEA.MHEEICBDOEE();
	}

	[CompilerGenerated]
	private void CMNLLFLEAFG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void CJGJOFCNAFI(GameObject PJIBLJBPEAO)
	{
		OIMGHIDDHGP(2);
	}

	private void OABFGHHMFJB()
	{
		EHJJHDDOCPM.text = (MDDEKHOLIJJ.BLEDKJHAPGF * NCJIMHLOBKB).ToString();
		EHJJHDDOCPM.color = ((MIKJJAENCKE >= MDDEKHOLIJJ.BLEDKJHAPGF * NCJIMHLOBKB) ? NDLAGPIBJPA : OGHFECDKBND.PKGCJACBLPD);
	}

	private void OIMGHIDDHGP(int EPNADLJEHFK)
	{
		ONAHKCACMHK.gameObject.SetActive(EPNADLJEHFK == 1);
		HIOPHBGNIJC.gameObject.SetActive(EPNADLJEHFK == 2);
		OMBLGEKENFA.transform.parent.gameObject.SetActive(EPNADLJEHFK == 2);
		MFOACPGPPMN.transform.parent.gameObject.SetActive(EPNADLJEHFK == 1);
		HLBCLDBCECP.transform.parent.gameObject.SetActive(EPNADLJEHFK == 1);
		EKLHLCICAGO.transform.parent.gameObject.SetActive(EPNADLJEHFK == 2);
		int value = ((EPNADLJEHFK != 1) ? 1 : 0);
		BCEOKEGFEPC.SetInteger(GGKJCGLJEKO, value);
		if (EPNADLJEHFK == 2)
		{
			DNLKHHPBGOE();
		}
		DFADEODHLAC.gameObject.JMHGAPHAOEO(EPNADLJEHFK == 2 && Singleton<ELCLECKEIGP>.Instance.JINCGHEACFE);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MIKJJAENCKE = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(MDDEKHOLIJJ.BFJLACHNEHM, KAFGHMIAFED: true, 0L);
	}

	private void LAAGKPDHIFL()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: true);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(1137u, MDDEKHOLIJJ.NBHOHNEKLBL);
	}

	private void NKDBLKLLPLM()
	{
		DODANKLOPFJ.interactable = NCJIMHLOBKB != AKKLNFBFMHH;
		MEINNPALLAK.interactable = NCJIMHLOBKB != NNCIKMCJNKN;
	}

	[CompilerGenerated]
	private void NDCJLKFNPLF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void DNLKHHPBGOE()
	{
		for (int i = 0; i < BBAHFDKGJML.Count; i++)
		{
			BBAHFDKGJML.get_Item(i).SetActive(value: false);
		}
		if (MFPBEBKEAEA.BLBGOJIOJPL == null)
		{
			return;
		}
		JDMHKFMEBOP.text = MFPBEBKEAEA.OCGPLEIDKBE;
		List<uint> bGNHOODJMBA = MFPBEBKEAEA.BGNHOODJMBA;
		for (int j = 0; j < bGNHOODJMBA.Count; j++)
		{
			uint num = bGNHOODJMBA.get_Item(j);
			CENFLCBEMEH dataById = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(num, ignoreEmpty: true);
			MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(dataById.MOLPHLKCLKJ);
			GameObject gameObject;
			if (j < BBAHFDKGJML.Count)
			{
				gameObject = BBAHFDKGJML.get_Item(j);
			}
			else
			{
				gameObject = Object.Instantiate(MHNPHIAOFEN, MHNPHIAOFEN.parent).gameObject;
				BBAHFDKGJML.Add(gameObject);
			}
			gameObject.GetComponent<Image>().sprite = APCFNMEIDEM.IDCLFCHCJHK("WeaponPart", dataById2.HOLIGFLIEDK);
			gameObject.SetActive(value: true);
		}
	}

	private void EKBCNGHLPFH(GameObject PJIBLJBPEAO)
	{
		uint kOKKEMABOMA = ((MDDEKHOLIJJ.BFJLACHNEHM != 0) ? MDDEKHOLIJJ.BFJLACHNEHM : 101u);
		uint nCJIMHLOBKB = (uint)Mathf.Clamp((uint)Mathf.FloorToInt((float)Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(kOKKEMABOMA, KAFGHMIAFED: true, 0L) * 1f / (float)MDDEKHOLIJJ.BLEDKJHAPGF), AKKLNFBFMHH, NNCIKMCJNKN);
		NCJIMHLOBKB = nCJIMHLOBKB;
		GJADOKBMBPA();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		BCEOKEGFEPC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Title");
		PIMPKDBDMIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropInfo");
		MHNPHIAOFEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPart");
		JDMHKFMEBOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectSuitName");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		JLOFBLJMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBtnAutoAdd");
		GKPHONOOMAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoAdd");
		DFADEODHLAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyTip");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void HIJJIMEACLD()
	{
		MFPBEBKEAEA = new ALDKDNFEOAP(ONAHKCACMHK);
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(MDDEKHOLIJJ.AFFLNOMFHNL);
		MFPBEBKEAEA.PKBKGFGNFBL(dataById);
	}

	[CompilerGenerated]
	private void JDPMFKOAGAN(GameObject PJIBLJBPEAO)
	{
		OIMGHIDDHGP(1);
	}

	private int NKFHBCLMAIN()
	{
		if (MDDEKHOLIJJ.EAJGLEGANGJ != 0)
		{
			return (int)MDDEKHOLIJJ.EAJGLEGANGJ;
		}
		if (MDDEKHOLIJJ.BFJLACHNEHM == 0 || MDDEKHOLIJJ.BLEDKJHAPGF == 0)
		{
			return -1;
		}
		return Mathf.FloorToInt((float)Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(MDDEKHOLIJJ.BFJLACHNEHM, KAFGHMIAFED: true, 0L) * 1f / (float)MDDEKHOLIJJ.BLEDKJHAPGF);
	}

	private void MCMEDHELELM()
	{
		CLABLAFDPMP.value = NCJIMHLOBKB;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OIMGHIDDHGP(1);
	}

	private void JCIAHONNLGG(GameObject PJIBLJBPEAO)
	{
		OPIEENNHMIG CS_0024_003C_003E8__locals15 = new OPIEENNHMIG();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (NCJIMHLOBKB == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
			return;
		}
		CS_0024_003C_003E8__locals15.simCombatData = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(MDDEKHOLIJJ.AFFLNOMFHNL);
		CS_0024_003C_003E8__locals15.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals15.simCombatData.IHCHOJFOAAJ);
		if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(CS_0024_003C_003E8__locals15.stageData.KLAEPHABIBA * NCJIMHLOBKB))
		{
			return;
		}
		if (MDDEKHOLIJJ.JBEFJPCGBIH != null)
		{
			int iNPCNDCGKEN = MDDEKHOLIJJ.JBEFJPCGBIH.INPCNDCGKEN;
			long num = iNPCNDCGKEN * NCJIMHLOBKB;
			List<double> list = Singleton<FMGKANMIAHD>.Instance.NCGIPKFDEIC((uint)MDDEKHOLIJJ.JBEFJPCGBIH.JOFKANPGNHN);
			if (list.Count > 0)
			{
				float num2 = Mathf.Min(list.Count, NCJIMHLOBKB);
				for (int i = 0; (float)i < num2; i++)
				{
					double num3 = list.get_Item(i);
					num += Mathf.CeilToInt((float)num3 * (float)iNPCNDCGKEN);
				}
				if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(MDDEKHOLIJJ.JBEFJPCGBIH.NLDIEBOKMDP, (int)num))
				{
					return;
				}
			}
		}
		EKLHLCICAGO.interactable = false;
		CS_0024_003C_003E8__locals15.suitId = MFPBEBKEAEA.KKBOBDLEKAD;
		Singleton<KILGDGPEMBF>.Instance.HKAKNIALLJA(CS_0024_003C_003E8__locals15.stageData.IHCHOJFOAAJ, (uint)CS_0024_003C_003E8__locals15.stageData.PAPJDGEPNMB, (uint)CS_0024_003C_003E8__locals15.suitId, (int code) =>
		{
			if (code != -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals15._003C_003E4__this);
			}
			else
			{
				PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{CS_0024_003C_003E8__locals15.simCombatData.ADJBNPIFEKD}", CS_0024_003C_003E8__locals15.suitId);
				Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(CS_0024_003C_003E8__locals15.stageData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals15._003C_003E4__this.NCJIMHLOBKB, CS_0024_003C_003E8__locals15._003C_003E4__this.MCFJNBGPFNG);
			}
		});
	}

	private void KALBBNKJAAN(int APJEAGOCGHJ)
	{
		long num = NCJIMHLOBKB + APJEAGOCGHJ;
		num = (uint)Mathf.Clamp(num, AKKLNFBFMHH, NNCIKMCJNKN);
		NCJIMHLOBKB = (uint)num;
		GJADOKBMBPA();
	}

	private void KEJFOAHIAME(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MIKJJAENCKE = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(MDDEKHOLIJJ.BFJLACHNEHM, KAFGHMIAFED: true, 0L);
		OABFGHHMFJB();
	}

	private void GJADOKBMBPA()
	{
		EJHOIGDHNOI();
		MCMEDHELELM();
		NKDBLKLLPLM();
		OABFGHHMFJB();
	}

	private void BGHDKLHLGAE()
	{
		JLOFBLJMDFB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = JCIAHONNLGG;
		MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ).onClick = GCKJFLDKLLI;
		MHCKECCEIAH.DCCGIKDBLPO(MEINNPALLAK).onClick = LFLKLKFGHEG;
		MHCKECCEIAH.DCCGIKDBLPO(GKPHONOOMAP).onClick = EKBCNGHLPFH;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OIMGHIDDHGP(1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OIMGHIDDHGP(2);
		};
		MLMKNPCIAIB(5000u, KEJFOAHIAME);
		MLMKNPCIAIB(9007u, KEJFOAHIAME);
		MLMKNPCIAIB(2020u, KEJFOAHIAME);
	}

	private void MCFJNBGPFNG(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = LAAGKPDHIFL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
	}

	private void KIHFBEBELMJ(float IMBDBDFDNLH)
	{
		long num = Mathf.CeilToInt(CLABLAFDPMP.value) - NCJIMHLOBKB;
		KALBBNKJAAN((int)num);
	}

	private void GCKJFLDKLLI(GameObject PJIBLJBPEAO)
	{
		KALBBNKJAAN(-1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NDLAGPIBJPA = EHJJHDDOCPM.color;
		BGHDKLHLGAE();
		JHBAJHILPLI();
		HIJJIMEACLD();
	}
}
