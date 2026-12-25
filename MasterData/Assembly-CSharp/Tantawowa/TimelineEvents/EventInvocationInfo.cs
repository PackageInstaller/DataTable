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

	public EventInvocationInfo(string p1, Behaviour p2, MethodInfo p3)
	{
		Key = p1;
		MethodInfo = p3;
		TargetBehaviour = p2;
	}

	public void Invoke(object p1)
	{
		if (MethodInfo != null)
		{
			MethodInfo.Invoke(TargetBehaviour, new object[1] { p1 });
		}
	}

	public void InvokEnum(int p1)
	{
		object obj = Enum.ToObject(MethodInfo.GetParameters()[0].ParameterType, p1);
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

	public void Invoke(bool p1, string p2)
	{
		try
		{
			if (p1)
			{
				Type parameterType = MethodInfo.GetParameters()[0].ParameterType;
				if (parameterType.IsEnum)
				{
					Invoke(p2.ConvertToType<int>());
				}
				else if (SupportedTypes.Contains(parameterType))
				{
					if (parameterType == typeof(string))
					{
						Invoke(p2);
						return;
					}
					if (parameterType == typeof(int))
					{
						Invoke(p2.ConvertToType<int>());
						return;
					}
					if (parameterType == typeof(float))
					{
						Invoke(p2.ConvertToType<float>());
						return;
					}
					if (parameterType == typeof(bool))
					{
						Invoke(p2.ConvertToType<bool>());
						return;
					}
					Debug.Log("Could not parse argument value " + p2 + " for method " + MethodInfo.Name + ". Ignoring");
				}
				else
				{
					Debug.Log("Could not parse argument value " + p2 + " for method " + MethodInfo.Name + ". Ignoring");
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
