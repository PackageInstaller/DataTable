using UnityEngine;

namespace RootMotion.Demos;

public class AnimatorController3rdPerson : MonoBehaviour
{
	public float rotateSpeed = 7f;

	public float blendSpeed = 10f;

	public float maxAngle = 90f;

	public float moveSpeed = 1.5f;

	public float rootMotionWeight;

	protected Animator JODIKCJCEIP;

	protected Vector3 HMKDJJNEGDB;

	protected Vector3 APOFOJPBCFG;

	protected Vector3 BIMLBBMNGDF;

	public virtual void FEEJPOONKEC(Vector3 APOFOJPBCFG, bool PHMPAFCIINF, Vector3 KNHHLJBPCHB, Vector3 FEAFENPJLNB)
	{
		this.APOFOJPBCFG = APOFOJPBCFG;
		Vector3 vector = transform.InverseTransformDirection(KNHHLJBPCHB);
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float num2 = num * Time.deltaTime * rotateSpeed;
		if (num > maxAngle)
		{
			num2 = Mathf.Clamp(num2, num - maxAngle, num2);
		}
		if (num < 0f - maxAngle)
		{
			num2 = Mathf.Clamp(num2, num2, num + maxAngle);
		}
		transform.Rotate(Vector3.up, num2);
		HMKDJJNEGDB = Vector3.Lerp(HMKDJJNEGDB, APOFOJPBCFG, Time.deltaTime * blendSpeed);
		JODIKCJCEIP.SetFloat("X", HMKDJJNEGDB.x);
		JODIKCJCEIP.SetFloat("Z", HMKDJJNEGDB.z);
		JODIKCJCEIP.SetBool("IsMoving", PHMPAFCIINF);
	}

	protected virtual void Start()
	{
		JODIKCJCEIP = GetComponent<Animator>();
	}

	private void OnAnimatorMove()
	{
		BIMLBBMNGDF = Vector3.Lerp(BIMLBBMNGDF, transform.rotation * Vector3.ClampMagnitude(APOFOJPBCFG, 1f) * moveSpeed, Time.deltaTime * blendSpeed);
		transform.position += Vector3.Lerp(BIMLBBMNGDF * Time.deltaTime, JODIKCJCEIP.deltaPosition, rootMotionWeight);
	}
}
