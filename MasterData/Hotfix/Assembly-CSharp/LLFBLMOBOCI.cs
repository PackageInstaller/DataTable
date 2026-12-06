using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLFBLMOBOCI
{
	private int HDMKLIHONJN;

	private int JFDBEBMJNEE;

	private int JFILCEPPLDE;

	public bool JLDANEKNAAH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform GNMDEMAPHGN;

	private RectTransform FFILPKPMCIB;

	private RectTransform BJIJJACPOAJ;

	private Text GIGOLENLOMG;

	public LLFBLMOBOCI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int HDMKLIHONJN, int JFDBEBMJNEE)
	{
		this.HDMKLIHONJN = HDMKLIHONJN;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		CANGFAFCLFG dataById = LKPKEOCIFAI.LJFCKJMFBGI.GetDataById(JFDBEBMJNEE + 1);
		if (dataById == null)
		{
			LoggerHelper.Error($"[UIGrpQuestTarget_1] index {JFDBEBMJNEE} invalid");
		}
		else
		{
			JFILCEPPLDE = (int)dataById.DNKINNAGKKE;
		}
		OOBMAFNFHCM();
	}

	public void OOBMAFNFHCM()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(BJIJJACPOAJ, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(FFILPKPMCIB, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GNMDEMAPHGN, ECACABAAFDJ: false);
		List<CANGFAFCLFG> list = Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO();
		JLDANEKNAAH = HDMKLIHONJN >= JFILCEPPLDE;
		if (JLDANEKNAAH && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < list.Count)
		{
			if (Singleton<MGPGAIFINMN>.Instance.KFGPGBIBILG(list.get_Item(JFDBEBMJNEE).BJHIGAPDGBP))
			{
				HNPDKPBBNJF.BOCNBCKMHOI(GNMDEMAPHGN, ECACABAAFDJ: true);
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FFILPKPMCIB, ECACABAAFDJ: true);
			}
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(BJIJJACPOAJ, ECACABAAFDJ: true);
		}
		GIGOLENLOMG.text = JFILCEPPLDE.ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		FFILPKPMCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanReceive");
		BJIJJACPOAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CannotReceive");
		GIGOLENLOMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FlagPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		AGHHMENBCAK(KGLHBNLBMMA);
	}
}
