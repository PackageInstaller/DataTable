using UnityEngine;

namespace IWanna;

public class IWannaVineActorBehaviour : IWannaMapTileBehaviour
{
	private enum GDGHHHMFLJM
	{
		Idle = 1,
		Start,
		End
	}

	private GDGHHHMFLJM CLJAGNNBCDP = GDGHHHMFLJM.Idle;

	private float KEFLODHFPPK;

	public float bombDuration = 2f;

	private bool JLCKNPAMKPP;

	private new IWannaVineActorBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaVineActorBlackboard>();

	protected virtual void IBHJCECJLFF()
	{
		GDGHHHMFLJM cLJAGNNBCDP = CLJAGNNBCDP;
		if (cLJAGNNBCDP == GDGHHHMFLJM.Start)
		{
			if (Time.time - KEFLODHFPPK >= bombDuration)
			{
				PJOPLFMLOPC().GCCMABMJBBD();
				CLJAGNNBCDP = GDGHHHMFLJM.End;
			}
			if (Time.time - KEFLODHFPPK >= ICIFKLCECDC.closeColliderTime && !JLCKNPAMKPP)
			{
				ICIFKLCECDC.collider.enabled = false;
				JLCKNPAMKPP = true;
			}
		}
	}

	protected override void LODCEMCIFDE()
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnDied);
			ICIFKLCECDC.PKBJDDMKOOD(HAFEAFKOIAH.DIE);
			CLJAGNNBCDP = GDGHHHMFLJM.Start;
			KEFLODHFPPK = Time.time;
			ICIFKLCECDC.effect.PADJHECFOCO();
			ICIFKLCECDC.renderer.enabled = false;
			BCBOEILLANC();
		}
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		IBHJCECJLFF();
	}
}
