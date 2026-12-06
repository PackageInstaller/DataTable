using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class MDNHINNPHLJ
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

	public static MDNHINNPHLJ EMCFBFHJMNJ(PlayableGraph GOCKCDLBLJJ, AnimationClip LPGLJLFKGKP, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		MDNHINNPHLJ mDNHINNPHLJ = new MDNHINNPHLJ();
		mDNHINNPHLJ.JJPJFHEJFGH = LPGLJLFKGKP;
		mDNHINNPHLJ.OPNBBGOMKMF = AnimationMixerPlayable.Create(GOCKCDLBLJJ, 2);
		mDNHINNPHLJ.OPNBBGOMKMF.SetSpeed(GMLNMKJCLGK);
		mDNHINNPHLJ.MPBPDGGLFNN = AnimationClipPlayable.Create(GOCKCDLBLJJ, mDNHINNPHLJ.JJPJFHEJFGH);
		if (!ABIFNFEAIOP)
		{
			mDNHINNPHLJ.MPBPDGGLFNN.SetDuration(LPGLJLFKGKP.length - 0.0001f);
		}
		mDNHINNPHLJ.OPNBBGOMKMF.ConnectInput(0, mDNHINNPHLJ.MPBPDGGLFNN, 0);
		mDNHINNPHLJ.OPNBBGOMKMF.SetInputWeight(0, 1f);
		return mDNHINNPHLJ;
	}

	public void AMFAPFFHDEB(AnimationMixerPlayable JHFLFLMPGDN)
	{
		int num = OPNBBGOMKMF.GetInputCount() - 1;
		OPNBBGOMKMF.DisconnectInput(num);
		OPNBBGOMKMF.ConnectInput(num, JHFLFLMPGDN, 0);
		OPNBBGOMKMF.SetInputWeight(num, 1f);
	}

	public MDNHINNPHLJ()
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
