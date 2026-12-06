using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class AIKLNPLNJJL
{
	private Transform OCJJGAOBAFC;

	private Text AJEALCCKOGH;

	private Transform IEJMHKIGCLA;

	private Text KFOOIKNOGNE;

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		OCJJGAOBAFC.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public AIKLNPLNJJL()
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

	public void LPGHBBNLIFA(Transform IIHMKDNGOAA)
	{
		OCJJGAOBAFC = IIHMKDNGOAA;
		AJEALCCKOGH = IIHMKDNGOAA.Find("Text_Tip").GetComponent<Text>();
		KFOOIKNOGNE = IIHMKDNGOAA.Find("Text_Num").GetComponent<Text>();
		IEJMHKIGCLA = IIHMKDNGOAA.Find("GrpItem");
		KFOOIKNOGNE.KJKHOEOBEPE(JLDANEKNAAH: false);
		IEJMHKIGCLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJEALCCKOGH.text = LanguageDataManager.Instance.GetLanguageStringContent(147L);
		KFOOIKNOGNE.text = LanguageDataManager.Instance.GetLanguageStringContent(148L);
	}
}
