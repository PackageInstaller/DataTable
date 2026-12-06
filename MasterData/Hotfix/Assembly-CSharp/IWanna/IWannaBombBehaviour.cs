using UnityEngine;

namespace IWanna;

public class IWannaBombBehaviour : IWannaCommonBehaviour
{
	private enum DBCFJPOAMEC
	{
		Idle = 1,
		Start,
		End
	}

	private DBCFJPOAMEC CLJAGNNBCDP = DBCFJPOAMEC.Idle;

	private float KEFLODHFPPK;

	public float bombDuration = 0.5f;

	private IWannaBombBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaBombBlackboard>();

	protected override void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		base.BJJMOOCJNKE(FJIJPJEHALB);
		if (FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG())
		{
			HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
			hDCKEOJNJHH.PGLIFEADPLM = PJOPLFMLOPC<IWannaActorBase>();
			hDCKEOJNJHH.LOKMLJIFKIO = -1;
			FJIJPJEHALB.IEELGIJIDAL.MLPLHOKHBLE(hDCKEOJNJHH);
			LODCEMCIFDE();
		}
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
		ICIFKLCECDC.actorCollider.c2d.enabled = false;
		CLJAGNNBCDP = DBCFJPOAMEC.Start;
		KEFLODHFPPK = Time.time;
		ICIFKLCECDC.bombEffect.PADJHECFOCO();
		ICIFKLCECDC.bombRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		BCBOEILLANC();
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		IBHJCECJLFF();
	}

	protected virtual void IBHJCECJLFF()
	{
		DBCFJPOAMEC cLJAGNNBCDP = CLJAGNNBCDP;
		if (cLJAGNNBCDP == DBCFJPOAMEC.Start && Time.time - KEFLODHFPPK >= bombDuration)
		{
			PJOPLFMLOPC().GCCMABMJBBD();
			CLJAGNNBCDP = DBCFJPOAMEC.End;
		}
	}
}
