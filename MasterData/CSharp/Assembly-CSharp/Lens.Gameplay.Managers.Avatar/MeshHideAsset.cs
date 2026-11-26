using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class MeshHideAsset : ScriptableObject, ISerializationCallbackReceiver
{
	[Serializable]
	public class serializedFlags
	{
		public int[] flags;

		public int Count;

		public serializedFlags(int count)
		{
			Count = count;
			flags = new int[(Count + 31) / 32];
		}
	}

	[SerializeField]
	[HideInInspector]
	private SlotDataAsset _asset;

	[SerializeField]
	[HideInInspector]
	private string _assetSlotName = "";

	private BitArray[] _triangleFlags;

	[SerializeField]
	private serializedFlags[] _serializedFlags;

	[SerializeField]
	public SlotDataAsset asset
	{
		get
		{
			if (_asset != null)
			{
				_assetSlotName = _asset.slotName;
				_asset = null;
			}
			return AssetIndexer.Instance.GetAsset<SlotDataAsset>(_assetSlotName);
		}
		set
		{
			if (value != null)
			{
				_assetSlotName = value.slotName;
			}
			else
			{
				_assetSlotName = "";
			}
		}
	}

	public bool HasReference => _asset != null;

	public string AssetSlotName
	{
		get
		{
			if (string.IsNullOrEmpty(_assetSlotName) && _asset != null)
			{
				_assetSlotName = _asset.slotName;
			}
			return _assetSlotName;
		}
		set
		{
			_assetSlotName = value;
		}
	}

	public BitArray[] triangleFlags => _triangleFlags;

	public int SubmeshCount
	{
		get
		{
			if (_triangleFlags != null)
			{
				return _triangleFlags.Length;
			}
			return 0;
		}
	}

	public int TriangleCount
	{
		get
		{
			if (_triangleFlags != null)
			{
				int num = 0;
				for (int i = 0; i < _triangleFlags.Length; i++)
				{
					num += _triangleFlags[i].Count;
				}
				return num;
			}
			return 0;
		}
	}

	public int HiddenCount
	{
		get
		{
			if (_triangleFlags != null)
			{
				int num = 0;
				for (int i = 0; i < _triangleFlags.Length; i++)
				{
					num += AvatarUtils.GetCardinality(_triangleFlags[i]);
				}
				return num;
			}
			return 0;
		}
	}

	public void FreeReference()
	{
		if (_asset != null)
		{
			_assetSlotName = _asset.slotName;
			_asset = null;
		}
	}

	public void OnBeforeSerialize()
	{
		if (_triangleFlags == null)
		{
			return;
		}
		if (TriangleCount > 0)
		{
			_serializedFlags = new serializedFlags[_triangleFlags.Length];
			for (int i = 0; i < _triangleFlags.Length; i++)
			{
				_serializedFlags[i] = new serializedFlags(_triangleFlags[i].Length);
				_serializedFlags[i].flags.Initialize();
			}
		}
		for (int j = 0; j < _triangleFlags.Length; j++)
		{
			_triangleFlags[j].CopyTo(_serializedFlags[j].flags, 0);
		}
		if (_serializedFlags == null && Debug.isDebugBuild)
		{
			Debug.LogError("Serializing triangle flags failed!");
		}
	}

	public void OnAfterDeserialize()
	{
		if (_asset == null && string.IsNullOrEmpty(_assetSlotName))
		{
			return;
		}
		if (_asset != null)
		{
			_assetSlotName = _asset.slotName;
		}
		if (_serializedFlags != null && _serializedFlags.Length != 0)
		{
			_triangleFlags = new BitArray[_serializedFlags.Length];
			for (int i = 0; i < _serializedFlags.Length; i++)
			{
				_triangleFlags[i] = new BitArray(_serializedFlags[i].flags);
				_triangleFlags[i].Length = _serializedFlags[i].Count;
			}
		}
	}

	[ExecuteInEditMode]
	public void Initialize()
	{
		SlotDataAsset slotDataAsset = asset;
		if (slotDataAsset == null)
		{
			_triangleFlags = null;
		}
		else if (!(slotDataAsset.meshData == null))
		{
			_triangleFlags = new BitArray[slotDataAsset.meshData.subMeshCount];
			for (int i = 0; i < slotDataAsset.meshData.subMeshCount; i++)
			{
				_triangleFlags[i] = new BitArray(slotDataAsset.meshData.submeshes[i].triangles.Length / 3);
			}
		}
	}

	[ExecuteInEditMode]
	public void SetTriangleFlag(int triangleIndex, bool flag, int submesh = 0)
	{
		if (_triangleFlags == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Triangle Array not initialized!");
			}
		}
		else if (triangleIndex >= 0 && _triangleFlags[submesh].Length - 3 > triangleIndex)
		{
			_triangleFlags[submesh].set_Item(triangleIndex, flag);
		}
	}

	[ExecuteInEditMode]
	public void SaveSelection(BitArray selection)
	{
		int subMeshIndex = asset.subMeshIndex;
		if (selection.Count != _triangleFlags[subMeshIndex].Count)
		{
			_ = Debug.isDebugBuild;
			return;
		}
		_triangleFlags[subMeshIndex].SetAll(value: false);
		if (selection.Length == _triangleFlags[subMeshIndex].Length)
		{
			_triangleFlags[subMeshIndex] = new BitArray(selection);
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
	}

	public static BitArray[] GenerateMask(List<MeshHideAsset> assets)
	{
		List<BitArray[]> list = new List<BitArray[]>();
		foreach (MeshHideAsset asset in assets)
		{
			list.Add(asset.triangleFlags);
		}
		return CombineTriangleFlags(list);
	}

	public static BitArray[] CombineTriangleFlags(List<BitArray[]> flags)
	{
		if (flags == null || flags.Count <= 0)
		{
			return null;
		}
		BitArray[] array = new BitArray[flags.get_Item(0).Length];
		for (int i = 0; i < flags.get_Item(0).Length; i++)
		{
			array[i] = new BitArray(flags.get_Item(0)[i]);
		}
		for (int j = 1; j < flags.Count; j++)
		{
			for (int k = 0; k < flags.get_Item(j).Length; k++)
			{
				if (flags.get_Item(j)[k].Count == flags.get_Item(0)[k].Count)
				{
					array[k].Or(flags.get_Item(j)[k]);
				}
			}
		}
		return array;
	}
}
