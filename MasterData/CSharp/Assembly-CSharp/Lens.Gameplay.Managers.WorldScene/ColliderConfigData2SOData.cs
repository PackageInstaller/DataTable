using System;
using System.IO;
using System.Runtime.InteropServices;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[SOData(typeof(ColliderConfigData2))]
public sealed class ColliderConfigData2SOData : ISOData
{
	private const int ColliderInfoRecordSize = 95;

	private byte[] _data;

	private int _offsetMaxValues;

	private int _existBlocksCount;

	private int _resultBlocksCount;

	private int _colliderInfosOffset;

	private int _colliderInfosCount;

	private int[] _lodMeshes;

	private int[] _colliderLodStart;

	private int[] _colliderLodCount;

	private VString[] _meshNames;

	private VString[] _soundNames;

	public int BlockSize => ReadInt32(_offsetMaxValues);

	public int MaxLoadedBoxColliderNum => ReadInt32(_offsetMaxValues + 4);

	public int MaxLoadedSphereColliderNum => ReadInt32(_offsetMaxValues + 8);

	public int MaxLoadedCapsuleColliderNum => ReadInt32(_offsetMaxValues + 12);

	public int ColliderInfosCount => _colliderInfosCount;

	public int MeshNameCount => _meshNames.Length;

	public int SoundNameCount => _soundNames.Length;

	public void Dispose()
	{
	}

	public void ToBytes(IMemoryWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (_data == null)
		{
			throw new InvalidOperationException("RuntimeView 尚未初始化（FromSource/FromBytes 未调用）。");
		}
		writer.Write(1);
		int num = _data.Length;
		writer.Write(num);
		writer.Write(_data.AsSpan(0, num));
		int num2 = _lodMeshes?.Length ?? 0;
		writer.Write(num2);
		for (int i = 0; i < num2; i++)
		{
			writer.Write(_lodMeshes[i]);
		}
		int num3 = _colliderLodStart?.Length ?? 0;
		writer.Write(num3);
		for (int j = 0; j < num3; j++)
		{
			writer.Write(_colliderLodStart[j]);
		}
		int num4 = _colliderLodCount?.Length ?? 0;
		writer.Write(num4);
		for (int k = 0; k < num4; k++)
		{
			writer.Write(_colliderLodCount[k]);
		}
		int num5 = _meshNames?.Length ?? 0;
		writer.Write(num5);
		for (int l = 0; l < num5; l++)
		{
			writer.Write(_meshNames[l]);
		}
		int num6 = _soundNames?.Length ?? 0;
		writer.Write(num6);
		for (int m = 0; m < num6; m++)
		{
			writer.Write(_soundNames[m]);
		}
	}

	public void FromBytes(IMemoryReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		int num = reader.ReadInt32();
		if (num != 1)
		{
			throw new NotSupportedException($"ColliderConfig2RuntimeView.FromBytes: 不支持的版本号 {num}");
		}
		int num2 = reader.ReadInt32();
		if (num2 < 0)
		{
			throw new InvalidDataException("Invalid data length.");
		}
		_data = new byte[num2];
		ReadExact(reader, _data.AsSpan());
		RebuildOffsetsFromData();
		int num3 = reader.ReadInt32();
		if (num3 > 0)
		{
			_lodMeshes = new int[num3];
			for (int i = 0; i < num3; i++)
			{
				_lodMeshes[i] = reader.ReadInt32();
			}
		}
		else
		{
			_lodMeshes = Array.Empty<int>();
		}
		int num4 = reader.ReadInt32();
		if (num4 > 0)
		{
			_colliderLodStart = new int[num4];
			for (int j = 0; j < num4; j++)
			{
				_colliderLodStart[j] = reader.ReadInt32();
			}
		}
		else
		{
			_colliderLodStart = Array.Empty<int>();
		}
		int num5 = reader.ReadInt32();
		if (num5 > 0)
		{
			_colliderLodCount = new int[num5];
			for (int k = 0; k < num5; k++)
			{
				_colliderLodCount[k] = reader.ReadInt32();
			}
		}
		else
		{
			_colliderLodCount = Array.Empty<int>();
		}
		int num6 = reader.ReadInt32();
		if (num6 > 0)
		{
			_meshNames = new VString[num6];
			for (int l = 0; l < num6; l++)
			{
				_meshNames[l] = reader.ReadVString();
			}
		}
		else
		{
			_meshNames = Array.Empty<VString>();
		}
		int num7 = reader.ReadInt32();
		if (num7 > 0)
		{
			_soundNames = new VString[num7];
			for (int m = 0; m < num7; m++)
			{
				_soundNames[m] = reader.ReadVString();
			}
		}
		else
		{
			_soundNames = Array.Empty<VString>();
		}
	}

