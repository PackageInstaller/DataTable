using System;
using UnityEngine;

[DefaultExecutionOrder(400)]
public class DZUpdateTipsPos : MonoBehaviour
{
	private BDMBBEEBBJP JENCAPAELCK;

	private RectTransform JPLJOEOEMIP;

	private RectTransform KJCIILCAEHF;

	private Func<Vector2> HJFMEKNFHOF;

	private int PAPJDGEPNMB;

	public Vector3 DAPGPDGCICH()
	{
		switch (PAPJDGEPNMB)
		{
		case 1:
			return DMAIBPDOCDD.CNEGNMJOJDI.NLALKPGGFMI(JENCAPAELCK, JPLJOEOEMIP);
		case 2:
		{
			uint num = JENCAPAELCK.EECLMFDFDOC.NMDDKOLKCLD.IJFIACAFKBC;
			Vector3 vector = new Vector3(0f, (float)num * 0.01f, 0f);
			return DMAIBPDOCDD.CNEGNMJOJDI.NLALKPGGFMI(JENCAPAELCK.COAJIAIFHLN.NNIKPDKALCI + vector, JPLJOEOEMIP);
		}
		default:
			return Vector3.zero;
		}
	}

	private void LateUpdate()
	{
		if (JENCAPAELCK != null)
		{
			bool flag = MMJCJHGDHGJ.EJNPKDAADCL(JENCAPAELCK.COAJIAIFHLN.NNIKPDKALCI);
			MMJCJHGDHGJ.DJFKHFOGNND(transform, flag);
			if (flag)
			{
				KJCIILCAEHF.anchoredPosition = DAPGPDGCICH();
			}
		}
	}

	public void HPDBDPIAAIJ()
	{
		KJCIILCAEHF.anchoredPosition = DAPGPDGCICH();
		GetComponent<CanvasGroup>().alpha = 0f;
	}

	public void PIHKNKOGBBH(BDMBBEEBBJP JENCAPAELCK, int PAPJDGEPNMB = 0)
	{
		this.JENCAPAELCK = JENCAPAELCK;
		KJCIILCAEHF = transform.GetComponent<RectTransform>();
		JPLJOEOEMIP = transform.parent.GetComponent<RectTransform>();
		if (this.PAPJDGEPNMB != PAPJDGEPNMB && PAPJDGEPNMB != 0)
		{
			this.PAPJDGEPNMB = PAPJDGEPNMB;
		}
	}

	public DZUpdateTipsPos()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
