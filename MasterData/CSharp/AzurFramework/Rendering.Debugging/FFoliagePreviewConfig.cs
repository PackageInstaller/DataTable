using System;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Rendering.Debugging;

[Serializable]
public struct FFoliagePreviewConfig
{
	public const int kMaxCount = 1023;

	public GDiskOriented sampleDisk;

	[Range(1f, 1023f)]
	public int count;

	public Mesh mesh;

	public Material material;

	[Range(0f, 1f)]
	public float scaleRandom;

	[Range(0f, 1f)]
	public float yawRandom;

	public static FFoliagePreviewConfig kDefault = new FFoliagePreviewConfig
	{
		sampleDisk = new GDiskOriented(0f, kfloat3.up, 10f, kfloat3.right),
		count = 256,
		scaleRandom = 0.1f,
		yawRandom = 0.1f
	};

	public bool Valid
	{
		get
		{
			if (mesh != null && material != null)
			{
				return count > 0;
			}
			return false;
		}
	}
}
