using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CAGHLJLLCAI : DBOOHNKJMPC
{
	[CompilerGenerated]
	private sealed class LFOEPEHKOOF
	{
		public float endPercent;

		public float startPercent;

		public CAGHLJLLCAI _003C_003E4__this;

		public LFOEPEHKOOF()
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

		internal float AKFJOHNENPH()
		{
			return startPercent;
		}

		internal void OHCBCDANDFJ()
		{
			_003C_003E4__this.JAGHCMICCCJ.FillAmount = endPercent;
			_003C_003E4__this.JLGDEDMNIHP.FillAmount = startPercent;
		}
	}

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Text ALECGJNLLNK;

	public SmoothMask JLGDEDMNIHP;

	public SmoothMask JAGHCMICCCJ;

	public Animator KNLOEPNJDIK;

	private AJKNCHEJGEA MOANDGMOFNN;

	private static string OEOPOOAEGPL = "+{0}";

	private int PPPGIIOMEMG;

	private int FMLENLIPJEG;

	private Sequence BHLDFIGIMBM;

	private static int LECKKOBJBPK = Animator.StringToHash("FadeOut");

	public void POCADIOFKLJ(int CONEILLICCH, int JCECOLIPJCB)
	{
		ALECGJNLLNK.text = string.Format(OEOPOOAEGPL, JCECOLIPJCB - CONEILLICCH);
		CHGMEKGLDAP(CONEILLICCH, JCECOLIPJCB);
		BHLDFIGIMBM = DOTween.Sequence();
		for (int i = PPPGIIOMEMG; i <= FMLENLIPJEG; i++)
		{
			LFOEPEHKOOF CS_0024_003C_003E8__locals13 = new LFOEPEHKOOF();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			int num = HBEEJJKECDM(i);
			int num2 = HBEEJJKECDM(i - 1);
			CS_0024_003C_003E8__locals13.endPercent = 1f;
			CS_0024_003C_003E8__locals13.startPercent = 0f;
			float num3 = 0f;
			if (JCECOLIPJCB < num)
			{
				CS_0024_003C_003E8__locals13.endPercent = 1f * (float)(JCECOLIPJCB - num2) / (1f * (float)(num - num2));
			}
			if (PPPGIIOMEMG == i)
			{
				CS_0024_003C_003E8__locals13.startPercent = 1f * (float)(CONEILLICCH - num2) / (1f * (float)(num - num2));
			}
			num3 = 1.5f * ((float)(num - num2) * (CS_0024_003C_003E8__locals13.endPercent - CS_0024_003C_003E8__locals13.startPercent)) / (1f * (float)(JCECOLIPJCB - CONEILLICCH));
			BHLDFIGIMBM.OABHLFCLLAJ(() =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.JAGHCMICCCJ.FillAmount = CS_0024_003C_003E8__locals13.endPercent;
				CS_0024_003C_003E8__locals13._003C_003E4__this.JLGDEDMNIHP.FillAmount = CS_0024_003C_003E8__locals13.startPercent;
			}, 0f);
			BHLDFIGIMBM.Append(DOTween.To(() => CS_0024_003C_003E8__locals13.startPercent, (float MDLJCPCEJCM) =>
			{
				JLGDEDMNIHP.FillAmount = MDLJCPCEJCM;
			}, CS_0024_003C_003E8__locals13.endPercent, num3));
		}
		BHLDFIGIMBM.Play();
	}

	public void CHGMEKGLDAP(int CONEILLICCH, int JCECOLIPJCB)
	{
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(Singleton<LMAIIFAKIDH>.Instance.HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(dataById.KIAHDDCCKFI).BJHIGAPDGBP;
		int count = repeatedField.Count;
		PPPGIIOMEMG = (FMLENLIPJEG = 1);
		for (int i = 1; i < count; i++)
		{
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(repeatedField[i - 1]);
			CILOMMIAMEI dataById3 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(repeatedField[i]);
			if (CONEILLICCH >= dataById2.CFPDINLKEEA && CONEILLICCH < dataById3.CFPDINLKEEA)
			{
				PPPGIIOMEMG = i;
			}
			if (JCECOLIPJCB >= dataById2.CFPDINLKEEA && JCECOLIPJCB < dataById3.CFPDINLKEEA)
			{
				FMLENLIPJEG = i;
			}
		}
	}

	public void MKMMHBMJNEE()
	{
		KNLOEPNJDIK.SetTrigger(LECKKOBJBPK);
	}

	public void OFCHJEBIIKP()
	{
		if (BHLDFIGIMBM != null)
		{
			BHLDFIGIMBM.Kill();
			BHLDFIGIMBM = null;
		}
	}

	[CompilerGenerated]
	private void CGDIGBGPFMG(float MDLJCPCEJCM)
	{
		JLGDEDMNIHP.FillAmount = MDLJCPCEJCM;
	}

	public int HBEEJJKECDM(int FMDDONDECMJ)
	{
		if (FMDDONDECMJ < 1)
		{
			return 0;
		}
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(Singleton<LMAIIFAKIDH>.Instance.HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(dataById.KIAHDDCCKFI).BJHIGAPDGBP;
		return (int)LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(repeatedField[FMDDONDECMJ]).CFPDINLKEEA;
	}

	public CAGHLJLLCAI(GameObject MLJDJMHELDN)
		: base(MLJDJMHELDN)
	{
	}

	public override void BECGLGNGOJH()
	{
		IIOABMACGMK = GLBFMEOGCKC;
		EBPOFLJGDIC = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JLGDEDMNIHP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		JAGHCMICCCJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpAddBar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		if (BHLDFIGIMBM != null)
		{
			BHLDFIGIMBM.Kill();
			BHLDFIGIMBM = null;
		}
	}
}
