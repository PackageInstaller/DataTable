using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.VM;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

public class UIBinding : MonoBehaviour
{
	public enum EBindingType
	{
		Lua,
		Cs
	}

	[Serializable]
	public class BindConfig
	{
		public string binderType;

		public UnityEngine.Object obj;

		public int attributeType = -1;

		public int orderId;
	}

	public enum BindValueType
	{
		Int,
		Float,
		Bool,
		String,
		Vector2
	}

	[Serializable]
	public class BindValueDef
	{
		public string bindName;

		public BindValueType valueType;

		public int intValue;

		public float floatValue;

		public bool boolValue;

		public string stringValue;

		public Vector2 vector2Value;
	}

	[Serializable]
	public class BindComponent
	{
		public string name;

		public Component obj;
	}

	public class LinkerData
	{
		public string label;

		public int attributeType;
	}

	public static readonly HashSet<string> InternalKeywords = new HashSet<string> { "assetName", "moduleName" };

	private Animation m_Animation;

	public string pageName;

	public string[] labels;

	public BindConfig[] bindConfigs;

	public EBindingType bindingType;

	public List<BindComponent> bindComponents;

	public BindValueDef[] bindValueDefs;

	private bool m_bindComponentsInitialized;

	private Dictionary<string, Component> m_nameComponentMap;

	public const string NAVIGATION_BINDING_NAME = "UINavigationBinding";

	public const string INPUT_ACTION_BINDING_NAME = "UIInputActionBinding";

	private static Dictionary<string, BinderBase> m_registerBinderDic = new Dictionary<string, BinderBase>();

	private Animation Animation
	{
		get
		{
			if (m_Animation == null)
			{
				m_Animation = GetComponent<Animation>();
			}
			return m_Animation;
		}
	}

	public Dictionary<string, Component> BindComponentMap
	{
		get
		{
			InitializeBindComponents();
			return m_nameComponentMap;
		}
	}

