using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFAPOAAJIGN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint DIKCGECBKMO;

	private int NPPIFFMGHOF;

	private JEIKLAEFOEM OHCFNEAEMIM;

	private JEIKLAEFOEM DHEMDBFGCCH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IDFKDPLEKMD;

	private Text FJBCPPDOCDJ;

	private Text DMIKKNFHNKI;

	private Text BELJJHPOIAE;

	private Text ALECGJNLLNK;

	private GFButton AHPKDCHMMLK;

	private GFButton EFNGIBDCLCK;

	private RectTransform CELCJNLKPAD;

	private Text DCLHIBHKHKB;

	private Image FDDLDACIDGD;

	private void BLNADMDHGNK()
	{
		int num = Singleton<HNODGCDADKL>.Instance.CJOOKOMMNBJ(DIKCGECBKMO);
		foreach (uint item in Singleton<HNODGCDADKL>.Instance.ECPKGPAEIFM().BJHIGAPDGBP)
		{
			JEIKLAEFOEM dataById = LKPKEOCIFAI.KLLJFCFIKBP.GetDataById(item);
			if (dataById.JJDBINEHHEK == num)
			{
				OHCFNEAEMIM = dataById;
			}
			if (dataById.JJDBINEHHEK == num + 1)
			{
				DHEMDBFGCCH = dataById;
			}
		}
		if (DHEMDBFGCCH == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("土地已满级！");
			EFNGIBDCLCK.onClick.Invoke();
			return;
		}
		uint lBMJJLEKMDG = ((OHCFNEAEMIM != null) ? OHCFNEAEMIM.CFPDINLKEEA : 0u);
		uint hKJKFNPFIGE = ((OHCFNEAEMIM != null) ? OHCFNEAEMIM.AGPAHNIFMMA : 0u);
		int[] array = Singleton<HNODGCDADKL>.Instance.OIALNIEKMED((uint)num, (int)hKJKFNPFIGE, (int)lBMJJLEKMDG);
		int[] array2 = Singleton<HNODGCDADKL>.Instance.OIALNIEKMED((uint)(num + 1), (int)DHEMDBFGCCH.AGPAHNIFMMA, (int)DHEMDBFGCCH.CFPDINLKEEA);
		NPPIFFMGHOF = array2[0];
		IDFKDPLEKMD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410185), num);
		FJBCPPDOCDJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410185), num + 1);
		DMIKKNFHNKI.text = array[1].ToString();
		BELJJHPOIAE.text = array2[1].ToString();
		FDDLDACIDGD.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		DCLHIBHKHKB.text = ((num == 0) ? HOMJKCMHFCE.OEFJKLGKDEC(410162) : HOMJKCMHFCE.OEFJKLGKDEC(410161));
		ALECGJNLLNK.text = NPPIFFMGHOF.ToString();
		ALECGJNLLNK.color = ((NPPIFFMGHOF > Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA) ? CPCHHGOFGPK.CKOFAFELKOI("#D75454") : CPCHHGOFGPK.CKOFAFELKOI("#EFEFEF"));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IDFKDPLEKMD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore1");
		FJBCPPDOCDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow1");
		DMIKKNFHNKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore2");
		BELJJHPOIAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnConfirm");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCancel");
		CELCJNLKPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnConfirm");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
	}

	public CFAPOAAJIGN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		DIKCGECBKMO = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	[CompilerGenerated]
	private void HAMHNPPNGBD(GameObject PJIBLJBPEAO)
	{
		if (NPPIFFMGHOF > Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410163));
			return;
		}
		Singleton<HNODGCDADKL>.Instance.HBPJHDDOJLE(DIKCGECBKMO, IFNKOGPEFBM: false, checked((int JDDALMNFPKL) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}));
	}

	private void JOPOBCPDHCB()
	{
		AHPKDCHMMLK.transform.SetAsFirstSibling();
		checked
		{
			AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				if (NPPIFFMGHOF > Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410163));
				}
				else
				{
					Singleton<HNODGCDADKL>.Instance.HBPJHDDOJLE(DIKCGECBKMO, IFNKOGPEFBM: false, (int JDDALMNFPKL) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0004: Unknown opcode: 0xC9*/;
					});
				}
			});
			EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				Singleton<HNODGCDADKL>.Instance.HBPJHDDOJLE(DIKCGECBKMO, IFNKOGPEFBM: true, (int JDDALMNFPKL) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC9*/;
				});
			});
		}
	}

	[CompilerGenerated]
	private void OPDCIAFBFJK(int JDDALMNFPKL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		OHCFNEAEMIM = null;
		DHEMDBFGCCH = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void HOGMNJJDFHG(int JDDALMNFPKL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		BLNADMDHGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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

	[CompilerGenerated]
	private void KJOFKDPAPIA(GameObject PJIBLJBPEAO)
	{
		Singleton<HNODGCDADKL>.Instance.HBPJHDDOJLE(DIKCGECBKMO, IFNKOGPEFBM: true, checked((int JDDALMNFPKL) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
		OHCFNEAEMIM = null;
		DHEMDBFGCCH = null;
	}
}
