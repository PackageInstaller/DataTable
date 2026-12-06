using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIAHFJHOPOL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private OIJFLKHENML JPCDKDEOKMG;

	private List<HBDPNMOJCDL> NMADCNHILHG = new List<HBDPNMOJCDL>();

	private List<Tuple<int, int>> CPFJIIBIPEJ = new List<Tuple<int, int>>();

	private uint MPFKNEIHHPF = 1u;

	private uint GADEMKOMFAP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text LDIMAGLOLCN;

	private Text OIEFHCGAAOA;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button EBKJPOHGDOK;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Button ALNKLDFBHJE;

	private Button PFEHCCOMGJO;

	private Button EKOHMAECCPM;

	private Button MLKABBOOIOF;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Slider OONEBGHJFBO;

	private Text LFPFEPHCPEB;

	private Text ONBDFEMBCLN;

	private Text FHMIIPHFEJB;

	private void DMGLLIDENOI()
	{
		ALNKLDFBHJE.NPHPGCCJMMO(MPFKNEIHHPF > 1);
		PFEHCCOMGJO.NPHPGCCJMMO(MPFKNEIHHPF > 1);
		MLKABBOOIOF.NPHPGCCJMMO(MPFKNEIHHPF != GADEMKOMFAP && MPFKNEIHHPF != 0);
		EKOHMAECCPM.NPHPGCCJMMO(MPFKNEIHHPF != GADEMKOMFAP && MPFKNEIHHPF != 0);
		OONEBGHJFBO.value = MPFKNEIHHPF;
		OIEFHCGAAOA.text = MPFKNEIHHPF.ToString();
	}

	private void ANJMAJHIIFH(GameObject PJIBLJBPEAO)
	{
		if (MPFKNEIHHPF < GADEMKOMFAP)
		{
			PJAJDMHKDDN(MPFKNEIHHPF + 1);
		}
	}

	private void PMFPKGHKKNI(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PJAJDMHKDDN(float IMBDBDFDNLH)
	{
		MPFKNEIHHPF = (uint)IMBDBDFDNLH;
		DMGLLIDENOI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as OIJFLKHENML;
	}

	[CompilerGenerated]
	private void CKFNBPOCEHC(GameObject PJIBLJBPEAO)
	{
		GNIONKMLMDA();
	}

	private void NLEPJCNFIGL(OIJFLKHENML DMLAAAJAFLL, List<Tuple<int, int>> JPFCMHEDDEJ)
	{
		LFPFEPHCPEB.text = HOMJKCMHFCE.OEFJKLGKDEC(260045);
		int num = int.Parse(DMLAAAJAFLL.DPPENLJMBCA);
		ECLEKHEMIDB dataById = LKPKEOCIFAI.CBMCJNAHDEL.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		int count = dataById.FJOHFBDLKDH.Count;
		for (int i = 0; i < count; i++)
		{
			string[] array = dataById.FJOHFBDLKDH[i].Split(':');
			if (array.Length == 3)
			{
				int item = int.Parse(array[0]);
				int item2 = int.Parse(array[1]);
				JPFCMHEDDEJ.Add(new Tuple<int, int>(item, item2));
			}
		}
	}

	private void MPCNKJNKGOL()
	{
		MDPHBEDHNFI.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
		GHEMEBAPEEJ();
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (Tuple<int, int> item3 in CPFJIIBIPEJ)
		{
			int item = item3.Item1;
			int item2 = item3.Item2;
			OIJFLKHENML jPCDKDEOKMG = HOMJKCMHFCE.OMFPOKKFHHO(item);
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num + 1));
			HBDPNMOJCDL hBDPNMOJCDL = null;
			if (num >= NMADCNHILHG.Count)
			{
				hBDPNMOJCDL = new HBDPNMOJCDL(transform2);
				NMADCNHILHG.Add(hBDPNMOJCDL);
			}
			else
			{
				hBDPNMOJCDL = NMADCNHILHG.get_Item(num);
			}
			hBDPNMOJCDL.PKBKGFGNFBL(jPCDKDEOKMG, item2);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NMADCNHILHG.Clear();
		CPFJIIBIPEJ.Clear();
		MPCNKJNKGOL();
		LGFIFNIFJMK();
		FAPICEEJJGF();
	}

	[CompilerGenerated]
	private void PIBOHAPPNCM(float IMBDBDFDNLH)
	{
		PJAJDMHKDDN(IMBDBDFDNLH);
	}

	[CompilerGenerated]
	private void ACEMEOABDFO(int JENJHNLHGFO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		if (JENJHNLHGFO != -1000001)
		{
			return;
		}
		int num = 0;
		uint kOKKEMABOMA = 0u;
		for (int i = 0; i <= Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count - 1; i++)
		{
			PGCEMCDNEJI pGCEMCDNEJI = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ()[i];
			if (pGCEMCDNEJI.MDDFBDBEDLO == 0)
			{
				num++;
			}
			else
			{
				kOKKEMABOMA = pGCEMCDNEJI.HFECNFHCGGM;
			}
		}
		if (num > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		else
		{
			PDOCNHDPILG.DPKEEBEJHHK(kOKKEMABOMA);
		}
	}

	private void LGFIFNIFJMK()
	{
		FHMIIPHFEJB.text = HOMJKCMHFCE.OEFJKLGKDEC(1078);
		ONBDFEMBCLN.text = HOMJKCMHFCE.OEFJKLGKDEC(1079);
		uint gADEMKOMFAP = (uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JPCDKDEOKMG.IHCHOJFOAAJ, 0L);
		MPFKNEIHHPF = 1u;
		GADEMKOMFAP = gADEMKOMFAP;
		GADEMKOMFAP = Math.Min(GADEMKOMFAP, LKPKEOCIFAI.HJEOEEHIBHG.PAFBPAPLFFI);
		NMOACOHKBKM.text = GADEMKOMFAP.ToString();
		OONEBGHJFBO.minValue = 1f;
		OONEBGHJFBO.maxValue = GADEMKOMFAP;
		OONEBGHJFBO.onValueChanged.AddListener((float IMBDBDFDNLH) =>
		{
			PJAJDMHKDDN(IMBDBDFDNLH);
		});
		DMGLLIDENOI();
	}

	private void GNIONKMLMDA()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < CPFJIIBIPEJ.Count; i++)
		{
			Tuple<int, int> tuple = CPFJIIBIPEJ.get_Item(i);
			dictionary.set_Item(tuple.Item1, tuple.Item2 * (int)MPFKNEIHHPF);
		}
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(dictionary, 0, JHCNPDJBJLA: false, JPCDKDEOKMG.PAPJDGEPNMB == LGKMAACCKOO.Random.GetHashCode()))
		{
			return;
		}
		Singleton<EEDEOLNDCFF>.Instance.LELPHBHGCBL(JPCDKDEOKMG.IHCHOJFOAAJ, MPFKNEIHHPF, (int JENJHNLHGFO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			if (JENJHNLHGFO == -1000001)
			{
				int num = 0;
				uint kOKKEMABOMA = 0u;
				for (int j = 0; j <= Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count - 1; j++)
				{
					PGCEMCDNEJI pGCEMCDNEJI = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ()[j];
					if (pGCEMCDNEJI.MDDFBDBEDLO == 0)
					{
						num++;
					}
					else
					{
						kOKKEMABOMA = pGCEMCDNEJI.HFECNFHCGGM;
					}
				}
				if (num > 0)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
				else
				{
					PDOCNHDPILG.DPKEEBEJHHK(kOKKEMABOMA);
				}
			}
		});
	}

	private void FAONHDAPFFN(OIJFLKHENML DMLAAAJAFLL, List<Tuple<int, int>> JPFCMHEDDEJ)
	{
		LFPFEPHCPEB.text = HOMJKCMHFCE.OEFJKLGKDEC(260415);
		JPFCMHEDDEJ.Clear();
		string[] array = DMLAAAJAFLL.GEBMKHDCGCH.Trim(';').Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
			{
				JPFCMHEDDEJ.Add(new Tuple<int, int>(result, result2));
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		ALNKLDFBHJE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnMinimum");
		PFEHCCOMGJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnReduce");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		MLKABBOOIOF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnMaximum");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		LFPFEPHCPEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemTip");
		ONBDFEMBCLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameSelf");
		FHMIIPHFEJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameSelf0");
	}

	public FIAHFJHOPOL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void AIBJEJEPNJA(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(GADEMKOMFAP);
	}

	private void FIBPGCAOIPF(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(1f);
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

	private void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(ALNKLDFBHJE).onClick = FIBPGCAOIPF;
		MHCKECCEIAH.DCCGIKDBLPO(MLKABBOOIOF).onClick = AIBJEJEPNJA;
		MHCKECCEIAH.DCCGIKDBLPO(EKOHMAECCPM).onClick = ANJMAJHIIFH;
		MHCKECCEIAH.DCCGIKDBLPO(PFEHCCOMGJO).onClick = GPFKBKJOJHF;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GNIONKMLMDA();
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (HBDPNMOJCDL item in NMADCNHILHG)
		{
			item.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	private void GHEMEBAPEEJ()
	{
		LGKMAACCKOO lGKMAACCKOO = (LGKMAACCKOO)JPCDKDEOKMG.PAPJDGEPNMB;
		if (lGKMAACCKOO == LGKMAACCKOO.ItemPackageUsable)
		{
			FAONHDAPFFN(JPCDKDEOKMG, CPFJIIBIPEJ);
		}
		else
		{
			NLEPJCNFIGL(JPCDKDEOKMG, CPFJIIBIPEJ);
		}
	}

	private void GPFKBKJOJHF(GameObject PJIBLJBPEAO)
	{
		if (MPFKNEIHHPF > 1)
		{
			PJAJDMHKDDN(MPFKNEIHHPF - 1);
		}
	}
}
