using CommonFrameWork;
using UnityEngine;

public class JIGIPFKDJCE
{
	public GameObject HKHNLOMKDMN;

	public NCNLJOAEJGK LLMDEDJFAED;

	public void GCOIBHGFMOC()
	{
		if (HKHNLOMKDMN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
			HKHNLOMKDMN = null;
		}
		LLMDEDJFAED = null;
	}

	public void LPGHBBNLIFA(NCNLJOAEJGK CBJNHMPKKCN)
	{
		LLMDEDJFAED = CBJNHMPKKCN;
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/DeathZoneRange");
		}
		else
		{
			HKHNLOMKDMN.SetActive(value: true);
		}
		HKHNLOMKDMN.transform.position = LLMDEDJFAED.DNDDFBCEICN + new Vector3(0f, 0.1f, 0f);
	}

	public JIGIPFKDJCE()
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

	public void NALMLFBHNBK()
	{
		if (HKHNLOMKDMN != null)
		{
			HKHNLOMKDMN.SetActive(value: false);
		}
		LLMDEDJFAED = null;
	}
}
