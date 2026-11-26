using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PhysicsSimulation;
using UnityEngine;

namespace Azur.Gameplay.Range;

[Serializable]
public class RangeData
{
	public ERangeType rangeType;

	public float radius = 10f;

	public float height = 40f;

	public EAxisDirection axisDirection = EAxisDirection.YAxis;

	public Vector3 boxSize = new Vector3(20f, 20f, 20f);

	public const float DEFAULT_FLOAT_ENCODING_MULTIPLIER = 1000f;

	public static int EncodeFloat(float floatValue, float multiplier = 1000f)
	{
		return Mathf.RoundToInt(floatValue * multiplier);
	}

	public static float DecodeFloat(int encodedValue, float multiplier = 1000f)
	{
		return (float)encodedValue / multiplier;
	}

	public void Deserialize(string str)
	{
		List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
		resultList.Clear();
		str.ToListInt(ref resultList);
		Deserialize(resultList);
		resultList.Clear();
		AzurCollectionPool<List<int>, int>.Release(resultList);
	}

	public void Deserialize(List<int> list)
	{
		if (list.Count == 0)
		{
			rangeType = ERangeType.None;
			return;
		}
		rangeType = (ERangeType)list.get_Item(0);
		switch (rangeType)
		{
		case ERangeType.Sphere:
			if (list.Count > 1)
			{
				radius = DecodeFloat(list.get_Item(1));
			}
			break;
		case ERangeType.Capsule:
			switch (list.Count)
			{
			case 2:
				break;
			case 3:
				height = DecodeFloat(list.get_Item(2));
				break;
			default:
				axisDirection = (EAxisDirection)list.get_Item(3);
				goto case 3;
			case 1:
				return;
			}
			radius = DecodeFloat(list.get_Item(1));
			break;
		case ERangeType.Box:
			if (list.Count > 3)
			{
				boxSize = new Vector3(DecodeFloat(list.get_Item(1)), DecodeFloat(list.get_Item(2)), DecodeFloat(list.get_Item(3)));
			}
			break;
		}
	}

	public string Serialize()
	{
		return rangeType switch
		{
			ERangeType.Sphere => $"{(int)rangeType}|{EncodeFloat(radius)}", 
			ERangeType.Capsule => $"{(int)rangeType}|{EncodeFloat(radius)}|{EncodeFloat(height)}|{(int)axisDirection}", 
			ERangeType.Box => $"{(int)rangeType}|{EncodeFloat(boxSize.x)}|{EncodeFloat(boxSize.y)}|{EncodeFloat(boxSize.z)}", 
			_ => "", 
		};
	}

	public RangeData()
	{
		rangeType = ERangeType.None;
	}

	public RangeData(ERangeType inRangeType)
	{
		rangeType = inRangeType;
	}
}
