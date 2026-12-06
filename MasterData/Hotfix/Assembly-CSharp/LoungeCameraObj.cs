using DG.Tweening;
using UnityEngine;

public class LoungeCameraObj : MonoBehaviour
{
	public Camera Camera;

	public bool UseDoTween = true;

	public float CameraFixPosDuration = 0.3f;

	public float FadeValue;

	public float FadeDistance;

	public float ditherDistance = 0.3f;

	public float radiusScale = 0.9f;

	public float radiusScale2 = 0.9f;

	[HideInInspector]
	public int transparentLayerMask;

	[HideInInspector]
	public int cameraHitLayerMask;

	[HideInInspector]
	public int friendLayerMask;

	[HideInInspector]
	public int onlyFriendLayerMask;

	public Vector3 TargetPos;

	private LoungeCameraPreObj NOAEPPBECEI;

	private bool LPJCIHHKIEK = true;

	private Collider[] HCMGHLCPPIA = new Collider[2];

	private Vector3 HKOGPHDABAA;

	private Collider[] KEJLHKINICO = new Collider[2];

	public void PLEICODNPJO(LoungeCameraPreObj NGGHFLEJKOM)
	{
		NOAEPPBECEI = NGGHFLEJKOM;
	}

	public void MFOBBBPJCLH()
	{
		if (Camera != null)
		{
			Camera.transform.localPosition = Vector3.zero;
			Camera.transform.localRotation = Quaternion.identity;
		}
		KAEPGHGJLCG();
	}

	public void DHPBBBCEBHJ()
	{
		if (null == NOAEPPBECEI)
		{
			return;
		}
		Vector3 position = NOAEPPBECEI.transform.position;
		float offsetZ = NOAEPPBECEI.CameraFocusObj.OffsetZ;
		float num = NOAEPPBECEI.EAEOCKOMKAO;
		Mathf.Abs(offsetZ);
		if (Physics.OverlapSphereNonAlloc(position, num * radiusScale2, HCMGHLCPPIA, friendLayerMask) > 0)
		{
			float num2 = BLFJMMCIPPL(friendLayerMask);
			if (UseDoTween)
			{
				transform.DOLocalMoveZ(num2, CameraFixPosDuration);
			}
			else
			{
				transform.localPosition = new Vector3(0f, 0f, num2);
			}
			Vector3 position2 = new Vector3(0f, 0f, num2);
			TargetPos = NOAEPPBECEI.transform.TransformPoint(position2);
		}
		else
		{
			float num3 = BLFJMMCIPPL(cameraHitLayerMask);
			if (UseDoTween)
			{
				transform.DOLocalMoveZ(num3, CameraFixPosDuration);
			}
			else
			{
				transform.localPosition = new Vector3(0f, 0f, num3);
			}
			Vector3 position3 = new Vector3(0f, 0f, num3);
			TargetPos = NOAEPPBECEI.transform.TransformPoint(position3);
		}
	}

