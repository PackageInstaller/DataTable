using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DnaHumanoid_Byte
{
	public byte height;

	public byte headSize;

	public byte headWidth;

	public byte neckThickness;

	public byte armLength;

	public byte forearmLength;

	public byte armWidth;

	public byte forearmWidth;

	public byte handsSize;

	public byte feetSize;

	public byte legSeparation;

	public byte upperMuscle;

	public byte lowerMuscle;

	public byte upperWeight;

	public byte lowerWeight;

	public byte legsSize;

	public byte belly;

	public byte waist;

	public byte gluteusSize;

	public byte earsSize;

	public byte earsPosition;

	public byte earsRotation;

	public byte noseSize;

	public byte noseCurve;

	public byte noseWidth;

	public byte noseInclination;

	public byte nosePosition;

	public byte nosePronounced;

	public byte noseFlatten;

	public byte chinSize;

	public byte chinPronounced;

	public byte chinPosition;

	public byte mandibleSize;

	public byte jawsSize;

	public byte jawsPosition;

	public byte cheekSize;

	public byte cheekPosition;

	public byte lowCheekPronounced;

	public byte lowCheekPosition;

	public byte foreheadSize;

	public byte foreheadPosition;

	public byte lipsSize;

	public byte mouthSize;

	public byte eyeRotation;

	public byte eyeSize;

	public byte breastSize;

	public DnaHumanoid ToDna()
	{
		return new DnaHumanoid
		{
			height = (float)(int)height * (1f / 255f),
			headSize = (float)(int)headSize * (1f / 255f),
			headWidth = (float)(int)headWidth * (1f / 255f),
			neckThickness = (float)(int)neckThickness * (1f / 255f),
			armLength = (float)(int)armLength * (1f / 255f),
			forearmLength = (float)(int)forearmLength * (1f / 255f),
			armWidth = (float)(int)armWidth * (1f / 255f),
			forearmWidth = (float)(int)forearmWidth * (1f / 255f),
			handsSize = (float)(int)handsSize * (1f / 255f),
			feetSize = (float)(int)feetSize * (1f / 255f),
			legSeparation = (float)(int)legSeparation * (1f / 255f),
			upperMuscle = (float)(int)upperMuscle * (1f / 255f),
			lowerMuscle = (float)(int)lowerMuscle * (1f / 255f),
			upperWeight = (float)(int)upperWeight * (1f / 255f),
			lowerWeight = (float)(int)lowerWeight * (1f / 255f),
			legsSize = (float)(int)legsSize * (1f / 255f),
			belly = (float)(int)belly * (1f / 255f),
			waist = (float)(int)waist * (1f / 255f),
			gluteusSize = (float)(int)gluteusSize * (1f / 255f),
			earsSize = (float)(int)earsSize * (1f / 255f),
			earsPosition = (float)(int)earsPosition * (1f / 255f),
			earsRotation = (float)(int)earsRotation * (1f / 255f),
			noseSize = (float)(int)noseSize * (1f / 255f),
			noseCurve = (float)(int)noseCurve * (1f / 255f),
			noseWidth = (float)(int)noseWidth * (1f / 255f),
			noseInclination = (float)(int)noseInclination * (1f / 255f),
			nosePosition = (float)(int)nosePosition * (1f / 255f),
			nosePronounced = (float)(int)nosePronounced * (1f / 255f),
			noseFlatten = (float)(int)noseFlatten * (1f / 255f),
			chinSize = (float)(int)chinSize * (1f / 255f),
			chinPronounced = (float)(int)chinPronounced * (1f / 255f),
			chinPosition = (float)(int)chinPosition * (1f / 255f),
			mandibleSize = (float)(int)mandibleSize * (1f / 255f),
			jawsSize = (float)(int)jawsSize * (1f / 255f),
			jawsPosition = (float)(int)jawsPosition * (1f / 255f),
			cheekSize = (float)(int)cheekSize * (1f / 255f),
			cheekPosition = (float)(int)cheekPosition * (1f / 255f),
			lowCheekPronounced = (float)(int)lowCheekPronounced * (1f / 255f),
			lowCheekPosition = (float)(int)lowCheekPosition * (1f / 255f),
			foreheadSize = (float)(int)foreheadSize * (1f / 255f),
			foreheadPosition = (float)(int)foreheadPosition * (1f / 255f),
			lipsSize = (float)(int)lipsSize * (1f / 255f),
			mouthSize = (float)(int)mouthSize * (1f / 255f),
			eyeRotation = (float)(int)eyeRotation * (1f / 255f),
			eyeSize = (float)(int)eyeSize * (1f / 255f),
			breastSize = (float)(int)breastSize * (1f / 255f)
		};
	}

	public static DnaHumanoid_Byte FromDna(DnaHumanoid dna)
	{
		return new DnaHumanoid_Byte
		{
			height = (byte)(dna.height * 255f + 0.5f),
			headSize = (byte)(dna.headSize * 255f + 0.5f),
			headWidth = (byte)(dna.headWidth * 255f + 0.5f),
			neckThickness = (byte)(dna.neckThickness * 255f + 0.5f),
			armLength = (byte)(dna.armLength * 255f + 0.5f),
			forearmLength = (byte)(dna.forearmLength * 255f + 0.5f),
			armWidth = (byte)(dna.armWidth * 255f + 0.5f),
			forearmWidth = (byte)(dna.forearmWidth * 255f + 0.5f),
			handsSize = (byte)(dna.handsSize * 255f + 0.5f),
			feetSize = (byte)(dna.feetSize * 255f + 0.5f),
			legSeparation = (byte)(dna.legSeparation * 255f + 0.5f),
			upperMuscle = (byte)(dna.upperMuscle * 255f + 0.5f),
			lowerMuscle = (byte)(dna.lowerMuscle * 255f + 0.5f),
			upperWeight = (byte)(dna.upperWeight * 255f + 0.5f),
			lowerWeight = (byte)(dna.lowerWeight * 255f + 0.5f),
			legsSize = (byte)(dna.legsSize * 255f + 0.5f),
			belly = (byte)(dna.belly * 255f + 0.5f),
			waist = (byte)(dna.waist * 255f + 0.5f),
			gluteusSize = (byte)(dna.gluteusSize * 255f + 0.5f),
			earsSize = (byte)(dna.earsSize * 255f + 0.5f),
			earsPosition = (byte)(dna.earsPosition * 255f + 0.5f),
			earsRotation = (byte)(dna.earsRotation * 255f + 0.5f),
			noseSize = (byte)(dna.noseSize * 255f + 0.5f),
			noseCurve = (byte)(dna.noseCurve * 255f + 0.5f),
			noseWidth = (byte)(dna.noseWidth * 255f + 0.5f),
			noseInclination = (byte)(dna.noseInclination * 255f + 0.5f),
			nosePosition = (byte)(dna.nosePosition * 255f + 0.5f),
			nosePronounced = (byte)(dna.nosePronounced * 255f + 0.5f),
			noseFlatten = (byte)(dna.noseFlatten * 255f + 0.5f),
			chinSize = (byte)(dna.chinSize * 255f + 0.5f),
			chinPronounced = (byte)(dna.chinPronounced * 255f + 0.5f),
			chinPosition = (byte)(dna.chinPosition * 255f + 0.5f),
			mandibleSize = (byte)(dna.mandibleSize * 255f + 0.5f),
			jawsSize = (byte)(dna.jawsSize * 255f + 0.5f),
			jawsPosition = (byte)(dna.jawsPosition * 255f + 0.5f),
			cheekSize = (byte)(dna.cheekSize * 255f + 0.5f),
			cheekPosition = (byte)(dna.cheekPosition * 255f + 0.5f),
			lowCheekPronounced = (byte)(dna.lowCheekPronounced * 255f + 0.5f),
			lowCheekPosition = (byte)(dna.lowCheekPosition * 255f + 0.5f),
			foreheadSize = (byte)(dna.foreheadSize * 255f + 0.5f),
			foreheadPosition = (byte)(dna.foreheadPosition * 255f + 0.5f),
			lipsSize = (byte)(dna.lipsSize * 255f + 0.5f),
			mouthSize = (byte)(dna.mouthSize * 255f + 0.5f),
			eyeRotation = (byte)(dna.eyeRotation * 255f + 0.5f),
			eyeSize = (byte)(dna.eyeSize * 255f + 0.5f),
			breastSize = (byte)(dna.breastSize * 255f + 0.5f)
		};
	}
}
