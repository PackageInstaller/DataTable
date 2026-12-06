using UnityEngine;

public static class BDGOKDFFAAI
{
	public static void LECLFHINCGB(this Transform PPJGFEAOAKE, bool NMBFAHLNFFF, params Transform[] MPCHFDHCAAL)
	{
		if (MPCHFDHCAAL == null)
		{
			return;
		}
		foreach (Transform transform in MPCHFDHCAAL)
		{
			if (transform != null && transform.IsChildOf(PPJGFEAOAKE))
			{
				transform.gameObject.SetActive(NMBFAHLNFFF);
			}
		}
	}

	public static void MDCAEBBOIKK(this Transform PPJGFEAOAKE)
	{
		PPJGFEAOAKE.localPosition = Vector3.zero;
		PPJGFEAOAKE.localScale = Vector3.one;
		PPJGFEAOAKE.localRotation = Quaternion.identity;
	}
}
