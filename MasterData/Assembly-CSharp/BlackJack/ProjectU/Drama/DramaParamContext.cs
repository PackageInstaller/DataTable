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

	public void SetCtx(DramaBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, int> mInt in mIntList)
		{
			_1.Set(mInt.Key, mInt.Value);
		}
		foreach (KeyValuePair<string, float> mFloat in mFloatList)
		{
			_1.Set(mFloat.Key, mFloat.Value);
		}
		foreach (KeyValuePair<string, string> mString in mStringList)
		{
			_1.Set(mString.Key, mString.Value);
		}
		foreach (KeyValuePair<string, bool> mBool in mBoolList)
		{
			_1.Set(mBool.Key, mBool.Value);
		}
		foreach (KeyValuePair<string, Vector3> mVector in mVector3List)
		{
			_1.Set(mVector.Key, mVector.Value);
		}
		foreach (KeyValuePair<string, GameObject> mGameObject in mGameObjectList)
		{
			_1.Set(mGameObject.Key, mGameObject.Value);
		}
		foreach (KeyValuePair<string, MonoList> item in mMonoObjectListDictionary)
		{
			_1.Set(item.Key, item.Value);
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

	public float GetFloat(string _1)
	{
		if (mFloatList.ContainsKey(_1))
		{
			return mFloatList[_1];
		}
		return 0f;
	}

	public void SetFloat(string _1, float _1)
	{
		mFloatList[_1] = _1;
	}

	public int GetInt(string _1)
	{
		if (mIntList.ContainsKey(_1))
		{
			return mIntList[_1];
		}
		return 0;
	}

	public void SetInt(string _1, int _1)
	{
		mIntList[_1] = _1;
	}

	public string GetString(string _1)
	{
		if (mStringList.ContainsKey(_1))
		{
			return mStringList[_1];
		}
		return "";
	}

	public void SetString(string _1, string _1)
	{
		mStringList[_1] = _1;
	}

	public bool GetBool(string _1)
	{
		if (mBoolList.ContainsKey(_1))
		{
			return mBoolList[_1];
		}
		return false;
	}

	public void SetBool(string _1, bool _1)
	{
		mBoolList[_1] = _1;
	}

	public Vector3 GetVector3(string _1)
	{
		if (mVector3List.ContainsKey(_1))
		{
			return mVector3List[_1];
		}
		return Vector3.zero;
	}

	public void SetVector3(string _1, Vector3 _1)
	{
		mVector3List[_1] = _1;
	}

	public GameObject GetGameObject(string _1)
	{
		if (mGameObjectList.ContainsKey(_1))
		{
			return mGameObjectList[_1];
		}
		return null;
	}

	public void SetGameObject(string _1, GameObject _1)
	{
		mGameObjectList[_1] = _1;
	}

	public List<MonoBehaviour> GetGameObjectList(string _1)
	{
		if (mMonoObjectListDictionary.ContainsKey(_1))
		{
			return mMonoObjectListDictionary[_1].mMonoBehaviours;
		}
		mMonoObjectListDictionary.Add(_1, new MonoList());
		return mMonoObjectListDictionary[_1].mMonoBehaviours;
	}

	public void SetGameObjectList(string _1, MonoList _1)
	{
		mMonoObjectListDictionary[_1] = _1;
	}
}
