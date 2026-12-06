using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCPKKPNJIOO : DBOOHNKJMPC
{
	[CompilerGenerated]
	private sealed class AGACFFJLMHK
	{
		public float progressLast;

		public OCPKKPNJIOO _003C_003E4__this;

		public uint heatTodayLast;

		public uint nowHeatToday;

		public AGACFFJLMHK()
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

		internal void NAJACEMFNBM(uint x)
		{
			nowHeatToday = x;
			_003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		}

		internal void HDOFGKHMKLI(float x)
		{
			_003C_003E4__this.HBIICEPNCLH.FillAmount = x;
		}

		internal float NLFEIJGJLLH()
		{
			return progressLast;
		}

		internal uint HHJCJJGBPEJ()
		{
			return heatTodayLast;
		}
	}

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Text ALECGJNLLNK;

	public GFButton FFMKONOGMHJ;

	public Text JLANDIPLNBF;

	public SmoothMask HBIICEPNCLH;

	public SmoothMask FDJDNNPOMHE;

	public Animator LNJMBIONFNG;

	private AJKNCHEJGEA MOANDGMOFNN;

	private bool MGINOGEMPHH;

	private uint IMMPDICEBIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	public void AIBDNICNJPJ()
	{
		if (MGINOGEMPHH)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		Singleton<BNBBMLJDNKF>.Instance.LLKLKJALOGI(IMMPDICEBIK);
		JNAEGLFNPDG(IDJOLHPECMD: false);
	}

	public void NEBDBCJMFPL()
	{
		AGACFFJLMHK CS_0024_003C_003E8__locals11 = new AGACFFJLMHK();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(800001);
		float num = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			num = (float)Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		CS_0024_003C_003E8__locals11.progressLast = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			CS_0024_003C_003E8__locals11.progressLast = (float)Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		HBIICEPNCLH.FillAmount = CS_0024_003C_003E8__locals11.progressLast;
		FDJDNNPOMHE.FillAmount = num;
		float duration = 2f;
		DOTween.To(() => CS_0024_003C_003E8__locals11.progressLast, (float x) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.HBIICEPNCLH.FillAmount = x;
		}, num, duration);
		CS_0024_003C_003E8__locals11.nowHeatToday = Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC;
		CS_0024_003C_003E8__locals11.heatTodayLast = Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC;
		IMMPDICEBIK = Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN;
		DOTween.To(() => CS_0024_003C_003E8__locals11.heatTodayLast, (uint x) =>
		{
			CS_0024_003C_003E8__locals11.nowHeatToday = x;
			CS_0024_003C_003E8__locals11._003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		}, IMMPDICEBIK, duration).OnComplete(AIBDNICNJPJ);
	}

	public void PKBKGFGNFBL()
	{
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(800001);
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		float fillAmount2 = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM != 0)
		{
			fillAmount2 = (float)Singleton<BNBBMLJDNKF>.Instance.DCDBHHECLHC * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
		}
		HBIICEPNCLH.FillAmount = fillAmount2;
		FDJDNNPOMHE.FillAmount = fillAmount;
		MGINOGEMPHH = false;
	}

	public override void BECGLGNGOJH()
	{
		IIOABMACGMK = GLBFMEOGCKC;
		EBPOFLJGDIC = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_Bar");
		FDJDNNPOMHE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_AddBar");
		LNJMBIONFNG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_QuestItem");
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = MGHAHABGMMH;
	}

	public void OFCHJEBIIKP()
	{
		MGINOGEMPHH = true;
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public OCPKKPNJIOO(GameObject MLJDJMHELDN)
		: base(MLJDJMHELDN)
	{
	}

	public void NMGGLLBOOHC()
	{
	}

	public void JNAEGLFNPDG(bool IDJOLHPECMD)
	{
		if (!(IIOABMACGMK == null) && !(LNJMBIONFNG == null) && !IDJOLHPECMD)
		{
			LNJMBIONFNG.SetTrigger("FadeOut");
		}
	}

	private void MGHAHABGMMH(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			LoggerHelper.Info("新手引导期间，不能点击弹窗活跃度窗口");
			return;
		}
		Singleton<BNBBMLJDNKF>.Instance.HDNKEOHMGAC();
		AGHHMENBCAK(IDJOLHPECMD: false);
	}
}
