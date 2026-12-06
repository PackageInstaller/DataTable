using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKCBLOEAIAC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EENMBEHBPFN
	{
		public string MAGMOFAOFJM;

		public Action<bool> LCJPHCHEHGO;

		public EENMBEHBPFN()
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

	public enum DCMJDGCLBCO
	{
		Normal,
		Suc,
		Failed
	}

	[CompilerGenerated]
	private sealed class FIONJABOCOK
	{
		public FKCBLOEAIAC _003C_003E4__this;

		public bool isCorrect;

		internal void POKCEBOLBFD(object obj)
		{
			_003C_003E4__this.DHOMFKBAHNC = null;
			_003C_003E4__this.GGEEJKAAHHF = false;
			_003C_003E4__this.HKFFJMDINEM(DCMJDGCLBCO.Normal);
			if (isCorrect)
			{
				_003C_003E4__this.BGGLELMHMNE(DMABCFMOFHP: true);
				return;
			}
			_003C_003E4__this.BPMFMOLJOBP();
			_003C_003E4__this.BEPABLGOKEB(0);
		}

		public FIONJABOCOK()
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
	private sealed class KEEFBPCGIJH
	{
		public FKCBLOEAIAC _003C_003E4__this;

		public Action<bool> onComplete;

		public bool success;

		internal JMONJFCHFJH GELIIJGDMMC()
		{
			return _003C_003E4__this.LIAFHLEDHLB.NLDOADIGHNG(_003C_003E4__this);
		}

		internal void EMGKDGGPKCI(JMONJFCHFJH task, object userData)
		{
			Action<bool> action = onComplete;
			onComplete = null;
			action?.Invoke(success);
		}

		public KEEFBPCGIJH()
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

	private readonly List<char> BLFAKAPHCOF = new List<char>
	{
		'1', '2', '3', '4', '5', '6', '7', '8', '9', ' ',
		'0', ' '
	};

	private EENMBEHBPFN DJLIOKGFDLM;

	private char[] OLHADLJHDHI;

	private int KMBFPMMMJEJ;

	private List<CLEBIMINPEA> PNNNLHHGAEA = new List<CLEBIMINPEA>();

	private List<AMGFFLBKLND> GFMJIMLHJDC = new List<AMGFFLBKLND>();

	private bool GGEEJKAAHHF;

	private AJKNCHEJGEA DHOMFKBAHNC;

	private bool ACOEKCGNKDD;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private ScrollListChild BAAGLPEBCKD;

	private ScrollListChild EPHEKCKCNCH;

	private GFButton GDAFPBPJKPG;

	private void HKFFJMDINEM(DCMJDGCLBCO PAPJDGEPNMB)
	{
		foreach (CLEBIMINPEA item in PNNNLHHGAEA)
		{
			item.JHCLDGJNNAJ(PAPJDGEPNMB switch
			{
				DCMJDGCLBCO.Failed => 3, 
				DCMJDGCLBCO.Suc => 2, 
				_ => 0, 
			});
		}
		JHCLDGJNNAJ(PAPJDGEPNMB switch
		{
			DCMJDGCLBCO.Failed => 2, 
			DCMJDGCLBCO.Suc => 1, 
			_ => 0, 
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DJLIOKGFDLM = (EENMBEHBPFN)MMCIMBBDCPD.CEGOMBCLFEM;
		int length = DJLIOKGFDLM.MAGMOFAOFJM.Length;
		OLHADLJHDHI = new char[length];
		for (int i = 0; i < length; i++)
		{
			CLEBIMINPEA item = new CLEBIMINPEA(BAAGLPEBCKD.JBJILGPFMHJ());
			PNNNLHHGAEA.Add(item);
		}
		BPMFMOLJOBP();
		for (int j = 0; j < BLFAKAPHCOF.Count; j++)
		{
			AMGFFLBKLND aMGFFLBKLND = new AMGFFLBKLND(EPHEKCKCNCH.JBJILGPFMHJ());
			aMGFFLBKLND.PKBKGFGNFBL(BLFAKAPHCOF.get_Item(j), DADODAKGNEF);
			GFMJIMLHJDC.Add(aMGFFLBKLND);
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		BEPABLGOKEB(0);
	}

	private void BPMFMOLJOBP()
	{
		foreach (CLEBIMINPEA item in PNNNLHHGAEA)
		{
			item.MEGBENKDIPG("-");
		}
	}

	private void JHCLDGJNNAJ(int JFDBEBMJNEE)
	{
		IIELBLPBLKC.SetInteger("Switch", JFDBEBMJNEE);
	}

	private void DADODAKGNEF(char NJLELAOLJLP)
	{
		if (!GGEEJKAAHHF)
		{
			OLHADLJHDHI[KMBFPMMMJEJ] = NJLELAOLJLP;
			PNNNLHHGAEA.get_Item(KMBFPMMMJEJ).MEGBENKDIPG(NJLELAOLJLP.ToString());
			int num = KMBFPMMMJEJ + 1;
			if (num >= PNNNLHHGAEA.Count)
			{
				FNEBDHBDECM();
			}
			else
			{
				BEPABLGOKEB(num);
			}
		}
	}

	private void FNEBDHBDECM()
	{
		FIONJABOCOK CS_0024_003C_003E8__locals12 = new FIONJABOCOK();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		if (DHOMFKBAHNC != null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("不会在检测输入的时候还会有等待延时逻辑，请检查错误!");
		}
		GGEEJKAAHHF = true;
		string mAGMOFAOFJM = DJLIOKGFDLM.MAGMOFAOFJM;
		string text = new string(OLHADLJHDHI);
		CS_0024_003C_003E8__locals12.isCorrect = mAGMOFAOFJM == text;
		CGBMGEDJEOK.GIHGGCIHBLK(CS_0024_003C_003E8__locals12.isCorrect ? 9705023 : 9705024);
		float pBJNMIALFIJ = (CS_0024_003C_003E8__locals12.isCorrect ? 0.7f : 0.4f);
		HKFFJMDINEM(CS_0024_003C_003E8__locals12.isCorrect ? DCMJDGCLBCO.Suc : DCMJDGCLBCO.Failed);
		DHOMFKBAHNC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object obj) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.DHOMFKBAHNC = null;
			CS_0024_003C_003E8__locals12._003C_003E4__this.GGEEJKAAHHF = false;
			CS_0024_003C_003E8__locals12._003C_003E4__this.HKFFJMDINEM(DCMJDGCLBCO.Normal);
			if (CS_0024_003C_003E8__locals12.isCorrect)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.BGGLELMHMNE(DMABCFMOFHP: true);
			}
			else
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.BPMFMOLJOBP();
				CS_0024_003C_003E8__locals12._003C_003E4__this.BEPABLGOKEB(0);
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BAAGLPEBCKD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Password");
		EPHEKCKCNCH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Input");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
	}

	private void BGGLELMHMNE(bool DMABCFMOFHP)
	{
		KEEFBPCGIJH CS_0024_003C_003E8__locals8 = new KEEFBPCGIJH();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.success = DMABCFMOFHP;
		if (!ACOEKCGNKDD && EIHHPPAADKL.LNKGGAMBIDN(() => CS_0024_003C_003E8__locals8._003C_003E4__this.LIAFHLEDHLB.NLDOADIGHNG(CS_0024_003C_003E8__locals8._003C_003E4__this)) is NJAHFIIIBEB.CEEEABDKJKP cEEEABDKJKP)
		{
			ACOEKCGNKDD = true;
			CS_0024_003C_003E8__locals8.onComplete = DJLIOKGFDLM.LCJPHCHEHGO;
			cEEEABDKJKP.LANABCFKEAD((JMONJFCHFJH task, object userData) =>
			{
				Action<bool> action = CS_0024_003C_003E8__locals8.onComplete;
				CS_0024_003C_003E8__locals8.onComplete = null;
				action?.Invoke(CS_0024_003C_003E8__locals8.success);
			});
		}
	}

	private void GPHNFJHIPEF(GameObject LLJMDMEOLKJ)
	{
		if (!GGEEJKAAHHF)
		{
			string mAGMOFAOFJM = DJLIOKGFDLM.MAGMOFAOFJM;
			string text = new string(OLHADLJHDHI);
			bool dMABCFMOFHP = mAGMOFAOFJM == text;
			BGGLELMHMNE(dMABCFMOFHP);
		}
	}

	private void BEPABLGOKEB(int JFDBEBMJNEE)
	{
		KMBFPMMMJEJ = JFDBEBMJNEE;
		for (int i = 0; i < PNNNLHHGAEA.Count; i++)
		{
			bool kHHPAPPMLHN = KMBFPMMMJEJ == i;
			PNNNLHHGAEA.get_Item(i).NKKEJDKGIKJ(kHHPAPPMLHN);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		foreach (CLEBIMINPEA item in PNNNLHHGAEA)
		{
			item.MHEEICBDOEE();
		}
		BAAGLPEBCKD.PNIJEOPHBEE();
		foreach (AMGFFLBKLND item2 in GFMJIMLHJDC)
		{
			item2.MHEEICBDOEE();
		}
		EPHEKCKCNCH.PNIJEOPHBEE();
		DHOMFKBAHNC?.CMDIPCEEPHO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BEPABLGOKEB(0);
	}

	public FKCBLOEAIAC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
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
}
