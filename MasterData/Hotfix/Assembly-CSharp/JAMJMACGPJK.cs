using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JAMJMACGPJK
{
	private Image JLAOPHIJGLJ;

	private Image JLJOHOMBBEP;

	private Image GNFGNIFLLDD;

	private Text JDHONFBEKIM;

	private Transform OCJJGAOBAFC;

	private Transform CIFCNDFMJOM;

	public Button BHMBNPHKLKN;

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.FKDGELDHGHP);
		GNFGNIFLLDD.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.IILPPJKCLIO);
	}

	public JAMJMACGPJK(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = component.GMBACJEEACH<Image>("mImg_Avatar");
		JLJOHOMBBEP = component.GMBACJEEACH<Image>("mImg_Duty");
		GNFGNIFLLDD = component.GMBACJEEACH<Image>("mImg_Color");
		JDHONFBEKIM = component.GMBACJEEACH<Text>("mText_Level");
		CIFCNDFMJOM = component.GMBACJEEACH<Transform>("mTrans_LevelRoot");
		BHMBNPHKLKN = IIHMKDNGOAA.GetComponent<GFButton>();
		OCJJGAOBAFC = IIHMKDNGOAA;
		JDHONFBEKIM.gameObject.SetActive(value: false);
		JLJOHOMBBEP.gameObject.SetActive(value: false);
		CIFCNDFMJOM.gameObject.SetActive(value: false);
	}

	public void FPNPPHIPMGF(bool DLKFPHKHGPI)
	{
		OCJJGAOBAFC?.gameObject?.SetActive(DLKFPHKHGPI);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(OCJJGAOBAFC?.gameObject);
	}
}
