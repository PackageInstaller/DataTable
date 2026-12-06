using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class DJLPFBILFJI
{
	[CompilerGenerated]
	private AnimationClip IOHAAPFJMJK__BackingField;

	[CompilerGenerated]
	private AnimationMixerPlayable DPBNJANGCBM__BackingField;

	[CompilerGenerated]
	private AnimationClipPlayable FBJMGFOEODL__BackingField;

	public AnimationClip JJPJFHEJFGH
	{
		[CompilerGenerated]
		get
		{
			return IOHAAPFJMJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOHAAPFJMJK__BackingField = value;
		}
	}

	public AnimationMixerPlayable OPNBBGOMKMF
	{
		[CompilerGenerated]
		get
		{
			return DPBNJANGCBM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPBNJANGCBM__BackingField = value;
		}
	}

	public AnimationClipPlayable MPBPDGGLFNN
	{
		[CompilerGenerated]
		get
		{
			return FBJMGFOEODL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBJMGFOEODL__BackingField = value;
		}
	}

	public static DJLPFBILFJI CFIFFOECECC(PlayableGraph GOCKCDLBLJJ, AnimationClip LPGLJLFKGKP, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		DJLPFBILFJI dJLPFBILFJI = new DJLPFBILFJI();
		dJLPFBILFJI.JJPJFHEJFGH = LPGLJLFKGKP;
		dJLPFBILFJI.OPNBBGOMKMF = AnimationMixerPlayable.Create(GOCKCDLBLJJ, 2);
		dJLPFBILFJI.OPNBBGOMKMF.SetSpeed(GMLNMKJCLGK);
		dJLPFBILFJI.MPBPDGGLFNN = AnimationClipPlayable.Create(GOCKCDLBLJJ, dJLPFBILFJI.JJPJFHEJFGH);
		if (!ABIFNFEAIOP)
		{
			dJLPFBILFJI.MPBPDGGLFNN.SetDuration(LPGLJLFKGKP.length - 0.0001f);
		}
		dJLPFBILFJI.OPNBBGOMKMF.ConnectInput(0, dJLPFBILFJI.MPBPDGGLFNN, 0);
		dJLPFBILFJI.OPNBBGOMKMF.SetInputWeight(0, 1f);
		return dJLPFBILFJI;
	}

	public DJLPFBILFJI()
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

	public void AMFAPFFHDEB(AnimationMixerPlayable JHFLFLMPGDN)
	{
		int num = OPNBBGOMKMF.GetInputCount() - 1;
		OPNBBGOMKMF.DisconnectInput(num);
		OPNBBGOMKMF.ConnectInput(num, JHFLFLMPGDN, 0);
		OPNBBGOMKMF.SetInputWeight(num, 1f);
	}
}
