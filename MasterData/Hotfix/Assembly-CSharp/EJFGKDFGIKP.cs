using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJFGKDFGIKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool BAOEGKLMNOL;

	private bool HKLNCEOOBJA;

	private Dictionary<uint, FCNFCGGOPMF> BGCLLOPIOLA = new Dictionary<uint, FCNFCGGOPMF>();

	private List<FCNFCGGOPMF> ILFNKFCABLC = new List<FCNFCGGOPMF>();

	private FCNFCGGOPMF PEOKHHKCIGG;

	private List<BNLIMONCOAL> IPOENCBOOAF = new List<BNLIMONCOAL>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild GPDOOPIDNFJ;

	private VirtualListEx LMDLIHFIBGC;

	private Text MJMDHBNDGNG;

	private ScrollListChild LOECLLOIOCA;

	public EJFGKDFGIKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void PIPBHPCMCPE(List<POJIACKEABB> DNFCPLPJMAE)
	{
		if (DNFCPLPJMAE.Count == 0)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(MJMDHBNDGNG.gameObject, ECACABAAFDJ: true);
			AGAKLCLLJEN.FPNPPHIPMGF(LMDLIHFIBGC.gameObject, ECACABAAFDJ: false);
		}
		else
		{
			AGAKLCLLJEN.FPNPPHIPMGF(MJMDHBNDGNG.gameObject, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(LMDLIHFIBGC.gameObject, ECACABAAFDJ: false);
			IHFCBCKDKNL(DNFCPLPJMAE);
		}
	}

	private void FAPICEEJJGF()
	{
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GPDOOPIDNFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_CharRoot");
		LMDLIHFIBGC = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mTran_BuffRoot");
		MJMDHBNDGNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffEmpty");
		LOECLLOIOCA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_BuffLs");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAPICEEJJGF();
		IPNFKGMIGKJ(MMCIMBBDCPD.CEGOMBCLFEM);
	}

	private void GPHNFJHIPEF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(882);
	}

	public void NALGFPKLLGF()
	{
		foreach (KeyValuePair<uint, FCNFCGGOPMF> item in BGCLLOPIOLA)
		{
			item.Value.MLCBIPNBJLE(PBKIFHNHAEO: false);
		}
		if (PEOKHHKCIGG != null)
		{
			PEOKHHKCIGG.MLCBIPNBJLE(PBKIFHNHAEO: true);
			PIPBHPCMCPE(PEOKHHKCIGG.KDENMMAHGLD);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HBOFFMCBFLO(KeyCode.Escape);
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
		for (int i = 0; i < IPOENCBOOAF.Count; i++)
		{
			IPOENCBOOAF.get_Item(i).FALCDMCOLAO();
		}
		IPOENCBOOAF.Clear();
		LOECLLOIOCA.PNIJEOPHBEE();
		if (PEOKHHKCIGG != null)
		{
			PEOKHHKCIGG.FALCDMCOLAO();
		}
		foreach (KeyValuePair<uint, FCNFCGGOPMF> item in BGCLLOPIOLA)
		{
			item.Value.FALCDMCOLAO();
			ILFNKFCABLC.Add(item.Value);
		}
		BGCLLOPIOLA.Clear();
		GPDOOPIDNFJ.PNIJEOPHBEE();
	}

	public void MCFNKECHFAK(uint FIANKPIDMJM)
	{
		foreach (KeyValuePair<uint, FCNFCGGOPMF> item in BGCLLOPIOLA)
		{
			bool flag = item.Key == FIANKPIDMJM;
			FCNFCGGOPMF value = item.Value;
			value.MLCBIPNBJLE(flag);
			if (flag)
			{
				PIPBHPCMCPE(value.KDENMMAHGLD);
			}
		}
		if (PEOKHHKCIGG != null)
		{
			PEOKHHKCIGG.MLCBIPNBJLE(PBKIFHNHAEO: false);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		uint fIANKPIDMJM = JKPFGPHNHNE.NJPHIOHJBJJ;
		MCFNKECHFAK(fIANKPIDMJM);
	}

	private void IPNFKGMIGKJ(object DMLAAAJAFLL)
	{
		uint[] array = JKPFGPHNHNE.ELOEFPBIGNP;
		foreach (uint num in array)
		{
			EFMBOCCGCMA mDOEPDEILIN = JKPFGPHNHNE.EAMILIPPMGC(num);
			FCNFCGGOPMF fCNFCGGOPMF = null;
			int count = ILFNKFCABLC.Count;
			if (count > 0)
			{
				int index = count - 1;
				fCNFCGGOPMF = ILFNKFCABLC.get_Item(index);
				ILFNKFCABLC.RemoveAt(index);
			}
			else
			{
				fCNFCGGOPMF = new FCNFCGGOPMF(GPDOOPIDNFJ.JBJILGPFMHJ());
			}
			BGCLLOPIOLA.Add(num, fCNFCGGOPMF);
			fCNFCGGOPMF.AGMGEFJLCJM(mDOEPDEILIN, this);
		}
		if ((bool)DMLAAAJAFLL)
		{
			if (PEOKHHKCIGG == null)
			{
				FCNFCGGOPMF pEOKHHKCIGG = new FCNFCGGOPMF(GPDOOPIDNFJ.JBJILGPFMHJ());
				PEOKHHKCIGG = pEOKHHKCIGG;
			}
			DMAIBPDOCDD.LJDOEGJAKGD.HJCJMIMBNKL(out var BDCDDLKOJBD);
			PEOKHHKCIGG.EJFODHBOGMF(BDCDDLKOJBD, this);
		}
		uint fIANKPIDMJM = JKPFGPHNHNE.NJPHIOHJBJJ;
		MCFNKECHFAK(fIANKPIDMJM);
	}

	private void IHFCBCKDKNL(List<POJIACKEABB> DNFCPLPJMAE)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(LMDLIHFIBGC.gameObject, ECACABAAFDJ: true);
		LMDLIHFIBGC.verticalNormalizedPosition = 1f;
		for (int i = 0; i < IPOENCBOOAF.Count; i++)
		{
			IPOENCBOOAF.get_Item(i).ICIIPEMJMDK();
		}
		for (int j = 0; j < DNFCPLPJMAE.Count; j++)
		{
			int index = DNFCPLPJMAE.Count - 1 - j;
			POJIACKEABB mDOEPDEILIN = DNFCPLPJMAE.get_Item(index);
			BNLIMONCOAL bNLIMONCOAL = null;
			if (j >= IPOENCBOOAF.Count)
			{
				bNLIMONCOAL = new BNLIMONCOAL(LOECLLOIOCA.JBJILGPFMHJ());
				IPOENCBOOAF.Add(bNLIMONCOAL);
			}
			else
			{
				bNLIMONCOAL = IPOENCBOOAF.get_Item(j);
			}
			bNLIMONCOAL.PKBKGFGNFBL(mDOEPDEILIN);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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
}
