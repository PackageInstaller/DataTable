using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MorphEmotionData
{
	public string EmotionName = string.Empty;

	[SerializeField]
	public List<BlendShapeData> ListBlendShape = new List<BlendShapeData>();

	[SerializeField]
	public float heihuaAlpha;

	[SerializeField]
	public float haixiuAlpha;

	public bool IsCommon
	{
		get
		{
			string emotionName = EmotionName;
			char mODEL_NAME_SPLIT = MorphEmotionDataManager.MODEL_NAME_SPLIT;
			return !emotionName.Contains(mODEL_NAME_SPLIT.ToString());
		}
	}

	public string GetModelName
	{
		get
		{
			if (IsCommon)
			{
				return EmotionName.Split(MorphEmotionDataManager.MODEL_NAME_SPLIT)[0];
			}
			return string.Empty;
		}
	}
}
