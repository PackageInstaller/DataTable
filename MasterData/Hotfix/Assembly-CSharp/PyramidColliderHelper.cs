using System;
using UnityEngine;

public class PyramidColliderHelper : MonoBehaviour
{
	private ALACEGCHEJA GIJIGBHBKGO = new ALACEGCHEJA();

	public void LPGHBBNLIFA(LayerMask BCDLGENOHEG, JDHIIIPEEPG JAJLPLAJDGB, JDHIIIPEEPG GADPKDHJAGC)
	{
		GIJIGBHBKGO.LPGHBBNLIFA(transform, BCDLGENOHEG, JAJLPLAJDGB, GADPKDHJAGC);
	}

	private void LateUpdate()
	{
		GIJIGBHBKGO.Update();
	}

	public void GCOIBHGFMOC()
	{
		GIJIGBHBKGO.GCOIBHGFMOC();
	}

	public void FDCHEKJPFDJ(Camera NBKOHMKKJII, float PKAMINEBJOJ)
	{
		if (NBKOHMKKJII.transform.forward.y < -0.01f)
		{
			float eBOIDJCFPPC = 0.5f * (float)Screen.width;
			float pGMNEDAHJNO = 0.5f * (float)Screen.height;
			Vector3 b = AJOOKCLJMAP.GHPGJAFGAKD(NBKOHMKKJII, eBOIDJCFPPC, pGMNEDAHJNO, 0f);
			float num = Vector3.Distance(NBKOHMKKJII.transform.position, b);
			float num2 = ((!NBKOHMKKJII.orthographic) ? (num * Mathf.Tan(NBKOHMKKJII.fieldOfView * ((float)Math.PI / 180f) * 0.5f)) : (NBKOHMKKJII.orthographicSize * 0.5f));
			GIJIGBHBKGO.GNGBDDHDBMH = new Vector3(PKAMINEBJOJ, num2 * 0.5f, num * 0.5f);
		}
	}

	private void OnDrawGizmos()
	{
		GIJIGBHBKGO.NNDKGGNAOCK();
	}

	public static PyramidColliderHelper GMBACJEEACH(GameObject BPNAMLNEDMJ)
	{
		PyramidColliderHelper pyramidColliderHelper = BPNAMLNEDMJ.GetComponent<PyramidColliderHelper>();
		if (pyramidColliderHelper == null)
		{
			pyramidColliderHelper = BPNAMLNEDMJ.AddComponent<PyramidColliderHelper>();
		}
		return pyramidColliderHelper;
	}
}
