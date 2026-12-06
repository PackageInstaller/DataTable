using UnityEngine;

public class LoungeCameraFocusObj : MonoBehaviour
{
	private float EAEOCKOMKAO = 0.2f;

	public float OffsetZ = 1f;

	public float CurOffsetZ = 1f;

	public float localPositionZ;

	public bool isUseLastPos;

	public float radiusScale = 0.9f;

	public bool IsRotate;

	[HideInInspector]
	public int cameraHitLayerMask;

	public float IJIIGBMPKKH()
	{
		return Vector3.Distance(LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.position, transform.position);
	}

	public void DMPNAHIDLAB()
	{
		if (IsRotate)
		{
			float distance = LoungeHelper.OKCIGDAPKMO.CameraPreObj.Distance;
			if (OffsetZ - localPositionZ <= distance)
			{
				KONIAPDOCMG();
			}
			else
			{
				localPositionZ = LoungeHelper.OKCIGDAPKMO.CameraObj.transform.localPosition.z;
				PJNCILMIAII();
			}
			IsRotate = false;
		}
	}

	public void FBLHJNPEIPM(float BJDMGNGGJMG)
	{
		LoungeCameraPreObj cameraPreObj = LoungeHelper.OKCIGDAPKMO.CameraPreObj;
		Physics.SphereCast(new Ray(cameraPreObj.transform.position, cameraPreObj.transform.forward), EAEOCKOMKAO * BJDMGNGGJMG, out var _, CurOffsetZ, cameraHitLayerMask);
	}

	public void OFHLJIOCPFB(float KKLLNAOJDIL)
	{
		Collider[] array = Physics.OverlapSphere(LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.position, KKLLNAOJDIL, cameraHitLayerMask);
		if (array.Length != 0)
		{
			Collider[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				_ = array2[i];
			}
		}
	}

	public void JPGCFBKOFCH()
	{
		if (IsRotate)
		{
			return;
		}
		LoungeCameraPreObj cameraPreObj = LoungeHelper.OKCIGDAPKMO.CameraPreObj;
		if (!(null == cameraPreObj))
		{
			Transform transform = cameraPreObj.transform;
			float num = BLFJMMCIPPL();
			Vector3 position = transform.position;
			Vector3 forward = transform.forward;
			Vector3 position2 = position + forward * num;
			base.transform.position = position2;
			if (isUseLastPos)
			{
				Vector3 position3 = position + -forward * localPositionZ;
				transform.position = position3;
				Vector3 localPosition = new Vector3(0f, 0f, localPositionZ);
				LoungeHelper.OKCIGDAPKMO.CameraObj.transform.localPosition = localPosition;
			}
			IsRotate = true;
		}
	}

	public Vector3 HJFMEKNFHOF()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	private float BLFJMMCIPPL()
	{
		LoungeCameraPreObj cameraPreObj = LoungeHelper.OKCIGDAPKMO.CameraPreObj;
		Transform transform = cameraPreObj.transform;
		Vector3 forward = transform.forward;
		Vector3 position = transform.position;
		Ray ray = new Ray(position, forward);
		Debug.DrawRay(ray.origin, ray.direction, Color.blue, 1f);
		PEFPIKNIMCM();
		bool flag = Physics.SphereCast(ray, EAEOCKOMKAO, out var hitInfo, CurOffsetZ, cameraHitLayerMask);
		bool flag2 = Physics.SphereCast(ray, EAEOCKOMKAO * radiusScale, out var hitInfo2, CurOffsetZ, cameraHitLayerMask);
		bool flag3 = cameraPreObj.AFDEHIEKJPA();
		if (!flag && !flag2 && !flag3)
		{
			return CurOffsetZ;
		}
		if (flag)
		{
			if (!flag2)
			{
				return 0f;
			}
			if ((EAEOCKOMKAO - (hitInfo2.distance - hitInfo.distance)) / EAEOCKOMKAO > radiusScale)
			{
				return 0f;
			}
			return hitInfo.distance;
		}
		return 0f;
	}

	private void DENIAKGJBEE()
	{
		LoungeHelper.OKCIGDAPKMO.LAGIDKAGKLF();
	}

	private void Awake()
	{
		cameraHitLayerMask = 1 << KBEBLHEANKM.EPIMNDFOBJG;
	}

	public void KONIAPDOCMG()
	{
		localPositionZ = 0f;
		CurOffsetZ = OffsetZ;
		isUseLastPos = false;
	}

	public void PJNCILMIAII()
	{
		CurOffsetZ = OffsetZ - localPositionZ;
		isUseLastPos = true;
	}

	public void PEFPIKNIMCM()
	{
		EAEOCKOMKAO = LoungeHelper.OKCIGDAPKMO.CameraPreObj.EAEOCKOMKAO;
		radiusScale = LoungeHelper.OKCIGDAPKMO.CameraObj.radiusScale;
	}

	public void OFLKADAAIFJ()
	{
		KONIAPDOCMG();
		LoungeCameraPreObj cameraPreObj = LoungeHelper.OKCIGDAPKMO.CameraPreObj;
		if (!(null == cameraPreObj))
		{
			Transform transform = cameraPreObj.transform;
			float num = BLFJMMCIPPL();
			Vector3 position = transform.position;
			Vector3 forward = transform.forward;
			Vector3 position2 = position + forward * num;
			base.transform.position = position2;
		}
	}
}
