using UnityEngine;
using UnityEngine.EventSystems;

public class GJPMOJCFHNF : LNMHJAHPIAE
{
	public static readonly JJHNMCGOHAJ DLGIBHJGGJA = new JJHNMCGOHAJ();

	private Vector3 NMPGEMLCDGC;

	public GJPMOJCFHNF(GFFCHMAEOHN ACAPFEHHJGN)
		: base(ACAPFEHHJGN)
	{
		NMPGEMLCDGC = Input.mousePosition;
	}

	public override void FMCMKNOCGBK()
	{
		if (JHPBPHNNDNB && !LBKIEKEGODH.KAKGOBDGHCI() && !(null == EventSystem.current) && !EventSystem.current.IsPointerOverGameObject())
		{
			Vector3 mousePosition = Input.mousePosition;
			float sqrMagnitude = (mousePosition - NMPGEMLCDGC).sqrMagnitude;
			NMPGEMLCDGC = mousePosition;
			BFALFNLKLDL.IDMAGCDBKKM(new KFJPCJNMCBK(sqrMagnitude));
			BFALFNLKLDL.IDMAGCDBKKM(new IDJNLLHBIFB(mousePosition));
		}
	}
}
