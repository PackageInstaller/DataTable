using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHDOPEAIEHM : DBNIBECPPNB
{
	[CompilerGenerated]
	private sealed class HHPOCNLJNGB
	{
		public LuaBindingNew luaBind;

		public MHDOPEAIEHM _003C_003E4__this;

		public Vector2 currPos;

		public float parentWidth;

		public RectTransform rectTrans;

		public Action<object> _003C_003E9__2;

		internal void BIIOFMLFOAO(object o2)
		{
			LoggerHelper.Info("热更Tip结束+ " + _003C_003E4__this.JPCDKDEOKMG.ENMNKBIPHDM);
			_003C_003E4__this.IGMJLLLLIGG();
		}

		internal void ENIIMKHADLE(object o)
		{
			luaBind.GMBACJEEACH<Animator>("mAnimator").SetTrigger("FadeOut");
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object obj) =>
			{
				LoggerHelper.Info("热更Tip结束+ " + _003C_003E4__this.JPCDKDEOKMG.ENMNKBIPHDM);
				_003C_003E4__this.IGMJLLLLIGG();
			});
		}

		public HHPOCNLJNGB()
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

		internal void JKGIENFBGPH(object o)
		{
			currPos.x -= 2f;
			if (currPos.x < 0f - parentWidth - rectTrans.rect.width)
			{
				currPos = Vector2.zero;
			}
			rectTrans.anchoredPosition = currPos;
		}
	}

	private AJKNCHEJGEA BFPELLHLGIE;

	private AJKNCHEJGEA MOONEAJFLJC;

	public override void BCHALHMDDGC()
	{
		HHPOCNLJNGB CS_0024_003C_003E8__locals19 = new HHPOCNLJNGB();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		LoggerHelper.Info("热更Tip弹出+ " + JPCDKDEOKMG.ENMNKBIPHDM);
		CS_0024_003C_003E8__locals19.luaBind = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
		Text text = CS_0024_003C_003E8__locals19.luaBind.GMBACJEEACH<Text>("mText");
		text.text = JPCDKDEOKMG.ENMNKBIPHDM;
		CS_0024_003C_003E8__locals19.currPos = Vector2.zero;
		CS_0024_003C_003E8__locals19.rectTrans = text.GetComponent<RectTransform>();
		CS_0024_003C_003E8__locals19.rectTrans.anchoredPosition = CS_0024_003C_003E8__locals19.currPos;
		CS_0024_003C_003E8__locals19.parentWidth = CS_0024_003C_003E8__locals19.rectTrans.parent.GetComponent<RectTransform>().rect.width;
		MOONEAJFLJC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(60f, (object o) =>
		{
			CS_0024_003C_003E8__locals19.luaBind.GMBACJEEACH<Animator>("mAnimator").SetTrigger("FadeOut");
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object obj) =>
			{
				LoggerHelper.Info("热更Tip结束+ " + CS_0024_003C_003E8__locals19._003C_003E4__this.JPCDKDEOKMG.ENMNKBIPHDM);
				CS_0024_003C_003E8__locals19._003C_003E4__this.IGMJLLLLIGG();
			});
		});
		BFPELLHLGIE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.033f, (object o) =>
		{
			CS_0024_003C_003E8__locals19.currPos.x -= 2f;
			if (CS_0024_003C_003E8__locals19.currPos.x < 0f - CS_0024_003C_003E8__locals19.parentWidth - CS_0024_003C_003E8__locals19.rectTrans.rect.width)
			{
				CS_0024_003C_003E8__locals19.currPos = Vector2.zero;
			}
			CS_0024_003C_003E8__locals19.rectTrans.anchoredPosition = CS_0024_003C_003E8__locals19.currPos;
		}, null, -1);
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MOONEAJFLJC?.OFCHJEBIIKP();
		BFPELLHLGIE?.OFCHJEBIIKP();
		BFPELLHLGIE = null;
		MOONEAJFLJC = null;
	}

	public MHDOPEAIEHM(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/HotUpdateTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.localPosition = Vector3.zero;
		component.sizeDelta = Vector2.zero;
	}
}
