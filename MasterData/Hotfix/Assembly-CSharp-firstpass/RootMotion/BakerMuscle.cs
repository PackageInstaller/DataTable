using System;
using UnityEngine;

namespace RootMotion;

[Serializable]
public class BakerMuscle
{
	public AnimationCurve curve;

	private int muscleIndex = -1;

	private string propertyName;

	public void NHGNJOCJHBF(float LMPKNNDBFFF)
	{
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, curve);
	}

	public void CPDHEJHBJCN(AnimationCurve PGOKBCDFBNF, float PPNMKJMCFHC)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid calli metadata token*/;
	}

	public void KIALEINBDPF(float LMPKNNDBFFF, float[] CCGAMLLMAID)
	{
		curve.AddKey(LMPKNNDBFFF, CCGAMLLMAID[muscleIndex]);
	}

	public void GGMBBFPLMHH()
	{
		curve = new AnimationCurve();
	}

	public BakerMuscle(int CLCLPKCGMOD)
	{
		muscleIndex = CLCLPKCGMOD;
		propertyName = OKBJACMFIBH(HumanTrait.MuscleName[CLCLPKCGMOD]);
		GGMBBFPLMHH();
	}

	private string OKBJACMFIBH(string OHGNCLJIIIE)
	{
		return OHGNCLJIIIE switch
		{
			"Left Index 1 Stretched" => "LeftHand.Index.1 Stretched", 
			"Left Index 2 Stretched" => "LeftHand.Index.2 Stretched", 
			"Left Index 3 Stretched" => "LeftHand.Index.3 Stretched", 
			"Left Middle 1 Stretched" => "LeftHand.Middle.1 Stretched", 
			"Left Middle 2 Stretched" => "LeftHand.Middle.2 Stretched", 
			"Left Middle 3 Stretched" => "LeftHand.Middle.3 Stretched", 
			"Left Ring 1 Stretched" => "LeftHand.Ring.1 Stretched", 
			"Left Ring 2 Stretched" => "LeftHand.Ring.2 Stretched", 
			"Left Ring 3 Stretched" => "LeftHand.Ring.3 Stretched", 
			"Left Little 1 Stretched" => "LeftHand.Little.1 Stretched", 
			"Left Little 2 Stretched" => "LeftHand.Little.2 Stretched", 
			"Left Little 3 Stretched" => "LeftHand.Little.3 Stretched", 
			"Left Thumb 1 Stretched" => "LeftHand.Thumb.1 Stretched", 
			"Left Thumb 2 Stretched" => "LeftHand.Thumb.2 Stretched", 
			"Left Thumb 3 Stretched" => "LeftHand.Thumb.3 Stretched", 
			"Left Index Spread" => "LeftHand.Index.Spread", 
			"Left Middle Spread" => "LeftHand.Middle.Spread", 
			"Left Ring Spread" => "LeftHand.Ring.Spread", 
			"Left Little Spread" => "LeftHand.Little.Spread", 
			"Left Thumb Spread" => "LeftHand.Thumb.Spread", 
			"Right Index 1 Stretched" => "RightHand.Index.1 Stretched", 
			"Right Index 2 Stretched" => "RightHand.Index.2 Stretched", 
			"Right Index 3 Stretched" => "RightHand.Index.3 Stretched", 
			"Right Middle 1 Stretched" => "RightHand.Middle.1 Stretched", 
			"Right Middle 2 Stretched" => "RightHand.Middle.2 Stretched", 
			"Right Middle 3 Stretched" => "RightHand.Middle.3 Stretched", 
			"Right Ring 1 Stretched" => "RightHand.Ring.1 Stretched", 
			"Right Ring 2 Stretched" => "RightHand.Ring.2 Stretched", 
			"Right Ring 3 Stretched" => "RightHand.Ring.3 Stretched", 
			"Right Little 1 Stretched" => "RightHand.Little.1 Stretched", 
			"Right Little 2 Stretched" => "RightHand.Little.2 Stretched", 
			"Right Little 3 Stretched" => "RightHand.Little.3 Stretched", 
			"Right Thumb 1 Stretched" => "RightHand.Thumb.1 Stretched", 
			"Right Thumb 2 Stretched" => "RightHand.Thumb.2 Stretched", 
			"Right Thumb 3 Stretched" => "RightHand.Thumb.3 Stretched", 
			"Right Index Spread" => "RightHand.Index.Spread", 
			"Right Middle Spread" => "RightHand.Middle.Spread", 
			"Right Ring Spread" => "RightHand.Ring.Spread", 
			"Right Little Spread" => "RightHand.Little.Spread", 
			"Right Thumb Spread" => "RightHand.Thumb.Spread", 
			_ => OHGNCLJIIIE, 
		};
	}

	public void KNDBODFEIIN(ref AnimationClip LPGLJLFKGKP, float IENKNKINHHF, float NEPPKHINCCJ)
	{
		CPDHEJHBJCN(curve, NEPPKHINCCJ);
		DAHLNGAMNNK.BPHLIBFGNND(curve, IENKNKINHHF);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), propertyName, curve);
	}
}
