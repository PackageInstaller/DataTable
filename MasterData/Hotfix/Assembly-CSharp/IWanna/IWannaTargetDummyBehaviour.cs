using UnityEngine;

namespace IWanna;

public class IWannaTargetDummyBehaviour : IWannaCommonBehaviour
{
	private enum ACBCDMFILEN
	{
		Idle = 1,
		Start,
		End
	}

	private ACBCDMFILEN CLJAGNNBCDP = ACBCDMFILEN.Idle;

	private float KEFLODHFPPK;

	public float bombDuration = 0.5f;

	private IWannaTargetDummyBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaTargetDummyBlackboard>();

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		IBHJCECJLFF();
	}

	protected override void LODCEMCIFDE()
	{
		if (ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			Debug.LogError("已经4了");
			return;
		}
		ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnDied);
		ICIFKLCECDC.PKBJDDMKOOD(HAFEAFKOIAH.DIE);
		CLJAGNNBCDP = ACBCDMFILEN.Start;
		KEFLODHFPPK = Time.time;
		ICIFKLCECDC.destroyEffect.PADJHECFOCO();
		ICIFKLCECDC.targetRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICIFKLCECDC.actorCollider.c2d.enabled = false;
		BCBOEILLANC();
	}

	protected virtual void IBHJCECJLFF()
	{
		ACBCDMFILEN cLJAGNNBCDP = CLJAGNNBCDP;
		if (cLJAGNNBCDP == ACBCDMFILEN.Start && Time.time - KEFLODHFPPK >= bombDuration)
		{
			PJOPLFMLOPC().GCCMABMJBBD();
			CLJAGNNBCDP = ACBCDMFILEN.End;
		}
	}
}
