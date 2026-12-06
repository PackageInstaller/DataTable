using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHMEOIDPOPN
{
	private Transform HOODHEPCCMM;

	private Text DCLHIBHKHKB;

	private Text HKBFFCPCLEB;

	private Transform ONEFDABAODP;

	private Image GCLAMIDCKEG;

	private Image PMEOOJGIODJ;

	private uint FHHHHHIMABG;

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void HKPPJMNLJPO(uint JDIOPLGDMBD)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD);
		if (dataById != null)
		{
			GCLAMIDCKEG.DMDCAAIMKDO(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			PMEOOJGIODJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(dataById.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH), dataById.JNKJGPLPKNN.EFBNCCHMFCE, null, GKHIJJPDAGD: false, 0u, null, StageSide.Player1, 0u, 0L);
			HKBFFCPCLEB.text = buffDetailInfo.BuffDetailDes;
		}
		ONEFDABAODP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public KHMEOIDPOPN(Transform IIHMKDNGOAA, KOOODOBOGBA.OFPKOLFGBEM OMHGBFJBHAN = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = component.GMBACJEEACH<Text>("mText_Detail");
		GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
		PMEOOJGIODJ = component.GMBACJEEACH<Image>("mImg_Element");
		ONEFDABAODP = component.GMBACJEEACH<Transform>("mImg_Frame");
		UIRichText component2 = HKBFFCPCLEB.GetComponent<UIRichText>();
		if (component2 != null)
		{
			component2.EDGMLECEGOB(null, LMIFAPIKJAL: true, OMHGBFJBHAN);
		}
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(0, 0)));
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			string text = EOICOPLMKAL.JGDNDCLHBNO(IHCHOJFOAAJ, null, new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L));
			HKBFFCPCLEB.text = text;
			int num = FKMFKJHEBJL.LHLJLJLLGLG(IHCHOJFOAAJ);
			PMEOOJGIODJ.gameObject.SetActive(num > 0);
			if (num > 0)
			{
				MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
				PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
			}
		}
		ONEFDABAODP.gameObject.SetActive(value: false);
	}
}
