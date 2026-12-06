using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBNEFEHDJBM
{
	private Action FPKCNOAJFIH;

	private GPPGLDLEKPD DMLAAAJAFLL;

	private List<MJHJCPICCOD> PJLFIDAFHLB = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform FADLIAOMDFA;

	private RectTransform ABDALNLHEPI;

	private Text ALECGJNLLNK;

	private Component CFFMBDHNCPK;

	private RectTransform KGLLDHNNLFC;

	private RectTransform NIAPFDGDFDK;

	private Button DFJBECNPPLD;

	private Image CFFOIOGHJHI;

	private Image JACADCHOLAN;

	[CompilerGenerated]
	private void MBCAFNFEDOK(GameObject PJIBLJBPEAO)
	{
		KCFEHDEMKLL();
	}

	public void GCOIBHGFMOC()
	{
		DMLAAAJAFLL = null;
		if (PJLFIDAFHLB != null)
		{
			foreach (MJHJCPICCOD item in PJLFIDAFHLB)
			{
				item?.MHEEICBDOEE();
			}
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void GIADJNADKKK()
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
		uint num = Singleton<IPEDFCLPJCD>.Instance.PMIFFFKDEJO;
		bool flag = Singleton<IPEDFCLPJCD>.Instance.PLLGHFLNBEA(DMLAAAJAFLL.BJHIGAPDGBP);
		if (flag)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: true);
		}
		else if (num >= DMLAAAJAFLL.DDFILLABJKL)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: true);
			MHCKECCEIAH.DCCGIKDBLPO(DFJBECNPPLD).onClick = (GameObject PJIBLJBPEAO) =>
			{
				KCFEHDEMKLL();
			};
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: true);
		}
		foreach (MJHJCPICCOD item in PJLFIDAFHLB)
		{
			item?.OEHACFHOMIH(flag);
		}
	}

	public FBNEFEHDJBM(Transform NMMILDIJDLE, Action FPKCNOAJFIH)
	{
		Transform transform = UnityEngine.Object.Instantiate(NMMILDIJDLE.GetComponent<ScrollListChild>().childItem);
		CABFAEFNFJI(transform);
		if (NMMILDIJDLE != null)
		{
			MHCKECCEIAH.AEADHDGMMFL(transform.gameObject, NMMILDIJDLE.gameObject);
			MHCKECCEIAH.CDGBJPIFIIN(transform.gameObject, NMMILDIJDLE.gameObject, DCDONGBBFKP: true);
		}
		this.FPKCNOAJFIH = FPKCNOAJFIH;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CFFMBDHNCPK = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_RewardText");
		KGLLDHNNLFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNo");
		NIAPFDGDFDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCompleted");
		DFJBECNPPLD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRecord");
		CFFOIOGHJHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankBg");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
	}

	[CompilerGenerated]
	private void PIHHIKDNJDA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Error("[OnClickClaimReward] error");
		}
		else
		{
			if (DMLAAAJAFLL == null)
			{
				return;
			}
			bool flag = Singleton<IPEDFCLPJCD>.Instance.PLLGHFLNBEA(DMLAAAJAFLL.BJHIGAPDGBP);
			if (!flag)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: true);
			foreach (MJHJCPICCOD item in PJLFIDAFHLB)
			{
				item?.OEHACFHOMIH(flag);
			}
			FPKCNOAJFIH?.Invoke();
		}
	}

	public void PKBKGFGNFBL(GPPGLDLEKPD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(DMLAAAJAFLL.DDFILLABJKL, JACADCHOLAN, CFFOIOGHJHI);
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC((int)DMLAAAJAFLL.LFGKLDPELDJ);
		if (DMLAAAJAFLL.NLDIEBOKMDP.OMLJOLDNBOE != null)
		{
			if (PJLFIDAFHLB == null)
			{
				PJLFIDAFHLB = new List<MJHJCPICCOD>();
			}
			for (int i = PJLFIDAFHLB.Count; i < DMLAAAJAFLL.NLDIEBOKMDP.OMLJOLDNBOE.Count; i++)
			{
				PJLFIDAFHLB.Add(null);
			}
			for (int j = 0; j < DMLAAAJAFLL.NLDIEBOKMDP.OMLJOLDNBOE.Count; j++)
			{
				MJHJCPICCOD mJHJCPICCOD;
				if (PJLFIDAFHLB.get_Item(j) != null)
				{
					mJHJCPICCOD = PJLFIDAFHLB.get_Item(j);
				}
				else
				{
					mJHJCPICCOD = new MJHJCPICCOD(FADLIAOMDFA, OCGOGGDCOFE: true);
					mJHJCPICCOD.HOODHEPCCMM.SetAsLastSibling();
					PJLFIDAFHLB.set_Item(j, mJHJCPICCOD);
				}
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.NLDIEBOKMDP.OMLJOLDNBOE[j]);
				mJHJCPICCOD.AGBIEHDPONB(dataById, (int)DMLAAAJAFLL.NLDIEBOKMDP.DNKINNAGKKE[j], 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
			if (DMLAAAJAFLL.NLDIEBOKMDP.OMLJOLDNBOE.Count < 3)
			{
				ABDALNLHEPI.SetAsLastSibling();
				HNPDKPBBNJF.BOCNBCKMHOI(ABDALNLHEPI, ECACABAAFDJ: true);
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(ABDALNLHEPI, ECACABAAFDJ: false);
			}
		}
		ABDALNLHEPI.SetAsLastSibling();
		GIADJNADKKK();
	}

	private void KCFEHDEMKLL()
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		Singleton<IPEDFCLPJCD>.Instance.HGELJFBBNLM(new uint[1] { DMLAAAJAFLL.BJHIGAPDGBP }, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				LoggerHelper.Error("[OnClickClaimReward] error");
			}
			else if (DMLAAAJAFLL != null)
			{
				bool flag = Singleton<IPEDFCLPJCD>.Instance.PLLGHFLNBEA(DMLAAAJAFLL.BJHIGAPDGBP);
				if (flag)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
					HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
					HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: true);
					foreach (MJHJCPICCOD item in PJLFIDAFHLB)
					{
						item?.OEHACFHOMIH(flag);
					}
					FPKCNOAJFIH?.Invoke();
				}
			}
		});
	}
}
