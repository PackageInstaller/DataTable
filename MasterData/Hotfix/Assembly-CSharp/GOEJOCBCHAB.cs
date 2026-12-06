using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOEJOCBCHAB
{
	private GameObject PMEDKMLLFFL;

	private Text CFBPPNDBJFI;

	private Text ALECGJNLLNK;

	private Image DPNHJLGFNJA;

	private RectTransform ALFLNHEGBMC;

	private Image JACADCHOLAN;

	public GOEJOCBCHAB()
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

	public void GDCNKNLNPAN(GameObject AIENIJMIGFB)
	{
		PMEDKMLLFFL = AIENIJMIGFB;
		LuaBindingNew luaBindingNew = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(AIENIJMIGFB);
		luaBindingNew.DEEGNNPPAOH<Text>("mTex_Name", out CFBPPNDBJFI);
		luaBindingNew.DEEGNNPPAOH<Text>("mText_Num", out ALECGJNLLNK);
		luaBindingNew.DEEGNNPPAOH<Image>("mIma_Icon", out DPNHJLGFNJA);
		luaBindingNew.DEEGNNPPAOH<RectTransform>("mTran_Root", out ALFLNHEGBMC);
		luaBindingNew.DEEGNNPPAOH<Image>("mImg_Rank", out JACADCHOLAN);
		AGAKLCLLJEN.FPNPPHIPMGF(AIENIJMIGFB, ECACABAAFDJ: false);
	}

	public float LMMECNLGAOD()
	{
		return ALFLNHEGBMC.rect.height;
	}

	public void PADJHECFOCO()
	{
		AGAKLCLLJEN.ACKGHGKFJDJ(PMEDKMLLFFL.transform);
		AGAKLCLLJEN.FPNPPHIPMGF(PMEDKMLLFFL, ECACABAAFDJ: true);
		Animation component = PMEDKMLLFFL.GetComponent<Animation>();
		component.Stop();
		component.clip.SampleAnimation(component.gameObject, 0f);
		component.Play();
	}

	public void OFCHJEBIIKP()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(PMEDKMLLFFL, ECACABAAFDJ: false);
	}

	public void PKBKGFGNFBL(GCONGKBEPMD KCCBIOGJIHL)
	{
		AGAKLCLLJEN.MEGBENKDIPG(CFBPPNDBJFI, KCCBIOGJIHL.LOFOELMBDBM);
		string iHIJNGMLPPK = $"×{KCCBIOGJIHL.INBEPFFJIJG.ToString()}";
		AGAKLCLLJEN.MEGBENKDIPG(ALECGJNLLNK, iHIJNGMLPPK);
		AGAKLCLLJEN.JCDBOJLIDBB(DPNHJLGFNJA, KCCBIOGJIHL.PPMJJMOOFKD);
		AGAKLCLLJEN.GPAHFGCPCKK(JACADCHOLAN, KCCBIOGJIHL.NJBCPAGLHGM);
	}
}
