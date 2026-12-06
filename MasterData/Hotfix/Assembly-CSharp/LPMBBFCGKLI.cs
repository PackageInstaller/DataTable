using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPMBBFCGKLI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Text KBADMONMIGD;

	private RectTransform HBAANDCCIPO;

	public void PKBKGFGNFBL(int LMOJOLOLOCJ)
	{
		int num = 0;
		int num2 = 0;
		CJLKJKECION dataById = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
		uint num3 = Singleton<BKEHAFOPMIA>.Instance.IMBNCNLIOKH();
		bool flag = false;
		int num4 = 0;
		if (num3 != 0)
		{
			flag = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(num3).hasMax;
			num4 = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(num3);
		}
		int num5 = (int)(LKPKEOCIFAI.IHMIGPPBMCB.JPHEKCGIAEK + dataById.HDEHPHMCDCJ);
		int num6 = (int)(LKPKEOCIFAI.IHMIGPPBMCB.HCPDNKIBIDP + dataById.FKGFNGJKOON);
		switch (LMOJOLOLOCJ)
		{
		case 0:
			num = 805019;
			num2 = 805020;
			if (num3 != 0)
			{
				KBADMONMIGD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(num2), num5, dataById.HDEHPHMCDCJ);
			}
			else
			{
				KBADMONMIGD.text = HOMJKCMHFCE.OEFJKLGKDEC(805061);
			}
			HBAANDCCIPO.KJKHOEOBEPE(flag || num4 >= num5);
			KBADMONMIGD.KJKHOEOBEPE(!flag && num4 < num5);
			break;
		case 1:
			num = 805021;
			num2 = 805022;
			KBADMONMIGD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(num2), num6, dataById.FKGFNGJKOON);
			break;
		case 2:
		{
			num = 805023;
			num2 = 805024;
			if (flag || num4 >= num5)
			{
				KBADMONMIGD.text = HOMJKCMHFCE.OEFJKLGKDEC(805060);
				break;
			}
			int num7 = Mathf.Max(0, num5 - num4) * 1800 / num6;
			KBADMONMIGD.text = NJLJGIPKOMP.GALPPFGJDPA(num7);
			break;
		}
		}
		if (num > 0)
		{
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(num);
		}
	}

	public LPMBBFCGKLI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		HBAANDCCIPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextMax");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
