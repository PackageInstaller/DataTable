using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOIJENFNFIE
{
	private Text CCLNEGHMPOF;

	private Text MIMGHGNCBCP;

	private Image OKIBCJPDNPI;

	private Image FFLNPCIAPAB;

	private Image ENLDOKFGECE;

	private Transform FEGONODNNFJ;

	private GameObject FGIAILLPFEB;

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FGIAILLPFEB);
	}

	public DOIJENFNFIE(Transform IIHMKDNGOAA, uint CMIJCFHPPEM, string CEKBJKFLAPP, uint GLMHFKJLMDP)
	{
		FGIAILLPFEB = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/NewChrTryInfoItem.prefab");
		FGIAILLPFEB.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		LuaBindingNew component = FGIAILLPFEB.GetComponent<LuaBindingNew>();
		CCLNEGHMPOF = component.GMBACJEEACH<Text>("mText_Name");
		MIMGHGNCBCP = component.GMBACJEEACH<Text>("mText_Detail");
		OKIBCJPDNPI = component.GMBACJEEACH<Image>("mImg_Icon");
		FFLNPCIAPAB = component.GMBACJEEACH<Image>("mImg_Element");
		FEGONODNNFJ = component.GMBACJEEACH<Transform>("mImg_Frame");
		ENLDOKFGECE = component.GMBACJEEACH<Image>("mImg_WeaponElement");
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		int num = dataById.FHIAKEBHKHK;
		if (num == 0)
		{
			FFLNPCIAPAB.gameObject.SetActive(value: false);
		}
		else
		{
			FFLNPCIAPAB.gameObject.SetActive(value: true);
			MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			if (dataById2 != null)
			{
				FFLNPCIAPAB.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.GPCAEFFCAME + "_Weakpoint");
			}
		}
		GEDOJPFMCMG iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GLFBKBMLNJM(GLMHFKJLMDP);
		int num2 = FKMFKJHEBJL.CBKEMCLAKBG(CMIJCFHPPEM, iOJPEFJHEJM);
		if (num2 == 0)
		{
			ENLDOKFGECE.gameObject.SetActive(value: false);
		}
		else
		{
			ENLDOKFGECE.gameObject.SetActive(value: true);
			GCHJFNAHLGD dataById3 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(num2);
			if (dataById3 != null)
			{
				ENLDOKFGECE.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById3.GPCAEFFCAME + "_Weakpoint");
			}
		}
		CCLNEGHMPOF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		FEGONODNNFJ.gameObject.SetActive(!dataById.MIPELPHMBBM);
		OKIBCJPDNPI.sprite = APCFNMEIDEM.CJBCCEIKJMB(dataById.HJANMMINPGN, 0u);
		MIMGHGNCBCP.text = CEKBJKFLAPP;
	}
}
