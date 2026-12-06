using UnityEngine;
using UnityEngine.EventSystems;

public class UIModelViewer : EventTrigger
{
	public float moveSpeed = 0.5f;

	private GameObject KIDOOIDDMDB;

	private const float EMBPEHEFGHG = 10f;

	private float PJOGLMLFKMM;

	private bool BBBHHFHPGEK;

	private HEMOFEBKPBA BAPDPPNNLJG;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (!BBBHHFHPGEK && BAPDPPNNLJG != null)
		{
			BAPDPPNNLJG.NBEIDALGGAH();
		}
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		PJOGLMLFKMM += IKDKPBFGCLO.delta.x;
		if (Mathf.Abs(PJOGLMLFKMM) >= 10f)
		{
			BBBHHFHPGEK = true;
		}
		if (KIDOOIDDMDB != null)
		{
			KIDOOIDDMDB.transform.Rotate(-Vector3.up, IKDKPBFGCLO.delta.x * moveSpeed);
		}
	}

	public void BIAOPJMJOEO(HEMOFEBKPBA JJKNCOLEFOO)
	{
		if (JJKNCOLEFOO != BAPDPPNNLJG)
		{
			BAPDPPNNLJG = JJKNCOLEFOO;
		}
	}

	private void OnDestroy()
	{
		if (BAPDPPNNLJG != null)
		{
			BAPDPPNNLJG.Dispose();
			BAPDPPNNLJG = null;
		}
		KIDOOIDDMDB = null;
	}

	public override void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		PJOGLMLFKMM = 0f;
		BBBHHFHPGEK = false;
	}

	public void DPFICIBAILK(GameObject BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ == null) && !(BPNAMLNEDMJ == KIDOOIDDMDB))
		{
			KIDOOIDDMDB = BPNAMLNEDMJ;
		}
	}

	public static UIModelViewer GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		UIModelViewer uIModelViewer = PJIBLJBPEAO.GetComponent<UIModelViewer>();
		if (uIModelViewer == null)
		{
			uIModelViewer = PJIBLJBPEAO.AddComponent<UIModelViewer>();
		}
		return uIModelViewer;
	}
}
