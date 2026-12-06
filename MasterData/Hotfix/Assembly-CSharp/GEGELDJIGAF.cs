using UnityEngine;

public static class GEGELDJIGAF
{
	public static Collider NKCJNFGJHHH(GameObject BPNAMLNEDMJ, PLAEFLMKLHH EABKAOABJKM)
	{
		if (!EABKAOABJKM.AFFJPPPMDLD())
		{
			return null;
		}
		Collider result = null;
		switch (EABKAOABJKM.PAPJDGEPNMB)
		{
		case PLAEFLMKLHH.NGABJBBIFMJ.Box:
		{
			BoxCollider boxCollider = BPNAMLNEDMJ.AddComponent<BoxCollider>();
			boxCollider.center = EABKAOABJKM.OEKBDIEELED;
			boxCollider.isTrigger = EABKAOABJKM.ECCIJLBBHKB;
			boxCollider.size = EABKAOABJKM.MICLJJNHJEA;
			result = boxCollider;
			break;
		}
		case PLAEFLMKLHH.NGABJBBIFMJ.Sphere:
		{
			SphereCollider sphereCollider = BPNAMLNEDMJ.AddComponent<SphereCollider>();
			sphereCollider.center = EABKAOABJKM.OEKBDIEELED;
			sphereCollider.isTrigger = EABKAOABJKM.ECCIJLBBHKB;
			sphereCollider.radius = EABKAOABJKM.KKLLNAOJDIL;
			result = sphereCollider;
			break;
		}
		}
		return result;
	}

	public static void NPKJGAOPLCK(Collider KILFPECINGN, PLAEFLMKLHH EABKAOABJKM)
	{
		switch (EABKAOABJKM.PAPJDGEPNMB)
		{
		case PLAEFLMKLHH.NGABJBBIFMJ.Box:
			if (KILFPECINGN is BoxCollider boxCollider)
			{
				boxCollider.center = EABKAOABJKM.OEKBDIEELED;
				boxCollider.isTrigger = EABKAOABJKM.ECCIJLBBHKB;
				boxCollider.size = EABKAOABJKM.MICLJJNHJEA;
			}
			break;
		case PLAEFLMKLHH.NGABJBBIFMJ.Sphere:
			if (KILFPECINGN is SphereCollider sphereCollider)
			{
				sphereCollider.center = EABKAOABJKM.OEKBDIEELED;
				sphereCollider.isTrigger = EABKAOABJKM.ECCIJLBBHKB;
				sphereCollider.radius = EABKAOABJKM.KKLLNAOJDIL;
			}
			break;
		}
	}

	public static Rigidbody KDMFNIJAOCD(GameObject BPNAMLNEDMJ, HBNJPPFKKFO HKEECEAMPNH)
	{
		if (!HKEECEAMPNH.AFFJPPPMDLD())
		{
			return null;
		}
		Rigidbody rigidbody = BPNAMLNEDMJ.GGIKAPJFCNL<Rigidbody>();
		rigidbody.useGravity = HKEECEAMPNH.EKKNMBPAKCF;
		rigidbody.mass = HKEECEAMPNH.DANDNFKPJKD;
		rigidbody.angularDrag = HKEECEAMPNH.GJFPADLBILB;
		rigidbody.isKinematic = HKEECEAMPNH.CAPBMPBANLA;
		rigidbody.constraints = HKEECEAMPNH.LENODJDBOIA;
		return rigidbody;
	}
}
