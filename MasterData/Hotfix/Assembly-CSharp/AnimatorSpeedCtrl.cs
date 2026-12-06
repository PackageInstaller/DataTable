using UnityEngine;

[ExecuteAlways]
public class AnimatorSpeedCtrl : MonoBehaviour
{
	public float timeScale = 1f;

	private HCMEGELGGDA PJFNKIAKJFB;

	private float GLAGBFPFGPD;

	private void OnDisable()
	{
		if (PJFNKIAKJFB != null)
		{
			PJFNKIAKJFB.JEMOHMDKCNI.PPLFOJFOEFD.JENMMJFKBCO = GLAGBFPFGPD;
		}
	}

	private void Update()
	{
		if (PJFNKIAKJFB != null)
		{
			PJFNKIAKJFB.JEMOHMDKCNI.PPLFOJFOEFD.JENMMJFKBCO = timeScale;
		}
	}

	public void JDILFIPPPDL(HCMEGELGGDA IOJPEFJHEJM)
	{
		PJFNKIAKJFB = IOJPEFJHEJM;
		DFGCIEMFOOG dFGCIEMFOOG = IOJPEFJHEJM.JEMOHMDKCNI.PPLFOJFOEFD;
		GLAGBFPFGPD = dFGCIEMFOOG.JENMMJFKBCO;
		dFGCIEMFOOG.JENMMJFKBCO = timeScale;
	}
}
