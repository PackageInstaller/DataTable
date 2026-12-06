using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerControllerTest : MonoBehaviour
{
	private CharacterController GNMGPDNMHGN;

	public float moveSpeed = 6f;

	private Animator JODIKCJCEIP;

	private Transform OJANGHFCIIC;

	private void Update()
	{
		JODIKCJCEIP.SetFloat("MoveSpeed", moveSpeed);
	}

	public void NLKENMHHMMI(PointerEventData IKDKPBFGCLO)
	{
	}

	private void Start()
	{
		GNMGPDNMHGN = GetComponent<CharacterController>();
		if (Camera.main != null)
		{
			Camera.main.transform.PLEEIGGKEIJ<CinemachineBrain>();
		}
		JODIKCJCEIP = GetComponentInChildren<Animator>();
		JODIKCJCEIP.ApplyBuiltinRootMotion();
		OJANGHFCIIC = JODIKCJCEIP.transform.Find("root/Root_M");
	}
}
