using System;
using System.Collections.Generic;
using RotaryHeart.Lib.SerializableDictionary;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaParamContext : MonoBehaviour
{
	[Serializable]
	public class S_FloatDictionary : SerializableDictionaryBase<string, float>
	{
	}

	[Serializable]
	public class S_IntDictionary : SerializableDictionaryBase<string, int>
	{
	}

	[Serializable]
	public class S_StringDictionary : SerializableDictionaryBase<string, string>
	{
	}

	[Serializable]
	public class S_BoolDictionary : SerializableDictionaryBase<string, bool>
	{
	}

	[Serializable]
	public class S_Vector3Dictionary : SerializableDictionaryBase<string, Vector3>
	{
	}

	[Serializable]
	public class S_GameObjectDictionary : SerializableDictionaryBase<string, GameObject>
	{
	}

	[Serializable]
	public class MonoList
	{
		public List<MonoBehaviour> mMonoBehaviours = new List<MonoBehaviour>();
	}

	[Serializable]
	public class S_MonoObjectListDictionary : SerializableDictionaryBase<string, MonoList>
	{
	}

	public int miID;

	public DramaBase.E_DramaType meDramaType;

	public string msTag;

	public S_IntDictionary mIntList = new S_IntDictionary();

	public S_FloatDictionary mFloatList = new S_FloatDictionary();

	public S_StringDictionary mStringList = new S_StringDictionary();

	public S_BoolDictionary mBoolList = new S_BoolDictionary();

	public S_Vector3Dictionary mVector3List = new S_Vector3Dictionary();

	public S_GameObjectDictionary mGameObjectList = new S_GameObjectDictionary();

	public S_MonoObjectListDictionary mMonoObjectListDictionary = new S_MonoObjectListDictionary();

	public void SetCtx(DramaBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, int> mInt in mIntList)
		{
			p1.Set(mInt.Key, mInt.Value);
		}
		foreach (KeyValuePair<string, float> mFloat in mFloatList)
		{
			p1.Set(mFloat.Key, mFloat.Value);
		}
		foreach (KeyValuePair<string, string> mString in mStringList)
		{
			p1.Set(mString.Key, mString.Value);
		}
		foreach (KeyValuePair<string, bool> mBool in mBoolList)
		{
			p1.Set(mBool.Key, mBool.Value);
		}
		foreach (KeyValuePair<string, Vector3> mVector in mVector3List)
		{
			p1.Set(mVector.Key, mVector.Value);
		}
		foreach (KeyValuePair<string, GameObject> mGameObject in mGameObjectList)
		{
			p1.Set(mGameObject.Key, mGameObject.Value);
		}
		foreach (KeyValuePair<string, MonoList> item in mMonoObjectListDictionary)
		{
			p1.Set(item.Key, item.Value);
		}
	}

	public void ClearData()
	{
		mIntList.Clear();
		mFloatList.Clear();
		mStringList.Clear();
		mBoolList.Clear();
		mVector3List.Clear();
		mGameObjectList.Clear();
		mMonoObjectListDictionary.Clear();
	}

	public float GetFloat(string p1)
	{
		if (mFloatList.ContainsKey(p1))
		{
			return mFloatList[p1];
		}
		return 0f;
	}

	public void SetFloat(string p1, float p2)
	{
		mFloatList[p1] = p2;
	}

	public int GetInt(string p1)
	{
		if (mIntList.ContainsKey(p1))
		{
			return mIntList[p1];
		}
		return 0;
	}

	public void SetInt(string p1, int p2)
	{
		mIntList[p1] = p2;
	}

	public string GetString(string p1)
	{
		if (mStringList.ContainsKey(p1))
		{
			return mStringList[p1];
		}
		return "";
	}

	public void SetString(string p1, string p2)
	{
		mStringList[p1] = p2;
	}

	public bool GetBool(string p1)
	{
		if (mBoolList.ContainsKey(p1))
		{
			return mBoolList[p1];
		}
		return false;
	}

	public void SetBool(string p1, bool p2)
	{
		mBoolList[p1] = p2;
	}

	public Vector3 GetVector3(string p1)
	{
		if (mVector3List.ContainsKey(p1))
		{
			return mVector3List[p1];
		}
		return Vector3.zero;
	}

	public void SetVector3(string p1, Vector3 p2)
	{
		mVector3List[p1] = p2;
	}

	public GameObject GetGameObject(string p1)
	{
		if (mGameObjectList.ContainsKey(p1))
		{
			return mGameObjectList[p1];
		}
		return null;
	}

	public void SetGameObject(string p1, GameObject p2)
	{
		mGameObjectList[p1] = p2;
	}

	public List<MonoBehaviour> GetGameObjectList(string p1)
	{
		if (mMonoObjectListDictionary.ContainsKey(p1))
		{
			return mMonoObjectListDictionary[p1].mMonoBehaviours;
		}
		mMonoObjectListDictionary.Add(p1, new MonoList());
		return mMonoObjectListDictionary[p1].mMonoBehaviours;
	}

	public void SetGameObjectList(string p1, MonoList p2)
	{
		mMonoObjectListDictionary[p1] = p2;
	}
}
