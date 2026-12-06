using UnityEngine;

public class TestAnimator : MonoBehaviour
{
	private float MDLJCPCEJCM = 0.1f;

	private Animator MAMBHNAGHMB;

	private void Start()
	{
		MAMBHNAGHMB = GetComponent<Animator>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			MDLJCPCEJCM = 1.1f;
		}
		if (Input.GetMouseButtonDown(1))
		{
			MDLJCPCEJCM = 0.65f;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			MAMBHNAGHMB.SetFloat("Run", MDLJCPCEJCM);
		}
		if (Input.GetMouseButtonDown(2))
		{
			MDLJCPCEJCM = 0f;
		}
	}
}
