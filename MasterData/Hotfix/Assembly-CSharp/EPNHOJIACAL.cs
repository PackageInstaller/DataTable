using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPNHOJIACAL
{
	private GameObject IIHMKDNGOAA;

	private GFButton FFMKONOGMHJ;

	private Image JLAOPHIJGLJ;

	private BDMBBEEBBJP BCBIJNALKLM;

	public void ENGADFKMDHK()
	{
		AGAKLCLLJEN.GHFBIPNAGJM(FFMKONOGMHJ, IMBDBDFDNLH: false);
		AGAKLCLLJEN.FPNPPHIPMGF(IIHMKDNGOAA, ECACABAAFDJ: false);
	}

	private void DKEJNEDNFOC()
	{
		BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.GLCOGPBHEJL(BCBIJNALKLM);
	}

	public void GDCNKNLNPAN(LuaBindingNew PEGKPGKABMP)
	{
		IIHMKDNGOAA = PEGKPGKABMP.gameObject;
		PEGKPGKABMP.DEEGNNPPAOH<GFButton>("mBtn_Root", out FFMKONOGMHJ);
		PEGKPGKABMP.DEEGNNPPAOH<Image>("mImg_Avatar", out JLAOPHIJGLJ);
		AGAKLCLLJEN.FPNPPHIPMGF(IIHMKDNGOAA, ECACABAAFDJ: false);
	}

	public bool ABONIMNJJPM(BDMBBEEBBJP IEELGIJIDAL)
	{
		return IEELGIJIDAL == BCBIJNALKLM;
	}

	public void MLCBIPNBJLE(bool PBKIFHNHAEO)
	{
		AGAKLCLLJEN.GHFBIPNAGJM(FFMKONOGMHJ, !PBKIFHNHAEO);
	}

	public EPNHOJIACAL()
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

	internal void PKBKGFGNFBL(BDMBBEEBBJP JENCAPAELCK, bool PBKIFHNHAEO)
	{
		BCBIJNALKLM = JENCAPAELCK;
		AGAKLCLLJEN.FPNPPHIPMGF(IIHMKDNGOAA, ECACABAAFDJ: true);
		Sprite iFECOKPIPNB = JNOIJGJBJJA.HACOMOFDDMB(JENCAPAELCK);
		AGAKLCLLJEN.JCDBOJLIDBB(JLAOPHIJGLJ, iFECOKPIPNB);
		MLCBIPNBJLE(PBKIFHNHAEO);
		if (JENCAPAELCK != null)
		{
			AGAKLCLLJEN.IBMAIAPBOFM(FFMKONOGMHJ, DKEJNEDNFOC);
		}
		else
		{
			AGAKLCLLJEN.IHDPIKDLLLP(FFMKONOGMHJ, DKEJNEDNFOC);
		}
	}
}
