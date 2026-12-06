using System;
using UnityEngine;

public struct NIMGAKAGLBC
{
	private const float NGFBMHBIBNB = 0.01f;

	public Quaternion MBBACMGANGM;

	public float EIDIBPDDAPG;

	public float DAMPHEOKIEN;

	public bool NJPAHBDPGAI;

	public bool JENNNLEINPI;

	public static NIMGAKAGLBC FMGMCEJGNEJ(Camera DAKLEAABHML)
	{
		NIMGAKAGLBC result = new NIMGAKAGLBC
		{
			MBBACMGANGM = Quaternion.identity
		};
		if (DAKLEAABHML == null)
		{
			return result;
		}
		Transform transform = DAKLEAABHML.transform;
		result.MBBACMGANGM = transform.rotation;
		result.EIDIBPDDAPG = transform.position.y;
		result.DAMPHEOKIEN = DAKLEAABHML.fieldOfView;
		result.JENNNLEINPI = true;
		result.NJPAHBDPGAI = (result.MBBACMGANGM * Vector3.forward).y < -0.01f;
		return result;
	}

	public void COAJIAIFHLN(Vector3 FACMABGMPMI, float MDDLGKBGEKN, float MMFAFLAJOCH, float NOCGNAMIHLC, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB)
	{
		if (NJPAHBDPGAI)
		{
			Vector3 vector = MBBACMGANGM * Vector3.forward;
			float num = (EIDIBPDDAPG - FACMABGMPMI.y) / (0f - vector.y);
			OPADFCOKLIM = new Vector3(FACMABGMPMI.x - vector.x * num, EIDIBPDDAPG, FACMABGMPMI.z - vector.z * num);
			LLKOLAIIBDB = MBBACMGANGM;
		}
		else
		{
			float f = MDDLGKBGEKN * ((float)Math.PI / 180f);
			Vector3 vector2 = new Vector3(0f, Mathf.Sin(f) * MMFAFLAJOCH, (0f - Mathf.Cos(f)) * MMFAFLAJOCH);
			OPADFCOKLIM = FACMABGMPMI + Quaternion.Euler(0f, NOCGNAMIHLC, 0f) * vector2;
			LLKOLAIIBDB = Quaternion.LookRotation(FACMABGMPMI - OPADFCOKLIM, Vector3.up);
		}
	}
}
