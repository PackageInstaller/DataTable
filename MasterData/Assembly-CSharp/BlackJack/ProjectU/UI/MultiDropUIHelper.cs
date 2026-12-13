using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public static class MultiDropUIHelper
{
	public static UTuple<bool, int> HasUnchartMultiDrop(SecretsCopyType _1)
	{
		MultiDropFuncType multiDropFuncType = ConvertSecretsCopyTypeToMultiDropFuncType(_1);
		if (multiDropFuncType == MultiDropFuncType.MultiDropFuncType_None || GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(_1: false, 0);
		}
		return GameStaticVar.gamePlayer._0024VvD(multiDropFuncType);
	}

	public static UTuple<bool, int> HasAnyUnchartMultiDrop()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(_1: false, 0);
		}
		MultiDropFuncType[] array = new MultiDropFuncType[3]
		{
			MultiDropFuncType.MultiDropFuncType_SpiritLight,
			MultiDropFuncType.MultiDropFuncType_CreateLife,
			MultiDropFuncType.MultiDropFuncType_ExpInstance
		};
		foreach (MultiDropFuncType multiDropFuncType in array)
		{
			UTuple<bool, int> uTuple = GameStaticVar.gamePlayer._0024VvD(multiDropFuncType);
			if (uTuple.Item1)
			{
				return uTuple;
			}
		}
		return new UTuple<bool, int>(_1: false, 0);
	}

	public static MultiDropFuncType ConvertSecretsCopyTypeToMultiDropFuncType(SecretsCopyType _1)
	{
		return _1 switch
		{
			SecretsCopyType.SecretsCopyType_SpiritLight => MultiDropFuncType.MultiDropFuncType_SpiritLight, 
			SecretsCopyType.SecretsCopyType_CreateLife => MultiDropFuncType.MultiDropFuncType_CreateLife, 
			SecretsCopyType.SecretsCopyType_ExpInstance => MultiDropFuncType.MultiDropFuncType_ExpInstance, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}

	public static UTuple<bool, int> HasRiftMultiDrop(RiftChapterDifficult _1)
	{
		MultiDropFuncType multiDropFuncType = ConvertRiftDifficultyToMultiDropFuncType(_1);
		if (multiDropFuncType == MultiDropFuncType.MultiDropFuncType_None || GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(_1: false, 0);
		}
		return GameStaticVar.gamePlayer._0024VvD(multiDropFuncType);
	}

	public static UTuple<bool, int> HasAnyRiftMultiDrop()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return new UTuple<bool, int>(_1: false, 0);
		}
		MultiDropFuncType[] array = new MultiDropFuncType[2]
		{
			MultiDropFuncType.MultiDropFuncType_RiftNormal,
			MultiDropFuncType.MultiDropFuncType_RiftHard
		};
		foreach (MultiDropFuncType multiDropFuncType in array)
		{
			UTuple<bool, int> uTuple = GameStaticVar.gamePlayer._0024VvD(multiDropFuncType);
			if (uTuple.Item1)
			{
				return uTuple;
			}
		}
		return new UTuple<bool, int>(_1: false, 0);
	}

	public static MultiDropFuncType ConvertRiftDifficultyToMultiDropFuncType(RiftChapterDifficult _1)
	{
		return _1 switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => MultiDropFuncType.MultiDropFuncType_RiftNormal, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => MultiDropFuncType.MultiDropFuncType_RiftHard, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}
}
