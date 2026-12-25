using System;
using System.Collections.Generic;
using System.Reflection;

namespace BlackJack.ProjectU.Common;

public class PropertyBinder<T> where T : class
{
	private delegate void BindHandler(T p1);

	private delegate void UnBindHandler(T p1);

	private readonly List<BindHandler> _0024oyA = new List<BindHandler>();

	private readonly List<UnBindHandler> _0024OyA = new List<UnBindHandler>();

	public void _0024Ppb<TProperty>(string p1, BindableProperty<TProperty>.ValueChangedHandler p2, BindingFlags p3) where TProperty : IEquatable<TProperty>
	{
		FieldInfo fieldInfo = typeof(T).GetField(p1, BindingFlags.Instance | p3);
		if (fieldInfo == null)
		{
			throw new Exception($"Unable to find BindableProperty field \"{typeof(T).Name}.{p1}\"");
		}
		_0024oyA.Add((T p4) =>
		{
			_0024rpb<TProperty>(p1, p4, fieldInfo).OnValueChanged += p2;
		});
		_0024OyA.Add((T p4) =>
		{
			_0024rpb<TProperty>(p1, p4, fieldInfo).OnValueChanged -= p2;
		});
	}

	public void _0024qpb(T p1)
	{
		if (p1 != null)
		{
			_0024oyA.ForEach((BindHandler bindHandler) =>
			{
				bindHandler(p1);
			});
		}
	}

	public void _0024Qpb(T p1)
	{
		if (p1 != null)
		{
			_0024OyA.ForEach((UnBindHandler unBindHandler) =>
			{
				unBindHandler(p1);
			});
		}
	}

	private BindableProperty<TProperty> _0024rpb<TProperty>(string p1, T p2, FieldInfo p3) where TProperty : IEquatable<TProperty>
	{
		return (p3.GetValue(p2) as BindableProperty<TProperty>) ?? throw new Exception($"Illegal bindableproperty field \"{typeof(T).Name}.{p1}\"");
	}
}
