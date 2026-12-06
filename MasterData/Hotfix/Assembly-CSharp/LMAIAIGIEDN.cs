using UnityEngine;

internal sealed class LMAIAIGIEDN
{
	private readonly int FCJGAJJLPCL;

	private Transform LKOOEPMJHAB;

	private Transform BBMLGICDBAC;

	private GameObject GEBOABAIHEM;

	public LMAIAIGIEDN(int PPOBNPLCMNF)
	{
		FCJGAJJLPCL = PPOBNPLCMNF;
	}

	public Transform EGHPPCJIHKA(Transform NMMILDIJDLE, GameObject PEDANDMBJDE)
	{
		GameObject gameObject = new GameObject("CutsceneActorRig_" + FCJGAJJLPCL);
		LKOOEPMJHAB = gameObject.transform;
		LKOOEPMJHAB.SetParent(NMMILDIJDLE, worldPositionStays: false);
		GEBOABAIHEM = PEDANDMBJDE;
		BBMLGICDBAC = PEDANDMBJDE.transform;
		BBMLGICDBAC.SetParent(LKOOEPMJHAB, worldPositionStays: false);
		BBMLGICDBAC.localPosition = Vector3.zero;
		BBMLGICDBAC.localRotation = Quaternion.identity;
		return LKOOEPMJHAB;
	}

	public void CMFFJJCDHPH()
	{
		if (LKOOEPMJHAB != null)
		{
			Object.Destroy(LKOOEPMJHAB.gameObject);
			LKOOEPMJHAB = null;
		}
		BBMLGICDBAC = null;
		GEBOABAIHEM = null;
	}

	public void IIJHAMPPEMO()
	{
		if (!(BBMLGICDBAC == null))
		{
			if (BBMLGICDBAC.localPosition.sqrMagnitude > 1.0000001E-06f)
			{
				BBMLGICDBAC.localPosition = Vector3.zero;
			}
			if (Quaternion.Angle(BBMLGICDBAC.localRotation, Quaternion.identity) > 0.1f)
			{
				BBMLGICDBAC.localRotation = Quaternion.identity;
			}
		}
	}
}
