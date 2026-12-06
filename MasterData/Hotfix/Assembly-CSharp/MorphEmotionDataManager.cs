using System.Collections.Generic;
using UnityEngine;

public static class MorphEmotionDataManager
{
	public static readonly string PATH_RESOURCE_COLLECTION_FILE_RESOURCE = "Prefab/Character/MorphEmotion/EmotionCollection";

	public static readonly char MODEL_NAME_SPLIT = '#';

	private static MorphEmotionDataCollection _collection = new MorphEmotionDataCollection();

	private static bool _inited = false;

	public static void SaveEmotion(MorphEmotionData in_emotion)
	{
		init();
		if (in_emotion == null || _collection == null || _collection.Collection == null)
		{
			return;
		}
		for (int i = 0; i < _collection.Collection.Count; i++)
		{
			MorphEmotionData morphEmotionData = _collection.Collection.get_Item(i);
			if (morphEmotionData.EmotionName == in_emotion.EmotionName)
			{
				morphEmotionData.ListBlendShape = in_emotion.ListBlendShape;
				morphEmotionData.heihuaAlpha = in_emotion.heihuaAlpha;
				morphEmotionData.haixiuAlpha = in_emotion.haixiuAlpha;
				return;
			}
		}
		_collection.Collection.Add(in_emotion);
	}

	public static void DeleteEmotion(string in_emotionName)
	{
		init();
		if (string.IsNullOrEmpty(in_emotionName) || _collection == null || _collection.Collection == null)
		{
			return;
		}
		for (int i = 0; i < _collection.Collection.Count; i++)
		{
			if (_collection.Collection.get_Item(i).EmotionName == in_emotionName)
			{
				_collection.Collection.RemoveAt(i);
				break;
			}
		}
	}

	public static List<string> GetAllEmotionName(string in_charName)
	{
		init();
		List<string> list = new List<string>();
		for (int i = 0; i < _collection.Collection.Count; i++)
		{
			MorphEmotionData morphEmotionData = _collection.Collection.get_Item(i);
			string emotionName = morphEmotionData.EmotionName;
			char mODEL_NAME_SPLIT = MODEL_NAME_SPLIT;
			if (!emotionName.Contains(mODEL_NAME_SPLIT.ToString()))
			{
				list.Add(morphEmotionData.EmotionName);
				continue;
			}
			if (!string.IsNullOrEmpty(in_charName))
			{
				string emotionName2 = morphEmotionData.EmotionName;
				mODEL_NAME_SPLIT = MODEL_NAME_SPLIT;
				if (!emotionName2.Contains(in_charName + mODEL_NAME_SPLIT))
				{
					continue;
				}
			}
			list.Add(morphEmotionData.EmotionName);
		}
		return list;
	}

	public static MorphEmotionData GetEmotion(string in_emotionName)
	{
		init();
		if (string.IsNullOrEmpty(in_emotionName) || _collection == null || _collection.Collection == null)
		{
			return null;
		}
		for (int i = 0; i < _collection.Collection.Count; i++)
		{
			MorphEmotionData morphEmotionData = _collection.Collection.get_Item(i);
			if (morphEmotionData.EmotionName == in_emotionName)
			{
				return morphEmotionData;
			}
		}
		return null;
	}

	public static string GetJsonStr()
	{
		init();
		return JsonUtility.ToJson(_collection);
	}

	private static void init()
	{
		if (!_inited)
		{
			_inited = true;
			TextAsset textAsset = Resources.Load<TextAsset>(PATH_RESOURCE_COLLECTION_FILE_RESOURCE);
			if (textAsset != null)
			{
				JsonUtility.FromJsonOverwrite(textAsset.text, _collection);
			}
		}
	}
}
