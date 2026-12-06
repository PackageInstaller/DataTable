using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KABOJDHLFCJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text DDIJEDOJOMC;

	private Text AEAEMNGPIFA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DDIJEDOJOMC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reward");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
	}

	public void PKBKGFGNFBL(NAOONIFAMML DMLAAAJAFLL)
	{
		DOLCKPBHMGD dataById = LKPKEOCIFAI.BHHNLGACIMG.GetDataById(DMLAAAJAFLL.BJHIGAPDGBP);
		if (dataById == null)
		{
			return;
		}
		GCLAMIDCKEG.sprite = APCFNMEIDEM.JJGIPFFFDLA(dataById.HJANMMINPGN);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		List<string> list = new List<string>();
		if (dataById.KOBOAGOEIPP != null)
		{
			foreach (KeyValuePair<uint, uint> item in dataById.KOBOAGOEIPP)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
				list.Add($"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}×{item.Value}");
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in dataById.FJOHFBDLKDH)
		{
			if (item2.Key == DMLAAAJAFLL.HFECNFHCGGM)
			{
				OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
				list.Add($"{oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE}×{item2.Value}");
				break;
			}
		}
		if (list.Count > 0)
		{
			if (list.Count == 1)
			{
				DDIJEDOJOMC.text = list.get_Item(0);
			}
			else if (list.Count == 2)
			{
				DDIJEDOJOMC.text = list.get_Item(0) + "\n" + list.get_Item(1);
			}
		}
		AEAEMNGPIFA.text = DKPKAKAEJLO.ODOGCFLNIEM(DMLAAAJAFLL.KBBCGIOKGBM).ToString("yyyy.MM.dd");
	}

	public KABOJDHLFCJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
