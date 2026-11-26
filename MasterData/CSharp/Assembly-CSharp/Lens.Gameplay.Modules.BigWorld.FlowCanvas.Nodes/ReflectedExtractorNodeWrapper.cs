using System;
using System.Collections.Generic;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Description("Chose and expose any number of fields or properties of the type. If you only require a single field / property, it's better to get that field / property directly without an Extractor.")]
[Icon("", false, "GetRuntimeIconType")]
public class ReflectedExtractorNodeWrapper<T> : FlowNode
{
	private static Dictionary<string, MemberInfo> _memberInfos;

	private static List<string> _instanceMemberNames;

	private static List<string> _staticMemberNames;

	[SerializeField]
	private List<string> _selectedInstanceMembers;

	[NonSerialized]
	private BaseReflectedExtractorNode extractorNode;

	public override string name => $"Extract ({typeof(T).FriendlyName()})";

	public Type GetRuntimeIconType()
	{
		return typeof(T);
	}

	private static void PopulateInfos()
	{
		if (_memberInfos != null)
		{
			return;
		}
		_memberInfos = new Dictionary<string, MemberInfo>(StringComparer.Ordinal);
		_instanceMemberNames = new List<string>();
		_staticMemberNames = new List<string>();
		Type typeFromHandle = typeof(T);
		FieldInfo[] array = typeFromHandle.RTGetFields();
		foreach (FieldInfo fieldInfo in array)
		{
			if (!(fieldInfo == null) && fieldInfo.IsPublic && !fieldInfo.IsObsolete())
			{
				_memberInfos.set_Item(fieldInfo.Name, (MemberInfo)fieldInfo);
				(fieldInfo.IsStatic ? _staticMemberNames : _instanceMemberNames).Add(fieldInfo.Name);
			}
		}
		PropertyInfo[] array2 = typeFromHandle.RTGetProperties();
		foreach (PropertyInfo propertyInfo in array2)
		{
			if (!(propertyInfo == null) && !propertyInfo.IsIndexerProperty() && !propertyInfo.IsObsolete())
			{
				MethodInfo methodInfo = propertyInfo.RTGetGetMethod();
				if (!(methodInfo == null) && methodInfo.IsPublic)
				{
					_memberInfos.set_Item(propertyInfo.Name, (MemberInfo)methodInfo);
					(methodInfo.IsStatic ? _staticMemberNames : _instanceMemberNames).Add(propertyInfo.Name);
				}
			}
		}
	}

	protected override void RegisterPorts()
	{
		PopulateInfos();
		if (_selectedInstanceMembers == null)
		{
			_selectedInstanceMembers = new List<string>();
		}
		MemberInfo[] array = new MemberInfo[_selectedInstanceMembers.Count];
		for (int i = 0; i < _selectedInstanceMembers.Count; i++)
		{
			string text = _selectedInstanceMembers.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				_memberInfos.TryGetValue(text, out var value);
				array[i] = value;
			}
		}
		extractorNode = BaseReflectedExtractorNode.GetExtractorNode(typeof(T), isStatic: false, array);
		if (extractorNode != null)
		{
			extractorNode.RegisterPorts(this);
		}
	}
}
