using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJHNBCCACEI
{
	[CompilerGenerated]
	private sealed class GOCBAFHCLIP
	{
		public float progressLast;

		public OJHNBCCACEI _003C_003E4__this;

		public uint nowHeatToday;

		internal void NAJACEMFNBM(uint x)
		{
			nowHeatToday = x;
			_003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		}

		public GOCBAFHCLIP()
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

		internal float NLFEIJGJLLH()
		{
			return progressLast;
		}

		internal void HDOFGKHMKLI(float x)
		{
			_003C_003E4__this.HBIICEPNCLH.FillAmount = x;
		}
	}

	private AJKNCHEJGEA HIHELGNDKPC;

	private AJKNCHEJGEA MOANDGMOFNN;

	private AJKNCHEJGEA FCAACPEEILD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Text JLANDIPLNBF;

	private SmoothMask HBIICEPNCLH;

	private SmoothMask FDJDNNPOMHE;

	private Animator LNJMBIONFNG;

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL()
	{
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(800001);
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		float fillAmount2 = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			fillAmount2 = (float)Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		HBIICEPNCLH.FillAmount = fillAmount2;
		FDJDNNPOMHE.FillAmount = fillAmount;
	}

	public OJHNBCCACEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BKLNOBHICGJ();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	[CompilerGenerated]
	private void JOKLCEFDPJM(object BPHHALPPCME)
	{
		if (IIOABMACGMK != null)
		{
			NEBDBCJMFPL();
		}
	}

	private void MGHAHABGMMH(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802059));
		}
		else
		{
			Singleton<BNBBMLJDNKF>.Instance.HDNKEOHMGAC();
		}
	}

	public void NMGGLLBOOHC()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		JNAEGLFNPDG(IDJOLHPECMD: true);
		MOANDGMOFNN?.OFCHJEBIIKP();
		MOANDGMOFNN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			if (IIOABMACGMK != null)
			{
				NEBDBCJMFPL();
			}
		});
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = MGHAHABGMMH;
	}

	public void AIBDNICNJPJ()
	{
		Singleton<BNBBMLJDNKF>.Instance.EDAODDNDBGF();
		JNAEGLFNPDG(IDJOLHPECMD: false);
		JFFKKOLKFMH();
	}

	public void NEBDBCJMFPL()
	{
		GOCBAFHCLIP CS_0024_003C_003E8__locals9 = new GOCBAFHCLIP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(800001);
		float num = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			num = (float)Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		CS_0024_003C_003E8__locals9.progressLast = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			CS_0024_003C_003E8__locals9.progressLast = (float)Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		HBIICEPNCLH.FillAmount = CS_0024_003C_003E8__locals9.progressLast;
		FDJDNNPOMHE.FillAmount = num;
		float duration = 2f;
		DOTween.To(() => CS_0024_003C_003E8__locals9.progressLast, (float x) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.HBIICEPNCLH.FillAmount = x;
		}, num, duration);
		CS_0024_003C_003E8__locals9.nowHeatToday = Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK;
		DOTween.To(() => Singleton<BNBBMLJDNKF>.Instance.JLDDNNBCCFK, (uint x) =>
		{
			CS_0024_003C_003E8__locals9.nowHeatToday = x;
			CS_0024_003C_003E8__locals9._003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		}, Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN, duration).OnComplete(AIBDNICNJPJ);
	}

	[CompilerGenerated]
	private void CMEHFPGOHJK(object BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyDailyQuestTip, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
		Singleton<BNBBMLJDNKF>.Instance.IIOHJAAHGEH();
	}

	public void JNAEGLFNPDG(bool IDJOLHPECMD)
	{
		if (!(IIOABMACGMK == null) && !(LNJMBIONFNG == null))
		{
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_Bar");
		FDJDNNPOMHE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_AddBar");
		LNJMBIONFNG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_QuestItem");
	}

	public void JFFKKOLKFMH()
	{
		FCAACPEEILD?.OFCHJEBIIKP();
		FCAACPEEILD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object BPHHALPPCME) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyDailyQuestTip, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
			Singleton<BNBBMLJDNKF>.Instance.IIOHJAAHGEH();
		});
	}
}
