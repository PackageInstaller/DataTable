using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEOMDPNIJKA
{
	private int BGPPMDLPCBM = 1;

	private List<HIEJBMKFGGG> AHPNCCONJMO = new List<HIEJBMKFGGG>();

	private bool GCHICMGBDAC = true;

	private string OAGPNKEIILD;

	private int NOGKHIFPDGJ;

	private int BKAPBJDPFCK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild DGGLPAJJLDJ;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Text ALECGJNLLNK;

	private RectTransform ABDALNLHEPI;

	private RectTransform ONAHKCACMHK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DGGLPAJJLDJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Record");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
	}

	private void BAPNMLHGCCO(int IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == -1)
		{
			BGPPMDLPCBM--;
			KLMBGFMIFFK();
		}
		else if (BGPPMDLPCBM < NOGKHIFPDGJ)
		{
			BGPPMDLPCBM++;
			KLMBGFMIFFK();
		}
		else if (GCHICMGBDAC)
		{
			GCHICMGBDAC = false;
			Singleton<HAICIEFCEOB>.Instance.EDNHMNNDKKK(BGPPMDLPCBM + 1, BKAPBJDPFCK, OAGPNKEIILD);
		}
	}

	public GEOMDPNIJKA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = EPOPCFGMODG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = ILMMGEBFOMP;
		Singleton<MessageSystemEx>.Instance.AddListener(1403u, BBFNNMFOEPH);
	}

	private void EPOPCFGMODG(GameObject PJIBLJBPEAO)
	{
		BAPNMLHGCCO(-1);
	}

	private void KLMBGFMIFFK()
	{
		ALECGJNLLNK.text = BGPPMDLPCBM.ToString();
		NDHJMEADGPD.interactable = BGPPMDLPCBM > 1;
		NMLPJKFKOEG.interactable = BGPPMDLPCBM < NOGKHIFPDGJ || !OAGPNKEIILD.Equals("");
		IPPHGLHMOEI();
		if (BGPPMDLPCBM < 1)
		{
			BGPPMDLPCBM = 1;
		}
		ALECGJNLLNK.text = BGPPMDLPCBM.ToString();
		NDHJMEADGPD.interactable = BGPPMDLPCBM > 1;
		NMLPJKFKOEG.interactable = BGPPMDLPCBM < NOGKHIFPDGJ || !OAGPNKEIILD.Equals("");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HPFDINAHPNO(int PAPJDGEPNMB)
	{
		BKAPBJDPFCK = PAPJDGEPNMB;
	}

	private void IPPDFDNPMGI()
	{
		foreach (HIEJBMKFGGG item in AHPNCCONJMO)
		{
			item.MHEEICBDOEE();
		}
		AHPNCCONJMO.Clear();
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1403u, BBFNNMFOEPH);
	}

	private void BBFNNMFOEPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM == null)
		{
			BGPPMDLPCBM = 1;
			NOGKHIFPDGJ = 1;
			OAGPNKEIILD = "";
		}
		else
		{
			int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
			BGPPMDLPCBM = Mathf.Max(1, num);
			if (num == 0)
			{
				NOGKHIFPDGJ = 0;
			}
			NOGKHIFPDGJ = Mathf.Max(0, NOGKHIFPDGJ, BGPPMDLPCBM);
			OAGPNKEIILD = DKMPBDOFJNA.NGKDJOAJPGD.ToString();
		}
		KLMBGFMIFFK();
		GCHICMGBDAC = true;
	}

	public void IPPHGLHMOEI()
	{
		List<IOPEKEBOEMP> list = Singleton<HAICIEFCEOB>.Instance.LGBNAPMIMOE(BGPPMDLPCBM);
		IPPDFDNPMGI();
		bool flag = true;
		foreach (IOPEKEBOEMP item in list)
		{
			HIEJBMKFGGG hIEJBMKFGGG = new HIEJBMKFGGG(DGGLPAJJLDJ.GHHMGPGKEBD());
			hIEJBMKFGGG.PKBKGFGNFBL(item);
			hIEJBMKFGGG.EHKMHOLGPMO(flag);
			flag = !flag;
			AHPNCCONJMO.Add(hIEJBMKFGGG);
		}
		ONAHKCACMHK.gameObject.KLCJCELOAKB(list.Count > 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(list.Count == 0);
	}

	private void ILMMGEBFOMP(GameObject PJIBLJBPEAO)
	{
		BAPNMLHGCCO(1);
	}
}
