using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AIDJPGAILAH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IKNJDCOHGPN OFFKBMHLHEF;

	private List<DCMMEFPHOJN> FPMAMMPFBMA = new List<DCMMEFPHOJN>();

	private int MOHLNCNMAKL = -1;

	private List<MJHJCPICCOD> KGDKMBIPKCL = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private ScrollListChild LLKJNOPPFOK;

	private Text ALECGJNLLNK;

	private RectTransform ONAHKCACMHK;

	private Text MIAIMHOFENJ;

	private RectTransform HCGNCOFJAIN;

	private Text IDDDBBOHGHB;

	private ScrollListChild EJBAFIEOODL;

	private Button PHHOOMCFILL;

	private RectTransform NGAHDLCHJLE;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Image GBPKIOJKBPO;

	private RectTransform HIKHEFHAFMH;

	private ScrollRect CECMCNNFOGA;

	private AutoScrollFade APFKKCIFIAE;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		MIAIMHOFENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventName");
		HCGNCOFJAIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventType");
		IDDDBBOHGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventType");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		PHHOOMCFILL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Review");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		HIKHEFHAFMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgLocked");
		CECMCNNFOGA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Tab");
		APFKKCIFIAE = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade");
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE)
	{
		MOHLNCNMAKL = JFDBEBMJNEE;
		EOBHELMIIEL.SetTrigger("Switch");
		BLNADMDHGNK();
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private int BCCJPFICBNH(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		int num = (OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(ACCGGGPIHAM) ? (-1) : ((!OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(ACCGGGPIHAM)) ? 1 : 0));
		int value = (OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(FMDHHEJLPML) ? (-1) : ((!OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(FMDHHEJLPML)) ? 1 : 0));
		int num2 = num.CompareTo(value);
		if (num2 == 0)
		{
			return ACCGGGPIHAM.CompareTo(FMDHHEJLPML);
		}
		return num2;
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		FPMAMMPFBMA.Clear();
		LLKJNOPPFOK.GCOIBHGFMOC();
		APFKKCIFIAE.enabled = true;
		KGDKMBIPKCL.Clear();
		EJBAFIEOODL.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		MHCKECCEIAH.DCCGIKDBLPO(PHHOOMCFILL).onClick = BNLBBLFPHLD;
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
		List<uint> list = OFFKBMHLHEF.AKFBPHIKGDJ.FKPHDNCIFLB();
		list.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
		{
			int num2 = (OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(ACCGGGPIHAM) ? (-1) : ((!OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(ACCGGGPIHAM)) ? 1 : 0));
			int value = (OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(FMDHHEJLPML) ? (-1) : ((!OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(FMDHHEJLPML)) ? 1 : 0));
			int num3 = num2.CompareTo(value);
			return (num3 == 0) ? ACCGGGPIHAM.CompareTo(FMDHHEJLPML) : num3;
		});
		for (int num = 0; num < list.Count; num++)
		{
			DCMMEFPHOJN dCMMEFPHOJN = new DCMMEFPHOJN(LLKJNOPPFOK.JBJILGPFMHJ());
			dCMMEFPHOJN.MPJLIKCKPBC(CFHIPHDPNFF);
			dCMMEFPHOJN.PFCMEJCNCJO(num);
			dCMMEFPHOJN.PKBKGFGNFBL(list.get_Item(num));
			FPMAMMPFBMA.Add(dCMMEFPHOJN);
		}
		CECMCNNFOGA.verticalNormalizedPosition = 1f;
		(int, int) tuple = OFFKBMHLHEF.KDLMMKDBNIE.BGCCBEACOFK();
		string format = HOMJKCMHFCE.OEFJKLGKDEC(382149);
		ALECGJNLLNK.text = string.Format(format, tuple.Item1, tuple.Item2);
		CFHIPHDPNFF(0);
	}

	private void FAAFCNHLABM(MJHJCPICCOD OIAPNLFMIFI)
	{
		DCMMEFPHOJN dCMMEFPHOJN = FPMAMMPFBMA.get_Item(MOHLNCNMAKL);
		if (dCMMEFPHOJN == null || !OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(dCMMEFPHOJN.BJHIGAPDGBP))
		{
			return;
		}
		if (OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(dCMMEFPHOJN.BJHIGAPDGBP))
		{
			OKPECGKGFLA.BJAJDPNJPHL(OFFKBMHLHEF.KDLMMKDBNIE.BOIJGMFPOGK(), (int CLPIBAHMDDP) =>
			{
				BLNADMDHGNK();
			});
		}
		else
		{
			NLMJDPDDGON.JLKLAKGIIAK(OIAPNLFMIFI.JPCDKDEOKMG, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void BNLBBLFPHLD(GameObject PJIBLJBPEAO)
	{
		APFKKCIFIAE.enabled = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookEventDetailPanel, FPMAMMPFBMA.get_Item(MOHLNCNMAKL).BJHIGAPDGBP);
	}

	public AIDJPGAILAH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	[CompilerGenerated]
	private void EMKHJNGIPMK(int CLPIBAHMDDP)
	{
		BLNADMDHGNK();
	}

	public void BLNADMDHGNK()
	{
		for (int i = 0; i < FPMAMMPFBMA.Count; i++)
		{
			FPMAMMPFBMA.get_Item(i).OCJHPGDFPFE(i == MOHLNCNMAKL);
			FPMAMMPFBMA.get_Item(i).OOBMAFNFHCM();
		}
		if (MOHLNCNMAKL > -1)
		{
			ONAHKCACMHK.gameObject.SetActive(value: true);
			DCMMEFPHOJN dCMMEFPHOJN = FPMAMMPFBMA.get_Item(MOHLNCNMAKL);
			KEPPEMGMLGD dataById = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(dCMMEFPHOJN.BJHIGAPDGBP);
			GBPKIOJKBPO.sprite = APCFNMEIDEM.INFDKHBCLGO("Event/" + dataById.OFCGONAHHGK);
			bool flag = OFFKBMHLHEF.KDLMMKDBNIE.IAGMEBGALIO(dCMMEFPHOJN.BJHIGAPDGBP);
			HIKHEFHAFMH.gameObject.SetActive(!flag);
			PHHOOMCFILL.gameObject.SetActive(flag);
			NGAHDLCHJLE.gameObject.SetActive(!flag);
			if (flag)
			{
				MIAIMHOFENJ.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
				HCGNCOFJAIN.gameObject.SetActive(dataById.JAPGHBLFAKE == 2);
				if (dataById.JAPGHBLFAKE == 2)
				{
					LKGPHDMOALO dataById2 = LKPKEOCIFAI.PJAKMEMIPBK.GetDataById(dataById.JAPGHBLFAKE);
					if (dataById2 != null)
					{
						IDDDBBOHGHB.text = dataById2.HFPBKKEMBMI.EFBNCCHMFCE;
					}
				}
			}
			else
			{
				HCGNCOFJAIN.gameObject.SetActive(value: false);
				MIAIMHOFENJ.text = HOMJKCMHFCE.OEFJKLGKDEC(382008);
			}
			bool flag2 = OFFKBMHLHEF.KDLMMKDBNIE.OLJDLGOKKAC(dCMMEFPHOJN.BJHIGAPDGBP);
			KGDKMBIPKCL.Clear();
			EJBAFIEOODL.PNIJEOPHBEE();
			{
				foreach (uint key in dataById.KGLGPCKECDN.Keys)
				{
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EJBAFIEOODL.JBJILGPFMHJ());
					mJHJCPICCOD.OEFDOBHINHI(key, (int)dataById.KGLGPCKECDN[key], 0L);
					mJHJCPICCOD.OEHACFHOMIH(flag && !flag2);
					mJHJCPICCOD.LIECKMJFODD(flag2);
					if (flag2)
					{
						mJHJCPICCOD.PPCLPDHBEPJ(FAAFCNHLABM);
					}
					KGDKMBIPKCL.Add(mJHJCPICCOD);
				}
				return;
			}
		}
		ONAHKCACMHK.gameObject.SetActive(value: false);
	}
}
