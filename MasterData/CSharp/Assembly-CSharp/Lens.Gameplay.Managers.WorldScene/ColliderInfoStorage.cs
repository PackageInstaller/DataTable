using System;
using System.IO;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderInfoStorage : IDisposable
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct ColliderInfo2Blob
	{
		public byte eventNameEnterIndex;

		public byte eventNameExitIndex;

		public byte auxBusNameEnterIndex;

		public byte auxBusNameExitIndex;

		public byte groupNameEnterIndex;

		public byte groupNameExitIndex;

		public byte stateNameEnterIndex;

		public byte stateNameExitIndex;

		public byte soundNameIndex;

		public byte colliderType;

		public byte direction;

		public byte colliderCategory;

		public float radius;

		public float height;

		public int layer;

		public uint attribBits;

		public Vector3 position;

		public Vector3 eulerAngles;

		public Vector3 lossyScale;

		public Vector3 center;

		public Vector3 size;

		public int lodMeshStart;

		public int lodMeshCount;

		public bool isTerrain
		{
			get
			{
				return (attribBits & 1) != 0;
			}
			set
			{
				attribBits = (value ? (attribBits | 1) : (attribBits & 0xFFFFFFFEu));
			}
		}

		public bool convex
		{
			get
			{
				return (attribBits & 2) != 0;
			}
			set
			{
				attribBits = (value ? (attribBits | 2) : (attribBits & 0xFFFFFFFDu));
			}
		}

		public bool isTrigger
		{
			get
			{
				return (attribBits & 4) != 0;
			}
			set
			{
				attribBits = (value ? (attribBits | 4) : (attribBits & 0xFFFFFFFBu));
			}
		}
	}

	private byte[] _rawData;

	private GCHandle _handle;

	private unsafe byte* _basePtr;

	private int[] _lodMeshes;

	private static readonly ProfilerMarker GetBlobMarker = new ProfilerMarker("ColliderInfo2.GetBlob");

	public int BlobCount { get; private set; }

	public int BlobSize { get; private set; }

	public unsafe ColliderInfoStorage(string path)
	{
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		BlobCount = binaryReader.ReadInt32();
		BlobSize = Marshal.SizeOf<ColliderInfo2Blob>();
		int count = BlobCount * BlobSize;
		_rawData = binaryReader.ReadBytes(count);
		_handle = GCHandle.Alloc(_rawData, GCHandleType.Pinned);
		_basePtr = (byte*)(void*)_handle.AddrOfPinnedObject();
		int num = binaryReader.ReadInt32();
		_lodMeshes = new int[num];
		for (int i = 0; i < num; i++)
		{
			_lodMeshes[i] = binaryReader.ReadInt32();
		}
	}

	public unsafe ref ColliderInfo2Blob GetBlob(int index)
	{
		using (GetBlobMarker.Auto())
		{
			if (index < 0 || index >= BlobCount)
			{
				throw new IndexOutOfRangeException();
			}
			return ref UnsafeUtility.AsRef<ColliderInfo2Blob>(_basePtr + index * BlobSize);
		}
	}

	public ReadOnlySpan<int> GetLodMeshesSpan(ref ColliderInfo2Blob blob)
	{
		if (blob.lodMeshCount == 0)
		{
			return ReadOnlySpan<int>.Empty;
		}
		return new ReadOnlySpan<int>(_lodMeshes, blob.lodMeshStart, blob.lodMeshCount);
	}

	public unsafe void Dispose()
	{
		if (_handle.IsAllocated)
		{
			_handle.Free();
		}
		_rawData = null;
		_basePtr = null;
		_lodMeshes = null;
	}
}
