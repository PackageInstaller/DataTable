using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIKAAOMAKHL
{
	private const int NDEHAEOEKLH = 260439;

	private const int CIBJBJAPOOD = 260440;

	private readonly List<OOEDOMCFFAM> OHFEDHNLJHI = new List<OOEDOMCFFAM>();

	private readonly List<HPPAMIHLNBH> COEPDOMKBKH = new List<HPPAMIHLNBH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FHBPKMGMFOJ;

	private ScrollListChild AFCOHFEDDIG;

	private Image MFKJAPBBBAB;

	private void OHGJLDOLPGP()
	{
		foreach (HPPAMIHLNBH item in COEPDOMKBKH)
		{
			item.MHEEICBDOEE();
		}
		COEPDOMKBKH.Clear();
		OHFEDHNLJHI.Clear();
		AFCOHFEDDIG.PNIJEOPHBEE();
	}

	private void HNKJNEJBJKE(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OHFEDHNLJHI.Count)
		{
			OOEDOMCFFAM oOEDOMCFFAM = OHFEDHNLJHI.get_Item(JFDBEBMJNEE);
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = oOEDOMCFFAM.AHIMLLJCLLP,
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes,
				OPKMALFJPLH = oOEDOMCFFAM.IHCHOJFOAAJ
			};
			FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(oOEDOMCFFAM.AHIMLLJCLLP, jKDLNFGCMHA);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
		}
	}

	public NIKAAOMAKHL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		OHGJLDOLPGP();
	}

	public void MDIOMBNPLAJ(List<uint> EGLFBCCLFDP)
	{
		OHGJLDOLPGP();
		if (EGLFBCCLFDP == null || EGLFBCCLFDP.Count == 0)
		{
			return;
		}
		List<(OOEDOMCFFAM, bool)> list = new List<(OOEDOMCFFAM, bool)>();
		foreach (uint item in EGLFBCCLFDP)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO((int)item);
			if (oIJFLKHENML == null || oIJFLKHENML.PAPJDGEPNMB != 13)
			{
				LoggerHelper.Error($"皮肤礼包随机档位包含非Costume类型道具({item})，暂不支持显示");
				continue;
			}
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(oIJFLKHENML.JJJJFNFNCAI[0]);
			if (dataById != null)
			{
				if (list.Count == 0)
				{
					MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.KKGGKKJLEFG);
				}
				list.Add((dataById, PLNOKHGIEKN.NJHAMCIFKAG(item)));
			}
		}
		List<(OOEDOMCFFAM, bool)> list2 = list.OrderBy(((OOEDOMCFFAM clothesData, bool owned) s) => s.owned).ToList();
		int num = 0;
		foreach (var item2 in list2)
		{
			OHFEDHNLJHI.Add(item2.Item1);
			HPPAMIHLNBH hPPAMIHLNBH = new HPPAMIHLNBH(AFCOHFEDDIG.JBJILGPFMHJ());
			hPPAMIHLNBH.PKBKGFGNFBL(null, item2.Item1, num);
			hPPAMIHLNBH.JPPFKIJODAG(HNKJNEJBJKE);
			hPPAMIHLNBH.PHLDJPJEFPJ();
			hPPAMIHLNBH.MOBDANGHGDO(item2.Item2);
			hPPAMIHLNBH.NKKEJDKGIKJ(GFDABLKFBKG: false);
			COEPDOMKBKH.Add(hPPAMIHLNBH);
			num++;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FHBPKMGMFOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PossibilityInfo");
		AFCOHFEDDIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Skin");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
	}

	public void DFLDGHIOPJJ(float GEMMDGOPGKM)
	{
		if (GEMMDGOPGKM <= 0f)
		{
			FHBPKMGMFOJ.text = HOMJKCMHFCE.OEFJKLGKDEC(260440);
			return;
		}
		FHBPKMGMFOJ.text = HOMJKCMHFCE.OEFJKLGKDEC(260439, GEMMDGOPGKM.ToString("0.##"));
	}
}
