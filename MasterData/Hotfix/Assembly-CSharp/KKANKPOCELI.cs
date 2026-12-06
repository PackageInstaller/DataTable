using UnityEngine;
using UnityEngine.UI;

public class KKANKPOCELI : TweenAction.IJMLEGOPJOH
{
	private RectTransform.Axis HHHEBPAMKCA;

	private float PAEKIIOAMHO;

	private float DBKKOHPFFGI;

	private bool BNCPKPHEENO;

	private readonly ScrollRect PCHIJDPGCKE;

	private float JFIIKAHCGOK;

	public KKANKPOCELI(ScrollRect DGDEAALIDFK)
	{
		PCHIJDPGCKE = DGDEAALIDFK;
	}

	public static void PADJHECFOCO(ScrollRect IEELGIJIDAL, RectTransform.Axis AINAKKLMPEA, float BHPNAHLMIHE, float LMPKNNDBFFF, bool EPHDGMPGDKG)
	{
		KKANKPOCELI kKANKPOCELI = new KKANKPOCELI(IEELGIJIDAL);
		kKANKPOCELI.HHHEBPAMKCA = AINAKKLMPEA;
		if (AINAKKLMPEA == RectTransform.Axis.Horizontal)
		{
			kKANKPOCELI.JFIIKAHCGOK = IEELGIJIDAL.horizontalNormalizedPosition;
			kKANKPOCELI.PAEKIIOAMHO = IEELGIJIDAL.content.sizeDelta.x;
		}
		else
		{
			kKANKPOCELI.JFIIKAHCGOK = IEELGIJIDAL.verticalNormalizedPosition;
			kKANKPOCELI.PAEKIIOAMHO = IEELGIJIDAL.content.sizeDelta.y;
		}
		kKANKPOCELI.DBKKOHPFFGI = BHPNAHLMIHE;
		kKANKPOCELI.BNCPKPHEENO = EPHDGMPGDKG;
		TweenAction tweenAction = TweenAction.GMBACJEEACH(IEELGIJIDAL.gameObject);
		tweenAction.time = LMPKNNDBFFF;
		tweenAction.ICHJCPODGEA(kKANKPOCELI);
		tweenAction.PADJHECFOCO();
	}

	public void FEFCMDCNIAL(float CJKIMHCCNEJ)
	{
		float size = Mathf.Lerp(PAEKIIOAMHO, DBKKOHPFFGI, CJKIMHCCNEJ);
		PCHIJDPGCKE.content.SetSizeWithCurrentAnchors(HHHEBPAMKCA, size);
		if (BNCPKPHEENO)
		{
			PCHIJDPGCKE.Rebuild(CanvasUpdate.PostLayout);
			if (HHHEBPAMKCA == RectTransform.Axis.Horizontal)
			{
				PCHIJDPGCKE.horizontalNormalizedPosition = JFIIKAHCGOK;
			}
			else
			{
				PCHIJDPGCKE.verticalNormalizedPosition = JFIIKAHCGOK;
			}
		}
	}

	public static void PADJHECFOCO(ScrollRect IEELGIJIDAL, RectTransform.Axis AINAKKLMPEA, float FEJNILNCPEL, float BHPNAHLMIHE, float LMPKNNDBFFF)
	{
		KKANKPOCELI kKANKPOCELI = new KKANKPOCELI(IEELGIJIDAL);
		kKANKPOCELI.HHHEBPAMKCA = AINAKKLMPEA;
		kKANKPOCELI.PAEKIIOAMHO = FEJNILNCPEL;
		kKANKPOCELI.DBKKOHPFFGI = BHPNAHLMIHE;
		TweenAction tweenAction = TweenAction.GMBACJEEACH(IEELGIJIDAL.gameObject);
		tweenAction.time = LMPKNNDBFFF;
		tweenAction.ICHJCPODGEA(kKANKPOCELI);
		tweenAction.PADJHECFOCO();
	}
}
