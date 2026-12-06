using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class LoungeCameraCollideTrigger : MonoBehaviour
{
	public Transform focus;

	private Rigidbody BJGFAKLLEGD;

	private Vector3 PHOPFACKPOG = Vector3.zero;

	private ContactPoint IFBPCIEFAOM;

	private void Start()
	{
		focus = transform.parent;
		BJGFAKLLEGD = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		BJGFAKLLEGD.velocity = Vector3.zero;
	}

	private void OnCollisionEnter(Collision BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.CollideEnter, this, BMALJDGNHOM.contacts);
		}
	}

	private void OnCollisionStay(Collision BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.CollideStay, this, BMALJDGNHOM.contacts);
		}
	}

	private void OnCollisionExit(Collision BMALJDGNHOM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.CollideExit, this, null);
	}
}
