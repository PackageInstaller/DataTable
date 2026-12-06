using System.Collections.Generic;
using GF.Trail;
using UnityEngine;

public class CarDriftingPathEffect : MonoBehaviour
{
	public float effectDuration = 0.5f;

	public float sampleDistance = 0.5f;

	public float driftStrength = 1.2f;

	public float turnThreshold = 15f;

	public float maxDriftAngle = 20f;

	private EJMAAEEBJLB[] NHFOKHHGEPH;

	private float[] GNHKKJFEPOB;

	private float HANAFJDEOAH;

	private float NGICJILIONC;

	private Transform JKLMLNPNGKI;

	private Transform DELJMPEPKFK;

	public int trailSampleCount = 3;

	private WeaponTrail[] BHPCMKPNLGD;

	private void HLBHLKBCGIJ(float PBJNMIALFIJ)
	{
		if (JKLMLNPNGKI == null || NHFOKHHGEPH == null || NHFOKHHGEPH.Length < 2)
		{
			return;
		}
		NGICJILIONC += PBJNMIALFIJ;
		float num = Mathf.Clamp01(NGICJILIONC / effectDuration);
		float num2 = num * HANAFJDEOAH;
		float num3 = 0f;
		int value = 0;
		for (int i = 0; i < GNHKKJFEPOB.Length; i++)
		{
			if (num3 + GNHKKJFEPOB[i] > num2)
			{
				value = i;
				break;
			}
			num3 += GNHKKJFEPOB[i];
		}
		value = Mathf.Clamp(value, 0, GNHKKJFEPOB.Length - 1);
		float num4 = GNHKKJFEPOB[value];
		float t = ((num4 > 0f) ? Mathf.Clamp01((num2 - num3) / num4) : 0f);
		Vector3 hIBJHKBGELE = Vector3.Lerp(NHFOKHHGEPH[value].OPADFCOKLIM, NHFOKHHGEPH[value + 1].OPADFCOKLIM, t);
		Vector3 normalized = Vector3.Slerp(NHFOKHHGEPH[value].KJHBGFCCFCE, NHFOKHHGEPH[value + 1].KJHBGFCCFCE, t).normalized;
		AHPPCKAIMPI(hIBJHKBGELE, normalized);
		if (num >= 1f)
		{
			EJMAAEEBJLB eJMAAEEBJLB = NHFOKHHGEPH[NHFOKHHGEPH.Length - 1];
			AHPPCKAIMPI(eJMAAEEBJLB.OPADFCOKLIM, eJMAAEEBJLB.KJHBGFCCFCE);
		}
		MJMKGJKGDDJ();
	}

	private void AHPPCKAIMPI(Vector3 HIBJHKBGELE, Vector3 KJHBGFCCFCE)
	{
		JKLMLNPNGKI.position = HIBJHKBGELE;
		JKLMLNPNGKI.forward = KJHBGFCCFCE;
		if (DELJMPEPKFK != null)
		{
			DELJMPEPKFK.position = HIBJHKBGELE;
			DELJMPEPKFK.forward = KJHBGFCCFCE;
		}
	}

	private void Awake()
	{
		BHPCMKPNLGD = GetComponentsInChildren<WeaponTrail>();
	}

	private void Update()
	{
		if (trailSampleCount <= 1)
		{
			HLBHLKBCGIJ(Time.deltaTime);
			return;
		}
		float pBJNMIALFIJ = Time.deltaTime / (float)trailSampleCount;
		for (int i = 0; i < trailSampleCount; i++)
		{
			HLBHLKBCGIJ(pBJNMIALFIJ);
		}
	}

	private void MJMKGJKGDDJ()
	{
		WeaponTrail[] bHPCMKPNLGD = BHPCMKPNLGD;
		for (int i = 0; i < bHPCMKPNLGD.Length; i++)
		{
			bHPCMKPNLGD[i].BNNFECIHIHC(0f);
		}
	}

	public bool JAJBPKJDKGG(Transform IGJNMPLCOJJ, IReadOnlyList<NCNLJOAEJGK> FNMKOGOHBDM, Vector3 JFAGHLNODKJ)
	{
		DELJMPEPKFK = IGJNMPLCOJJ;
		List<Vector3> list = new List<Vector3>(FNMKOGOHBDM.Count);
		list.Add(IGJNMPLCOJJ.position);
		for (int i = 1; i < FNMKOGOHBDM.Count; i++)
		{
			list.Add(FNMKOGOHBDM.get_Item(i).DNDDFBCEICN);
		}
		NHFOKHHGEPH = LAPHFPGPNCG.FMGIACCOBAN(list, sampleDistance, driftStrength, turnThreshold, maxDriftAngle, 0.01f, JFAGHLNODKJ);
		if (NHFOKHHGEPH == null || NHFOKHHGEPH.Length < 2)
		{
			return false;
		}
		GNHKKJFEPOB = new float[NHFOKHHGEPH.Length - 1];
		HANAFJDEOAH = 0f;
		for (int j = 0; j < GNHKKJFEPOB.Length; j++)
		{
			GNHKKJFEPOB[j] = Vector3.Distance(NHFOKHHGEPH[j + 1].OPADFCOKLIM, NHFOKHHGEPH[j].OPADFCOKLIM);
			HANAFJDEOAH += GNHKKJFEPOB[j];
		}
		return true;
	}

	private void OnEnable()
	{
		if (NHFOKHHGEPH != null && NHFOKHHGEPH.Length >= 2)
		{
			JKLMLNPNGKI = transform;
			NGICJILIONC = 0f;
			AHPPCKAIMPI(NHFOKHHGEPH[0].OPADFCOKLIM, NHFOKHHGEPH[0].KJHBGFCCFCE);
		}
	}
}
