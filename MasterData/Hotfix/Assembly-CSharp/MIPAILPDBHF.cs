using CommonFrameWork;
using UnityEngine;

public class MIPAILPDBHF
{
	private GameObject HKHNLOMKDMN;

	public NCNLJOAEJGK LLMDEDJFAED;

	public void Update(NCNLJOAEJGK CBJNHMPKKCN)
	{
		LLMDEDJFAED = CBJNHMPKKCN;
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/FloatGrid");
			HKHNLOMKDMN.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.CBBDCHFDMFO);
		}
		else
		{
			HKHNLOMKDMN.SetActive(value: true);
		}
		float num = 0.1f;
		HKHNLOMKDMN.transform.position = new Vector3(LLMDEDJFAED.DNDDFBCEICN.x, LLMDEDJFAED.DNDDFBCEICN.y + num, LLMDEDJFAED.DNDDFBCEICN.z);
	}

	public MIPAILPDBHF()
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
