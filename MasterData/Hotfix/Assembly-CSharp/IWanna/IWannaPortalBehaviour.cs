using UnityEngine;

namespace IWanna;

public class IWannaPortalBehaviour : IWannaCommonBehaviour
{
	private IWannaPortalBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaPortalBlackboard>();

	protected new DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB;

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		PNPHMCOCELJ nLCEOGLCJCH = IPGDKGJKDNO.NLCEOGLCJCH;
		if (nLCEOGLCJCH == PNPHMCOCELJ.PlayPortalEffect)
		{
			MFOMHCKFILP(IPGDKGJKDNO as GGPFOFJADIL);
		}
	}

	public override void DHOKOFBGMEO()
	{
		if (ICIFKLCECDC.portalType == OCELDMPGJOK.PortalIn)
		{
			IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
			if (wannaPlayerActor != null && Vector2.Distance(wannaPlayerActor.transform.position, PJOPLFMLOPC().transform.position) < 0.5f * PJOPLFMLOPC().transform.lossyScale.x && ICIFKLCECDC.ONDBCJJFEKK != null)
			{
				GGPFOFJADIL eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GGPFOFJADIL>();
				PJOPLFMLOPC().MLPLHOKHBLE(eKKHGACDHMG);
				eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GGPFOFJADIL>();
				ICIFKLCECDC.ONDBCJJFEKK.MLPLHOKHBLE(eKKHGACDHMG);
				DLEPKJLPABH dLEPKJLPABH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DLEPKJLPABH>();
				dLEPKJLPABH.AFEANGCIHIP = ICIFKLCECDC.ONDBCJJFEKK.transform.position;
				wannaPlayerActor.MLPLHOKHBLE(dLEPKJLPABH);
			}
		}
	}

	public IWannaPortalBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void MFOMHCKFILP(GGPFOFJADIL FJIJPJEHALB)
	{
		if (ICIFKLCECDC.portalType == OCELDMPGJOK.PortalIn)
		{
			ICIFKLCECDC.InEffect.PADJHECFOCO();
		}
		else
		{
			ICIFKLCECDC.OutEffect.PADJHECFOCO();
		}
	}
}
