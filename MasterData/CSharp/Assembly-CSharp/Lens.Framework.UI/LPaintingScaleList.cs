using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class LPaintingScaleList : MonoBehaviour
{
	[Serializable]
	public class ScaleData
	{
		public string panelName = "";

		public float scale;

		public Vector2 anchoredPosition = Vector2.zero;
	}

	[Serializable]
	public class FaceData
	{
		public string faceId = "";

		public float scale = 1f;

		public Vector2 anchoredPosition = Vector2.zero;

		public FaceData(string id, float sle, Vector2 pos)
		{
			faceId = id;
			scale = sle;
			anchoredPosition = pos;
		}
	}

	[Serializable]
	public class CharacterData
	{
		public string characterId;

		[SerializeField]
		public List<FaceData> faceList;

		public CharacterData(string id, List<FaceData> fList)
		{
			characterId = id;
			faceList = fList;
		}
	}

	[SerializeField]
	[NonReorderable]
	public List<ScaleData> scaleList;

	[SerializeField]
	[NonReorderable]
	public List<CharacterData> characterList;

	public void NewScaleValue(string key, float value, Vector2 anchoredPosition)
	{
		if (scaleList == null)
		{
			scaleList = new List<ScaleData>();
		}
		bool flag = false;
		for (int i = 0; i < scaleList.Count; i++)
		{
			if (scaleList.get_Item(i).panelName == key)
			{
				scaleList.get_Item(i).scale = value;
				scaleList.get_Item(i).anchoredPosition = anchoredPosition;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			scaleList.Add(new ScaleData
			{
				panelName = key,
				scale = value,
				anchoredPosition = anchoredPosition
			});
		}
	}

	public void SaveFaceData(string characterId, List<string> idList, List<float> scaleList, List<Vector2> anchorList)
	{
		bool flag = false;
		if (characterList == null)
		{
			characterList = new List<CharacterData>();
		}
		for (int i = 0; i < characterList.Count; i++)
		{
			if (characterList.get_Item(i).characterId == characterId)
			{
				List<FaceData> list = new List<FaceData>();
				for (int j = 0; j < idList.Count; j++)
				{
					FaceData item = new FaceData(idList.get_Item(j), scaleList.get_Item(j), anchorList.get_Item(j));
					list.Add(item);
				}
				characterList.get_Item(i).characterId = characterId;
				characterList.get_Item(i).faceList = list;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			List<FaceData> list2 = new List<FaceData>();
			for (int k = 0; k < idList.Count; k++)
			{
				FaceData item2 = new FaceData(idList.get_Item(k), scaleList.get_Item(k), anchorList.get_Item(k));
				list2.Add(item2);
			}
			characterList.Add(new CharacterData(characterId, list2));
		}
	}

	public bool GetScaleData(string key, out ScaleData data)
	{
		data = null;
		for (int i = 0; i < scaleList.Count; i++)
		{
			if (scaleList.get_Item(i).panelName == key)
			{
				data = scaleList.get_Item(i);
				return true;
			}
		}
		return false;
	}

	public void RemoveScaleValue(string key)
	{
		for (int i = 0; i < scaleList.Count; i++)
		{
			if (scaleList.get_Item(i).panelName == key)
			{
				scaleList.RemoveAt(i);
				break;
			}
		}
	}

	private void Awake()
	{
		if (scaleList == null)
		{
			scaleList = new List<ScaleData>();
		}
	}
}
