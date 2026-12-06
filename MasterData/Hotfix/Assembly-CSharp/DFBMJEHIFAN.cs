using UnityEngine;

public class DFBMJEHIFAN : TweenAction.IJMLEGOPJOH
{
	private Vector2 PAEKIIOAMHO;

	private Vector2 DBKKOHPFFGI;

	private readonly RectTransform ECKKFNNPDFE;

	public DFBMJEHIFAN(RectTransform PPJGFEAOAKE)
	{
		ECKKFNNPDFE = PPJGFEAOAKE;
	}

	public static void PADJHECFOCO(RectTransform IEELGIJIDAL, Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE, float LMPKNNDBFFF)
	{
		DFBMJEHIFAN dFBMJEHIFAN = new DFBMJEHIFAN(IEELGIJIDAL);
		dFBMJEHIFAN.PAEKIIOAMHO = FEJNILNCPEL;
		dFBMJEHIFAN.DBKKOHPFFGI = BHPNAHLMIHE;
		TweenAction tweenAction = TweenAction.GMBACJEEACH(IEELGIJIDAL.gameObject);
		tweenAction.time = LMPKNNDBFFF;
		tweenAction.ICHJCPODGEA(dFBMJEHIFAN);
		tweenAction.PADJHECFOCO();
	}

	public void FEFCMDCNIAL(float CJKIMHCCNEJ)
	{
		float size = Mathf.Lerp(PAEKIIOAMHO.x, DBKKOHPFFGI.x, CJKIMHCCNEJ);
		float size2 = Mathf.Lerp(PAEKIIOAMHO.y, DBKKOHPFFGI.y, CJKIMHCCNEJ);
		ECKKFNNPDFE.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		ECKKFNNPDFE.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
	}
}
