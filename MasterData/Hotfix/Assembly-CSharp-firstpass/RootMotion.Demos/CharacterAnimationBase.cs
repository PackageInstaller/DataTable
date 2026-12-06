using UnityEngine;

namespace RootMotion.Demos;

public abstract class CharacterAnimationBase : MonoBehaviour
{
	public bool smoothFollow = true;

	public float smoothFollowSpeed = 20f;

	protected bool DEBMMLPHKPF;

	private Vector3 HOIOOMJHBJL;

	private Vector3 ANDDEMIPBPJ;

	private Quaternion GOKLEPHMCJB;

	private Quaternion FIJGKDJFAMF;

	public virtual bool OJOGOFDLFAD => true;

	protected virtual void LateUpdate()
	{
		if (!DEBMMLPHKPF)
		{
			DPALMBFDDAH();
		}
	}

	public virtual Vector3 BKNBAOAFIOH()
	{
		return transform.position;
	}

	protected virtual void FixedUpdate()
	{
		if (DEBMMLPHKPF)
		{
			DPALMBFDDAH();
		}
	}

	private void DPALMBFDDAH()
	{
		if (smoothFollow)
		{
			transform.position = Vector3.Lerp(HOIOOMJHBJL, transform.parent.TransformPoint(ANDDEMIPBPJ), Time.deltaTime * smoothFollowSpeed);
			transform.rotation = Quaternion.Lerp(FIJGKDJFAMF, transform.parent.rotation * GOKLEPHMCJB, Time.deltaTime * smoothFollowSpeed);
		}
		else
		{
			transform.localPosition = ANDDEMIPBPJ;
			transform.localRotation = GOKLEPHMCJB;
		}
		HOIOOMJHBJL = transform.position;
		FIJGKDJFAMF = transform.rotation;
	}

	protected virtual void Start()
	{
		if (transform.parent.GetComponent<CharacterBase>() == null)
		{
			Debug.LogWarning("Animation controllers should be parented to character controllers!", transform);
		}
		HOIOOMJHBJL = transform.position;
		ANDDEMIPBPJ = transform.localPosition;
		FIJGKDJFAMF = transform.rotation;
		GOKLEPHMCJB = transform.localRotation;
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
}
