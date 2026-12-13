using System;
using System.Reflection;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Prefab;

public class PrefabControllerBase : MonoBehaviour
{
	protected bool m_inited;

	protected string m_ctrlName;

	public PrefabResourceContainer m_resContainer;

	protected PrefabControllerNextUpdateExecutor m_nextUpdateExecutor = new PrefabControllerNextUpdateExecutor();

	public string CtrlName => m_ctrlName;

	public virtual void Initlize(string _1, bool _1)
	{
		if (!m_inited)
		{
			m_inited = true;
			m_ctrlName = _1;
			if (_1)
			{
				BindFields();
			}
			BindResContainer();
		}
	}

	public T GetAssetInContainer<T>(string _1) where T : UnityEngine.Object
	{
		if (m_resContainer == null)
		{
			return null;
		}
		return m_resContainer.GetAsset(_1) as T;
	}

	public UnityEngine.Object GetAssetInContainer(string _1)
	{
		return GetAssetInContainer<UnityEngine.Object>(_1);
	}

	public void BindResContainer()
	{
		m_resContainer = GetComponent<PrefabResourceContainer>();
	}

	public virtual void BindFields()
	{
		FieldInfo[] fields = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(AutoBindAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				continue;
			}
			AutoBindAttribute autoBindAttribute = null;
			object[] array = customAttributes;
			foreach (object obj in array)
			{
				if (obj is AutoBindAttribute)
				{
					autoBindAttribute = obj as AutoBindAttribute;
					break;
				}
			}
			if (autoBindAttribute != null)
			{
				string path = autoBindAttribute.m_path;
				bool optional = autoBindAttribute.m_optional;
				Type fieldType = fieldInfo.FieldType;
				UnityEngine.Object obj2 = BindFieldImpl(fieldType, path, autoBindAttribute.m_initState, fieldInfo.Name, fieldType.Name, optional);
				if (obj2 != null)
				{
					fieldInfo.SetValue(this, obj2);
				}
			}
		}
		OnBindFiledsCompleted();
	}

	public PrefabControllerNextUpdateExecutor GetNextUpdateExecutor()
	{
		return m_nextUpdateExecutor;
	}

	protected virtual void OnBindFiledsCompleted()
	{
	}

	protected virtual UnityEngine.Object BindFieldImpl(Type _1, string _1, AutoBindAttribute.InitState _1, string _1, string _1 = null, bool _1 = false)
	{
		UnityEngine.Object result = null;
		GameObject childByPath = GetChildByPath(_1);
		if (childByPath == null)
		{
			if (!_1)
			{
				Debug.LogError($"BindFields fail can not found child {_1} in {gameObject} {GetType().Name}");
			}
			return null;
		}
		if (_1 == typeof(GameObject))
		{
			result = childByPath;
		}
		else if (_1.IsSubclassOf(typeof(PrefabControllerBase)))
		{
			PrefabControllerBase prefabControllerBase = childByPath.GetComponent(_1) as PrefabControllerBase;
			if (prefabControllerBase == null)
			{
				if (!_1)
				{
					Debug.LogError($"BindFields fail can not found comp in child {_1} {_1.Name}");
				}
				return null;
			}
			result = prefabControllerBase;
		}
		else if (_1.IsSubclassOf(typeof(Component)))
		{
			Component component = childByPath.GetComponent(_1);
			if (component == null)
			{
				if (!_1)
				{
					Debug.LogError($"BindFields fail can not found comp in child {_1} {_1.Name}");
				}
				return null;
			}
			result = component;
		}
		switch (_1)
		{
		case AutoBindAttribute.InitState.Active:
			childByPath.SetActive(value: true);
			break;
		case AutoBindAttribute.InitState.Inactive:
			childByPath.SetActive(value: false);
			break;
		}
		return result;
	}

	public GameObject GetChildByPath(string _1)
	{
		int num = _1.LastIndexOf("../");
		Transform transform = null;
		if (num == -1)
		{
			num = _1.IndexOf('/');
			if (num == -1)
			{
				return gameObject;
			}
			string n = _1.Substring(num + 1);
			transform = base.transform.Find(n);
		}
		else
		{
			Transform parent = base.transform;
			int num2 = num / 3;
			while (num2 >= 0)
			{
				num2--;
				parent = parent.parent;
			}
			string n2 = _1.Substring(num + 3);
			transform = parent.Find(n2);
		}
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static PrefabControllerBase AddControllerToGameObject(GameObject _1, string _1, TypeDNName _1, string _1, string _1 = null, bool _1 = false)
	{
		Type type = ClassLoader.Instance.LoadType(_1);
		if (type == null)
		{
			Debug.LogError($"AddControllerToGameObject fail for {_1.m_typeFullName}");
			return null;
		}
		int num = _1.IndexOf('/');
		PrefabControllerBase prefabControllerBase;
		if (num == -1)
		{
			if (_1.name.Contains(_1))
			{
				prefabControllerBase = _1.GetComponent(type) as PrefabControllerBase;
				if (prefabControllerBase != null)
				{
					return prefabControllerBase;
				}
				prefabControllerBase = _1.AddComponent(type) as PrefabControllerBase;
				if (prefabControllerBase != null)
				{
					prefabControllerBase.Initlize(_1, _1);
				}
				return prefabControllerBase;
			}
			Debug.LogError($"AddControllerToGameObject fail path error {_1}");
			return null;
		}
		string n = _1.Substring(num + 1);
		Transform transform = _1.transform.Find(n);
		if (transform == null)
		{
			Debug.LogError($"AddControllerToGameObject fail path error {_1}");
			return null;
		}
		GameObject gameObject = transform.gameObject;
		prefabControllerBase = gameObject.GetComponent(type) as PrefabControllerBase;
		if (prefabControllerBase != null)
		{
			return prefabControllerBase;
		}
		prefabControllerBase = gameObject.AddComponent(type) as PrefabControllerBase;
		if (prefabControllerBase != null)
		{
			prefabControllerBase.Initlize(_1, _1);
		}
		return prefabControllerBase;
	}
}
