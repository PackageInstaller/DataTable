using System;
using System.Linq;
using System.Reflection;
using Tantawowa.Extensions;
using UnityEngine;

namespace Tantawowa.TimelineEvents;

public class EventInvocationInfo
{
	public Behaviour TargetBehaviour;

	public MethodInfo MethodInfo;

	public static Type[] SupportedTypes = new Type[4]
	{
		typeof(string),
		typeof(float),
		typeof(int),
		typeof(bool)
	};

	public string Key;

	public EventInvocationInfo(string _1, Behaviour _1, MethodInfo _1)
	{
		Key = _1;
		MethodInfo = _1;
		TargetBehaviour = _1;
	}

	public void Invoke(object _1)
	{
		if (MethodInfo != null)
		{
			MethodInfo.Invoke(TargetBehaviour, new object[1] { _1 });
		}
	}

	public void InvokEnum(int _1)
	{
		object obj = Enum.ToObject(MethodInfo.GetParameters()[0].ParameterType, _1);
		if (MethodInfo != null)
		{
			MethodInfo.Invoke(TargetBehaviour, new object[1] { obj });
		}
	}

	public void InvokeNoArgs()
	{
		if (MethodInfo != null)
		{
			MethodInfo.Invoke(TargetBehaviour, null);
		}
	}

	public void Invoke(bool _1, string _1)
	{
		try
		{
			if (_1)
			{
				Type parameterType = MethodInfo.GetParameters()[0].ParameterType;
				if (parameterType.IsEnum)
				{
					Invoke(_1.ConvertToType<int>());
				}
				else if (SupportedTypes.Contains(parameterType))
				{
					if (parameterType == typeof(string))
					{
						Invoke(_1);
						return;
					}
					if (parameterType == typeof(int))
					{
						Invoke(_1.ConvertToType<int>());
						return;
					}
					if (parameterType == typeof(float))
					{
						Invoke(_1.ConvertToType<float>());
						return;
					}
					if (parameterType == typeof(bool))
					{
						Invoke(_1.ConvertToType<bool>());
						return;
					}
					Debug.Log("Could not parse argument value " + _1 + " for method " + MethodInfo.Name + ". Ignoring");
				}
				else
				{
					Debug.Log("Could not parse argument value " + _1 + " for method " + MethodInfo.Name + ". Ignoring");
				}
			}
			else
			{
				InvokeNoArgs();
			}
		}
		catch (Exception ex)
		{
			Debug.Log("Exception while executing timeline event " + MethodInfo.Name + " " + ex);
		}
	}
}
