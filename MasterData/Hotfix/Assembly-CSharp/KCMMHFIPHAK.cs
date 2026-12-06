using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCMMHFIPHAK : HNKNNPGHGEH
{
	[CompilerGenerated]
	private sealed class MOEFHOHHMJC
	{
		public KCMMHFIPHAK _003C_003E4__this;

		public JCDIBFCJHKA data;

		public Action<KCMMHFIPHAK> ButtonClickedEvent;

		public MessageBoxAction _003C_003E9__1;

		internal void PDBCHIGAAGO(GameObject go)
		{
			if (!_003C_003E4__this.AACOAIMFPIK)
			{
				return;
			}
			if (_003C_003E4__this.FNAGFBBOBIG)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802046), data.ODABMLGKIBL), null, (object o) =>
				{
					ButtonClickedEvent(_003C_003E4__this);
				}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else
			{
				ButtonClickedEvent(_003C_003E4__this);
			}
		}

		public MOEFHOHHMJC()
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

		internal void KPDGEIKHKCH(object o)
		{
			ButtonClickedEvent(_003C_003E4__this);
		}
	}

	[CompilerGenerated]
	private sealed class FMPMGGOEFJK
	{
		public KCMMHFIPHAK _003C_003E4__this;

		public bool isSelected;

		public FMPMGGOEFJK()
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

		internal void JLABJHEGAOC(object o)
		{
			_003C_003E4__this.CJLGKBHIMCF.SetBool("Sel", isSelected);
		}
	}

	public bool AACOAIMFPIK = true;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool FNAGFBBOBIG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FIEFPGENOID;

	private GFButton GHDLHHCFBJD;

	private RectTransform CCLGGJGMFPJ;

	private Animator CJLGKBHIMCF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FIEFPGENOID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Talk");
		GHDLHHCFBJD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyPlotTalkSelectItem");
		CCLGGJGMFPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_RectTransform");
		CJLGKBHIMCF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyPlotTalkSelectItem");
	}

	public void MHEEICBDOEE()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void LJNCKPGLOIO(bool FNAGFBBOBIG)
	{
		this.FNAGFBBOBIG = FNAGFBBOBIG;
	}

	public KCMMHFIPHAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LPGHBBNLIFA(JCDIBFCJHKA DMLAAAJAFLL, Action<KCMMHFIPHAK> NHDKOLJELPL)
	{
		MOEFHOHHMJC CS_0024_003C_003E8__locals12 = new MOEFHOHHMJC();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals12.ButtonClickedEvent = NHDKOLJELPL;
		AACOAIMFPIK = true;
		base.DMLAAAJAFLL = CS_0024_003C_003E8__locals12.data;
		FIEFPGENOID.text = CS_0024_003C_003E8__locals12.data.ODABMLGKIBL;
		MHCKECCEIAH.DCCGIKDBLPO(GHDLHHCFBJD).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.AACOAIMFPIK)
			{
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.FNAGFBBOBIG)
				{
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802046), CS_0024_003C_003E8__locals12.data.ODABMLGKIBL), null, (object o) =>
					{
						CS_0024_003C_003E8__locals12.ButtonClickedEvent(CS_0024_003C_003E8__locals12._003C_003E4__this);
					}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				else
				{
					CS_0024_003C_003E8__locals12.ButtonClickedEvent(CS_0024_003C_003E8__locals12._003C_003E4__this);
				}
			}
		};
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		FMPMGGOEFJK CS_0024_003C_003E8__locals4 = new FMPMGGOEFJK();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isSelected = JGOFOKFGDKI;
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.CJLGKBHIMCF.SetBool("Sel", CS_0024_003C_003E8__locals4.isSelected);
		});
	}
}
