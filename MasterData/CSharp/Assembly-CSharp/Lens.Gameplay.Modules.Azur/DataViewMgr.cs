using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Core.Play;

namespace Lens.Gameplay.Modules.Azur;

public class DataViewMgr : BasePlay
{
	[AttributeUsage(AttributeTargets.Property)]
	private class ViewAttribute : Attribute
	{
		public string describe;

		public int order { get; private set; }

		public ViewAttribute(string describe, [CallerLineNumber] int order = 0)
		{
			this.describe = describe;
			this.order = order;
		}
	}

	private List<IDataView> _dataViews;

	[View("测试", 17)]
	public static TestDataView testDV { get; private set; }

	public T Adopt<T>(Action<DataView> onDirty) where T : DataView
	{
		foreach (IDataView dataView in _dataViews)
		{
			if (dataView is T result)
			{
				dataView.Adopt(onDirty);
				return result;
			}
		}
		return null;
	}

	public T Abandon<T>(Action<DataView> onDirty) where T : DataView
	{
		foreach (IDataView dataView in _dataViews)
		{
			if (dataView as T != null)
			{
				dataView.Abandon(onDirty);
				break;
			}
		}
		return null;
	}

	public T Abandon<T>(T dataView, Action<DataView> onDirty) where T : DataView
	{
		((IDataView)dataView)?.Abandon(onDirty);
		return null;
	}

	protected override void OnCreate()
	{
		_InjectDataViews();
	}

	protected override void OnDispose()
	{
		foreach (IDataView dataView in _dataViews)
		{
			dataView.Dispose();
		}
	}

	private void _InjectDataViews()
	{
		_dataViews = new List<IDataView>();
		foreach (PropertyInfo item2 in from p in typeof(DataViewMgr).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where Attribute.IsDefined(p, typeof(ViewAttribute))
			orderby p.GetCustomAttribute<ViewAttribute>().order
			select p)
		{
			if (item2.CanWrite)
			{
				object obj = Activator.CreateInstance(item2.PropertyType);
				item2.SetValue(null, obj);
				if (obj is IDataView item)
				{
					_dataViews.Add(item);
				}
			}
		}
		foreach (IDataView dataView in _dataViews)
		{
			dataView.Create();
		}
	}
}
