using System;
using System.Text;

namespace IWanna;

[Serializable]
public class IWannaActorEventTrigger : IWannaTriggerBase
{
	private enum HIHNPDGHLNG
	{
		Suspend = 1,
		Executing
	}

	[NonSerialized]
	private IWannaActorBase TriggerActor;

	[NonSerialized]
	private HIHNPDGHLNG actorTriggerStatus;

	public override HFHNMKGMMKO Type
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public void HNLPAAFIMMH(IWannaActorBase IEELGIJIDAL)
	{
		TriggerActor = IEELGIJIDAL;
		actorTriggerStatus = HIHNPDGHLNG.Executing;
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: starg 225 (out-of-bounds)*/;
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		return base.IHPIDBFMAAJ(JDNMKPCKAOB);
	}

	protected override void EPAEMFLAKDN()
	{
		base.EPAEMFLAKDN();
		actorTriggerStatus = HIHNPDGHLNG.Suspend;
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		actorTriggerStatus = HIHNPDGHLNG.Suspend;
	}

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mStatus == IGLBBNGNMDB.Suspend && actorTriggerStatus == HIHNPDGHLNG.Suspend)
		{
			return IGLBBNGNMDB.Suspend;
		}
		return CEIFFJFKOJH();
	}
}
