using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJIIAHGEFFA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DBBHCABHBCO
	{
		public Dictionary<uint, uint> HCHDGLFGLEN;

		public bool IGEOKNILOCF;

		public OOEDOMCFFAM JIHOPHMLMEB;

		public Action MMLPMIDJGGC;

		public Action EDHMHIMEOGE;

		public Action<bool> KJPLNAKJMBF;

		public DBBHCABHBCO(Dictionary<uint, uint> AEGIEKIMFHD, bool MLAEJJNBIAI, OOEDOMCFFAM JKKGCLPPBLH, Action MMEBCFFDENL, Action FEADKMKENNG, Action<bool> ENNDGEHIAJM = null)
		{
			HCHDGLFGLEN = AEGIEKIMFHD;
			IGEOKNILOCF = MLAEJJNBIAI;
			JIHOPHMLMEB = JKKGCLPPBLH;
			MMLPMIDJGGC = MMEBCFFDENL;
			EDHMHIMEOGE = FEADKMKENNG;
			KJPLNAKJMBF = ENNDGEHIAJM;
		}
	}

	private DBBHCABHBCO LOCOPFKAMLB;

	private Dictionary<uint, uint> PBJHPCDLICA = new Dictionary<uint, uint>();

	private List<uint> AHLHGCAMHHD = new List<uint>();

	private bool EDAEKBMDGFP;

	private OOEDOMCFFAM LLJHKLCNPBL;

	private bool HBIPJJIOAKI = true;

	private Action DIOIEBGIMJK;

	private Action DILEJIFPHNI;

	private Action<bool> ICCGNFEPLBJ;

	private Action<MEIKPEICJKP> GGCJOHPPGBP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private GFButton DBHBFJCBPNJ;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform MKHIDAGGAKH;

	private RectTransform NGDHONJOAAM;

	private ScrollListChild BHHAOKAGEED;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		BHHAOKAGEED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabList");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(520018);
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		ADHGBDOCIBE();
		GFFAJAJCDBP();
		FNGNNBIAFNC();
	}

	[CompilerGenerated]
	private void HIGKBPLKNEM(GameObject PJIBLJBPEAO)
	{
		HBIPJJIOAKI = !HBIPJJIOAKI;
		NGDHONJOAAM.KJKHOEOBEPE(HBIPJJIOAKI);
	}

	public void PCAEJGOBPFD(Action<MEIKPEICJKP> JJKNCOLEFOO)
	{
		GGCJOHPPGBP = JJKNCOLEFOO;
	}

	public EJIIAHGEFFA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void EEIAHIBOJFN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void LMBGFCLMLDI(GameObject PJIBLJBPEAO)
	{
		if (HBIPJJIOAKI)
		{
			DIOIEBGIMJK?.Invoke();
			ICCGNFEPLBJ?.Invoke(obj: true);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		else
		{
			ICCGNFEPLBJ?.Invoke(obj: false);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GFFAJAJCDBP()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		if (LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(LLJHKLCNPBL.BJHIGAPDGBP) == null)
		{
			LoggerHelper.Error($"UIStoreAppearancePartBuyDialog partsTypeListData == null clothId: {LLJHKLCNPBL.BJHIGAPDGBP}");
			return;
		}
		foreach (uint item in AHLHGCAMHHD)
		{
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item);
			if (dataById.MHLBFDCIHJG != 0 && dataById.HFECNFHCGGM != 0 && LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM) != null)
			{
				Transform transform2 = null;
				transform2 = ((transform.childCount <= num) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num));
				new MEIKPEICJKP(transform2).PKBKGFGNFBL(new MEIKPEICJKP.JIPLBFPFFMG(dataById, LLJHKLCNPBL, Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(LLJHKLCNPBL.IHCHOJFOAAJ)));
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
		}
	}

	private void FNGNNBIAFNC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DBHBFJCBPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HBIPJJIOAKI = !HBIPJJIOAKI;
			NGDHONJOAAM.KJKHOEOBEPE(HBIPJJIOAKI);
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (HBIPJJIOAKI)
			{
				DIOIEBGIMJK?.Invoke();
				ICCGNFEPLBJ?.Invoke(obj: true);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			else
			{
				ICCGNFEPLBJ?.Invoke(obj: false);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		};
	}

	[CompilerGenerated]
	private void BCMPGBLBBLM(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void ALFDENKKJDO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ADHGBDOCIBE();
		GFFAJAJCDBP();
		MKHIDAGGAKH.KJKHOEOBEPE(EDAEKBMDGFP);
		NGDHONJOAAM.KJKHOEOBEPE(HBIPJJIOAKI);
		DILEJIFPHNI();
	}

	private void ADHGBDOCIBE()
	{
		AHLHGCAMHHD.Clear();
		foreach (KeyValuePair<uint, uint> item in PBJHPCDLICA)
		{
			AHLHGCAMHHD.Add(item.Value);
		}
		AHLHGCAMHHD.Sort((uint a, uint b) =>
		{
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(a);
			HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(b);
			if (dataById.MHLBFDCIHJG == 0 || dataById.HFECNFHCGGM == 0)
			{
				return 1;
			}
			if (dataById2.MHLBFDCIHJG == 0 || dataById2.HFECNFHCGGM == 0)
			{
				return -1;
			}
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
			if (dataById3 == null)
			{
				return 1;
			}
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById3.PAPJDGEPNMB, dataById3.BJHIGAPDGBP) != 0)
			{
				return 1;
			}
			OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById2.HFECNFHCGGM);
			if (dataById4 == null)
			{
				return -1;
			}
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById4.PAPJDGEPNMB, dataById4.BJHIGAPDGBP) != 0)
			{
				return -1;
			}
			return (a >= b) ? 1 : (-1);
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			LOCOPFKAMLB = (DBBHCABHBCO)MMCIMBBDCPD.CEGOMBCLFEM;
			PBJHPCDLICA = LOCOPFKAMLB.HCHDGLFGLEN;
			EDAEKBMDGFP = LOCOPFKAMLB.IGEOKNILOCF;
			LLJHKLCNPBL = LOCOPFKAMLB.JIHOPHMLMEB;
			DIOIEBGIMJK = LOCOPFKAMLB.MMLPMIDJGGC;
			DILEJIFPHNI = LOCOPFKAMLB.EDHMHIMEOGE;
			ICCGNFEPLBJ = LOCOPFKAMLB.KJPLNAKJMBF;
		}
		MLMKNPCIAIB(1136u, ALFDENKKJDO);
	}
}
