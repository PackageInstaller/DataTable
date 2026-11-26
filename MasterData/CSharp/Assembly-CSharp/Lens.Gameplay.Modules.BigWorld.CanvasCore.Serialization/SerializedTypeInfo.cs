using System;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

[Serializable]
public class SerializedTypeInfo : ISerializedReflectedInfo, ISerializationCallbackReceiver
{
	[SerializeField]
	private string _baseInfo;

	[NonSerialized]
	private Type _type;

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		if (_type != null)
		{
			_baseInfo = _type.FullName;
		}
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		if (_baseInfo != null)
		{
			_type = ReflectionTools.GetType(_baseInfo, fallbackNoNamespace: true);
		}
	}

	public SerializedTypeInfo()
	{
	}

	public SerializedTypeInfo(Type info)
	{
		_baseInfo = null;
		_type = info;
	}

	public MemberInfo AsMemberInfo()
	{
		return _type;
	}

	public string AsString()
	{
		return _baseInfo;
	}

	public override string ToString()
	{
		return _baseInfo;
	}

	public static implicit operator Type(SerializedTypeInfo value)
	{
		return value?._type;
	}
}
