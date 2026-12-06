using UnityEngine;

namespace AVG3DSystem;

public class AVG3DCameraRoot : MonoBehaviour
{
	private AVG3DLetterBoxCamera JCAAGLGMEFP;

	private Vector3 KBMIOPOODDH = Vector3.zero;

	private Vector3 BOGBNBGFOMG = Vector3.one;

	private Vector3 KKFOAHOMNPG = Vector3.one;

	public AVG3DLetterBoxCamera MIOEJNNPEFM
	{
		get
		{
			if (JCAAGLGMEFP == null)
			{
				JCAAGLGMEFP = gameObject.GetComponentInChildren<AVG3DLetterBoxCamera>(includeInactive: true);
			}
			return JCAAGLGMEFP;
		}
	}

	internal void BOOANDLFHCI()
	{
		transform.localPosition = KBMIOPOODDH;
		transform.localScale = BOGBNBGFOMG;
		transform.localEulerAngles = KKFOAHOMNPG;
		MIOEJNNPEFM.BOOANDLFHCI();
	}

	private void Awake()
	{
		KBMIOPOODDH = transform.localPosition;
		BOGBNBGFOMG = transform.localScale;
		KKFOAHOMNPG = transform.localEulerAngles;
	}
}
