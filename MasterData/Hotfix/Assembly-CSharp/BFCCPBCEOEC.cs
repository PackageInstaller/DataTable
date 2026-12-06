using UnityEngine;
using UnityEngine.UI;

public class BFCCPBCEOEC
{
	private Text MMDBAKJCKLJ;

	private Text HBCDHIJILEK;

	private Transform JKGCGJEILDL;

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint INBEPFFJIJG)
	{
		DOJMNCEFIOO dataById = LKPKEOCIFAI.GFJAIFMDLKN.GetDataById(IHCHOJFOAAJ);
		MMDBAKJCKLJ.text = dataById.JCKKEMPFJOB.EFBNCCHMFCE;
		if (dataById.NLCEOGLCJCH == 1)
		{
			HBCDHIJILEK.text = INBEPFFJIJG.ToString();
		}
		else
		{
			HBCDHIJILEK.text = (float)INBEPFFJIJG * 0.1f + "%";
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		JKGCGJEILDL.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BFCCPBCEOEC(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		MMDBAKJCKLJ = IIHMKDNGOAA.Find("Text_Attribute").GetComponent<Text>();
		HBCDHIJILEK = IIHMKDNGOAA.Find("Text_Num").GetComponent<Text>();
	}
}
