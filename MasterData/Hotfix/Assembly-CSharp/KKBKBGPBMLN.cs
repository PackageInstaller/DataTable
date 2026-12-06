using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKBKBGPBMLN
{
	[CompilerGenerated]
	private sealed class IKHHDGCBCLA
	{
		public KKBKBGPBMLN _003C_003E4__this;

		public float prevValue;

		public float curValue;

		public IKHHDGCBCLA()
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

		internal void CCAKFAMJPHG()
		{
			_003C_003E4__this.HMNPECJMOEG = false;
			_003C_003E4__this.JMIFMGJCBAB.fillAmount = prevValue / _003C_003E4__this.KKOANBIKLEC;
			_003C_003E4__this.PFLMIFILLCD.fillAmount = curValue / _003C_003E4__this.KKOANBIKLEC;
		}
	}

	public DOJMNCEFIOO AHIJDPKOADO;

	public DOJMNCEFIOO JPCDKDEOKMG;

	public Tweener JKDHMLPABHJ;

	private bool HMNPECJMOEG;

	private float IMBDBDFDNLH;

	private float KKOANBIKLEC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFHMNOFIMMK;

	private Text OENFDEDINON;

	private Text KBAMJELDNKL;

	private Text ICLEAFNFECN;

	private RectTransform ILEALPJDFJJ;

	private RectTransform DDBLLOFGCNN;

	private Image PFLMIFILLCD;

	private Image JMIFMGJCBAB;

	private Animator KNLOEPNJDIK;

	public void PPBNDMKAJEI(int ABLMEECPNBD, int GMOBBPEAJFL)
	{
		KNLOEPNJDIK.ResetTrigger("LvUp");
		KNLOEPNJDIK.SetTrigger("LvUp");
		IJMKEAAFKMG.MPOKJAPNIEC(KBAMJELDNKL, ABLMEECPNBD, GMOBBPEAJFL, 0.5f, null, 0.3f);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BFHMNOFIMMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrName");
		OENFDEDINON = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNum");
		KBAMJELDNKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNumBefore");
		ICLEAFNFECN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNumNow");
		ILEALPJDFJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowRoot");
		DDBLLOFGCNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiffRoot");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		JMIFMGJCBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBefore");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public KKBKBGPBMLN(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		CABFAEFNFJI((!(BPNAMLNEDMJ == null)) ? BPNAMLNEDMJ : Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem, NMMILDIJDLE, worldPositionStays: false));
	}

	public void FNJCMIIMDGP(float GACAPDGGFPB, float ODDJFLOFBKC)
	{
		Image pFLMIFILLCD = PFLMIFILLCD;
		float aBLMEECPNBD = GACAPDGGFPB / KKOANBIKLEC;
		float aAOAAJLAKPK = ODDJFLOFBKC / KKOANBIKLEC;
		if (AHIJDPKOADO.PEHPKKFOKGN == 2)
		{
			KBAMJELDNKL.text = HNFHDGIOPMF(GACAPDGGFPB);
			ICLEAFNFECN.text = HNFHDGIOPMF(ODDJFLOFBKC);
		}
		else
		{
			KBAMJELDNKL.text = GACAPDGGFPB.ToString();
			ICLEAFNFECN.text = ODDJFLOFBKC.ToString();
		}
		if (JKDHMLPABHJ != null)
		{
			UITweenManager.KIGGLBFMIML(JKDHMLPABHJ);
		}
		JKDHMLPABHJ = UITweenManager.IHLDOMCGNIF(pFLMIFILLCD, aBLMEECPNBD, aAOAAJLAKPK, 0.5f);
	}

	public void HMDCFFBDPMH(DOJMNCEFIOO DMLAAAJAFLL, float GACAPDGGFPB, float ODDJFLOFBKC, bool ICMIEHAKDDN = false, bool KNHKAKCNMEK = false)
	{
		IKHHDGCBCLA CS_0024_003C_003E8__locals19 = new IKHHDGCBCLA();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.prevValue = GACAPDGGFPB;
		CS_0024_003C_003E8__locals19.curValue = ODDJFLOFBKC;
		if (HMNPECJMOEG && !KNHKAKCNMEK)
		{
			return;
		}
		if (DMLAAAJAFLL == null)
		{
			DMLAAAJAFLL = AHIJDPKOADO;
		}
		else
		{
			AHIJDPKOADO = DMLAAAJAFLL;
			JPCDKDEOKMG = DMLAAAJAFLL;
		}
		KBAMJELDNKL.color = KOHOOBALENF.NAMEBMBPBOC.PKJAFLNHDMA;
		if (CS_0024_003C_003E8__locals19.curValue >= KKOANBIKLEC)
		{
			ICLEAFNFECN.color = KOHOOBALENF.NAMEBMBPBOC.FLGJDBEJJJG;
		}
		else
		{
			ICLEAFNFECN.color = KOHOOBALENF.NAMEBMBPBOC.PFFBANLKLAO;
		}
		BFHMNOFIMMK.text = AHIJDPKOADO.JNBNDPLPCHO.EFBNCCHMFCE;
		float cONEILLICCH = CS_0024_003C_003E8__locals19.prevValue / KKOANBIKLEC;
		float jCECOLIPJCB = CS_0024_003C_003E8__locals19.curValue / KKOANBIKLEC;
		if (ICMIEHAKDDN)
		{
			HMNPECJMOEG = true;
			CCLEOMEILMB.DOOHKINKCBK(JMIFMGJCBAB, PFLMIFILLCD, cONEILLICCH, jCECOLIPJCB, 0.5f, null, () =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.HMNPECJMOEG = false;
				CS_0024_003C_003E8__locals19._003C_003E4__this.JMIFMGJCBAB.fillAmount = CS_0024_003C_003E8__locals19.prevValue / CS_0024_003C_003E8__locals19._003C_003E4__this.KKOANBIKLEC;
				CS_0024_003C_003E8__locals19._003C_003E4__this.PFLMIFILLCD.fillAmount = CS_0024_003C_003E8__locals19.curValue / CS_0024_003C_003E8__locals19._003C_003E4__this.KKOANBIKLEC;
			});
		}
		else
		{
			JMIFMGJCBAB.fillAmount = CS_0024_003C_003E8__locals19.prevValue / KKOANBIKLEC;
			PFLMIFILLCD.fillAmount = CS_0024_003C_003E8__locals19.curValue / KKOANBIKLEC;
		}
		if (AHIJDPKOADO.PEHPKKFOKGN == 2)
		{
			KBAMJELDNKL.text = HNFHDGIOPMF(CS_0024_003C_003E8__locals19.prevValue);
			ICLEAFNFECN.text = HNFHDGIOPMF(CS_0024_003C_003E8__locals19.curValue);
		}
		else
		{
			KBAMJELDNKL.text = CS_0024_003C_003E8__locals19.prevValue.ToString();
			ICLEAFNFECN.text = CS_0024_003C_003E8__locals19.curValue.ToString();
		}
		DDBLLOFGCNN.KJKHOEOBEPE(JLDANEKNAAH: true);
		ILEALPJDFJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PKBKGFGNFBL(DOJMNCEFIOO DMLAAAJAFLL, float IMBDBDFDNLH = 0f, float KKOANBIKLEC = 0f, bool CJDKLCLCPBF = false)
	{
		if (DMLAAAJAFLL != null)
		{
			AHIJDPKOADO = DMLAAAJAFLL;
			JPCDKDEOKMG = DMLAAAJAFLL;
			this.IMBDBDFDNLH = IMBDBDFDNLH;
			this.KKOANBIKLEC = KKOANBIKLEC;
			BFHMNOFIMMK.text = DMLAAAJAFLL.JNBNDPLPCHO.EFBNCCHMFCE;
			float fillAmount = IMBDBDFDNLH / KKOANBIKLEC;
			string text = IMBDBDFDNLH.ToString();
			if (AHIJDPKOADO.PEHPKKFOKGN == 2)
			{
				text = HNFHDGIOPMF(IMBDBDFDNLH);
			}
			OENFDEDINON.text = text;
			KBAMJELDNKL.text = text;
			ICLEAFNFECN.text = text;
			JMIFMGJCBAB.fillAmount = fillAmount;
			if (IMBDBDFDNLH >= this.KKOANBIKLEC)
			{
				OENFDEDINON.color = KOHOOBALENF.NAMEBMBPBOC.FLGJDBEJJJG;
				PFLMIFILLCD.fillAmount = 0f;
			}
			else
			{
				OENFDEDINON.color = KOHOOBALENF.NAMEBMBPBOC.PKJAFLNHDMA;
			}
			IIOABMACGMK.gameObject.SetActive(value: true);
			DDBLLOFGCNN.KJKHOEOBEPE(JLDANEKNAAH: false);
			ILEALPJDFJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			AHIJDPKOADO = null;
			JPCDKDEOKMG = null;
			IIOABMACGMK.gameObject.SetActive(value: false);
		}
	}

	public void MKPEHCOCCNC(bool HAGLNLAFGNA)
	{
		DDBLLOFGCNN.KJKHOEOBEPE(HAGLNLAFGNA);
		ILEALPJDFJJ.KJKHOEOBEPE(!HAGLNLAFGNA);
	}

	public string HNFHDGIOPMF(float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 10f;
		IMBDBDFDNLH = Mathf.Floor(IMBDBDFDNLH * 10f + 0.5f) / 10f;
		return IMBDBDFDNLH + "%";
	}

	public void BAFBJLKEOIG()
	{
		PFLMIFILLCD.fillAmount = JMIFMGJCBAB.fillAmount;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
