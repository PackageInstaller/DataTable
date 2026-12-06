using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using MICASDK;
using UnityEngine;
using XLua.LuaUiBind;

public class StartPanel : MonoBehaviour
{
	public BMIBOHANEKI ServerType;

	private Dictionary<string, Component> BBMNEBPFMPL = new Dictionary<string, Component>();

	private CanvasGroup FPILHDABJIM;

	private CanvasGroup BFDBOIFOODE;

	private CanvasGroup ECECOEHKFPN;

	private bool CCJALCABEPE;

	[CompilerGenerated]
	private unsafe void HOBEDDBKNOG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	private void ECJODFMJPDD()
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			CCJALCABEPE = true;
		}
		else
		{
			ALPNMBDDKCO();
		}
	}

	private void Awake()
	{
		HNPKKMKJHLO.LPGHBBNLIFA();
		FPDCOLBFIFO();
		bool flag = GameRoot.Instance.RegionServerType == PlatformSetting.RegionServerType.OverSeas;
		ServerType = (flag ? BMIBOHANEKI.Alien : BMIBOHANEKI.China);
		ALPNMBDDKCO();
		QualitySettings.renderPipeline = null;
		CriWareAudioController.NEOIDFGBJAL();
	}

	private unsafe void ALPNMBDDKCO()
	{
		Sequence sequence = DOTween.Sequence();
		if (ServerType == BMIBOHANEKI.China)
		{
			FPILHDABJIM.alpha = 0f;
			BFDBOIFOODE.alpha = 0f;
			sequence.Append(FPILHDABJIM.DOFade(1f, 0.5f));
			sequence.AppendCallback(CriWareAudioController.JPFDACBGPHD);
			sequence.AppendCallback(CriWareAudioController.DIFIHEAEDGB);
			sequence.Append(ECECOEHKFPN.DOFade(1f, 1.5f));
			sequence.Append(FPILHDABJIM.DOFade(0f, 0.5f));
			sequence.Append(ECECOEHKFPN.DOFade(1f, 1.5f));
			sequence.Append(BFDBOIFOODE.DOFade(1f, 0.5f));
			sequence.Append(ECECOEHKFPN.DOFade(1f, 1.5f));
			sequence.Append(BFDBOIFOODE.DOFade(0f, 0.5f));
			sequence.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			});
			return;
		}
		FPILHDABJIM.alpha = 0f;
		BFDBOIFOODE.alpha = 0f;
		sequence.Append(FPILHDABJIM.DOFade(1f, 0.5f));
		sequence.AppendCallback(CriWareAudioController.JPFDACBGPHD);
		sequence.AppendCallback(CriWareAudioController.DIFIHEAEDGB);
		sequence.Append(ECECOEHKFPN.DOFade(1f, 1.5f));
		sequence.Append(FPILHDABJIM.DOFade(0f, 0.5f));
		sequence.OnComplete(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		});
	}

	[CompilerGenerated]
	private unsafe void DKNJFIKKNAF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	private void MOJNOLOEAKF()
	{
		if (!(FPILHDABJIM == null))
		{
			Transform transform = FPILHDABJIM.transform.Find("Image2");
			Transform transform2 = FPILHDABJIM.transform.Find("Image1");
			Transform transform3 = FPILHDABJIM.transform.Find("Image_SunBorn_EN");
			Transform transform4 = FPILHDABJIM.transform.Find("Image_MicaTeam_EN");
			Transform transform5 = FPILHDABJIM.transform.Find("Image_Haowan");
			Transform transform6 = FPILHDABJIM.transform.Find("Image_THSGame");
			if (KBEBLHEANKM.BAJCCPMCAIN())
			{
				transform6?.gameObject?.SetActive(value: true);
				transform4?.gameObject?.SetActive(value: true);
				transform?.gameObject?.SetActive(value: false);
				transform2?.gameObject?.SetActive(value: false);
				transform3?.gameObject?.SetActive(value: false);
				transform5?.gameObject?.SetActive(value: false);
			}
			else if (GameRoot.Instance.RegionServerType == PlatformSetting.RegionServerType.OverSeas)
			{
				transform?.gameObject?.SetActive(value: false);
				transform2?.gameObject?.SetActive(value: false);
				transform4?.gameObject?.SetActive(value: true);
				bool flag = GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay;
				transform3?.gameObject?.SetActive(!flag);
				transform5?.gameObject?.SetActive(flag);
			}
			else
			{
				transform?.gameObject?.SetActive(value: true);
				transform2?.gameObject?.SetActive(value: true);
				transform3?.gameObject?.SetActive(value: false);
				transform4?.gameObject?.SetActive(value: false);
				transform5?.gameObject?.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
		if (CCJALCABEPE)
		{
			CCJALCABEPE = false;
			Singleton<FBMILMFLJFI>.Instance.NEAMCKNMDPA();
		}
	}

	private void FPDCOLBFIFO()
	{
		LuaBindingNew component = transform.Find("UIOpeningPanel").GetComponent<LuaBindingNew>();
		for (int i = 0; i < component.HOBDJGKFHHB.Count; i++)
		{
			BBMNEBPFMPL.set_Item(component.HOBDJGKFHHB.get_Item(i), component.BOPCJOMIGAC(component.HOBDJGKFHHB.get_Item(i)));
		}
		FPILHDABJIM = BBMNEBPFMPL.get_Item("mCanvasGroup_Logo") as CanvasGroup;
		BFDBOIFOODE = BBMNEBPFMPL.get_Item("mCanvasGroup_Text") as CanvasGroup;
		ECECOEHKFPN = BBMNEBPFMPL.get_Item("mCanvasGroup_ImgBg") as CanvasGroup;
	}

	private void Start()
	{
		MOJNOLOEAKF();
	}
}
