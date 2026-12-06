using UnityEngine;

namespace IWanna;

public class IWannaLazerBehaviour : IWannaCommonBehaviour
{
	private IWannaLazerBlackboard HGJCNCECMIP => LIDAOPJEMCN<IWannaLazerBlackboard>();

	protected override void CBBANGHFMKA(EDMAAGFDAJF FJIJPJEHALB)
	{
		base.CBBANGHFMKA(FJIJPJEHALB);
		if (FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG())
		{
			PFEKOALJELH(FJIJPJEHALB.IEELGIJIDAL);
		}
	}

	private void DJIDEFEBLMO(FHKCHKEMAPJ FJIJPJEHALB)
	{
		IWannaLazerBlackboard wannaLazerBlackboard = HGJCNCECMIP;
		if (!(wannaLazerBlackboard == null) && FJIJPJEHALB != null)
		{
			wannaLazerBlackboard.length = FJIJPJEHALB.JKGKBGCPPDN;
			wannaLazerBlackboard.MABGEKIMNOG();
		}
	}

	private void DLKHPNEEHDD(IMCGGBKNCMI FJIJPJEHALB)
	{
		IWannaLazerBlackboard wannaLazerBlackboard = HGJCNCECMIP;
		if (!(wannaLazerBlackboard == null) && FJIJPJEHALB != null)
		{
			wannaLazerBlackboard.rotateSpeed = FJIJPJEHALB.KCOLLDIKJNA;
		}
	}

	public override void BAIGHMCKJAF()
	{
		base.BAIGHMCKJAF();
	}

	private void DMEFNDHKLPF()
	{
		IWannaLazerBlackboard wannaLazerBlackboard = HGJCNCECMIP;
		if (!(wannaLazerBlackboard == null) && !(wannaLazerBlackboard.lazerRoot == null) && wannaLazerBlackboard.rotateSpeed != 0f)
		{
			float num = (wannaLazerBlackboard.isForward ? 1f : (-1f));
			wannaLazerBlackboard.lazerRoot.Rotate(0f, 0f, wannaLazerBlackboard.rotateSpeed * num * Time.deltaTime);
		}
	}

	private void PFEKOALJELH(IWannaActorBase IEELGIJIDAL)
	{
		if (IEELGIJIDAL.AFGJDJJPBKG())
		{
			HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
			hDCKEOJNJHH.PGLIFEADPLM = PJOPLFMLOPC<IWannaActorBase>();
			hDCKEOJNJHH.LOKMLJIFKIO = -1;
			IEELGIJIDAL.MLPLHOKHBLE(hDCKEOJNJHH);
		}
	}

	public IWannaLazerBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		base.BJJMOOCJNKE(FJIJPJEHALB);
		if (FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG())
		{
			PFEKOALJELH(FJIJPJEHALB.IEELGIJIDAL);
		}
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		DMEFNDHKLPF();
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		switch (IPGDKGJKDNO.NLCEOGLCJCH)
		{
		case PNPHMCOCELJ.SetLazerSpeed:
			DLKHPNEEHDD(IPGDKGJKDNO as IMCGGBKNCMI);
			break;
		case PNPHMCOCELJ.SetLazerLength:
			DJIDEFEBLMO(IPGDKGJKDNO as FHKCHKEMAPJ);
			break;
		case PNPHMCOCELJ.SetLazerDirection:
			NCHOOKNGNCP(IPGDKGJKDNO as EKLFDNBICIB);
			break;
		}
	}

	private void NCHOOKNGNCP(EKLFDNBICIB FJIJPJEHALB)
	{
		IWannaLazerBlackboard wannaLazerBlackboard = HGJCNCECMIP;
		if (!(wannaLazerBlackboard == null) && FJIJPJEHALB != null)
		{
			wannaLazerBlackboard.isForward = FJIJPJEHALB.LJLBNGMHLPI;
		}
	}
}