	public int CalculateBytesLength()
	{
		if (_data == null)
		{
			return 0;
		}
		int num = 0 + 8 + _data.Length + 4 + (_lodMeshes?.Length ?? 0) * 4 + 4 + (_colliderLodStart?.Length ?? 0) * 4 + 4 + (_colliderLodCount?.Length ?? 0) * 4;
		int num2 = Marshal.SizeOf<VString>();
		return num + 4 + (_meshNames?.Length ?? 0) * num2 + 4 + (_soundNames?.Length ?? 0) * num2;
	}

	public void FromSource(object sourceObj)
	{
		if (!(sourceObj is ColliderConfigData2 so))
		{
			throw new ArgumentException("FromSource 仅支持 ColliderConfigData2", "sourceObj");
		}
		BuildFromScriptableObject(so);
	}

	private void BuildFromScriptableObject(ColliderConfigData2 so)
	{
		if (so == null)
		{
			throw new ArgumentNullException("so");
		}
		int num = ((so.colliderInfos != null) ? so.colliderInfos.Count : 0);
		int num2 = 0;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				ColliderInfo2 colliderInfo = so.colliderInfos.get_Item(i);
				if (colliderInfo.lodMeshes != null)
				{
					num2 += colliderInfo.lodMeshes.Length;
				}
			}
		}
		_lodMeshes = ((num2 > 0) ? new int[num2] : Array.Empty<int>());
		_colliderLodStart = ((num > 0) ? new int[num] : Array.Empty<int>());
		_colliderLodCount = ((num > 0) ? new int[num] : Array.Empty<int>());
		int num3 = 0;
		for (int j = 0; j < num; j++)
		{
			ColliderInfo2 colliderInfo2 = so.colliderInfos.get_Item(j);
			int num4 = ((colliderInfo2.lodMeshes != null) ? colliderInfo2.lodMeshes.Length : 0);
			_colliderLodStart[j] = num3;
			_colliderLodCount[j] = num4;
			for (int k = 0; k < num4; k++)
			{
				_lodMeshes[num3++] = colliderInfo2.lodMeshes[k];
			}
		}
		if (so.meshNameList != null && so.meshNameList.Count > 0)
		{
			_meshNames = new VString[so.meshNameList.Count];
			for (int l = 0; l < so.meshNameList.Count; l++)
			{
				_meshNames[l] = SODataHelper.AssetPathToVString(so.meshNameList.get_Item(l));
			}
		}
		else
		{
			_meshNames = Array.Empty<VString>();
		}
		if (so.soundNameList != null && so.soundNameList.Count > 0)
		{
			_soundNames = new VString[so.soundNameList.Count];
			for (int m = 0; m < so.soundNameList.Count; m++)
			{
				_soundNames[m] = SODataHelper.ToVString_EmptyIsNull(so.soundNameList.get_Item(m));
			}
		}
		else
		{
			_soundNames = Array.Empty<VString>();
		}
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(2);
		_offsetMaxValues = (int)memoryStream.Position;
		binaryWriter.Write(so.blockSize);
		binaryWriter.Write(0);
		binaryWriter.Write(0);
		binaryWriter.Write(0);
		_existBlocksCount = 0;
		binaryWriter.Write(_existBlocksCount);
		_resultBlocksCount = 0;
		binaryWriter.Write(_resultBlocksCount);
		_colliderInfosCount = num;
		binaryWriter.Write(_colliderInfosCount);
		_colliderInfosOffset = (int)memoryStream.Position;
		ColliderInfo2Runtime value = default;
		for (int n = 0; n < _colliderInfosCount; n++)
		{
			ColliderInfo2 colliderInfo3 = so.colliderInfos.get_Item(n);
			value.eventNameEnterIndex = colliderInfo3.eventNameEnterIndex;
			value.eventNameExitIndex = colliderInfo3.eventNameExitIndex;
			value.auxBusNameEnterIndex = colliderInfo3.auxBusNameEnterIndex;
			value.auxBusNameExitIndex = colliderInfo3.auxBusNameExitIndex;
			value.groupNameEnterIndex = colliderInfo3.groupNameEnterIndex;
			value.groupNameExitIndex = colliderInfo3.groupNameExitIndex;
			value.stateNameEnterIndex = colliderInfo3.stateNameEnterIndex;
			value.stateNameExitIndex = colliderInfo3.stateNameExitIndex;
			value.soundNameIndex = colliderInfo3.soundNameIndex;
			value.colliderType = colliderInfo3.colliderType;
			value.direction = colliderInfo3.direction;
			value.colliderCategory = colliderInfo3.colliderCategory;
			value.radius = colliderInfo3.radius;
			value.height = colliderInfo3.height;
			value.layer = colliderInfo3.layer;
			value.attribBits = colliderInfo3.attribBits;
			value.collisionForceBehavior = colliderInfo3.collisionForceBehavior;
			value.position = colliderInfo3.position;
			value.eulerAngles = colliderInfo3.eulerAngles;
			value.lossyScale = colliderInfo3.lossyScale;
			value.center = colliderInfo3.center;
			value.size = colliderInfo3.size;
			binaryWriter.WriteStruct(in value);
		}
		binaryWriter.Flush();
		_data = memoryStream.ToArray();
	}

	private void RebuildOffsetsFromData()
	{
		if (_data == null || _data.Length < 20)
		{
			throw new InvalidDataException("ColliderConfig2RuntimeView.RebuildOffsetsFromData: data 太短或为空。");
		}
		int num = 0;
		ReadInt32(num);
		num = (_offsetMaxValues = num + 4) + 16;
		_existBlocksCount = ReadInt32(num);
		num += 4;
		num += _existBlocksCount * 4;
		_resultBlocksCount = ReadInt32(num);
		num += 4;
		num += _resultBlocksCount * 4;
		_colliderInfosCount = ReadInt32(num);
		num += 4;
		_colliderInfosOffset = num;
	}

	private static void WriteVector3(BinaryWriter bw, Vector3 v)
	{
		bw.Write(v.x);
		bw.Write(v.y);
		bw.Write(v.z);
	}

	private int ReadInt32(int offset)
	{
		return _data[offset] | (_data[offset + 1] << 8) | (_data[offset + 2] << 16) | (_data[offset + 3] << 24);
	}

	private uint ReadUInt32(int offset)
	{
		return (uint)(_data[offset] | (_data[offset + 1] << 8) | (_data[offset + 2] << 16) | (_data[offset + 3] << 24));
	}

	private float ReadSingle(int offset)
	{
		return BitConverter.ToSingle(_data, offset);
	}

	private Vector3 ReadVector3(int offset)
	{
		float x = ReadSingle(offset);
		float y = ReadSingle(offset + 4);
		float z = ReadSingle(offset + 8);
		return new Vector3(x, y, z);
	}

	private static void ReadExact(IMemoryReader reader, Span<byte> buffer)
	{
		int num = buffer.Length;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = reader.Read(buffer.Slice(num2, num));
			if (num3 <= 0)
			{
				throw new EndOfStreamException("IMemoryStream.Read 返回 0，数据不足。");
			}
			num2 += num3;
			num -= num3;
		}
	}

	public unsafe ref ColliderInfo2Runtime GetColliderInfo(int index)
	{
		if ((uint)index >= (uint)_colliderInfosCount)
		{
			throw new IndexOutOfRangeException("index");
		}
		fixed (byte* data = _data)
		{
			return ref *(ColliderInfo2Runtime*)(data + _colliderInfosOffset + index * 95);
		}
	}

	public int GetColliderLodMeshCount(int colliderIndex)
	{
		if ((uint)colliderIndex >= (uint)_colliderLodCount.Length)
		{
			throw new IndexOutOfRangeException("colliderIndex");
		}
		return _colliderLodCount[colliderIndex];
	}

	public int GetColliderLodMesh(int colliderIndex, int lodIndex)
	{
		if ((uint)colliderIndex >= (uint)_colliderLodCount.Length)
		{
			throw new IndexOutOfRangeException("colliderIndex");
		}
		int num = _colliderLodCount[colliderIndex];
		if ((uint)lodIndex >= (uint)num)
		{
			throw new IndexOutOfRangeException("lodIndex");
		}
		int num2 = _colliderLodStart[colliderIndex];
		return _lodMeshes[num2 + lodIndex];
	}

	public VString GetMeshName(int index)
	{
		if ((uint)index >= (uint)_meshNames.Length)
		{
			throw new IndexOutOfRangeException("index");
		}
		return _meshNames[index];
	}

	public VString GetSoundName(byte index)
	{
		if (index == byte.MaxValue)
		{
			return VString.Invalid;
		}
		if (index >= _soundNames.Length)
		{
			return VString.Invalid;
		}
		return _soundNames[index];
	}
}
