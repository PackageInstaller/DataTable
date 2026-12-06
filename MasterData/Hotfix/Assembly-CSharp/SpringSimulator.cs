using System.Collections.Generic;
using UnityEngine;

public class SpringSimulator : MonoBehaviour
{
	public Transform rootTrans;

	public bool useXAxis = true;

	public float endPointRestoreForce = 100f;

	public float endPointRemapping = 10f;

	[Range(0f, 1f)]
	public float endPointDecay = 0.98f;

	private float LIFEJANPMJI = 1000f;

	private float KGJEEHGNMFF = 100f;

	private bool JFLJGKHKOAO;

	private Vector3 HOIOOMJHBJL;

	private Vector3 OEDGDEKCJBE;

	private Vector3 BIMLBBMNGDF;

	private Vector3 OMBHGLCCMJH;

	private List<Transform> OPAMKIIHLCD = new List<Transform>();

	private List<float> KNILJKKMAAP = new List<float>();

	private float LLJKAPBLKJJ;

	private Vector3 AJFNHPBIIJL;

	private Vector3 PJHIMAEGCKJ;

	private Vector3 HPEAICGCDCO(float MKEMAJFGGCH)
	{
		if (useXAxis)
		{
			return new Vector3(MKEMAJFGGCH, 0f, 0f);
		}
		return new Vector3(0f, MKEMAJFGGCH, 0f);
	}

	private void FixedUpdate()
	{
		if (JFLJGKHKOAO)
		{
			Vector3 vector = rootTrans.TransformPoint(HPEAICGCDCO(LLJKAPBLKJJ));
			BIMLBBMNGDF = (vector - HOIOOMJHBJL) / Time.fixedDeltaTime;
			if (BIMLBBMNGDF.sqrMagnitude > LIFEJANPMJI * LIFEJANPMJI)
			{
				BIMLBBMNGDF = BIMLBBMNGDF.normalized * LIFEJANPMJI;
			}
			OMBHGLCCMJH = (BIMLBBMNGDF - OEDGDEKCJBE) / Time.fixedDeltaTime;
			OMBHGLCCMJH = rootTrans.TransformDirection(OMBHGLCCMJH);
			if (OMBHGLCCMJH.sqrMagnitude > KGJEEHGNMFF * KGJEEHGNMFF)
			{
				OMBHGLCCMJH = OMBHGLCCMJH.normalized * KGJEEHGNMFF;
			}
			DGEDPNKLAAN(OMBHGLCCMJH);
			NKFOEMLFBJB(PJHIMAEGCKJ);
			HOIOOMJHBJL = vector;
			OEDGDEKCJBE = BIMLBBMNGDF;
		}
	}

	private float IFEBGOHAFGM(Vector3 JIHAKLJLEHM)
	{
		return JIHAKLJLEHM.magnitude * (useXAxis ? Mathf.Sign(JIHAKLJLEHM.x) : Mathf.Sign(JIHAKLJLEHM.y));
	}

	private void NKFOEMLFBJB(Vector3 EGOOMCHELHO)
	{
		EGOOMCHELHO *= endPointRemapping / (float)(OPAMKIIHLCD.Count - 1);
		Quaternion quaternion = ((!useXAxis) ? Quaternion.Euler(0f - EGOOMCHELHO.z, 0f, EGOOMCHELHO.x) : Quaternion.Euler(0f, EGOOMCHELHO.z, EGOOMCHELHO.y));
		for (int i = 1; i < OPAMKIIHLCD.Count; i++)
		{
			Transform transform = OPAMKIIHLCD.get_Item(i);
			float mKEMAJFGGCH = KNILJKKMAAP.get_Item(i);
			Vector3 localPosition = quaternion * HPEAICGCDCO(mKEMAJFGGCH);
			transform.localRotation = quaternion;
			transform.localPosition = localPosition;
		}
	}

	private void DGEDPNKLAAN(Vector3 CJIFIDBKDCI)
	{
		Vector3 vector = CJIFIDBKDCI - PJHIMAEGCKJ * endPointRestoreForce;
		AJFNHPBIIJL += Time.fixedDeltaTime * vector;
		AJFNHPBIIJL *= endPointDecay;
		PJHIMAEGCKJ += Time.fixedDeltaTime * AJFNHPBIIJL;
	}

	private void OnEnable()
	{
		JFLJGKHKOAO = rootTrans != null;
		if (!JFLJGKHKOAO)
		{
			return;
		}
		OPAMKIIHLCD = new List<Transform>();
		Transform child = rootTrans;
		if (child.childCount == 0)
		{
			JFLJGKHKOAO = false;
			return;
		}
		OPAMKIIHLCD.Add(child);
		KNILJKKMAAP.Add(child.localPosition.magnitude);
		while (child.childCount > 0)
		{
			child = child.GetChild(0);
			OPAMKIIHLCD.Add(child);
			float num = IFEBGOHAFGM(child.localPosition);
			KNILJKKMAAP.Add(num);
			LLJKAPBLKJJ += num;
		}
		HOIOOMJHBJL = rootTrans.TransformPoint(HPEAICGCDCO(LLJKAPBLKJJ));
	}
}
