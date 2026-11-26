using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class BindDataComponent : UIComponent, IInitSystem<GameObject>, IUISystem
{
	public struct BindData
	{
		public ELinkerType linkType;

		public Object obj;

		public string binderType;

		public int linkId;
	}

	private UIBinding m_binding;

	private MultiPlatformPrefabConfig m_multiPlatformConfig;

	private Dictionary<string, BindData> m_linkerMap = new Dictionary<string, BindData>();

	public UIBinding uiBinding => m_binding;

	public MultiPlatformPrefabConfig multiPlatformConfig => m_multiPlatformConfig;

	public void Initialize(GameObject go)
	{
		m_binding = go.GetComponent<UIBinding>();
		m_multiPlatformConfig = go.GetComponent<MultiPlatformPrefabConfig>();
		if (m_multiPlatformConfig != null)
		{
			m_multiPlatformConfig.TryApplyRuntimePlatform();
		}
		for (int i = 0; i < m_binding.bindConfigs.Length; i++)
		{
			string key = m_binding.labels[i];
			UIBinding.BindConfig bindConfig = m_binding.bindConfigs[i];
			int num = NormalizeLegacyAttributeType(bindConfig.binderType, bindConfig.attributeType);
			m_linkerMap.set_Item(key, new BindData
			{
				linkType = GetLinkType(num),
				obj = bindConfig.obj,
				binderType = bindConfig.binderType,
				linkId = num
			});
		}
	}

	public override void OnReset()
	{
		RemoveAllBindings();
		parent = null;
		m_binding = null;
		m_multiPlatformConfig = null;
		foreach (KeyValuePair<string, BindData> item in m_linkerMap)
		{
			BindData value = item.Value;
			value.obj = null;
		}
		m_linkerMap.Clear();
	}

	private ELinkerType GetLinkType(int attributeType)
	{
		return (ELinkerType)(attributeType % 10000);
	}

	private int NormalizeLegacyAttributeType(string binderType, int attributeType)
	{
		if (attributeType != 10011 || string.IsNullOrEmpty(binderType))
		{
			return attributeType;
		}
		string a = binderType.Split('.')[^1];
		if (string.Equals(a, "LList") || string.Equals(a, "LGridView") || string.Equals(a, "LTableView") || string.Equals(a, "LScrollFold"))
		{
			return 10201;
		}
		return attributeType;
	}

	public T GetComponent<T>(string key) where T : Component
	{
		return m_binding.GetBindComponent<T>(key);
	}

	public T Get<T>(string key) where T : Object
	{
		m_linkerMap.TryGetValue(key, out var value);
		return value.obj as T;
	}

	private BinderBase GetBinder(string key, ELinkerType linkerType, out BindData bd)
	{
		BinderBase result = null;
		if (m_linkerMap.TryGetValue(key, out bd) && bd.linkType == linkerType)
		{
			result = UIBinding.GetLinker(bd.binderType);
		}
		return result;
	}

	public BinderBase GetBinder(string key, out BindData bd)
	{
		BinderBase binderBase = null;
		if (m_linkerMap.TryGetValue(key, out bd) && !string.IsNullOrEmpty(bd.binderType))
		{
			binderBase = UIBinding.GetLinker(bd.binderType);
		}
		if (binderBase == null)
		{
			MJLog.LogError("UIBind 生成代码找不到Binder GameObject{0} Label:{1}", uiBinding.gameObject.name, key, ELogModule.UIMgr);
		}
		return binderBase;
	}

	public int GetBindIntValue(string key)
	{
		return m_binding.GetBindIntValue(key);
	}

	public float GetBindFloatValue(string key)
	{
		return m_binding.GetBindFloatValue(key);
	}

	public bool GetBindBoolValue(string key)
	{
		return m_binding.GetBindBoolValue(key);
	}

	public string GetBindStringValue(string key)
	{
		return m_binding.GetBindStringValue(key);
	}

	public Vector2 GetBindVector2Value(string key)
	{
		return m_binding.GetBindVector2Value(key);
	}

	public void SetVector2(string key, Vector2 val)
	{
		GetBinder(key, ELinkerType.Vector2, out var bd)?.SetVector2(bd.obj, bd.linkId, val);
	}

	public void SetVector3(string key, Vector3 val)
	{
		GetBinder(key, ELinkerType.Vector3, out var bd)?.SetVector3(bd.obj, bd.linkId, val);
	}

	public void SetQuaternion(string key, Quaternion val)
	{
		GetBinder(key, ELinkerType.Quaternion, out var bd)?.SetQuaternion(bd.obj, bd.linkId, val);
	}

	public void SetBool(string key, bool val)
	{
		GetBinder(key, ELinkerType.Boolean, out var bd)?.SetBoolean(bd.obj, bd.linkId, val);
	}

	public void SetInt(string key, int val)
	{
		GetBinder(key, ELinkerType.Int32, out var bd)?.SetInt32(bd.obj, bd.linkId, val);
	}

	public void SetString(string key, string val)
	{
		GetBinder(key, ELinkerType.String, out var bd)?.SetString(bd.obj, bd.linkId, val);
	}

	public void SetLangString(string key, LangString val, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		GetBinder(key, ELinkerType.String, out var bd)?.SetLangString(bd.obj, bd.linkId, FormatLangString.Get(val, param1, param2, param3, param4, param5, param6));
	}

	public void SetFloat(string key, float val)
	{
		GetBinder(key, ELinkerType.Single, out var bd)?.SetSingle(bd.obj, bd.linkId, val);
	}

	public void SetColor(string key, Color val)
	{
		GetBinder(key, ELinkerType.Color, out var bd)?.SetColor(bd.obj, bd.linkId, val);
	}

	public void SetColors(string key, Color[] val)
	{
		GetBinder(key, ELinkerType.Color, out var bd)?.SetColors(bd.obj, bd.linkId, val);
	}

	public void SetSprite(string key, Sprite val)
	{
		GetBinder(key, ELinkerType.Sprite, out var bd)?.SetSprite(bd.obj, bd.linkId, val);
	}

	public void SetChar(string key, char val)
	{
		GetBinder(key, ELinkerType.Char, out var bd)?.SetChar(bd.obj, bd.linkId, val);
	}

	public void SetRect(string key, Rect val)
	{
		GetBinder(key, ELinkerType.Rect, out var bd)?.SetRect(bd.obj, bd.linkId, val);
	}

	public void SetObject(string key, object val)
	{
		BinderBase binder = GetBinder(key, ELinkerType.Object, out var bd);
		if (binder == null)
		{
			binder = GetBinder(key, ELinkerType.ListBinding, out bd);
		}
		binder?.SetSystemObject(bd.obj, bd.linkId, val);
	}

	public void SetRectTransform(string key, RectTransform val)
	{
		GetBinder(key, ELinkerType.RectTransform, out var bd)?.SetRectTransform(bd.obj, bd.linkId, val);
	}

	public void SetAction(string key, UnityAction val)
	{
		GetBinder(key, ELinkerType.UnityAction, out var bd)?.SetAction(bd.obj, bd.linkId, val);
	}

	public void SetActionBool(string key, UnityAction<bool> val)
	{
		GetBinder(key, ELinkerType.UnityAction_Boolean, out var bd)?.SetActionBoolean(bd.obj, bd.linkId, val);
	}

	public void SetActionInt(string key, UnityAction<int> val)
	{
		GetBinder(key, ELinkerType.UnityAction_int32, out var bd)?.SetActionInt32(bd.obj, bd.linkId, val);
	}

	public void SetActionFloat(string key, UnityAction<float> val)
	{
		GetBinder(key, ELinkerType.UnityAction_Single, out var bd)?.SetActionSingle(bd.obj, bd.linkId, val);
	}

	public void SetActionString(string key, UnityAction<string> val)
	{
		GetBinder(key, ELinkerType.UnityAction_String, out var bd)?.SetActionString(bd.obj, bd.linkId, val);
	}

	public void SetSetActionVector2(string key, UnityAction<Vector2> val)
	{
		GetBinder(key, ELinkerType.UnityAction_Vector2, out var bd)?.SetActionVector2(bd.obj, bd.linkId, val);
	}

	public void Set(string key, UIBinding binding)
	{
		GetBinder(key, ELinkerType.UIBinding, out var _);
	}

	public void RemoveAllBindings()
	{
		m_binding.RemoveAllBindings();
	}
}