	public static IEnumerator Register()
	{
		m_registerBinderDic.Clear();
		int perframeHandleCount = 500;
		int handleCount = 0;
		Type[] types = VirtualMachineManager.GetTypes(UIBindingTypesGetter.GroupId);
		for (int i = 0; i < types.Length; i++)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(types[i], inherit: true);
			foreach (Attribute attribute in customAttributes)
			{
				if (attribute is BinderAttribute)
				{
					BinderAttribute binderAttribute = attribute as BinderAttribute;
					m_registerBinderDic.Add(binderAttribute.binderType.ToString(), (BinderBase)Activator.CreateInstance(types[i]));
				}
			}
			handleCount++;
			if (handleCount > perframeHandleCount)
			{
				handleCount = 0;
				yield return Yielder.endOfFrame;
			}
		}
	}

	public static void RegisterAllBinders()
	{
		m_registerBinderDic.Clear();
		Type[] types = VirtualMachineManager.GetTypes(UIBindingTypesGetter.GroupId);
		for (int i = 0; i < types.Length; i++)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(types[i], inherit: true);
			foreach (Attribute attribute in customAttributes)
			{
				if (attribute is BinderAttribute)
				{
					BinderAttribute binderAttribute = attribute as BinderAttribute;
					m_registerBinderDic.Add(binderAttribute.binderType.ToString(), (BinderBase)Activator.CreateInstance(types[i]));
				}
			}
		}
	}

	public static BinderBase GetLinker(string binderName)
	{
		if (string.IsNullOrEmpty(binderName))
		{
			Debug.LogError("GetLinker dont has bunderName:" + binderName);
			return null;
		}
		BinderBase value = null;
		if (m_registerBinderDic.TryGetValue(binderName, out value))
		{
			return value;
		}
		return null;
	}

	private void InitializeBindComponents()
	{
		if (m_bindComponentsInitialized)
		{
			return;
		}
		if (m_nameComponentMap == null)
		{
			m_nameComponentMap = new Dictionary<string, Component>();
		}
		else
		{
			m_nameComponentMap.Clear();
		}
		UINavigationBinding component = GetComponent<UINavigationBinding>();
		if ((bool)component)
		{
			m_nameComponentMap.Add("UINavigationBinding", component);
		}
		UIInputActionBinding component2 = GetComponent<UIInputActionBinding>();
		if ((bool)component2)
		{
			m_nameComponentMap.Add("UIInputActionBinding", component2);
		}
		if (bindComponents != null)
		{
			foreach (BindComponent bindComponent in bindComponents)
			{
				m_nameComponentMap.Add(bindComponent.name, bindComponent.obj);
			}
		}
		m_bindComponentsInitialized = true;
	}

	private void OnDestroy()
	{
		RemoveAllBindings();
	}

	public void PlayAnimation(string animName)
	{
		if (Animation == null)
		{
			Debug.LogError("dont has animation:" + animName);
		}
		else
		{
			Animation.Play(animName);
		}
	}

	public void StopAnimation(string animName)
	{
		if (Animation == null)
		{
			Debug.LogError("dont has animation:" + animName);
		}
		else
		{
			Animation.Stop(animName);
		}
	}

	public void RecoverSprite()
	{
		if (bindConfigs == null)
		{
			return;
		}
		BindConfig[] array = bindConfigs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].obj is LImage lImage)
			{
				lImage.RecoverSprite();
			}
		}
		foreach (BindComponent bindComponent in bindComponents)
		{
			if (bindComponent.obj is LImage lImage2)
			{
				lImage2.RecoverSprite();
			}
		}
	}

	public void RemoveAllBindings()
	{
		if (bindConfigs == null)
		{
			return;
		}
		BindConfig[] array = bindConfigs;
		foreach (BindConfig bindConfig in array)
		{
			if (bindConfig.obj is IUnbindable unbindable)
			{
				unbindable.ClearBindings();
			}
			if (!string.IsNullOrEmpty(bindConfig.binderType))
			{
				GetLinker(bindConfig.binderType)?.RemoveAllAction(bindConfig.obj);
			}
		}
		foreach (BindComponent bindComponent in bindComponents)
		{
			if (bindComponent.obj is IUnbindable unbindable2)
			{
				unbindable2.ClearBindings();
			}
		}
	}

	public Component GetBindComponent(string compName)
	{
		BindComponentMap.TryGetValue(compName, out var value);
		return value;
	}

	public T GetBindComponent<T>(string compName) where T : Component
	{
		return GetBindComponent(compName) as T;
	}

	public int GetBindIntValue(string bindName)
	{
		BindValueDef bindValueDef = GetBindValueDef(bindName);
		if (bindValueDef != null)
		{
			return bindValueDef.intValue;
		}
		MJLog.LogError("[UIBinding] can not find bind value by name");
		return 0;
	}

	public float GetBindFloatValue(string bindName)
	{
		BindValueDef bindValueDef = GetBindValueDef(bindName);
		if (bindValueDef != null)
		{
			return bindValueDef.floatValue;
		}
		MJLog.LogError("[UIBinding] can not find bind value by name");
		return 0f;
	}

	public bool GetBindBoolValue(string bindName)
	{
		BindValueDef bindValueDef = GetBindValueDef(bindName);
		if (bindValueDef != null)
		{
			return bindValueDef.boolValue;
		}
		MJLog.LogError("[UIBinding] can not find bind value by name");
		return false;
	}

	public string GetBindStringValue(string bindName)
	{
		BindValueDef bindValueDef = GetBindValueDef(bindName);
		if (bindValueDef != null)
		{
			return bindValueDef.stringValue;
		}
		MJLog.LogError("[UIBinding] can not find bind value by name");
		return "";
	}

	public Vector2 GetBindVector2Value(string bindName)
	{
		BindValueDef bindValueDef = GetBindValueDef(bindName);
		if (bindValueDef != null)
		{
			return bindValueDef.vector2Value;
		}
		MJLog.LogError("[UIBinding] can not find bind value by name");
		return Vector2.zero;
	}

	private BindValueDef GetBindValueDef(string bindName)
	{
		BindValueDef[] array = bindValueDefs;
		if (array != null && array.Length > 0)
		{
			array = bindValueDefs;
			foreach (BindValueDef bindValueDef in array)
			{
				if (bindValueDef.bindName.Equals(bindName))
				{
					return bindValueDef;
				}
			}
		}
		return null;
	}

	public LinkerData[] GetBindConfigs()
	{
		List<LinkerData> list = new List<LinkerData>();
		if (labels.Length > bindConfigs.Length)
		{
			Debug.LogError("[UIBinding] Prefab【<color=red>" + gameObject.name + "</color>】数据不合法，请尝试Reimport该prefab进行修复");
		}
		else
		{
			for (int i = 0; i < labels.Length; i++)
			{
				if (bindConfigs[i].attributeType > 0)
				{
					list.Add(new LinkerData
					{
						label = labels[i],
						attributeType = bindConfigs[i].attributeType - bindConfigs[i].attributeType / 10000 * 10000
					});
				}
			}
		}
		return list.ToArray();
	}

	public void LinkerSetQuaternion(int id, Quaternion value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetQuaternion(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetString(int id, string value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetString(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetLangString(int id, FormatLangString value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetLangString(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetSingle(int id, float value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetSingle(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetVector2(int id, Vector2 value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetVector2(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetVector3(int id, Vector3 value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetVector3(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetColor(int id, Color value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetColor(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetSystemObject(int id, object value, bool ignoreRefresh = false)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetSystemObject(bindConfig.obj, bindConfig.attributeType, value, ignoreRefresh);
		}
	}

	public void LinkerSetAction(int id, UnityAction value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetAction(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveAction(int id, UnityAction value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveAction(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetActionInt32(int id, UnityAction<int> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetActionInt32(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveActionInt32(int id, UnityAction<int> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveActionInt32(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetActionSingle(int id, UnityAction<float> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetActionSingle(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveActionSingle(int id, UnityAction<float> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveActionSingle(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetActionString(int id, UnityAction<string> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetActionString(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveActionString(int id, UnityAction<string> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveActionString(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetInt32(int id, int value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetInt32(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetBoolean(int id, bool value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetBoolean(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetSprite(int id, Sprite value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetSprite(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetChar(int id, char value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetChar(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetRect(int id, Rect value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetRect(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetActionBoolean(int id, UnityAction<bool> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetActionBoolean(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveActionBoolean(int id, UnityAction<bool> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveActionBoolean(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerSetActionVector2(int id, UnityAction<Vector2> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.SetActionVector2(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public void LinkerRemoveActionVector2(int id, UnityAction<Vector2> value)
	{
		if (id >= 0)
		{
			BindConfig bindConfig = bindConfigs[id];
			GetLinker(bindConfig.binderType)?.RemoveActionVector2(bindConfig.obj, bindConfig.attributeType, value);
		}
	}

	public RectTransform GetRectTransform(int id)
	{
		if (id >= 0)
		{
			return bindConfigs[id].obj as RectTransform;
		}
		return null;
	}

	public Dictionary<string, BindConfig> GetLabel2BindConfigDic()
	{
		Dictionary<string, BindConfig> dictionary = new Dictionary<string, BindConfig>();
		for (int i = 0; i < labels.Length; i++)
		{
			BindConfig value = bindConfigs[i];
			string key = labels[i];
			dictionary.Add(key, value);
		}
		return dictionary;
	}
}
