namespace IWanna;

public class IWannaWalkerBehaviour : IWannaCommonBehaviour
{
	private unsafe IWannaWalkerBlackboard IPCAGCKCGLI
	{
		get
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (IWannaWalkerBlackboard)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/);
		}
	}

	public IWannaWalkerBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		if (FJIJPJEHALB.IEELGIJIDAL is IWannaPlayerActor wannaPlayerActor)
		{
			HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
			hDCKEOJNJHH.LOKMLJIFKIO = -1;
			hDCKEOJNJHH.PGLIFEADPLM = PJOPLFMLOPC<IWannaActorBase>();
			wannaPlayerActor.MLPLHOKHBLE(hDCKEOJNJHH);
		}
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 120;
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void LODCEMCIFDE()
	{
		base.LODCEMCIFDE();
		EPOBHNEKDIE.ECGJKJOBAIK(DLBCNOODDBL.EnemyDie_ShotReason, PJOPLFMLOPC().gameObject);
		IPCAGCKCGLI.collider2d.enabled = false;
		IPCAGCKCGLI.AnimationProxy.PADJHECFOCO(IMAJGGLJHOP.Die);
	}

	protected override void ONCDGDEMEKA(HDCKEOJNJHH FJIJPJEHALB)
	{
		if (FJIJPJEHALB.PGLIFEADPLM.AFGJDJJPBKG() || FJIJPJEHALB.PGLIFEADPLM.DHCJIBKENDH())
		{
			base.ONCDGDEMEKA(FJIJPJEHALB);
		}
	}
}
