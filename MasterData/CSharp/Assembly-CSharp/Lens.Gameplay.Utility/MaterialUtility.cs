using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Utility;

public static class MaterialUtility
{
	public struct MaskInfo
	{
		public uint maskValue;

		public uint oldMaskValue;

		public int maskIndex;

		public bool isChanged => maskValue != oldMaskValue;
	}

	private const int MIN_AUTO_MASK_INDEX = 3;

	public const int MAX_MASK_INDEX = 23;

	public static int EnableKeyword(this Material mat, string keyword, string keywordMask, int index = -1)
	{
		MaskInfo maskInfo = mat.GetMaskInfo(keyword, keywordMask, index);
		if (maskInfo.isChanged)
		{
			mat.SetInt(keywordMask, (int)maskInfo.maskValue);
			mat.EnableKeyword(keyword);
		}
		return maskInfo.maskIndex;
	}

	public static MaskInfo GetMaskInfo(this Material mat, string keyword, string keywordMask, int index = -1)
	{
		int keywordMask2 = Shader.PropertyToID(keywordMask);
		return mat.GetMaskInfo(keyword, keywordMask2, index);
	}

	public static MaskInfo GetMaskInfo(this Material mat, string keyword, int keywordMask, int index = -1)
	{
		MaskInfo result = default;
		if (!mat.HasProperty(keywordMask))
		{
			result.maskIndex = -1;
			return result;
		}
		uint num = (result.oldMaskValue = (uint)mat.GetInt(keywordMask));
		if (index == -1)
		{
			for (int i = 3; i < 23; i++)
			{
				uint num2 = (uint)(1 << i);
				if ((num & num2) == 0)
				{
					index = i;
					break;
				}
			}
			if (index == -1)
			{
				result.maskValue = num;
				result.maskIndex = -1;
				MJLog.LogError("未找到可用的掩码 Keyword:[{0}] KeywordMask:[{1} MaskValue:[{2} MaskIndex:[{3}]]] Error", keyword, keywordMask, num, result.maskIndex);
				return result;
			}
		}
		uint num3 = (uint)(1 << index);
		num |= num3;
		result.maskIndex = index;
		result.maskValue = num;
		return result;
	}

	public static void DisableKeyword(this Material mat, string keyword, string keywordMask, int maskIndex)
	{
		int keywordMask2 = Shader.PropertyToID(keywordMask);
		mat.DisableKeyword(keyword, keywordMask2, maskIndex);
	}

	public static void DisableKeyword(this Material mat, string keyword, int keywordMask, int maskIndex)
	{
		if (!mat.HasProperty(keywordMask))
		{
			return;
		}
		uint num = (uint)mat.GetInt(keywordMask);
		uint num2 = num;
		if (maskIndex == -1)
		{
			return;
		}
		num &= (uint)(~(1 << maskIndex));
		if (num2 != num)
		{
			mat.SetInt(keywordMask, (int)num);
			if (num == 0)
			{
				mat.DisableKeyword(keyword);
			}
		}
	}
}
