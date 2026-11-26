using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ProtoContract]
public class BoneAnim
{
	[ProtoMember(1)]
	public string name { get; set; }

	[ProtoMember(2)]
	public int index { get; set; }

	[ProtoMember(3)]
	public bool isLoop { get; set; }

	[ProtoMember(4)]
	public short frameCount { get; set; }

	[ProtoMember(5)]
	public List<int> positionData { get; set; } = new List<int>();

	[ProtoMember(6)]
	public List<int> rotationData { get; set; } = new List<int>();

	[ProtoMember(7)]
	public List<int> scaleData { get; set; } = new List<int>();

	public Vector3 GetPosition(int frameIndex)
	{
		int num = frameIndex * 3;
		if (num + 2 >= positionData.Count)
		{
			return Vector3.zero;
		}
		int value = positionData.get_Item(num);
		int value2 = positionData.get_Item(num + 1);
		return new Vector3(z: FixedPoint.FixedToFloat(positionData.get_Item(num + 2)), x: FixedPoint.FixedToFloat(value), y: FixedPoint.FixedToFloat(value2));
	}

	public Vector3 GetRotation(int frameIndex)
	{
		int num = frameIndex * 3;
		if (num + 2 >= rotationData.Count)
		{
			return Vector3.zero;
		}
		int value = rotationData.get_Item(num);
		int value2 = rotationData.get_Item(num + 1);
		return new Vector3(z: FixedPoint.FixedToFloat(rotationData.get_Item(num + 2)), x: FixedPoint.FixedToFloat(value), y: FixedPoint.FixedToFloat(value2));
	}

	public Vector3 GetScale(int frameIndex)
	{
		int num = frameIndex * 3;
		if (num + 2 >= scaleData.Count)
		{
			return Vector3.one;
		}
		int value = scaleData.get_Item(num);
		int value2 = scaleData.get_Item(num + 1);
		return new Vector3(z: FixedPoint.FixedToFloat(scaleData.get_Item(num + 2)), x: FixedPoint.FixedToFloat(value), y: FixedPoint.FixedToFloat(value2));
	}
}
