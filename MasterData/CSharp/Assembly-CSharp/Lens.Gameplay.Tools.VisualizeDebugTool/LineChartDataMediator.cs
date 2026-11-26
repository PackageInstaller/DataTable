using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class LineChartDataMediator
{
	public IList<Vector2> Inject<T>(IList<T> vertexs)
	{
		IList<Vector2> list = new List<Vector2>();
		PropertyInfo[] properties = typeof(T).GetProperties();
		foreach (T vertex in vertexs)
		{
			float x = 0f;
			float y = 0f;
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (propertyInfo.Name.Equals("xValue"))
				{
					x = (float)propertyInfo.GetValue(vertex, null);
				}
				if (propertyInfo.Name.Equals("yValue"))
				{
					y = (float)propertyInfo.GetValue(vertex, null);
				}
			}
			list.Add(new Vector2(x, y));
		}
		return list;
	}

	public IList<Vector2>[] Inject<T>(IList<T>[] vertexs)
	{
		IList<Vector2>[] array = new IList<Vector2>[vertexs.Length];
		for (int i = 0; i < vertexs.Length; i++)
		{
			array.SetValue(Inject(vertexs[i]), i);
		}
		return array;
	}

	public IList<Vector2> Inject(IList<Vector2> vertexs)
	{
		return vertexs;
	}
}
