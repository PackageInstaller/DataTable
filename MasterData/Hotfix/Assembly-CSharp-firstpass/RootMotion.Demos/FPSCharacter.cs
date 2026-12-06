using UnityEngine;

namespace RootMotion.Demos;

public class FPSCharacter : MonoBehaviour
{
	[Range(0f, 1f)]
	public float walkSpeed = 0.5f;

	private float ECKGOOJCPDP;

	private Animator JODIKCJCEIP;

	private FPSAiming CLFNJPCFLKI;

	private void Start()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		CLFNJPCFLKI = GetComponent<FPSAiming>();
	}

	private void Update()
	{
		CLFNJPCFLKI.sightWeight = Mathf.SmoothDamp(CLFNJPCFLKI.sightWeight, Input.GetMouseButton(1) ? 1f : 0f, ref ECKGOOJCPDP, 0.1f);
		if (CLFNJPCFLKI.sightWeight < 0.001f)
		{
			CLFNJPCFLKI.sightWeight = 0f;
		}
		if (CLFNJPCFLKI.sightWeight > 0.999f)
		{
			CLFNJPCFLKI.sightWeight = 1f;
		}
		JODIKCJCEIP.SetFloat("Speed", walkSpeed);
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(Screen.width - 210, 10f, 200f, 25f), "Hold RMB to aim down the sight");
	}
}
