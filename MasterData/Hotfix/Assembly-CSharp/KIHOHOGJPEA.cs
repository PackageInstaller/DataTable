using UnityEngine;
using UnityEngine.UI;

public class KIHOHOGJPEA : EAPMCHGOPJO
{
	private Text HKALECDKCIC;

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		if (!HKALECDKCIC)
		{
			HKALECDKCIC = JKGCGJEILDL.Find("GrpText/Text_Influence").GetComponent<Text>();
		}
		HKALECDKCIC.text = EFAOABPGIJN;
	}

	public KIHOHOGJPEA(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}
}
