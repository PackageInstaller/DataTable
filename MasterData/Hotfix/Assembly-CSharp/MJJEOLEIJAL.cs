using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJJEOLEIJAL
{
	private Action FPKCNOAJFIH;

	private GPPGLDLEKPD DMLAAAJAFLL;

	private List<MJHJCPICCOD> PJLFIDAFHLB = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private RectTransform FADLIAOMDFA;

	private RectTransform ABDALNLHEPI;

	private RectTransform KGLLDHNNLFC;

	private RectTransform NIAPFDGDFDK;

	private Button DFJBECNPPLD;

	private RectTransform JJAMEBACIJO;

	public void GIADJNADKKK()
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
		uint num = Singleton<IPEDFCLPJCD>.Instance.KDOLMIIOMOB;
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

	[CompilerGenerated]
	private void PIHHIKDNJDA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Error("[OnClickClaimReward] error");
		}
		else
		{
			if (DMLAAAJAFLL == null || !Singleton<IPEDFCLPJCD>.Instance.PLLGHFLNBEA(DMLAAAJAFLL.BJHIGAPDGBP))
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: true);
			foreach (MJHJCPICCOD item in PJLFIDAFHLB)
			{
				item?.OEHACFHOMIH(CEBFNMDHFAA: true);
			}
			FPKCNOAJFIH?.Invoke();
		}
	}

	[CompilerGenerated]
	private void MBCAFNFEDOK(GameObject PJIBLJBPEAO)
	{
		KCFEHDEMKLL();
	}

	public MJJEOLEIJAL(Transform NMMILDIJDLE, Action FPKCNOAJFIH)
	{
		Transform transform = UnityEngine.Object.Instantiate(NMMILDIJDLE.GetComponent<ScrollListChild>().childItem);
		CABFAEFNFJI(transform);
		this.FPKCNOAJFIH = FPKCNOAJFIH;
		if (NMMILDIJDLE != null)
		{
			MHCKECCEIAH.AEADHDGMMFL(transform.gameObject, NMMILDIJDLE.gameObject);
			MHCKECCEIAH.CDGBJPIFIIN(transform.gameObject, NMMILDIJDLE.gameObject, DCDONGBBFKP: true);
		}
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
			else if (DMLAAAJAFLL != null && Singleton<IPEDFCLPJCD>.Instance.PLLGHFLNBEA(DMLAAAJAFLL.BJHIGAPDGBP))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				HNPDKPBBNJF.BOCNBCKMHOI(DFJBECNPPLD, ECACABAAFDJ: false);
				HNPDKPBBNJF.BOCNBCKMHOI(KGLLDHNNLFC, ECACABAAFDJ: false);
				HNPDKPBBNJF.BOCNBCKMHOI(NIAPFDGDFDK, ECACABAAFDJ: true);
				foreach (MJHJCPICCOD item in PJLFIDAFHLB)
				{
					item?.OEHACFHOMIH(CEBFNMDHFAA: true);
				}
				FPKCNOAJFIH?.Invoke();
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		KGLLDHNNLFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNo");
		NIAPFDGDFDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCompleted");
		DFJBECNPPLD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRecord");
		JJAMEBACIJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnRecord");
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

	public void PKBKGFGNFBL(GPPGLDLEKPD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		uint num = Singleton<IPEDFCLPJCD>.Instance.KDOLMIIOMOB;
		if (num >= DMLAAAJAFLL.DDFILLABJKL)
		{
			num = DMLAAAJAFLL.DDFILLABJKL;
		}
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC((int)DMLAAAJAFLL.LFGKLDPELDJ, num, DMLAAAJAFLL.DDFILLABJKL);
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
		GIADJNADKKK();
	}
}
