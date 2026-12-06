using CommonFrameWork;
using UnityEngine;

public class MAMJDJIICHA
{
	private GameObject HKHNLOMKDMN;

	public NCNLJOAEJGK LLMDEDJFAED;

	public void Update(NCNLJOAEJGK CBJNHMPKKCN)
	{
		LLMDEDJFAED = CBJNHMPKKCN;
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/SelectGrid");
			if (HKHNLOMKDMN != null)
			{
				HKHNLOMKDMN.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE);
			}
		}
		else
		{
			HKHNLOMKDMN.SetActive(value: true);
		}
		float y = 0.1f;
		HKHNLOMKDMN.transform.position = LLMDEDJFAED.DNDDFBCEICN + new Vector3(0f, y, 0f);
	}

	public void NALMLFBHNBK()
	{
		if (HKHNLOMKDMN != null)
		{
			HKHNLOMKDMN.SetActive(value: false);
		}
		LLMDEDJFAED = null;
	}

	public MAMJDJIICHA()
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

	public void GCOIBHGFMOC()
	{
		if (HKHNLOMKDMN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
			HKHNLOMKDMN = null;
		}
		LLMDEDJFAED = null;
	}
}
