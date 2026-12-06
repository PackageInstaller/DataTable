using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDJOICLLEPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JGLPIPCAOGJ> NMADCNHILHG = new List<JGLPIPCAOGJ>();

	private LECNNBLJJMF IKDKPBFGCLO;

	private uint CGGDJPGDHAH;

	private List<uint> KBLOOOFEFMC;

	private List<uint> OCBGHPPAEHN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private Button MKKIEBOAPAL;

	private Button EKLHLCICAGO;

	private Text HEHCDNHGMAD;

	private ScrollListChild FAALMOIFKAC;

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
	private void FBPPEEMJHBD(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != -1000001)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrLoveDemandDialog);
		if (CGGDJPGDHAH == Singleton<CBKFICBBIIB>.Instance.KJGEPIGAFFL())
		{
			return;
		}
		Action lCHDHKPOFMB = () =>
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0006: Stack underflow*/ != 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0xF0*/;
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog, lCHDHKPOFMB);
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public EDJOICLLEPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			IKDKPBFGCLO = BLBAOLKJKLI.CEGOMBCLFEM as LECNNBLJJMF;
		}
	}

	[CompilerGenerated]
	private void NMBEPGHNMNK(GameObject MDLJCPCEJCM)
	{
		bool flag = false;
		foreach (KeyValuePair<uint, uint> item in IKDKPBFGCLO.JAHLPONLOOI)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(item.Key, KAFGHMIAFED: true, 0L) < item.Value)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990019));
			return;
		}
		CGGDJPGDHAH = Singleton<CBKFICBBIIB>.Instance.KJGEPIGAFFL();
		Singleton<CBKFICBBIIB>.Instance.KDFLCFKDMMM(IKDKPBFGCLO.KOPEKKOAHAD, (int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrLoveDemandDialog);
				if (CGGDJPGDHAH != Singleton<CBKFICBBIIB>.Instance.KJGEPIGAFFL())
				{
					Action lCHDHKPOFMB = () =>
					{
						//IL_0001: Invalid comparison between Unknown and I4
						if ((int)/*Error near IL_0006: Stack underflow*/ != 6)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0006: Unknown opcode: 0xF0*/;
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog, lCHDHKPOFMB);
				}
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HEHCDNHGMAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectTip");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void CPEDBGDJBEP()
	{
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(IKDKPBFGCLO.OBDIMOACNBE);
		CLHFHGJABNF cLHFHGJABNF = Singleton<CBKFICBBIIB>.Instance.JBMPKKPDEFD(IKDKPBFGCLO.KOPEKKOAHAD);
		if (cLHFHGJABNF != null)
		{
			HEHCDNHGMAD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300008), cLHFHGJABNF.LOFOELMBDBM.EFBNCCHMFCE);
		}
		KBLOOOFEFMC = IKDKPBFGCLO.JAHLPONLOOI.Keys.ToList();
		OCBGHPPAEHN = IKDKPBFGCLO.JAHLPONLOOI.Values.ToList();
		for (int i = 0; i < KBLOOOFEFMC.Count; i++)
		{
			JGLPIPCAOGJ jGLPIPCAOGJ;
			if (NMADCNHILHG.Count > i)
			{
				jGLPIPCAOGJ = NMADCNHILHG.get_Item(i);
			}
			else
			{
				jGLPIPCAOGJ = new JGLPIPCAOGJ(FAALMOIFKAC.GHHMGPGKEBD());
				NMADCNHILHG.Add(jGLPIPCAOGJ);
			}
			jGLPIPCAOGJ.PKBKGFGNFBL(HOMJKCMHFCE.OMFPOKKFHHO(KBLOOOFEFMC.get_Item(i)), (int)OCBGHPPAEHN.get_Item(i));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPEDBGDJBEP();
		FJNHIPFPBME();
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject MDLJCPCEJCM) =>
		{
			bool flag = false;
			foreach (KeyValuePair<uint, uint> item in IKDKPBFGCLO.JAHLPONLOOI)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(item.Key, KAFGHMIAFED: true, 0L) < item.Value)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990019));
			}
			else
			{
				CGGDJPGDHAH = Singleton<CBKFICBBIIB>.Instance.KJGEPIGAFFL();
				Singleton<CBKFICBBIIB>.Instance.KDFLCFKDMMM(IKDKPBFGCLO.KOPEKKOAHAD, (int IHIJNGMLPPK) =>
				{
					if (IHIJNGMLPPK == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrLoveDemandDialog);
						if (CGGDJPGDHAH != Singleton<CBKFICBBIIB>.Instance.KJGEPIGAFFL())
						{
							Action lCHDHKPOFMB = () =>
							{
								//IL_0001: Invalid comparison between Unknown and I4
								if ((int)/*Error near IL_0006: Stack underflow*/ != 6)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_0006: Unknown opcode: 0xF0*/;
							};
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog, lCHDHKPOFMB);
						}
					}
				});
			}
		};
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		AAJALCNGMLK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		AAJALCNGMLK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	private void AAJALCNGMLK()
	{
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).PKBKGFGNFBL(HOMJKCMHFCE.OMFPOKKFHHO(KBLOOOFEFMC.get_Item(i)), (int)OCBGHPPAEHN.get_Item(i));
		}
	}
}
