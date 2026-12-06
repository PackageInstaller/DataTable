using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCEMJPGIKFB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class COBCPHIHOMB
	{
		public PPFOGGEBJNC IDPFLGLLMFL;

		public IECBCGLGBGM KHHJBPLFMHG;

		public COBCPHIHOMB(PPFOGGEBJNC PBFNDMDPOBJ, IECBCGLGBGM AMJKDICEIFL)
		{
			IDPFLGLLMFL = PBFNDMDPOBJ;
			KHHJBPLFMHG = AMJKDICEIFL;
		}
	}

	[CompilerGenerated]
	private sealed class LCJENDLFCEF
	{
		public uint itemId;

		public HCEMJPGIKFB _003C_003E4__this;

		internal void LOLAHEANDMD()
		{
			_003C_003E4__this.LMIBNJECBHM = itemId;
			_003C_003E4__this.DAPCOADBOGA();
		}

		public LCJENDLFCEF()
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

	public PPFOGGEBJNC IDPFLGLLMFL;

	public IECBCGLGBGM KHHJBPLFMHG;

	private uint LMIBNJECBHM;

	private List<BIENBADNGOF> FJCKKPPFOEF = new List<BIENBADNGOF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private void DAPCOADBOGA()
	{
		foreach (BIENBADNGOF item in FJCKKPPFOEF)
		{
			item.IKFPEKCJCNB(item.KOKKEMABOMA == LMIBNJECBHM);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void NLCLCDIDODI(object BPHHALPPCME)
	{
		Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(IDPFLGLLMFL.IHCHOJFOAAJ, LMIBNJECBHM, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	[CompilerGenerated]
	private void PPFMFJHPKHE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (LMIBNJECBHM == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(440013));
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LMIBNJECBHM);
		if (dataById == null || dataById.FJOHFBDLKDH.Count <= 0)
		{
			return;
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.FJOHFBDLKDH[0]);
		MessageBox.KMAIKLFCPGD(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(500036), dataById2.LOFOELMBDBM.EFBNCCHMFCE), (object BPHHALPPCME) =>
		{
			Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(IDPFLGLLMFL.IHCHOJFOAAJ, LMIBNJECBHM, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			});
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		if (KHHJBPLFMHG != null && KHHJBPLFMHG.LCHBPNMACIJ != 0)
		{
			LMIBNJECBHM = KHHJBPLFMHG.LCHBPNMACIJ;
		}
		using (IEnumerator<uint> enumerator = IDPFLGLLMFL.FNLAIPODABP.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				LCJENDLFCEF CS_0024_003C_003E8__locals7 = new LCJENDLFCEF();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				CS_0024_003C_003E8__locals7.itemId = enumerator.Current;
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals7.itemId);
				if (dataById != null && dataById.FJOHFBDLKDH.Count > 0)
				{
					uint pPDENFGPIIO = (uint)dataById.FJOHFBDLKDH[0];
					BIENBADNGOF bIENBADNGOF = new BIENBADNGOF(FAALMOIFKAC.GHHMGPGKEBD());
					bIENBADNGOF.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.itemId, pPDENFGPIIO, () =>
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.LMIBNJECBHM = CS_0024_003C_003E8__locals7.itemId;
						CS_0024_003C_003E8__locals7._003C_003E4__this.DAPCOADBOGA();
					});
					FJCKKPPFOEF.Add(bIENBADNGOF);
				}
			}
		}
		DAPCOADBOGA();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public HCEMJPGIKFB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is COBCPHIHOMB cOBCPHIHOMB)
		{
			IDPFLGLLMFL = cOBCPHIHOMB.IDPFLGLLMFL;
			KHHJBPLFMHG = cOBCPHIHOMB.KHHJBPLFMHG;
		}
	}
}
