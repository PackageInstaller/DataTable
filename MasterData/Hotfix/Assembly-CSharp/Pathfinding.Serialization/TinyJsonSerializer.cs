using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using Pathfinding.Util;
using Pathfinding.WindowsStore;
using UnityEngine;

namespace Pathfinding.Serialization;

public class TinyJsonSerializer
{
	private StringBuilder output = new StringBuilder();

	private Dictionary<Type, Action<object>> serializers = new Dictionary<Type, Action<object>>();

	private static readonly CultureInfo invariantCulture = CultureInfo.InvariantCulture;

	public static void Serialize(object obj, StringBuilder output)
	{
		TinyJsonSerializer tinyJsonSerializer = new TinyJsonSerializer();
		tinyJsonSerializer.output = output;
		tinyJsonSerializer.Serialize(obj);
	}

	private TinyJsonSerializer()
	{
		serializers.set_Item(typeof(float), (Action<object>)((object v) =>
		{
			output.Append(((float)v).ToString("R", invariantCulture));
		}));
		serializers.set_Item(typeof(bool), (Action<object>)((object v) =>
		{
			output.Append(((bool)v) ? "true" : "false");
		}));
		Dictionary<Type, Action<object>> dictionary = serializers;
		Type typeFromHandle = typeof(Version);
		Dictionary<Type, Action<object>> dictionary2 = serializers;
		Type typeFromHandle2 = typeof(uint);
		Action<object> action;
		serializers.set_Item(typeof(int), action = (object v) =>
		{
			output.Append(v.ToString());
		});
		Action<object> value;
		dictionary2.set_Item(typeFromHandle2, value = action);
		dictionary.set_Item(typeFromHandle, value);
		serializers.set_Item(typeof(string), (Action<object>)((object v) =>
		{
			output.AppendFormat("\"{0}\"", v.ToString().Replace("\"", "\\\""));
		}));
		serializers.set_Item(typeof(Vector2), (Action<object>)((object v) =>
		{
			output.AppendFormat("{{ \"x\": {0}, \"y\": {1} }}", ((Vector2)v).x.ToString("R", invariantCulture), ((Vector2)v).y.ToString("R", invariantCulture));
		}));
		serializers.set_Item(typeof(Vector3), (Action<object>)((object v) =>
		{
			output.AppendFormat("{{ \"x\": {0}, \"y\": {1}, \"z\": {2} }}", ((Vector3)v).x.ToString("R", invariantCulture), ((Vector3)v).y.ToString("R", invariantCulture), ((Vector3)v).z.ToString("R", invariantCulture));
		}));
		serializers.set_Item(typeof(Pathfinding.Util.Guid), (Action<object>)((object v) =>
		{
			output.AppendFormat("{{ \"value\": \"{0}\" }}", v.ToString());
		}));
		serializers.set_Item(typeof(LayerMask), (Action<object>)((object v) =>
		{
			output.AppendFormat("{{ \"value\": {0} }}", ((int)(LayerMask)v).ToString());
		}));
	}

	private void Serialize(object obj)
	{
		if (obj == null)
		{
			output.Append("null");
			return;
		}
		Type type = obj.GetType();
		Type typeInfo = WindowsStoreCompatibility.GetTypeInfo(type);
		if (serializers.ContainsKey(type))
		{
			serializers.get_Item(type)(obj);
			return;
		}
		if (typeInfo.IsEnum)
		{
			output.Append("\"" + obj.ToString() + "\"");
			return;
		}
		if (obj is IList)
		{
			output.Append("[");
			IList list = obj as IList;
			for (int i = 0; i < list.Count; i++)
			{
				if (i != 0)
				{
					output.Append(", ");
				}
				Serialize(list.get_Item(i));
			}
			output.Append("]");
			return;
		}
		if (obj is UnityEngine.Object)
		{
			SerializeUnityObject(obj as UnityEngine.Object);
			return;
		}
		bool flag = typeInfo.GetCustomAttributes(typeof(JsonOptInAttribute), inherit: true).Length != 0;
		output.Append("{");
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		bool flag2 = false;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if ((!flag && fieldInfo.IsPublic) || fieldInfo.GetCustomAttributes(typeof(JsonMemberAttribute), inherit: true).Length != 0)
			{
				if (flag2)
				{
					output.Append(", ");
				}
				flag2 = true;
				output.AppendFormat("\"{0}\": ", fieldInfo.Name);
				Serialize(fieldInfo.GetValue(obj));
			}
		}
		output.Append("}");
	}

	private void QuotedField(string name, string contents)
	{
		output.AppendFormat("\"{0}\": \"{1}\"", name, contents);
	}

	private void SerializeUnityObject(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			Serialize(null);
			return;
		}
		output.Append("{");
		QuotedField("Name", obj.name);
		output.Append(", ");
		QuotedField("Type", obj.GetType().FullName);
		Component component = obj as Component;
		GameObject gameObject = obj as GameObject;
		if (component != null || gameObject != null)
		{
			if (component != null && gameObject == null)
			{
				gameObject = component.gameObject;
			}
			UnityReferenceHelper unityReferenceHelper = gameObject.GetComponent<UnityReferenceHelper>();
			if (unityReferenceHelper == null)
			{
				unityReferenceHelper = gameObject.AddComponent<UnityReferenceHelper>();
			}
			unityReferenceHelper.Reset();
			output.Append(", ");
			QuotedField("GUID", unityReferenceHelper.GetGUID().ToString());
		}
		output.Append("}");
	}
}
