using UnityEngine;
using UnityEngine.UI;

internal sealed class NKOFHMGKCFH
{
	private readonly Transform BDPENFDOCPE;

	private readonly Text AOCIKOFFOAM;

	public NKOFHMGKCFH(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		AOCIKOFFOAM = ((!(IIHMKDNGOAA != null)) ? null : (IIHMKDNGOAA.Find("Text_Des")?.GetComponent<Text>() ?? IIHMKDNGOAA.GetComponentInChildren<Text>(includeInactive: true)));
	}

	public void PKBKGFGNFBL(GHFJBDFJMEM IJGCFGNDKJK)
	{
		AOCIKOFFOAM?.IADCEMBKBHK(IJGCFGNDKJK.CBKAMNBKFLA);
		Transform bDPENFDOCPE = BDPENFDOCPE;
		if ((object)bDPENFDOCPE != null)
		{
			bDPENFDOCPE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
