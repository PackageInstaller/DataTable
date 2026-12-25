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

	public virtual void Initlize(string p1, bool p2)
	{
		if (!m_inited)
		{
			m_inited = true;
			m_ctrlName = p1;
			if (p2)
			{
				BindFields();
			}
			BindResContainer();
		}
	}

	public T GetAssetInContainer<T>(string p1) where T : UnityEngine.Object
	{
		if (m_resContainer == null)
		{
			return null;
		}
		return m_resContainer.GetAsset(p1) as T;
	}

	public UnityEngine.Object GetAssetInContainer(string p1)
	{
		return GetAssetInContainer<UnityEngine.Object>(p1);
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

	protected virtual UnityEngine.Object BindFieldImpl(Type p1, string p2, AutoBindAttribute.InitState p3, string p4, string p5 = null, bool p6 = false)
	{
		UnityEngine.Object result = null;
		GameObject childByPath = GetChildByPath(p2);
		if (childByPath == null)
		{
			if (!p6)
			{
				Debug.LogError($"BindFields fail can not found child {p2} in {gameObject} {GetType().Name}");
			}
			return null;
		}
		if (p1 == typeof(GameObject))
		{
			result = childByPath;
		}
		else if (p1.IsSubclassOf(typeof(PrefabControllerBase)))
		{
			PrefabControllerBase prefabControllerBase = childByPath.GetComponent(p1) as PrefabControllerBase;
			if (prefabControllerBase == null)
			{
				if (!p6)
				{
					Debug.LogError($"BindFields fail can not found comp in child {p2} {p1.Name}");
				}
				return null;
			}
			result = prefabControllerBase;
		}
		else if (p1.IsSubclassOf(typeof(Component)))
		{
			Component component = childByPath.GetComponent(p1);
			if (component == null)
			{
				if (!p6)
				{
					Debug.LogError($"BindFields fail can not found comp in child {p2} {p1.Name}");
				}
				return null;
			}
			result = component;
		}
		switch (p3)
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

	public GameObject GetChildByPath(string p1)
	{
		int num = p1.LastIndexOf("../");
		Transform transform = null;
		if (num == -1)
		{
			num = p1.IndexOf('/');
			if (num == -1)
			{
				return gameObject;
			}
			string n = p1.Substring(num + 1);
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
			string n2 = p1.Substring(num + 3);
			transform = parent.Find(n2);
		}
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static PrefabControllerBase AddControllerToGameObject(GameObject p1, string p2, TypeDNName p3, string p4, string p5 = null, bool p6 = false)
	{
		Type type = ClassLoader.Instance.LoadType(p3);
		if (type == null)
		{
			Debug.LogError($"AddControllerToGameObject fail for {p3.m_typeFullName}");
			return null;
		}
		int num = p2.IndexOf('/');
		PrefabControllerBase prefabControllerBase;
		if (num == -1)
		{
			if (p1.name.Contains(p2))
			{
				prefabControllerBase = p1.GetComponent(type) as PrefabControllerBase;
				if (prefabControllerBase != null)
				{
					return prefabControllerBase;
				}
				prefabControllerBase = p1.AddComponent(type) as PrefabControllerBase;
				if (prefabControllerBase != null)
				{
					prefabControllerBase.Initlize(p4, p6);
				}
				return prefabControllerBase;
			}
			Debug.LogError($"AddControllerToGameObject fail path error {p2}");
			return null;
		}
		string n = p2.Substring(num + 1);
		Transform transform = p1.transform.Find(n);
		if (transform == null)
		{
			Debug.LogError($"AddControllerToGameObject fail path error {p2}");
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
			prefabControllerBase.Initlize(p4, p6);
		}
		return prefabControllerBase;
	}
}
