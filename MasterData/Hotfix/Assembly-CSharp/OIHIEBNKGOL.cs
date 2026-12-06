using System.Collections.Generic;
using UGUIBezierLine;
using UnityEngine;

public class OIHIEBNKGOL
{
	public JLHAODNNICJ GGADMAHAOFC;

	private BezierLineMesh CADALHHNAGE;

	private UIGuildWarLineConfig BNDBHBJPCPL;

	public void PKBKGFGNFBL(LLLAEFENGBB DOOKDDOEPED, uint JEAHNONCEFN, uint CLONPABBCCG, bool EOLEMADNBFN)
	{
		CADALHHNAGE.gameObject.name = $"Line_{JEAHNONCEFN}_{CLONPABBCCG}";
		KANCDGPDJMG kANCDGPDJMG = DOOKDDOEPED.IBHEAHNHIII(JEAHNONCEFN);
		KANCDGPDJMG kANCDGPDJMG2 = DOOKDDOEPED.IBHEAHNHIII(CLONPABBCCG);
		if (kANCDGPDJMG == null || kANCDGPDJMG2 == null)
		{
			return;
		}
		Vector3 vector = CADALHHNAGE.transform.InverseTransformPoint(kANCDGPDJMG.IGPGPFPFPKL().transform.position);
		Vector3 vector2 = CADALHHNAGE.transform.InverseTransformPoint(kANCDGPDJMG2.IGPGPFPFPKL().transform.position);
		Vector3 vector3 = (vector + vector2) / 2f;
		if (EOLEMADNBFN)
		{
			Vector3 vector4 = new Vector3(vector2.x - vector.x, vector2.y - vector.y, 0f);
			Vector3 vector5 = new Vector3(0f - vector4.y, vector4.x, 0f);
			if (vector5.sqrMagnitude > 0.0001f)
			{
				vector5.Normalize();
			}
			if (vector5.y < 0f)
			{
				vector5 = -vector5;
			}
			float num = BNDBHBJPCPL.linePointHeight + vector4.magnitude * BNDBHBJPCPL.linePointHeightRatio;
			vector3 += vector5 * num;
		}
		CADALHHNAGE.JOGLPDEFPEG(vector, vector3, vector2);
	}

	public void KMJHNLJJNCI(JLHAODNNICJ GGADMAHAOFC, GameObject PJIBLJBPEAO)
	{
		this.GGADMAHAOFC = GGADMAHAOFC;
		CADALHHNAGE = PJIBLJBPEAO.GetComponent<BezierLineMesh>();
	}

	public void KCKMOHCANIL(Vector3 GBGJHPBNPBI, Vector3 DKCMMHJENJJ)
	{
		List<Vector3> oBJHPBPDPCP = new List<Vector3> { GBGJHPBNPBI, DKCMMHJENJJ };
		CADALHHNAGE.AADKGALIGEP(oBJHPBPDPCP);
	}

	public void CDGBJPIFIIN(RectTransform NMMILDIJDLE)
	{
		CADALHHNAGE.transform.SetParent(NMMILDIJDLE);
	}

	public OIHIEBNKGOL()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		CADALHHNAGE.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void EFNODPDPDBH(float DEFOAMHMDLH)
	{
		CADALHHNAGE.JBJEMGANCCO(DEFOAMHMDLH);
	}

	public void LEFEMHFPPKA(UIGuildWarLineConfig OHOBGIGFMNL)
	{
		BNDBHBJPCPL = OHOBGIGFMNL;
	}
}
