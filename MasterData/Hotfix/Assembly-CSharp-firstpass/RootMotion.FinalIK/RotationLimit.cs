using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public abstract class RotationLimit : MonoBehaviour
{
	public Vector3 axis = Vector3.forward;

	[HideInInspector]
	public Quaternion defaultLocalRotation;

	[CompilerGenerated]
	private bool BADCHMEMOFA__BackingField;

	private bool JOHCLJKEGLP;

	private bool HDIHLEJHMHM;

	private bool AALEPIKELKP;

	public Vector3 MONPOEJPDME => new Vector3(axis.y, axis.z, axis.x);

	public Vector3 CBEDJOKDOFH => Vector3.Cross(axis, MONPOEJPDME);

	public bool KHKBKPFJHFD
	{
		[CompilerGenerated]
		get
		{
			return BADCHMEMOFA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BADCHMEMOFA__BackingField = value;
		}
	}

	protected static Quaternion BDJNGNCGBAF(Quaternion LLKOLAIIBDB, Vector3 AINAKKLMPEA, Vector3 OONKFAOGLIL, float EJNOAJGJEBE)
	{
		EJNOAJGJEBE = Mathf.Clamp(EJNOAJGJEBE, 0f, 180f);
		if (EJNOAJGJEBE >= 180f)
		{
			return LLKOLAIIBDB;
		}
		Vector3 normal = LLKOLAIIBDB * AINAKKLMPEA;
		Vector3 tangent = OONKFAOGLIL;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		Vector3 tangent2 = LLKOLAIIBDB * OONKFAOGLIL;
		Vector3.OrthoNormalize(ref normal, ref tangent2);
		Quaternion quaternion = Quaternion.FromToRotation(tangent2, tangent) * LLKOLAIIBDB;
		if (EJNOAJGJEBE <= 0f)
		{
			return quaternion;
		}
		return Quaternion.RotateTowards(quaternion, LLKOLAIIBDB, EJNOAJGJEBE);
	}

	protected static Quaternion GOIPKOLGAKJ(Quaternion LLKOLAIIBDB, Vector3 AINAKKLMPEA)
	{
		return Quaternion.FromToRotation(LLKOLAIIBDB * AINAKKLMPEA, AINAKKLMPEA) * LLKOLAIIBDB;
	}

	public void ILLIIPANEOH()
	{
		if (JOHCLJKEGLP)
		{
			enabled = false;
			return;
		}
		Awake();
		enabled = false;
	}

	protected abstract Quaternion GBPMELDOJDO(Quaternion LLKOLAIIBDB);

	public void INJJOLFLFLL()
	{
		defaultLocalRotation = transform.localRotation;
		AALEPIKELKP = true;
		KHKBKPFJHFD = false;
	}

	private void LateUpdate()
	{
		KHHAIAPMDAF();
	}

	public void HAJCHPBDPMN(string DKMPBDOFJNA)
	{
		FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, transform);
	}

	protected static float BIJLLOHFEIA(Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP, Vector3 EDMLKCMJGCP)
	{
		Vector3.OrthoNormalize(ref EDMLKCMJGCP, ref GFJLEDIDCNG);
		Vector3.OrthoNormalize(ref EDMLKCMJGCP, ref AOFBMHNMJHP);
		return Vector3.Angle(GFJLEDIDCNG, AOFBMHNMJHP);
	}

	public Quaternion CIMMHIMHKGO(Quaternion GOKLEPHMCJB, out bool HGLHDPELNPL)
	{
		if (!JOHCLJKEGLP)
		{
			Awake();
		}
		Quaternion quaternion = Quaternion.Inverse(defaultLocalRotation) * GOKLEPHMCJB;
		Quaternion q = GBPMELDOJDO(quaternion);
		q = Quaternion.Normalize(q);
		HGLHDPELNPL = q != quaternion;
		if (!HGLHDPELNPL)
		{
			return GOKLEPHMCJB;
		}
		return defaultLocalRotation * q;
	}

	public bool KHHAIAPMDAF()
	{
		bool HGLHDPELNPL = false;
		transform.localRotation = CIMMHIMHKGO(transform.localRotation, out HGLHDPELNPL);
		return HGLHDPELNPL;
	}

	private void Awake()
	{
		if (!AALEPIKELKP)
		{
			INJJOLFLFLL();
		}
		if (axis == Vector3.zero)
		{
			Debug.LogError("Axis is Vector3.zero.");
		}
		JOHCLJKEGLP = true;
	}

	public void INJJOLFLFLL(Quaternion GOKLEPHMCJB)
	{
		defaultLocalRotation = GOKLEPHMCJB;
		AALEPIKELKP = true;
		KHKBKPFJHFD = true;
	}
}
