using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKOIOCCLJFK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OMPOAAHMJBH;

	private RectTransform KDPGPBGLKDH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GKOIOCCLJFK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OMPOAAHMJBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHexagon");
		KDPGPBGLKDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttribute");
	}

	public void PKBKGFGNFBL(ALFOOBAFOFO FCGMIKMDMCE)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		uint num = LKPKEOCIFAI.DCFFKEDABGN.KKMGLDEPLLK;
		uint num2 = LKPKEOCIFAI.DCFFKEDABGN.AOKCNCEMFNL;
		List<uint> list3 = CHBCOICEBKF.JOHNBBIBBNC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		for (uint num3 = 1u; num3 <= 6; num3++)
		{
			uint num4 = FCGMIKMDMCE.JMJGDAGECHD(num3);
			list2.Add(num4);
			list.Add(list3.get_Item((int)(num3 - 1)));
			if (num4 >= num)
			{
				num += ((num4 - num) / num2 + 1) * num;
			}
		}
		for (int i = 0; i < 6; i++)
		{
			list.get_Item(i) /= num;
			list2.get_Item(i) /= num;
		}
		for (int j = 1; j <= 6; j++)
		{
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(j);
			Transform transform = KDPGPBGLKDH.Find($"GrpAttribute{j}/FormationSupportAdjustAttributeItem");
			Text component = transform.Find("GrpName/Text_Name").GetComponent<Text>();
			component.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			component.transform.Find("Img_Icon").GetComponent<Image>().sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN);
			transform.Find("Text_Num").GetComponent<Text>().text = FCGMIKMDMCE.JMJGDAGECHD((uint)j).ToString();
			Animator component2 = OMPOAAHMJBH.Find($"GrpHexagon{j}").GetComponent<Animator>();
			component2.SetFloat("Blend_02", list.get_Item(j - 1));
			component2.SetFloat("Blend_01", list2.get_Item(j - 1));
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
