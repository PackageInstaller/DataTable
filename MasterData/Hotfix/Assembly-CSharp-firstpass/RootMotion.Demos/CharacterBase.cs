using UnityEngine;

namespace RootMotion.Demos;

public abstract class CharacterBase : MonoBehaviour
{
	[Header("Base Parameters")]
	[Tooltip("If specified, will use the direction from the character to this Transform as the gravity vector instead of Physics.gravity. Physics.gravity.magnitude will be used as the magnitude of the gravity vector.")]
	public Transform gravityTarget;

	[Tooltip("Multiplies gravity applied to the character even if 'Individual Gravity' is unchecked.")]
	public float gravityMultiplier = 2f;

	public float airborneThreshold = 0.6f;

	public float slopeStartAngle = 50f;

	public float slopeEndAngle = 85f;

	public float spherecastRadius = 0.1f;

	public LayerMask groundLayers;

	private PhysicMaterial AIFIMHIPCGB;

	private PhysicMaterial LCGOBIIKBJD;

	protected Rigidbody JEOBKKJDPFE;

	protected const float GFJLMPOGPAJ = 0.5f;

	protected float MKMHFOCPBCD;

	protected Vector3 LEKHDJNKDLH;

	protected CapsuleCollider FGHGAABMICG;

	protected void EGDFCMODJED(Vector3 PLBJLNMMDCI, Vector3 AINAKKLMPEA, float DHGMFPJDFNG)
	{
		Quaternion quaternion = Quaternion.AngleAxis(DHGMFPJDFNG, AINAKKLMPEA);
		Vector3 vector = transform.position - PLBJLNMMDCI;
		JEOBKKJDPFE.MovePosition(PLBJLNMMDCI + quaternion * vector);
		JEOBKKJDPFE.MoveRotation(quaternion * transform.rotation);
	}

	protected virtual RaycastHit NOMDFMKEOCG()
	{
		Vector3 up = transform.up;
		Ray ray = new Ray(JEOBKKJDPFE.position + up * airborneThreshold, -up);
		RaycastHit hitInfo = new RaycastHit
		{
			point = transform.position - transform.transform.up * airborneThreshold,
			normal = transform.up
		};
		Physics.SphereCast(ray, spherecastRadius, out hitInfo, airborneThreshold * 2f, groundLayers);
		return hitInfo;
	}

	public float KJPLDFOPIAE(Vector3 KJLICEFDMHM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = 6;
			/*Error near IL_0003: Invalid branch target*/;
		}
		/*Error near IL_001b: Invalid branch target*/;
	}

	protected void KGPABNNFPPF()
	{
		FGHGAABMICG.material = AIFIMHIPCGB;
	}

	protected float ODNNJNOGCLN(Vector3 BIMLBBMNGDF, Vector3 PCBCONKAAEM)
	{
		float num = 90f - Vector3.Angle(BIMLBBMNGDF, PCBCONKAAEM);
		num -= slopeStartAngle;
		float num2 = slopeEndAngle - slopeStartAngle;
		return 1f - Mathf.Clamp(num / num2, 0f, 1f);
	}

	public abstract void FEEJPOONKEC(Vector3 APFNHKFLFMG, Quaternion KNAPLIAGEJJ);

	protected virtual void Start()
	{
		FGHGAABMICG = GetComponent<Collider>() as CapsuleCollider;
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		MKMHFOCPBCD = FGHGAABMICG.height;
		LEKHDJNKDLH = FGHGAABMICG.center;
		AIFIMHIPCGB = new PhysicMaterial();
		AIFIMHIPCGB.dynamicFriction = 0f;
		AIFIMHIPCGB.staticFriction = 0f;
		AIFIMHIPCGB.frictionCombine = PhysicMaterialCombine.Minimum;
		AIFIMHIPCGB.bounciness = 0f;
		AIFIMHIPCGB.bounceCombine = PhysicMaterialCombine.Minimum;
		LCGOBIIKBJD = new PhysicMaterial();
		JEOBKKJDPFE.constraints = RigidbodyConstraints.FreezeRotation;
	}

	protected void OKLJIJMPDBP()
	{
		FGHGAABMICG.material = LCGOBIIKBJD;
	}

	protected void AHINLOOMFBK(float PPNMKJMCFHC)
	{
		if (FGHGAABMICG.height != MKMHFOCPBCD * PPNMKJMCFHC)
		{
			FGHGAABMICG.height = Mathf.MoveTowards(FGHGAABMICG.height, MKMHFOCPBCD * PPNMKJMCFHC, Time.deltaTime * 4f);
			FGHGAABMICG.center = Vector3.MoveTowards(FGHGAABMICG.center, LEKHDJNKDLH * PPNMKJMCFHC, Time.deltaTime * 2f);
		}
	}

	protected Vector3 CBNHKGDPKCL()
	{
		if (gravityTarget != null)
		{
			return (gravityTarget.position - transform.position).normalized * Physics.gravity.magnitude;
		}
		return Physics.gravity;
	}
}