	public void BKJOMOAMDFM()
	{
		Camera.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	public void ACJOBJIEFBO()
	{
	}

	public void APHKBIDHBGI(bool NMBFAHLNFFF)
	{
		LPJCIHHKIEK = NMBFAHLNFFF;
	}

	public void KAEPGHGJLCG(bool GLBABHCHCPC = false)
	{
		if (!(null == NOAEPPBECEI))
		{
			Transform transform = NOAEPPBECEI.transform;
			if (GLBABHCHCPC)
			{
				base.transform.position = Vector3.SmoothDamp(base.transform.position, transform.position, ref HKOGPHDABAA, 0.1f);
			}
			else
			{
				base.transform.position = transform.position;
			}
			base.transform.rotation = transform.rotation;
		}
	}

	private float BLFJMMCIPPL(int BJEEFAMCJLI)
	{
		Vector3 position = NOAEPPBECEI.CameraFocusObj.transform.position;
		Vector3 position2 = NOAEPPBECEI.transform.position;
		_ = NOAEPPBECEI.CameraFocusObj.OffsetZ;
		float localPositionZ = NOAEPPBECEI.CameraFocusObj.localPositionZ;
		float num = NOAEPPBECEI.CameraFocusObj.IJIIGBMPKKH();
		float num2 = NOAEPPBECEI.EAEOCKOMKAO;
		Vector3 direction = position2 - position;
		Ray ray = new Ray(position, direction);
		bool flag = Physics.SphereCast(ray, num2, out var hitInfo, num, BJEEFAMCJLI);
		bool flag2 = Physics.SphereCast(ray, num2 * radiusScale, out var _, num, BJEEFAMCJLI);
		if (!flag && !flag2)
		{
			NKAIACGGKEN();
			return localPositionZ;
		}
		if (flag)
		{
			NKAIACGGKEN();
			return num - hitInfo.distance;
		}
		return num;
	}

	private void Update()
	{
		if (LPJCIHHKIEK)
		{
			HBJIPEHDFBB();
		}
	}

	public void CHACGDCMCMP(float LNCKHOIOCCK)
	{
		Camera.fieldOfView = LNCKHOIOCCK;
	}

	public void BGDHGLKDDDK()
	{
		FFLJFIFICJN();
	}

	private void Awake()
	{
		Camera = transform.GetChild(0).gameObject.GetComponent<Camera>();
		transparentLayerMask = 1 << KBEBLHEANKM.GDFHLAADJHN;
		cameraHitLayerMask = 1 << KBEBLHEANKM.EPIMNDFOBJG;
		friendLayerMask = (1 << KBEBLHEANKM.HFBHJCMDEBI) | (1 << KBEBLHEANKM.KPDAGMPMJAM);
		onlyFriendLayerMask = 1 << KBEBLHEANKM.HFBHJCMDEBI;
	}

	public void GLLEICKCLEP()
	{
	}

	public bool EKMCMHLKBNK(Vector3 CGHJCBKENCM, float EBINJFLJBJA)
	{
		Ray ray = new Ray(transform.position, CGHJCBKENCM);
		float radius = NOAEPPBECEI.EAEOCKOMKAO;
		if (Physics.SphereCast(ray, radius, out var _, EBINJFLJBJA * Time.fixedDeltaTime, cameraHitLayerMask))
		{
			return true;
		}
		return false;
	}

	private void HBJIPEHDFBB()
	{
		if (LoungeHelper.IMEHFOJFKKB == null)
		{
			return;
		}
		DKNDONLGHBH dKNDONLGHBH = LoungeHelper.JNODPEICECO.JGEMOIFMFNM;
		if (dKNDONLGHBH != null && !(null == dKNDONLGHBH.CLCKNOFMHBK))
		{
			if (Physics.OverlapSphereNonAlloc(transform.position, ditherDistance, KEJLHKINICO, friendLayerMask) > 0)
			{
				dKNDONLGHBH.NHBMKIAAKNA(DOPNDNCHIAB: true);
			}
			else
			{
				dKNDONLGHBH.NHBMKIAAKNA(DOPNDNCHIAB: false);
			}
			bool dOPNDNCHIAB = dKNDONLGHBH.JHIDADOAIIF() > 0.1f;
			dKNDONLGHBH.LFEGFGFACJN(dOPNDNCHIAB);
		}
	}

	public void ELCFALOJNOP()
	{
		Vector3 position = transform.position;
		float num = NOAEPPBECEI.EAEOCKOMKAO;
		float num2 = ((NOAEPPBECEI.CameraFocusObj != null) ? NOAEPPBECEI.CameraFocusObj.OffsetZ : 1f);
		Vector3 direction = transform.forward * (num + num2);
		RaycastHit[] array = Physics.SphereCastAll(position, num, direction, FadeDistance, transparentLayerMask);
		LoungeHelper.IMGMOKJAGLF.FJNNJPKKIOL();
		if (array.Length == 0)
		{
			return;
		}
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			GameObject gameObject = raycastHit.transform.gameObject;
			if (gameObject.layer == KBEBLHEANKM.GDFHLAADJHN)
			{
				LoungeHelper.IMGMOKJAGLF.GPNJPEPCJIE(gameObject, FadeValue);
			}
		}
	}

	public void KOEMFGEAAPA()
	{
		Camera.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	public void NKAIACGGKEN()
	{
		float num = Vector3.Distance(NOAEPPBECEI.transform.position, NOAEPPBECEI.CameraFocusObj.transform.position);
		_ = Vector3.Distance(NOAEPPBECEI.transform.position, transform.position) - num;
		_ = 0.2f;
	}

	private void LateUpdate()
	{
		KAEPGHGJLCG(GLBABHCHCPC: true);
	}

	public void FFLJFIFICJN()
	{
		ELCFALOJNOP();
	}
}
