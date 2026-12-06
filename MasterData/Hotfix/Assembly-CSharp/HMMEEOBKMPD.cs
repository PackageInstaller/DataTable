using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMMEEOBKMPD
{
	private enum OBKFLFCNJLH
	{
		NotPurchasedButEligible,
		Ineligible,
		Received,
		Claimable
	}

	private static readonly int EIBKMBGFGGO = Animator.StringToHash("Switch");

	private uint JHPAAFJMBAB;

	private readonly uint[] FHPIHDFKMFJ = new uint[2];

	private OBKFLFCNJLH HMLPHGNNMOI;

	private AnimatorParamCache EBJBADIJHIH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LNHCHHAPOEN;

	private Animator PLFNHEGCNCP;

	private Image OOCBOOOPBAG;

	private Text BDBAHCDBDHO;

	private Image ICADCEJPNGG;

	private Text FIBPHPFHPLJ;

	private RectTransform LFNONDBHKCB;

	private RectTransform NGGKGLBBIFF;

	private GFButton GDANDJMOHGM;

	private GFButton FPHJABCENKC;

	private GFButton FFMKONOGMHJ;

	public HMMEEOBKMPD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EBJBADIJHIH = AnimatorParamCache.GMBACJEEACH(PLFNHEGCNCP.gameObject);
		HPEDFOGKOID();
	}

	[CompilerGenerated]
	private void JBHMEJGKHND(GameObject PJIBLJBPEAO)
	{
		FKKHFNPNKLA(0);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LNHCHHAPOEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Index");
		PLFNHEGCNCP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_State");
		OOCBOOOPBAG = EBPOFLJGDIC.GMBACJEEACH<Image>("mIcon_Reward1");
		BDBAHCDBDHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum1");
		ICADCEJPNGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mIcon_Reward2");
		FIBPHPFHPLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum2");
		LFNONDBHKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward1");
		NGGKGLBBIFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward2");
		GDANDJMOHGM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward1");
		FPHJABCENKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward2");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	[CompilerGenerated]
	private void HKONMPDANDI(GameObject PJIBLJBPEAO)
	{
		FKKHFNPNKLA(1);
	}

	public void MHEEICBDOEE()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(GDANDJMOHGM).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(FPHJABCENKC).onClick = null;
	}

	private void BGLOMPPCOBC(FCPMDGCFGBM DMLAAAJAFLL)
	{
		int i = 0;
		if (DMLAAAJAFLL.AGIAEBKPEIM != null)
		{
			for (; i < DMLAAAJAFLL.AGIAEBKPEIM.OMLJOLDNBOE.Count && i < 2; i++)
			{
				DPDNOCPCJKI(i, DMLAAAJAFLL.AGIAEBKPEIM.OMLJOLDNBOE[i], DMLAAAJAFLL.AGIAEBKPEIM.DNKINNAGKKE[i], IDJOLHPECMD: true);
			}
		}
		for (int j = i; j < 2; j++)
		{
			DPDNOCPCJKI(j, 0u, 0u, IDJOLHPECMD: false);
		}
	}

	private void NAGBIMIBMAK()
	{
		EBJBADIJHIH.AJCJJBBPHFH(EIBKMBGFGGO, (int)HMLPHGNNMOI);
	}

	private OBKFLFCNJLH PKADIOLECPP()
	{
		PFBGLBBAPEP pFBGLBBAPEP = Singleton<MKEEOCNKMMM>.Instance.FCOOFKBHBLD;
		if (!pFBGLBBAPEP.HHLGGGNOPMC())
		{
			if (JHPAAFJMBAB != 1)
			{
				return OBKFLFCNJLH.Ineligible;
			}
			return OBKFLFCNJLH.NotPurchasedButEligible;
		}
		if (pFBGLBBAPEP.ELMFGKNCNJC(JHPAAFJMBAB))
		{
			return OBKFLFCNJLH.Received;
		}
		if (pFBGLBBAPEP.DKDFJMPGGEJ(JHPAAFJMBAB))
		{
			return OBKFLFCNJLH.Claimable;
		}
		return OBKFLFCNJLH.Ineligible;
	}

	private void DPDNOCPCJKI(int LIIAEDJDEMG, uint KOKKEMABOMA, uint INBEPFFJIJG, bool IDJOLHPECMD)
	{
		FHPIHDFKMFJ[LIIAEDJDEMG] = KOKKEMABOMA;
		if (LIIAEDJDEMG == 0)
		{
			LFNONDBHKCB.KJKHOEOBEPE(IDJOLHPECMD);
			if (IDJOLHPECMD)
			{
				OOCBOOOPBAG.sprite = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
				BDBAHCDBDHO.text = INBEPFFJIJG.ToString();
			}
		}
		else
		{
			NGGKGLBBIFF.KJKHOEOBEPE(IDJOLHPECMD);
			if (IDJOLHPECMD)
			{
				ICADCEJPNGG.sprite = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
				FIBPHPFHPLJ.text = INBEPFFJIJG.ToString();
			}
		}
	}

	private void IIKKCAPIEGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<MKEEOCNKMMM>.Instance.HHGAIKIMPPE(new List<uint> { JHPAAFJMBAB }, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				FMLOJIJGJJI();
			}
		});
	}

	[CompilerGenerated]
	private void KAFPMDADKCJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			FMLOJIJGJJI();
		}
	}

	public void PKBKGFGNFBL(FCPMDGCFGBM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		JHPAAFJMBAB = DMLAAAJAFLL.NPFIMMGKEMM;
		LNHCHHAPOEN.text = JHPAAFJMBAB.ToString("D2");
		BGLOMPPCOBC(DMLAAAJAFLL);
		FMLOJIJGJJI();
	}

	public void FMLOJIJGJJI()
	{
		HMLPHGNNMOI = PKADIOLECPP();
		NAGBIMIBMAK();
		FFMKONOGMHJ.interactable = HMLPHGNNMOI == OBKFLFCNJLH.Claimable;
	}

	private void FKKHFNPNKLA(int LIIAEDJDEMG)
	{
		uint num = FHPIHDFKMFJ[LIIAEDJDEMG];
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (dataById != null)
		{
			NLMJDPDDGON.JLKLAKGIIAK(dataById, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	private void HPEDFOGKOID()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = IIKKCAPIEGJ;
		ButtonEventTriggerListener.GMBACJEEACH(GDANDJMOHGM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FKKHFNPNKLA(0);
		};
		ButtonEventTriggerListener.GMBACJEEACH(FPHJABCENKC).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FKKHFNPNKLA(1);
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
