using System;
using System.Collections.Generic;
using System.Reflection;

namespace BlackJack.ProjectU.Common;

public class PropertyBinder<T> where T : class
{
	private delegate void BindHandler(T _1);

	private delegate void UnBindHandler(T _1);

	private readonly List<BindHandler> _0024QXA = new List<BindHandler>();

	private readonly List<UnBindHandler> _0024rXA = new List<UnBindHandler>();

	public void _0024iOb<TProperty>(string _1, BindableProperty<TProperty>.ValueChangedHandler _1, BindingFlags _1) where TProperty : IEquatable<TProperty>
	{
		FieldInfo fieldInfo = typeof(T).GetField(_1, BindingFlags.Instance | _1);
		if (fieldInfo == null)
		{
			throw new Exception($"Unable to find BindableProperty field \"{typeof(T).Name}.{_1}\"");
		}
		_0024QXA.Add((T val) =>
		{
			_0024JOb<TProperty>(_1, val, fieldInfo).OnValueChanged += _1;
		});
		_0024rXA.Add((T val) =>
		{
			_0024JOb<TProperty>(_1, val, fieldInfo).OnValueChanged -= _1;
		});
	}

	public void _0024IOb(T _1)
	{
		if (_1 != null)
		{
			_0024QXA.ForEach((BindHandler bindHandler) =>
			{
				bindHandler(_1);
			});
		}
	}

	public void _0024jOb(T _1)
	{
		if (_1 != null)
		{
			_0024rXA.ForEach((UnBindHandler unBindHandler) =>
			{
				unBindHandler(_1);
			});
		}
	}

	private BindableProperty<TProperty> _0024JOb<TProperty>(string _1, T _1, FieldInfo _1) where TProperty : IEquatable<TProperty>
	{
		return (_1.GetValue(_1) as BindableProperty<TProperty>) ?? throw new Exception($"Illegal bindableproperty field \"{typeof(T).Name}.{_1}\"");
	}
}
