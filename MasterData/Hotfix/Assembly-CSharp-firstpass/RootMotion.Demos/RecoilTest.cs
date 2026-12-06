using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class RecoilTest : MonoBehaviour
{
	public float magnitude = 1f;

	private Recoil GNFJJBNFJOL;

	private void Start()
	{
		GNFJJBNFJOL = GetComponent<Recoil>();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(0))
		{
			GNFJJBNFJOL.MGKGKLHBNBM(magnitude);
		}
	}

	private void OnGUI()
	{
		GUILayout.Label("Press R or LMB for procedural recoil.");
	}
}
