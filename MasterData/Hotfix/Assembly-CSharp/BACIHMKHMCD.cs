using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class BACIHMKHMCD : DBNIBECPPNB
{
	[CompilerGenerated]
	private sealed class FABOMJMNCHC
	{
		public BACIHMKHMCD _003C_003E4__this;

		public AJEOHJPDOEO mNewView;

		public Action<object> _003C_003E9__3;

		public FABOMJMNCHC()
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

		internal void BIIOFMLFOAO(object o)
		{
			_003C_003E4__this.CGECMKLPJAO();
		}

		internal void ENIIMKHADLE(GameObject go)
		{
			_003C_003E4__this.LFPHBCLMCHF(go, _003C_003E4__this.JPCDKDEOKMG.HNPMAKOFEGO, _003C_003E4__this.JPCDKDEOKMG.NOLJEJIHLME);
		}

		internal void IGMJNNJAEFB(object mObj)
		{
			_003C_003E4__this.MHEEICBDOEE();
		}

		internal void JKGIENFBGPH(object o)
		{
			if (_003C_003E4__this.HKHNLOMKDMN != null)
			{
				mNewView.EOBHELMIIEL.Play("FadeOut");
			}
			_003C_003E4__this.OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object mObj) =>
			{
				_003C_003E4__this.MHEEICBDOEE();
			});
		}
	}

	private AJKNCHEJGEA LHOHBODNCDL;

	private AJKNCHEJGEA OPGNFJILAEI;

	private AJKNCHEJGEA MDGPODGNAPE;

	private float PHFKJNPCCLM;

	public BACIHMKHMCD(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void MHEEICBDOEE()
	{
		PDOCNHDPILG.KPNIDJLLIDL.Dequeue();
		base.MHEEICBDOEE();
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
		}
		if (OPGNFJILAEI != null)
		{
			OPGNFJILAEI.OFCHJEBIIKP();
		}
		if (MDGPODGNAPE != null)
		{
			MDGPODGNAPE.OFCHJEBIIKP();
		}
		if (PDOCNHDPILG.DGPEIBGGMKG.Count > 0)
		{
			KGMAHEHMOFI kGMAHEHMOFI = PDOCNHDPILG.DGPEIBGGMKG.Dequeue();
			kGMAHEHMOFI.BCHALHMDDGC();
			PDOCNHDPILG.KPNIDJLLIDL.Enqueue(kGMAHEHMOFI);
		}
	}

	private void CGECMKLPJAO()
	{
		float fillAmount = ((float)(LKPKEOCIFAI.HJEOEEHIBHG.GJIAIJBNEHK / 1000) - (Time.realtimeSinceStartup - PHFKJNPCCLM)) / (float)(LKPKEOCIFAI.HJEOEEHIBHG.GJIAIJBNEHK / 1000);
		(JHCEICKGPPH as AJEOHJPDOEO).ACEALHJNGFB.FillAmount = fillAmount;
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/Btn_AssistQuestTipItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.HMELEIMAOLA.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		_ = HKHNLOMKDMN.GetComponent<Animator>() != null;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	public override void BCHALHMDDGC()
	{
		FABOMJMNCHC CS_0024_003C_003E8__locals11 = new FABOMJMNCHC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		AJEOHJPDOEO aJEOHJPDOEO = (AJEOHJPDOEO)(JHCEICKGPPH = new AJEOHJPDOEO(HKHNLOMKDMN));
		PHFKJNPCCLM = Time.realtimeSinceStartup;
		EventTriggerListener.GMBACJEEACH(aJEOHJPDOEO.LGIJLGKEHGO.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.LFPHBCLMCHF(go, CS_0024_003C_003E8__locals11._003C_003E4__this.JPCDKDEOKMG.HNPMAKOFEGO, CS_0024_003C_003E8__locals11._003C_003E4__this.JPCDKDEOKMG.NOLJEJIHLME);
		};
		CS_0024_003C_003E8__locals11.mNewView = JHCEICKGPPH as AJEOHJPDOEO;
		CS_0024_003C_003E8__locals11.mNewView.EOBHELMIIEL.Play("Ani_Btn_AssistQuestTipItem_FadeIn");
		LCMOMCEOIIA = DOTween.Sequence();
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LKPKEOCIFAI.HJEOEEHIBHG.GJIAIJBNEHK / 1000, (object o) =>
		{
			if (CS_0024_003C_003E8__locals11._003C_003E4__this.HKHNLOMKDMN != null)
			{
				CS_0024_003C_003E8__locals11.mNewView.EOBHELMIIEL.Play("FadeOut");
			}
			CS_0024_003C_003E8__locals11._003C_003E4__this.OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object mObj) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.MHEEICBDOEE();
			});
		});
		MDGPODGNAPE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object o) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.CGECMKLPJAO();
		}, null, (int)(LKPKEOCIFAI.HJEOEEHIBHG.GJIAIJBNEHK / 1000 * 100));
	}

	private void LFPHBCLMCHF(GameObject PJIBLJBPEAO, ulong HNPMAKOFEGO, FBJLNPJIBGI NOLJEJIHLME)
	{
		MHEEICBDOEE();
	}
}
