using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion;

public class CameraController : MonoBehaviour
{
	[Serializable]
	public enum UpdateMode
	{
		Update,
		FixedUpdate,
		LateUpdate,
		FixedLateUpdate
	}

	public Transform target;

	public Transform rotationSpace;

	public UpdateMode updateMode = UpdateMode.LateUpdate;

	public bool lockCursor = true;

	[Header("Position")]
	public bool smoothFollow;

	public Vector3 offset = new Vector3(0f, 1.5f, 0.5f);

	public float followSpeed = 10f;

	[Header("Rotation")]
	public float rotationSensitivity = 3.5f;

	public float yMinLimit = -20f;

	public float yMaxLimit = 80f;

	public bool rotateAlways = true;

	public bool rotateOnLeftButton;

	public bool rotateOnRightButton;

	public bool rotateOnMiddleButton;

	[Header("Distance")]
	public float distance = 10f;

	public float minDistance = 4f;

	public float maxDistance = 10f;

	public float zoomSpeed = 10f;

	public float zoomSensitivity = 1f;

	[Header("Blocking")]
	public LayerMask blockingLayers;

	public float blockingRadius = 1f;

	public float blockingSmoothTime = 0.1f;

	public float blockingOriginOffset;

	[Range(0f, 1f)]
	public float blockedOffset = 0.5f;

	[CompilerGenerated]
	private float LHMMBDOEODO__BackingField;

	[CompilerGenerated]
	private float NCCKADABPCN__BackingField;

	[CompilerGenerated]
	private float CMHPCJOHKLJ__BackingField;

	private Vector3 MGBMEPEDDOB;

	private Vector3 OPADFCOKLIM;

	private Quaternion LLKOLAIIBDB = Quaternion.identity;

	private Vector3 OPGOPFPOOBM;

	private Camera FIDKFDAAMKD;

	private bool NGKOODNEALI;

	private float HFIPKJJMGEG;

	private Quaternion JEOBKKJDPFE = Quaternion.identity;

	private Vector3 EOIBNAHOHAF;

	private float PCDFAANMMPB = 10f;

	private float ALELGGDIINM;

	public float MDLJCPCEJCM
	{
		[CompilerGenerated]
		get
		{
			return LHMMBDOEODO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHMMBDOEODO__BackingField = value;
		}
	}

	public float JNMGEKPDOCF
	{
		[CompilerGenerated]
		get
		{
			return NCCKADABPCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCCKADABPCN__BackingField = value;
		}
	}

	public float FLDIBCMIHMN
	{
		[CompilerGenerated]
		get
		{
			return CMHPCJOHKLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMHPCJOHKLJ__BackingField = value;
		}
	}

