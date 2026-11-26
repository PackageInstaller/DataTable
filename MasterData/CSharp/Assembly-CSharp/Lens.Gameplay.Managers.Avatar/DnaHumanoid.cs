using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DnaHumanoid : Dna
{
	public float height = 0.5f;

	public float headSize = 0.5f;

	public float headWidth = 0.5f;

	public float neckThickness = 0.5f;

	public float armLength = 0.5f;

	public float forearmLength = 0.5f;

	public float armWidth = 0.5f;

	public float forearmWidth = 0.5f;

	public float handsSize = 0.5f;

	public float feetSize = 0.5f;

	public float legSeparation = 0.5f;

	public float upperMuscle = 0.5f;

	public float lowerMuscle = 0.5f;

	public float upperWeight = 0.5f;

	public float lowerWeight = 0.5f;

	public float legsSize = 0.5f;

	public float belly = 0.5f;

	public float waist = 0.5f;

	public float gluteusSize = 0.5f;

	public float earsSize = 0.5f;

	public float earsPosition = 0.5f;

	public float earsRotation = 0.5f;

	public float noseSize = 0.5f;

	public float noseCurve = 0.5f;

	public float noseWidth = 0.5f;

	public float noseInclination = 0.5f;

	public float nosePosition = 0.5f;

	public float nosePronounced = 0.5f;

	public float noseFlatten = 0.5f;

	public float chinSize = 0.5f;

	public float chinPronounced = 0.5f;

	public float chinPosition = 0.5f;

	public float mandibleSize = 0.5f;

	public float jawsSize = 0.5f;

	public float jawsPosition = 0.5f;

	public float cheekSize = 0.5f;

	public float cheekPosition = 0.5f;

	public float lowCheekPronounced = 0.5f;

	public float lowCheekPosition = 0.5f;

	public float foreheadSize = 0.5f;

	public float foreheadPosition = 0.5f;

	public float lipsSize = 0.5f;

	public float mouthSize = 0.5f;

	public float eyeRotation = 0.5f;

	public float eyeSize = 0.5f;

	public float breastSize = 0.5f;

	public override int Count => 46;

	public override float[] Values
	{
		get
		{
			return new float[46]
			{
				height, headSize, headWidth, neckThickness, armLength, forearmLength, armWidth, forearmWidth, handsSize, feetSize,
				legSeparation, upperMuscle, lowerMuscle, upperWeight, lowerWeight, legsSize, belly, waist, gluteusSize, earsSize,
				earsPosition, earsRotation, noseSize, noseCurve, noseWidth, noseInclination, nosePosition, nosePronounced, noseFlatten, chinSize,
				chinPronounced, chinPosition, mandibleSize, jawsSize, jawsPosition, cheekSize, cheekPosition, lowCheekPronounced, lowCheekPosition, foreheadSize,
				foreheadPosition, lipsSize, mouthSize, eyeRotation, eyeSize, breastSize
			};
		}
		set
		{
			height = value[0];
			headSize = value[1];
			headWidth = value[2];
			neckThickness = value[3];
			armLength = value[4];
			forearmLength = value[5];
			armWidth = value[6];
			forearmWidth = value[7];
			handsSize = value[8];
			feetSize = value[9];
			legSeparation = value[10];
			upperMuscle = value[11];
			lowerMuscle = value[12];
			upperWeight = value[13];
			lowerWeight = value[14];
			legsSize = value[15];
			belly = value[16];
			waist = value[17];
			gluteusSize = value[18];
			earsSize = value[19];
			earsPosition = value[20];
			earsRotation = value[21];
			noseSize = value[22];
			noseCurve = value[23];
			noseWidth = value[24];
			noseInclination = value[25];
			nosePosition = value[26];
			nosePronounced = value[27];
			noseFlatten = value[28];
			chinSize = value[29];
			chinPronounced = value[30];
			chinPosition = value[31];
			mandibleSize = value[32];
			jawsSize = value[33];
			jawsPosition = value[34];
			cheekSize = value[35];
			cheekPosition = value[36];
			lowCheekPronounced = value[37];
			lowCheekPosition = value[38];
			foreheadSize = value[39];
			foreheadPosition = value[40];
			lipsSize = value[41];
			mouthSize = value[42];
			eyeRotation = value[43];
			eyeSize = value[44];
			breastSize = value[45];
		}
	}

	public override string[] Names => GetNames();

	public override float GetValue(int idx)
	{
		return idx switch
		{
			0 => height, 
			1 => headSize, 
			2 => headWidth, 
			3 => neckThickness, 
			4 => armLength, 
			5 => forearmLength, 
			6 => armWidth, 
			7 => forearmWidth, 
			8 => handsSize, 
			9 => feetSize, 
			10 => legSeparation, 
			11 => upperMuscle, 
			12 => lowerMuscle, 
			13 => upperWeight, 
			14 => lowerWeight, 
			15 => legsSize, 
			16 => belly, 
			17 => waist, 
			18 => gluteusSize, 
			19 => earsSize, 
			20 => earsPosition, 
			21 => earsRotation, 
			22 => noseSize, 
			23 => noseCurve, 
			24 => noseWidth, 
			25 => noseInclination, 
			26 => nosePosition, 
			27 => nosePronounced, 
			28 => noseFlatten, 
			29 => chinSize, 
			30 => chinPronounced, 
			31 => chinPosition, 
			32 => mandibleSize, 
			33 => jawsSize, 
			34 => jawsPosition, 
			35 => cheekSize, 
			36 => cheekPosition, 
			37 => lowCheekPronounced, 
			38 => lowCheekPosition, 
			39 => foreheadSize, 
			40 => foreheadPosition, 
			41 => lipsSize, 
			42 => mouthSize, 
			43 => eyeRotation, 
			44 => eyeSize, 
			45 => breastSize, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public override void SetValue(int idx, float value)
	{
		switch (idx)
		{
		case 0:
			height = value;
			break;
		case 1:
			headSize = value;
			break;
		case 2:
			headWidth = value;
			break;
		case 3:
			neckThickness = value;
			break;
		case 4:
			armLength = value;
			break;
		case 5:
			forearmLength = value;
			break;
		case 6:
			armWidth = value;
			break;
		case 7:
			forearmWidth = value;
			break;
		case 8:
			handsSize = value;
			break;
		case 9:
			feetSize = value;
			break;
		case 10:
			legSeparation = value;
			break;
		case 11:
			upperMuscle = value;
			break;
		case 12:
			lowerMuscle = value;
			break;
		case 13:
			upperWeight = value;
			break;
		case 14:
			lowerWeight = value;
			break;
		case 15:
			legsSize = value;
			break;
		case 16:
			belly = value;
			break;
		case 17:
			waist = value;
			break;
		case 18:
			gluteusSize = value;
			break;
		case 19:
			earsSize = value;
			break;
		case 20:
			earsPosition = value;
			break;
		case 21:
			earsRotation = value;
			break;
		case 22:
			noseSize = value;
			break;
		case 23:
			noseCurve = value;
			break;
		case 24:
			noseWidth = value;
			break;
		case 25:
			noseInclination = value;
			break;
		case 26:
			nosePosition = value;
			break;
		case 27:
			nosePronounced = value;
			break;
		case 28:
			noseFlatten = value;
			break;
		case 29:
			chinSize = value;
			break;
		case 30:
			chinPronounced = value;
			break;
		case 31:
			chinPosition = value;
			break;
		case 32:
			mandibleSize = value;
			break;
		case 33:
			jawsSize = value;
			break;
		case 34:
			jawsPosition = value;
			break;
		case 35:
			cheekSize = value;
			break;
		case 36:
			cheekPosition = value;
			break;
		case 37:
			lowCheekPronounced = value;
			break;
		case 38:
			lowCheekPosition = value;
			break;
		case 39:
			foreheadSize = value;
			break;
		case 40:
			foreheadPosition = value;
			break;
		case 41:
			lipsSize = value;
			break;
		case 42:
			mouthSize = value;
			break;
		case 43:
			eyeRotation = value;
			break;
		case 44:
			eyeSize = value;
			break;
		case 45:
			breastSize = value;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public static string[] GetNames()
	{
		return new string[46]
		{
			"height", "headSize", "headWidth", "neckThickness", "armLength", "forearmLength", "armWidth", "forearmWidth", "handsSize", "feetSize",
			"legSeparation", "upperMuscle", "lowerMuscle", "upperWeight", "lowerWeight", "legsSize", "belly", "waist", "gluteusSize", "earsSize",
			"earsPosition", "earsRotation", "noseSize", "noseCurve", "noseWidth", "noseInclination", "nosePosition", "nosePronounced", "noseFlatten", "chinSize",
			"chinPronounced", "chinPosition", "mandibleSize", "jawsSize", "jawsPosition", "cheekSize", "cheekPosition", "lowCheekPronounced", "lowCheekPosition", "foreheadSize",
			"foreheadPosition", "lipsSize", "mouthSize", "eyeRotation", "eyeSize", "breastSize"
		};
	}

	public static DnaHumanoid LoadInstance(string data)
	{
		return JsonUtility.FromJson<DnaHumanoid_Byte>(data).ToDna();
	}

	public static string SaveInstance(DnaHumanoid instance)
	{
		return JsonUtility.ToJson(DnaHumanoid_Byte.FromDna(instance));
	}
}
