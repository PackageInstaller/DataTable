using UnityEngine;

public class SphereColliderHelper : MonoBehaviour
{
	private AGDLLBBHCDH PAIFNLMMDAC = new AGDLLBBHCDH();

	public float EAEOCKOMKAO
	{
		get
		{
			return PAIFNLMMDAC.EAEOCKOMKAO;
		}
		set
		{
			PAIFNLMMDAC.EAEOCKOMKAO = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		PAIFNLMMDAC.GCOIBHGFMOC();
	}

	public static SphereColliderHelper GMBACJEEACH(GameObject BPNAMLNEDMJ)
	{
		SphereColliderHelper sphereColliderHelper = BPNAMLNEDMJ.GetComponent<SphereColliderHelper>();
		if (sphereColliderHelper == null)
		{
			sphereColliderHelper = BPNAMLNEDMJ.AddComponent<SphereColliderHelper>();
		}
		return sphereColliderHelper;
	}

	private void LateUpdate()
	{
		PAIFNLMMDAC.Update();
	}

	public void LPGHBBNLIFA(LayerMask BCDLGENOHEG, float KKLLNAOJDIL, JDHIIIPEEPG JAJLPLAJDGB, JDHIIIPEEPG GADPKDHJAGC)
	{
		PAIFNLMMDAC.LPGHBBNLIFA(transform, BCDLGENOHEG, KKLLNAOJDIL, JAJLPLAJDGB, GADPKDHJAGC);
	}
}
