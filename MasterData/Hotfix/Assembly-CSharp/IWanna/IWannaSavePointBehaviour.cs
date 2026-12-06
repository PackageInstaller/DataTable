namespace IWanna;

public class IWannaSavePointBehaviour : IWannaCommonBehaviour
{
	private IWannaSavePointActor BCKANOFJPEF => PJOPLFMLOPC<IWannaSavePointActor>();

	private IWannaSavePointBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaSavePointBlackboard>();

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 120;
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public IWannaSavePointBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		if (!ICIFKLCECDC.IsFakePoint && FJIJPJEHALB.IEELGIJIDAL is IWannaPlayerActor)
		{
			EMLIFKNOFMP.JHAGODECEDK("STAGE_REBORN_CHECKPOINT", BCKANOFJPEF);
			ICIFKLCECDC.ActiveEffec.PADJHECFOCO();
			IWannaGameSave.Instance.GameSave.LastSavePointStage.GICFPAGICGE = IWannaGameSave.Instance.CurrentStageId;
			IWannaGameSave.Instance.GameSave.LastSavePointStage.DMJJLPCJBPG = PJOPLFMLOPC().EEIHHPDOLBF;
		}
	}
}
