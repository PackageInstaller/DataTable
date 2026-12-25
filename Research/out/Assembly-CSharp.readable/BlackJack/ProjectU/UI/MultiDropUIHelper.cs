using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public static class MultiDropUIHelper
{
	public static UTuple<bool, int> HasUnchartMultiDrop(SecretsCopyType p1)
	{
		MultiDropFuncType multiDropFuncType = ConvertSecretsCopyTypeToMultiDropFuncType(p1);
		if (multiDropFuncType == MultiDropFuncType.MultiDropFuncType_None || GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(p1: false, 0);
		}
		return GameStaticVar.gamePlayer._0024pBe(multiDropFuncType);
	}

	public static UTuple<bool, int> HasAnyUnchartMultiDrop()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(p1: false, 0);
		}
		MultiDropFuncType[] array = new MultiDropFuncType[3]
		{
			MultiDropFuncType.MultiDropFuncType_SpiritLight,
			MultiDropFuncType.MultiDropFuncType_CreateLife,
			MultiDropFuncType.MultiDropFuncType_ExpInstance
		};
		foreach (MultiDropFuncType p in array)
		{
			UTuple<bool, int> uTuple = GameStaticVar.gamePlayer._0024pBe(p);
			if (uTuple.Item1)
			{
				return uTuple;
			}
		}
		return new UTuple<bool, int>(p1: false, 0);
	}

	public static MultiDropFuncType ConvertSecretsCopyTypeToMultiDropFuncType(SecretsCopyType p1)
	{
		return p1 switch
		{
			SecretsCopyType.SecretsCopyType_SpiritLight => MultiDropFuncType.MultiDropFuncType_SpiritLight, 
			SecretsCopyType.SecretsCopyType_CreateLife => MultiDropFuncType.MultiDropFuncType_CreateLife, 
			SecretsCopyType.SecretsCopyType_ExpInstance => MultiDropFuncType.MultiDropFuncType_ExpInstance, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}

	public static UTuple<bool, int> HasRiftMultiDrop(RiftChapterDifficult p1)
	{
		MultiDropFuncType multiDropFuncType = ConvertRiftDifficultyToMultiDropFuncType(p1);
		if (multiDropFuncType == MultiDropFuncType.MultiDropFuncType_None || GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(p1: false, 0);
		}
		return GameStaticVar.gamePlayer._0024pBe(multiDropFuncType);
	}

	public static UTuple<bool, int> HasAnyRiftMultiDrop()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(p1: false, 0);
		}
		MultiDropFuncType[] array = new MultiDropFuncType[2]
		{
			MultiDropFuncType.MultiDropFuncType_RiftNormal,
			MultiDropFuncType.MultiDropFuncType_RiftHard
		};
		foreach (MultiDropFuncType p in array)
		{
			UTuple<bool, int> uTuple = GameStaticVar.gamePlayer._0024pBe(p);
			if (uTuple.Item1)
			{
				return uTuple;
			}
		}
		return new UTuple<bool, int>(p1: false, 0);
	}

	public static MultiDropFuncType ConvertRiftDifficultyToMultiDropFuncType(RiftChapterDifficult p1)
	{
		return p1 switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => MultiDropFuncType.MultiDropFuncType_RiftNormal, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => MultiDropFuncType.MultiDropFuncType_RiftHard, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}
}
