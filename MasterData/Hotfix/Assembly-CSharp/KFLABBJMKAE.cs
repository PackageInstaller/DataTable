using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFLABBJMKAE
{
	[CompilerGenerated]
	private sealed class NELMFPHOBOF
	{
		public PBAGCMJFFDJ param;

		internal void ALOKIGGDNPI(int code)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(param);
		}

		public NELMFPHOBOF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint CFFBHJNBPHF;

	private uint BDMBKCCDENA;

	private JBBELMPDNEK FIOKPPBLCEN;

	private DIOOFOPGADF AGJGCDIDOIH;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private GFButton HHLCCPMCHCB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform MMCHBCCBLJP;

	private RectTransform GMJGMENDLDL;

	private RectTransform MDJMMBLOMJP;

	private Animation PMMEILIBOMP;

	public void MHEEICBDOEE()
	{
	}

	public KFLABBJMKAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(HHLCCPMCHCB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EEHHBKIHLFL();
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		PMMEILIBOMP = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Finished");
	}

	private void DHJAKDMMOBE()
	{
		OOBMAFNFHCM(null);
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.RewardStatusChanged, null, null);
	}

	private void EEHHBKIHLFL()
	{
		NELMFPHOBOF CS_0024_003C_003E8__locals2 = new NELMFPHOBOF();
		PMMEILIBOMP.playAutomatically = true;
		CS_0024_003C_003E8__locals2.param = new PBAGCMJFFDJ(DHJAKDMMOBE);
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, BDMBKCCDENA, (int code) =>
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(CS_0024_003C_003E8__locals2.param);
		});
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		EEHHBKIHLFL();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HPPHKKKPFKF hPPHKKKPFKF = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(CFFBHJNBPHF);
		AGJGCDIDOIH = Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, BDMBKCCDENA);
		if (hPPHKKKPFKF.JNMBCMFDCOD >= FIOKPPBLCEN.FMGBEOFMIDM)
		{
			if (AGJGCDIDOIH == DIOOFOPGADF.Received)
			{
				MMCHBCCBLJP.gameObject.SetActive(value: false);
				GMJGMENDLDL.gameObject.SetActive(value: true);
				MDJMMBLOMJP.gameObject.SetActive(value: false);
			}
			else
			{
				MMCHBCCBLJP.gameObject.SetActive(value: false);
				GMJGMENDLDL.gameObject.SetActive(value: false);
				MDJMMBLOMJP.gameObject.SetActive(value: true);
			}
		}
		else
		{
			MMCHBCCBLJP.gameObject.SetActive(value: true);
			GMJGMENDLDL.gameObject.SetActive(value: false);
			MDJMMBLOMJP.gameObject.SetActive(value: false);
		}
		PMMEILIBOMP.playAutomatically = false;
	}

	public void AGBIEHDPONB(PAOLBLCIILB BLBAOLKJKLI)
	{
		CFFBHJNBPHF = BLBAOLKJKLI.IAKANFPNIBJ;
		BDMBKCCDENA = BLBAOLKJKLI.AIBKBCOCBHJ;
		FIOKPPBLCEN = LKPKEOCIFAI.CENOKLMNMLA.GetDataById(BDMBKCCDENA);
		AMFPGGLMNAH.text = FIOKPPBLCEN.FMGBEOFMIDM.ToString();
		for (int i = 0; i < FAALMOIFKAC.transform.childCount; i++)
		{
			Object.Destroy(FAALMOIFKAC.transform.GetChild(i).gameObject);
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = FIOKPPBLCEN.JLMBMBFEDOJ;
		for (int j = 0; j < jHCFGJPMEPJ.OMLJOLDNBOE.Count; j++)
		{
			new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()).OEFDOBHINHI(jHCFGJPMEPJ.OMLJOLDNBOE[j], (int)jHCFGJPMEPJ.DNKINNAGKKE[j], 0L);
		}
		OOBMAFNFHCM(null);
	}
}
