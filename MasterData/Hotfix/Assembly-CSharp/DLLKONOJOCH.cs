using CommonFrameWork;
using GF2.Message;

public class DLLKONOJOCH : POJIACKEABB
{
	public override void NNHHLNDPHAK(bool HLJOCLGBCMH)
	{
		base.NNHHLNDPHAK(HLJOCLGBCMH);
		if (MCJPFDOOONA.BINOPALHLCI)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000083u, false, HLJOCLGBCMH);
			MCJPFDOOONA.KGEIICEKNJL?.NEJBKBDIGNC(HLJOCLGBCMH);
		}
	}

	public bool IHFGDHGIMHD(out string IHIJNGMLPPK)
	{
		IHIJNGMLPPK = string.Empty;
		FPMCGHHDJCP fPMCGHHDJCP = BADMHDJFNBB.NJDAHKKCOKB.DMCKKKIGELD.NOGKGCKDMEL.FEIMHDHNKPF;
		if (fPMCGHHDJCP == null || fPMCGHHDJCP.HAHCEGNLBLL.MCJPFDOOONA?.EECLMFDFDOC.JKHMLMIAGKA != PMGDNBGNODK.Teleport)
		{
			return false;
		}
		return (fPMCGHHDJCP.HAHCEGNLBLL.IMGJCKONECM as KJKGEGGCPHB)?.IHFGDHGIMHD(out IHIJNGMLPPK) ?? false;
	}

	public override void EGHPPCJIHKA(BDMBBEEBBJP PLJIMODMACH)
	{
		base.EGHPPCJIHKA(PLJIMODMACH);
		if (PLJIMODMACH.BINOPALHLCI)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000083u, true, this);
		}
	}

	public DLLKONOJOCH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldloc 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
