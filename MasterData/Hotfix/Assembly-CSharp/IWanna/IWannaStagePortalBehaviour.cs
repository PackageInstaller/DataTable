using UnityEngine;

namespace IWanna;

public class IWannaStagePortalBehaviour : IWannaCommonBehaviour
{
	private IWannaStagePortalBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaStagePortalBlackboard>();

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		if (wannaPlayerActor != null && Vector2.Distance(wannaPlayerActor.transform.position, PJOPLFMLOPC().transform.position) < 0.5f)
		{
			CLAAPIAAAIH.KIOMHMGBHLJ(ICIFKLCECDC.targetStageId).DGFCIHCNDKP();
		}
	}

	public IWannaStagePortalBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
