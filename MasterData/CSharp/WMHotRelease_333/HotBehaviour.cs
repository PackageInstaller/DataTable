using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class HotBehaviour
{
	public HotBehaviourRef hotRef;

	public GameObject gameObject;

	public Transform transform;

	private static Type HotBaseType = typeof(HotBehaviour);

	private bool _hasUpdate;

	private bool _hasLateUpdate;

	private bool _hasFixedUpdate;

	public bool __canUpdate;

	public bool __canLateUpdate;

	public bool __canFixedUpdate;

	private Dictionary<string, List<Coroutine>> _dicCoroutines;

	private Dictionary<string, List<Coroutine>> _dicInvokeCoroutines;

	public virtual void Update()
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	private void __HotOnEnable()
	{
		if (_hasUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.Update, addOrRemove: true, this);
		}
		if (_hasLateUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.LateUpdate, addOrRemove: true, this);
		}
		if (_hasFixedUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.FixedUpdate, addOrRemove: true, this);
		}
	}

	private void __HotOnDisable()
	{
		if (_hasUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.Update, addOrRemove: false, this);
		}
		if (_hasLateUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.LateUpdate, addOrRemove: false, this);
		}
		if (_hasFixedUpdate)
		{
			HotBehaviourUpdater.ChangeList(HotUpdateType.FixedUpdate, addOrRemove: false, this);
		}
	}

	public Coroutine StartCoroutine(IEnumerator coroutine)
	{
		if (coroutine == null)
		{
			return null;
		}
		return hotRef.StartCoroutine(coroutine);
	}

	public void StopCoroutine(Coroutine coroutine)
	{
		if (coroutine != null)
		{
			hotRef.StopCoroutine(coroutine);
		}
	}

	public void StopCoroutine(IEnumerator coroutine)
	{
		if (coroutine != null)
		{
			hotRef.StopCoroutine(coroutine);
		}
	}

	public void StopAllCoroutines()
	{
		hotRef.StopAllCoroutines();
	}

	public Coroutine StartCoroutine(string coroutine, params object[] objs)
	{
		Type type = GetType();
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		MethodInfo method = type.GetMethod(coroutine, bindingAttr);
		if (method != null)
		{
			if (_dicCoroutines == null)
			{
				_dicCoroutines = new Dictionary<string, List<Coroutine>>();
			}
			if (!_dicCoroutines.ContainsKey(coroutine))
			{
				_dicCoroutines.set_Item(coroutine, new List<Coroutine>());
			}
			IEnumerator enumerator = (IEnumerator)HotHelper.InvokeWithFixedILBug(this, method, objs);
			if (enumerator != null && method.ReturnType == HotHelper.TypeIEnumerator)
			{
				Coroutine coroutine2 = StartCoroutine(enumerator);
				_dicCoroutines.get_Item(coroutine).Add(coroutine2);
				return coroutine2;
			}
			Debug.LogError("使用StartCoroutine执行了非协程方法：" + coroutine + ", type: " + type.FullName);
			return null;
		}
		Debug.LogError("没有找到协程：" + coroutine + ", type: " + type.FullName);
		return null;
	}

	public void StopCoroutine(string coroutine)
	{
		if (_dicCoroutines != null && _dicCoroutines.ContainsKey(coroutine))
		{
			for (int i = 0; i < _dicCoroutines.get_Item(coroutine).Count; i++)
			{
				StopCoroutine(_dicCoroutines.get_Item(coroutine).get_Item(i));
			}
			_dicCoroutines.get_Item(coroutine).Clear();
		}
	}

	public void InvokeRepeating(string funcName, float time, float repeatRate)
	{
		if (_dicInvokeCoroutines == null)
		{
			_dicInvokeCoroutines = new Dictionary<string, List<Coroutine>>();
		}
		Coroutine item = StartCoroutine(__CoroutineInvokeRepeating(funcName, time, repeatRate));
		if (!_dicInvokeCoroutines.ContainsKey(funcName))
		{
			_dicInvokeCoroutines.set_Item(funcName, new List<Coroutine>());
		}
		_dicInvokeCoroutines.get_Item(funcName).Add(item);
	}

	public void Invoke(string funcName, float time)
	{
		if (_dicInvokeCoroutines == null)
		{
			_dicInvokeCoroutines = new Dictionary<string, List<Coroutine>>();
		}
		Coroutine item = StartCoroutine(__CoroutineInvoke(funcName, time));
		if (!_dicInvokeCoroutines.ContainsKey(funcName))
		{
			_dicInvokeCoroutines.set_Item(funcName, new List<Coroutine>());
		}
		_dicInvokeCoroutines.get_Item(funcName).Add(item);
	}

	public void CancelInvoke(string coroutine)
	{
		if (_dicInvokeCoroutines != null && _dicInvokeCoroutines.ContainsKey(coroutine))
		{
			for (int i = 0; i < _dicInvokeCoroutines.get_Item(coroutine).Count; i++)
			{
				StopCoroutine(_dicInvokeCoroutines.get_Item(coroutine).get_Item(i));
			}
			_dicInvokeCoroutines.get_Item(coroutine).Clear();
		}
	}

	public void CancelInvoke()
	{
		if (_dicInvokeCoroutines == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<Coroutine>> dicInvokeCoroutine in _dicInvokeCoroutines)
		{
			if (dicInvokeCoroutine.Value != null)
			{
				for (int i = 0; i < dicInvokeCoroutine.Value.Count; i++)
				{
					StopCoroutine(dicInvokeCoroutine.Value.get_Item(i));
				}
			}
			dicInvokeCoroutine.Value.Clear();
		}
		_dicInvokeCoroutines.Clear();
	}

	private IEnumerator __CoroutineInvokeRepeating(string funcName, float time, float repeatRate)
	{
		yield return new WaitForSeconds(time);
		while (true)
		{
			BindingFlags opt = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo method = GetType().GetMethod(funcName, opt);
			if (method != null)
			{
				HotHelper.InvokeWithFixedILBug(this, method);
			}
			else
			{
				Debug.LogError("没有找到方法：" + funcName);
			}
			yield return new WaitForSeconds(repeatRate);
		}
	}

	private IEnumerator __CoroutineInvoke(string funcName, float time)
	{
		yield return new WaitForSeconds(time);
		BindingFlags opt = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		MethodInfo method = GetType().GetMethod(funcName, opt);
		if (method != null)
		{
			HotHelper.InvokeWithFixedILBug(this, method);
		}
		else
		{
			Debug.LogError("没有找到方法：" + funcName);
		}
	}

	public void SendMessage(string funcName)
	{
		HotBehaviour[] hotComponents = gameObject.GetHotComponents<HotBehaviour>();
		for (int i = 0; i < hotComponents.Length; i++)
		{
			MethodInfo overrideMethod = hotComponents[i].GetOverrideMethod(funcName);
			if (overrideMethod != null)
			{
				HotHelper.InvokeWithFixedILBug(hotComponents[i], overrideMethod);
			}
		}
	}

	public T GetComponent<T>() where T : Component
	{
		return hotRef.GetComponent<T>();
	}

	public static void Destroy(UnityEngine.Object obj, float t = 0f)
	{
		UnityEngine.Object.Destroy(obj, t);
	}

	public static void DestroyImmediate(UnityEngine.Object obj)
	{
		UnityEngine.Object.DestroyImmediate(obj);
	}

	public void __Init(HotBehaviourRef hotRef)
	{
		__InitComponents(hotRef);
		__InitVariables();
	}

	private void __InitComponents(HotBehaviourRef hotRef)
	{
		this.hotRef = hotRef;
		gameObject = hotRef.gameObject;
		transform = gameObject.transform;
		_hasUpdate = GetOverrideMethod("Update") != null;
		_hasLateUpdate = GetOverrideMethod("LateUpdate") != null;
		_hasFixedUpdate = GetOverrideMethod("FixedUpdate") != null;
	}

	private void __InitVariables()
	{
		List<FieldInfo> publicFields = HotHelper.GetPublicFields(GetType(), HotBaseType);
		for (int i = 0; i < publicFields.Count; i++)
		{
			object value = GetRef(publicFields.get_Item(i).Name, publicFields.get_Item(i).FieldType, out var isContainsKey);
			if (isContainsKey)
			{
				publicFields.get_Item(i).SetValue(this, value);
			}
		}
	}

	private MethodInfo GetOverrideMethod(string funcName)
	{
		Type type = GetType();
		MethodInfo methodInfo = null;
		do
		{
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			methodInfo = type.GetMethod(funcName, bindingAttr);
			if (methodInfo != null)
			{
				break;
			}
			type = type.BaseType;
		}
		while (!(type == HotBaseType) && type != null);
		return methodInfo;
	}

	public T GetRef<T>(string key)
	{
		object obj = GetRef(key, typeof(T), out var isContainsKey);
		if (!isContainsKey)
		{
			Debug.LogError("没有找到引用：" + key);
		}
		if (obj == null)
		{
			return default;
		}
		return (T)obj;
	}

	private object GetRef(string key, Type type, out bool isContainsKey)
	{
		try
		{
			if (type.IsSubclassOf(HotHelper.TypeUnityObject))
			{
				if (type.IsSubclassOf(HotHelper.TypeComponent))
				{
					UnityEngine.Object refUnityObject = hotRef.GetRefUnityObject(key, out isContainsKey);
					if (refUnityObject == null)
					{
						return null;
					}
					return ((GameObject)refUnityObject).GetComponent(type);
				}
				UnityEngine.Object refUnityObject2 = hotRef.GetRefUnityObject(key, out isContainsKey);
				if (refUnityObject2 == null)
				{
					return null;
				}
				if (type == HotHelper.TypeGameObject)
				{
					return (GameObject)refUnityObject2;
				}
				return refUnityObject2;
			}
			if (type.IsSubclassOf(HotBaseType))
			{
				UnityEngine.Object refUnityObject3 = hotRef.GetRefUnityObject(key, out isContainsKey);
				if (refUnityObject3 == null)
				{
					return null;
				}
				return ((GameObject)refUnityObject3).GetHotComponent(type);
			}
			if (type == HotHelper.TypeString)
			{
				string refCommon = hotRef.GetRefCommon(key, out isContainsKey);
				if (!isContainsKey)
				{
					return null;
				}
				return refCommon;
			}
			if (type.IsValueType || type == HotHelper.TypeString)
			{
				string refCommon2 = hotRef.GetRefCommon(key, out isContainsKey);
				if (!isContainsKey)
				{
					return null;
				}
				try
				{
					if (type == HotHelper.TypeWMInt)
					{
						return (WMInt)int.Parse(refCommon2);
					}
					if (type == HotHelper.TypeWMBool)
					{
						return (WMBool)bool.Parse(refCommon2);
					}
					if (type == HotHelper.TypeWMFloat)
					{
						return (WMFloat)float.Parse(refCommon2);
					}
					if (type == HotHelper.TypeWMLong)
					{
						return (WMLong)long.Parse(refCommon2);
					}
					if (type == HotHelper.TypeInt)
					{
						return int.Parse(refCommon2);
					}
					if (type == HotHelper.TypeBool)
					{
						return bool.Parse(refCommon2);
					}
					if (type == HotHelper.TypeFloat)
					{
						return float.Parse(refCommon2);
					}
					if (type == HotHelper.TypeLong)
					{
						return long.Parse(refCommon2);
					}
					if (type == HotHelper.TypeDouble)
					{
						return double.Parse(refCommon2);
					}
					if (type == HotHelper.TypeUInt)
					{
						return uint.Parse(refCommon2);
					}
					if (type == HotHelper.TypeShort)
					{
						return short.Parse(refCommon2);
					}
					if (type.IsEnum)
					{
						return HotHelper.ParseEnum(type, refCommon2);
					}
					if (type == HotHelper.TypeVector3)
					{
						return HotHelper.ParseVector3(refCommon2);
					}
					if (type == HotHelper.TypeVector2)
					{
						return HotHelper.ParseVector2(refCommon2);
					}
					if (type == HotHelper.TypeColor)
					{
						return HotHelper.ParseColor4(refCommon2);
					}
					throw new Exception(string.Concat("unkown common type: ", type, "（key:", key, "，scriptName:", hotRef.hotBehaviourName, ")"));
				}
				catch (Exception ex)
				{
					throw new Exception(string.Concat("error parse type: ", type, "（key:", key, "，value:", refCommon2, "，scriptName:", hotRef.hotBehaviourName, ")， Exception: ", ex.ToString()));
				}
			}
			if (type.IsArray || (type.IsGenericType && type.GetGenericTypeDefinition() == HotHelper.TypeList))
			{
				Type type2 = null;
				if (type.IsArray)
				{
					type2 = type.GetElementType();
				}
				else
				{
					FieldInfo field = GetType().GetField(key, BindingFlags.Instance | BindingFlags.Public);
					if (field == null)
					{
						throw new Exception("ERROR LIST FIELD: " + key);
					}
					type2 = HotHelper.GetElementByList(field);
				}
				isContainsKey = false;
				if (type2.IsArray || (type2.IsGenericType && type2.GetGenericTypeDefinition() == HotHelper.TypeList))
				{
					return null;
				}
				List<object> list = new List<object>();
				List<string> list2 = ((!type2.IsSubclassOf(HotHelper.TypeUnityObject) && !type2.IsSubclassOf(HotBaseType)) ? hotRef.ReferencesCommon.Keys.ToList() : hotRef.ReferencesObject.Keys.ToList());
				for (int i = 0; i < list2.Count; i++)
				{
					string[] array = list2.get_Item(i).Split('[');
					if (array.Length == 1)
					{
						continue;
					}
					if (array.Length != 2)
					{
						throw new Exception("引用的数组KEY格式不正确：" + list2.get_Item(i));
					}
					if (!(array[0] == key))
					{
						continue;
					}
					int num = int.Parse(array[1].Split(']')[0]);
					isContainsKey = true;
					bool isContainsKey2 = false;
					object value = GetRef(list2.get_Item(i), type2, out isContainsKey2);
					if (!isContainsKey2)
					{
						throw new Exception("没有找到数组子项：" + list2.get_Item(i) + "， itemType：" + type2);
					}
					int count = list.Count;
					if (num >= count)
					{
						for (int j = 0; j < num - count + 1; j++)
						{
							list.Add(null);
						}
					}
					list.set_Item(num, value);
				}
				if (type.IsArray)
				{
					Array array2 = Array.CreateInstance(type2, list.Count);
					if (list.Count > 0)
					{
						Array.Copy(list.ToArray(), array2, array2.Length);
					}
					return array2;
				}
				object obj = Activator.CreateInstance(type);
				if (list.Count > 0)
				{
					BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
					MethodInfo method = obj.GetType().GetMethod("Add", bindingAttr);
					for (int k = 0; k < list.Count; k++)
					{
						HotHelper.InvokeWithFixedILBug(obj, method, new object[1] { list.get_Item(k) });
					}
				}
				return obj;
			}
			isContainsKey = false;
			return null;
		}
		catch (Exception ex2)
		{
			throw new Exception("反射赋值失败！脚本：" + hotRef.hotBehaviourName + "，字段: " + key + ", 字段类型: " + type.FullName + ", 例外信息：" + ex2.ToString());
		}
	}

	public static bool operator ==(HotBehaviour hot1, HotBehaviour hot2)
	{
		if (object.Equals(hot1, null))
		{
			return object.Equals(hot2, null) || hot2.gameObject == null;
		}
		if (object.Equals(hot2, null))
		{
			return object.Equals(hot1, null) || hot1.gameObject == null;
		}
		return object.Equals(hot1, hot2);
	}

	public static bool operator !=(HotBehaviour hot1, HotBehaviour hot2)
	{
		return !(hot1 == hot2);
	}

	public static string LANG(string key)
	{
		return WMClientLanguage.GetString("Key" + key);
	}
}
