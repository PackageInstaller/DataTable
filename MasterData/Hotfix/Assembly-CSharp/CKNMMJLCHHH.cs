using UGUIBezierLine;
using UnityEngine;

internal sealed class CKNMMJLCHHH
{
	private RectTransform IDBFGJNODOG;

	private RectTransform OCJKGBLFMGM;

	private BezierLineMesh FFGOONKPOJE;

	private readonly Vector3 DIHAICENJAJ;

	private Vector2 IHIHKFDGNEC;

	private Vector2 AIDJPIKKHDA;

	private bool PNDKEJCPDED;

	public void GCOIBHGFMOC()
	{
		BNMIMODLHDJ();
		if (OCJKGBLFMGM != null)
		{
			OCJKGBLFMGM.localScale = DIHAICENJAJ;
		}
		OCJKGBLFMGM = null;
		FFGOONKPOJE = null;
		IDBFGJNODOG = null;
		PNDKEJCPDED = false;
	}

	public void FJCKNDEFDKB(Vector2 JGLLOGLLMEL, Vector2 CHFLEMEJCPJ)
	{
		if (OCJKGBLFMGM == null || FFGOONKPOJE == null || IDBFGJNODOG == null || OCJKGBLFMGM.parent == null)
		{
			BNMIMODLHDJ();
			return;
		}
		Transform parent = OCJKGBLFMGM.parent;
		Vector2 vector = parent.InverseTransformPoint(IDBFGJNODOG.TransformPoint(JGLLOGLLMEL));
		Vector2 vector2 = parent.InverseTransformPoint(IDBFGJNODOG.TransformPoint(CHFLEMEJCPJ));
		Vector2 vector3 = vector2 - vector;
		if (vector3.magnitude <= Mathf.Epsilon)
		{
			BNMIMODLHDJ();
			return;
		}
		if (!PNDKEJCPDED || !IHIHKFDGNEC.Equals(vector) || !AIDJPIKKHDA.Equals(vector2))
		{
			OCJKGBLFMGM.localPosition = (vector + vector2) * 0.5f;
			OCJKGBLFMGM.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(vector3.y, vector3.x) * 57.29578f);
			Vector2 vector4 = OCJKGBLFMGM.InverseTransformPoint(parent.TransformPoint(vector));
			Vector2 vector5 = OCJKGBLFMGM.InverseTransformPoint(parent.TransformPoint(vector2));
			DKGADDGHEHC(FFGOONKPOJE.CONMKNPOAPA.get_Item(0), vector4);
			DKGADDGHEHC(FFGOONKPOJE.CONMKNPOAPA.get_Item(1), vector5);
			OCJKGBLFMGM.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Vector2.Distance(vector4, vector5));
			FFGOONKPOJE.BHPGFJMGJDI();
			IHIHKFDGNEC = vector;
			AIDJPIKKHDA = vector2;
			PNDKEJCPDED = true;
		}
		OCJKGBLFMGM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	public CKNMMJLCHHH(RectTransform DDCLBGMMECA, RectTransform BDPDNFGINBA)
	{
		OCJKGBLFMGM = DDCLBGMMECA;
		DIHAICENJAJ = ((DDCLBGMMECA != null) ? DDCLBGMMECA.localScale : Vector3.one);
		IDBFGJNODOG = BDPDNFGINBA;
		FFGOONKPOJE = ((DDCLBGMMECA != null) ? DDCLBGMMECA.GetComponent<BezierLineMesh>() : null);
		BNMIMODLHDJ();
		if (!(FFGOONKPOJE == null))
		{
			FFGOONKPOJE.raycastTarget = false;
			if (FFGOONKPOJE.CICLOEKMCDE)
			{
				FFGOONKPOJE.CICLOEKMCDE = false;
			}
			if (FFGOONKPOJE.CONMKNPOAPA.Count != 2)
			{
				FFGOONKPOJE.EKMOFCMGHCD();
				FFGOONKPOJE.NGNHMPOIACE(Vector2.zero);
				FFGOONKPOJE.NGNHMPOIACE(Vector2.zero);
			}
		}
	}

	public void FEENCLBGFPF(float GNMBMKEBIKP)
	{
		if (!(OCJKGBLFMGM == null))
		{
			Vector3 vector = DIHAICENJAJ * GNMBMKEBIKP;
			if (!OCJKGBLFMGM.localScale.Equals(vector))
			{
				OCJKGBLFMGM.localScale = vector;
				PNDKEJCPDED = false;
			}
		}
	}

	private static void DKGADDGHEHC(BezierNode NMHIDLMLBHE, Vector2 OPADFCOKLIM)
	{
		NMHIDLMLBHE.anchor = OPADFCOKLIM;
		NMHIDLMLBHE.inHandle = OPADFCOKLIM;
		NMHIDLMLBHE.outHandle = OPADFCOKLIM;
		NMHIDLMLBHE.mode = BezierNode.GDGEBFFMNGP.None;
	}

	public void BNMIMODLHDJ()
	{
		if (OCJKGBLFMGM != null)
		{
			OCJKGBLFMGM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}
}