	private float DLKAMINKLJN
	{
		get
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (axis > 0f)
			{
				return 0f - zoomSensitivity;
			}
			if (axis < 0f)
			{
				return zoomSensitivity;
			}
			return 0f;
		}
	}

	protected virtual void LateUpdate()
	{
		OCPJLFBLCPN();
		if (updateMode == UpdateMode.LateUpdate)
		{
			BGICJNKDNEK();
		}
		if (updateMode == UpdateMode.FixedLateUpdate && NGKOODNEALI)
		{
			BGICJNKDNEK(HFIPKJJMGEG);
			HFIPKJJMGEG = 0f;
			NGKOODNEALI = false;
		}
	}

	protected virtual void Update()
	{
		if (updateMode == UpdateMode.Update)
		{
			BGICJNKDNEK();
		}
	}

	public void BGIAPJMONKK(float CEHNCBPPFKH, float GHHANENOJKD)
	{
		MDLJCPCEJCM = CEHNCBPPFKH;
		JNMGEKPDOCF = GHHANENOJKD;
	}

	private float GBAEPEIHKLE(float DHGMFPJDFNG, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0016: Stack underflow*/;
			/*Error near IL_0016: Invalid field token*/;
		}
	}

	public void OCPJLFBLCPN()
	{
		if (FIDKFDAAMKD.enabled)
		{
			Cursor.lockState = (lockCursor ? CursorLockMode.Locked : CursorLockMode.None);
			Cursor.visible = !lockCursor;
			if (rotateAlways || (rotateOnLeftButton && Input.GetMouseButton(0)) || (rotateOnRightButton && Input.GetMouseButton(1)) || (rotateOnMiddleButton && Input.GetMouseButton(2)))
			{
				MDLJCPCEJCM += Input.GetAxis("Mouse X") * rotationSensitivity;
				JNMGEKPDOCF = GBAEPEIHKLE(JNMGEKPDOCF - Input.GetAxis("Mouse Y") * rotationSensitivity, yMinLimit, yMaxLimit);
			}
			FLDIBCMIHMN = Mathf.Clamp(FLDIBCMIHMN + DLKAMINKLJN, minDistance, maxDistance);
		}
	}

	protected virtual void Awake()
	{
		Vector3 eulerAngles = transform.eulerAngles;
		MDLJCPCEJCM = eulerAngles.y;
		JNMGEKPDOCF = eulerAngles.x;
		FLDIBCMIHMN = distance;
		OPGOPFPOOBM = transform.position;
		FIDKFDAAMKD = GetComponent<Camera>();
		EOIBNAHOHAF = ((rotationSpace != null) ? rotationSpace.up : Vector3.up);
	}

	public void BGIAPJMONKK(Quaternion LLKOLAIIBDB)
	{
		Vector3 eulerAngles = LLKOLAIIBDB.eulerAngles;
		MDLJCPCEJCM = eulerAngles.y;
		JNMGEKPDOCF = eulerAngles.x;
	}

	protected virtual void FixedUpdate()
	{
		NGKOODNEALI = true;
		HFIPKJJMGEG += Time.deltaTime;
		if (updateMode == UpdateMode.FixedUpdate)
		{
			BGICJNKDNEK();
		}
	}

	public void BGICJNKDNEK(float PHLIBECGKMO)
	{
		if (!FIDKFDAAMKD.enabled)
		{
			return;
		}
		LLKOLAIIBDB = Quaternion.AngleAxis(MDLJCPCEJCM, Vector3.up) * Quaternion.AngleAxis(JNMGEKPDOCF, Vector3.right);
		if (rotationSpace != null)
		{
			JEOBKKJDPFE = Quaternion.FromToRotation(EOIBNAHOHAF, rotationSpace.up) * JEOBKKJDPFE;
			LLKOLAIIBDB = JEOBKKJDPFE * LLKOLAIIBDB;
			EOIBNAHOHAF = rotationSpace.up;
		}
		if (target != null)
		{
			distance += (FLDIBCMIHMN - distance) * zoomSpeed * PHLIBECGKMO;
			if (!smoothFollow)
			{
				OPGOPFPOOBM = target.position;
			}
			else
			{
				OPGOPFPOOBM = Vector3.Lerp(OPGOPFPOOBM, target.position, PHLIBECGKMO * followSpeed);
			}
			Vector3 vector = OPGOPFPOOBM + LLKOLAIIBDB * offset;
			Vector3 vector2 = LLKOLAIIBDB * -Vector3.forward;
			if ((int)blockingLayers != -1)
			{
				if (Physics.SphereCast(vector - vector2 * blockingOriginOffset, blockingRadius, vector2, out var hitInfo, blockingOriginOffset + FLDIBCMIHMN - blockingRadius, blockingLayers))
				{
					PCDFAANMMPB = Mathf.SmoothDamp(PCDFAANMMPB, hitInfo.distance + blockingRadius * (1f - blockedOffset) - blockingOriginOffset, ref ALELGGDIINM, blockingSmoothTime);
				}
				else
				{
					PCDFAANMMPB = FLDIBCMIHMN;
				}
				distance = Mathf.Min(distance, PCDFAANMMPB);
			}
			OPADFCOKLIM = vector + vector2 * distance;
			transform.position = OPADFCOKLIM;
		}
		transform.rotation = LLKOLAIIBDB;
	}

	public void BGICJNKDNEK()
	{
		BGICJNKDNEK(Time.deltaTime);
	}
}
