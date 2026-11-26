using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public class NodeSnapshot
{
	public Transform root;

	public TransformData transform;

	public RectTransformData rectTransform;

	[SerializeReference]
	public ICaptureData[] extendedData = Array.Empty<ICaptureData>();

	public T GetExtended<T>() where T : ICaptureData
	{
		for (int i = 0; i < extendedData.Length; i++)
		{
			ICaptureData captureData = extendedData[i];
			if (captureData is T)
			{
				return (T)captureData;
			}
		}
		return default;
	}

	public ICaptureData GetExtended(Type type)
	{
		for (int i = 0; i < extendedData.Length; i++)
		{
			ref ICaptureData reference = ref extendedData[i];
			if (reference?.GetType() == type)
			{
				return reference;
			}
		}
		return null;
	}

	public static bool Equals(NodeSnapshot a, NodeSnapshot b, ICaptureDataFactory[] factories = null)
	{
		if (a == null || b == null)
		{
			return a == b;
		}
		if (!a.transform.Equals(b.transform))
		{
			return false;
		}
		if (!a.rectTransform.Equals(b.rectTransform))
		{
			return false;
		}
		int num = 0;
		int i = 0;
		while (true)
		{
			if (num < a.extendedData.Length && !CaptureDataTypeSet.IsCapturable(factories, a.extendedData[num]))
			{
				num++;
				continue;
			}
			for (; i < b.extendedData.Length && !CaptureDataTypeSet.IsCapturable(factories, b.extendedData[i]); i++)
			{
			}
			bool flag = num >= a.extendedData.Length;
			bool flag2 = i >= b.extendedData.Length;
			if (flag | flag2)
			{
				return flag & flag2;
			}
			if (!a.extendedData[num].Equals(b.extendedData[i]))
			{
				break;
			}
			num++;
			i++;
		}
		return false;
	}

	public void CopyFrom(NodeSnapshot otherNode)
	{
		root = otherNode.root;
		transform = ReflectionCopyUtility.CopyObject(otherNode.transform, transform);
		rectTransform = ReflectionCopyUtility.CopyObject(otherNode.rectTransform, rectTransform);
		int num = otherNode.extendedData.Length;
		ICaptureData[] array = ((num <= 1 && extendedData.Length == num) ? extendedData : new ICaptureData[num]);
		RangeEnumerator enumerator = (0..num).GetEnumerator();
		while (enumerator.MoveNext())
		{
			int current = enumerator.Current;
			ICaptureData captureData = otherNode.extendedData[current];
			Type type = captureData.GetType();
			array[current] = ReflectionCopyUtility.CopyObject(captureData, GetExtended(type), 7);
		}
		extendedData = array;
	}

	public static bool EqualsExtend(NodeSnapshot a, NodeSnapshot b)
	{
		return true;
	}
}
