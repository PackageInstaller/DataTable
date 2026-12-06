using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class PFBGLBBAPEP
{
	private uint CIKJEHLNBCI;

	private uint KBCHBMOOIAP;

	private uint BFGIECACOFJ;

	private List<FCPMDGCFGBM> FNOIKMCFBLC = new List<FCPMDGCFGBM>();

	public uint KACAJBGENCH => KBCHBMOOIAP;

	public bool HHLGGGNOPMC()
	{
		return KBCHBMOOIAP != 0;
	}

	public void HDILIKGLDJJ(IList<uint> GLJCEGGBFHC)
	{
		JJIHKEGOOJK(GLJCEGGBFHC);
		IPACDPFLEAB();
	}

	private void JJIHKEGOOJK(IList<uint> GLJCEGGBFHC)
	{
		for (int i = 0; i < GLJCEGGBFHC.Count; i++)
		{
			BFGIECACOFJ |= (uint)(1 << (int)(GLJCEGGBFHC.get_Item(i) - 1));
		}
	}

	private void PMLICDNGBDC(uint CIKJEHLNBCI)
	{
		if (this.CIKJEHLNBCI == CIKJEHLNBCI)
		{
			return;
		}
		this.CIKJEHLNBCI = CIKJEHLNBCI;
		JCCPKIKHAMA dataById = LKPKEOCIFAI.FBPOPDGBECP.GetDataById(CIKJEHLNBCI);
		if (dataById == null || dataById.NGMODGBPMLO == 0)
		{
			return;
		}
		FNOIKMCFBLC.Clear();
		MIHNNHMNDNH dataById2 = LKPKEOCIFAI.GPCNKMBLCAP.GetDataById(dataById.NGMODGBPMLO);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			FNOIKMCFBLC.Add(LKPKEOCIFAI.NAENBGFCNIA.GetDataById(item));
		}
		FNOIKMCFBLC.Sort((FCPMDGCFGBM l, FCPMDGCFGBM r) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE5*/;
		});
	}

	public bool BDPKKHLPEFE(uint NPFIMMGKEMM)
	{
		foreach (FCPMDGCFGBM item in FNOIKMCFBLC)
		{
			if (item.NPFIMMGKEMM > NPFIMMGKEMM)
			{
				break;
			}
			if (!ELMFGKNCNJC(item.NPFIMMGKEMM))
			{
				return false;
			}
		}
		return true;
	}

	private void IPACDPFLEAB()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Store/LeftTab_13/TopTab_117/RegressPaidSign");
		Singleton<MessageSystemEx>.Instance.SendMessage(1550u, null);
	}

	public void HIEEPMPIBJD()
	{
		CIKJEHLNBCI = 0u;
		KBCHBMOOIAP = 0u;
		BFGIECACOFJ = 0u;
		IPACDPFLEAB();
		FNOIKMCFBLC.Clear();
	}

	public void OFLOFCKFJDM(uint CIKJEHLNBCI, OOMHMMAADOM GLJCEGGBFHC)
	{
		if (this.CIKJEHLNBCI != CIKJEHLNBCI)
		{
			PMLICDNGBDC(CIKJEHLNBCI);
		}
		KBCHBMOOIAP = GLJCEGGBFHC.OOOAPFJNKIE;
		BFGIECACOFJ = 0u;
		JJIHKEGOOJK(GLJCEGGBFHC.EKJCMIJMLDO);
		IPACDPFLEAB();
	}

	public bool DKDFJMPGGEJ(uint NPFIMMGKEMM)
	{
		if (NPFIMMGKEMM == 0)
		{
			return false;
		}
		if (NPFIMMGKEMM <= KBCHBMOOIAP)
		{
			return !ELMFGKNCNJC(NPFIMMGKEMM);
		}
		return false;
	}

	public bool ELMFGKNCNJC(uint NPFIMMGKEMM)
	{
		if (NPFIMMGKEMM == 0)
		{
			return false;
		}
		return (BFGIECACOFJ & (uint)(1 << (int)(NPFIMMGKEMM - 1))) != 0;
	}

	public bool FGEKFHMBGJC()
	{
		return !BDPKKHLPEFE(KBCHBMOOIAP);
	}
}
