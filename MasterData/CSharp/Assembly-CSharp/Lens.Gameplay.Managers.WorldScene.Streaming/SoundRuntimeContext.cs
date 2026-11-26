using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public sealed class SoundRuntimeContext
{
	public Dictionary<int, int> m_existsBlocks;

	private Dictionary<int, int> m_soundHashToIndex;

	private Dictionary<int, int> m_areaHashToIndex;

	private Dictionary<int, int> m_obstructionHashToIndex;

	private Dictionary<int, int> m_curveHashToIndex;

	private Dictionary<string, int> m_levelNameToIndex;

	public SoundRuntimeBlob Blob { get; private set; }

	public int LevelCount => m_levelNameToIndex.Count;

	public SoundRuntimeContext(SoundRuntimeBlob blob)
	{
		Blob = blob;
		BuildBlockIndex();
		BuildSoundHashIndex();
		BuildAreaHashIndex();
		BuildObstructionHashIndex();
		BuildCurveHashIndex();
		BuildLevelIndex();
	}

	private void BuildLevelIndex()
	{
		string[] levelNames = Blob.levelNames;
		if (levelNames == null || levelNames.Length == 0)
		{
			m_levelNameToIndex = new Dictionary<string, int>(0);
			return;
		}
		m_levelNameToIndex = new Dictionary<string, int>(levelNames.Length);
		for (int i = 0; i < levelNames.Length; i++)
		{
			m_levelNameToIndex.set_Item(levelNames[i], i);
		}
	}

	public bool TryGetLevelIndex(string levelName, out int index)
	{
		index = -1;
		if (string.IsNullOrEmpty(levelName))
		{
			return false;
		}
		return m_levelNameToIndex.TryGetValue(levelName, out index);
	}

	public string GetLevelName(int index)
	{
		if (index < 0)
		{
			return string.Empty;
		}
		string[] levelNames = Blob.levelNames;
		if (levelNames == null || index >= levelNames.Length)
		{
			return string.Empty;
		}
		return levelNames[index];
	}

	public int GetSoundLevelIndex(int soundIndex)
	{
		return Blob.sounds[soundIndex].levelIndex;
	}

	public int GetObstructionLevelIndex(int obstructionIndex)
	{
		return Blob.obstructions[obstructionIndex].levelIndex;
	}

	private void BuildCurveHashIndex()
	{
		CurveRuntimeInfo[] curves = Blob.curves;
		if (curves == null)
		{
			m_curveHashToIndex = new Dictionary<int, int>(0);
			return;
		}
		m_curveHashToIndex = new Dictionary<int, int>(curves.Length);
		for (int i = 0; i < curves.Length; i++)
		{
			m_curveHashToIndex.set_Item(curves[i].curveHash, i);
		}
	}

	private void BuildObstructionHashIndex()
	{
		SoundObstructionRuntime[] obstructions = Blob.obstructions;
		m_obstructionHashToIndex = new Dictionary<int, int>(obstructions.Length);
		for (int i = 0; i < obstructions.Length; i++)
		{
			m_obstructionHashToIndex.set_Item(obstructions[i].hashId, i);
		}
	}

	private void BuildAreaHashIndex()
	{
		SoundAreaRuntime[] areas = Blob.areas;
		m_areaHashToIndex = new Dictionary<int, int>(areas.Length);
		for (int i = 0; i < areas.Length; i++)
		{
			m_areaHashToIndex.set_Item(areas[i].hashId, i);
		}
	}

	private void BuildBlockIndex()
	{
		SoundBlockRuntime[] blocks = Blob.blocks;
		m_existsBlocks = new Dictionary<int, int>(blocks.Length);
		for (int i = 0; i < blocks.Length; i++)
		{
			m_existsBlocks.set_Item(blocks[i].blockId, i);
		}
	}

	private void BuildSoundHashIndex()
	{
		SoundRuntime[] sounds = Blob.sounds;
		m_soundHashToIndex = new Dictionary<int, int>(sounds.Length);
		for (int i = 0; i < sounds.Length; i++)
		{
			m_soundHashToIndex.set_Item(sounds[i].hashId, i);
		}
	}

	public bool TryGetBlockIndex(int blockId, out int index)
	{
		return m_existsBlocks.TryGetValue(blockId, out index);
	}

	public ref SoundBlockRuntime GetBlockById(int blockId)
	{
		int num = m_existsBlocks.get_Item(blockId);
		return ref Blob.blocks[num];
	}

	public ReadOnlySpan<int> GetBlockCurveIndices(int blockId)
	{
		int blockIndex = m_existsBlocks.get_Item(blockId);
		return GetBlockCurveIndicesByIndex(blockIndex);
	}

	public ReadOnlySpan<int> GetBlockCurveIndicesByIndex(int blockIndex)
	{
		ref SoundBlockRuntime reference = ref Blob.blocks[blockIndex];
		return new ReadOnlySpan<int>(Blob.blockCurveIndices, reference.curveStart, reference.curveCount);
	}

	public ref CurveRuntimeInfo GetCurveByIndex(int curveIndex)
	{
		return ref Blob.curves[curveIndex];
	}

	public ReadOnlySpan<int> GetCurveSoundIndices(in CurveRuntimeInfo curve)
	{
		return new ReadOnlySpan<int>(Blob.curveSoundIndices, curve.soundStart, curve.soundCount);
	}

	public ReadOnlySpan<SoundRuntime> GetCurveSounds(in CurveRuntimeInfo curve)
	{
		return new ReadOnlySpan<SoundRuntime>(Blob.sounds, curve.soundStart, curve.soundCount);
	}

	public bool TryGetSoundByHash(int hashId, out SoundRuntime sound)
	{
		if (m_soundHashToIndex.TryGetValue(hashId, out var value))
		{
			sound = Blob.sounds[value];
			return true;
		}
		sound = default;
		return false;
	}

	public ref SoundRuntime GetSoundByHash(int hashId)
	{
		int num = m_soundHashToIndex.get_Item(hashId);
		return ref Blob.sounds[num];
	}

	public ref SoundRuntime GetSoundByIndex(int soundIndex)
	{
		return ref Blob.sounds[soundIndex];
	}

	public bool TryGetAreaByHash(int hashId, out SoundAreaRuntime area)
	{
		if (m_areaHashToIndex.TryGetValue(hashId, out var value))
		{
			area = Blob.areas[value];
			return true;
		}
		area = default;
		return false;
	}

	public ref SoundAreaRuntime GetAreaByHash(int hashId)
	{
		int num = m_areaHashToIndex.get_Item(hashId);
		return ref Blob.areas[num];
	}

	public ReadOnlySpan<Vector3> GetAreaPoints(in SoundAreaRuntime area)
	{
		return new ReadOnlySpan<Vector3>(Blob.areaPoints, area.pointStart, area.pointCount);
	}

	public ReadOnlySpan<Vector3> GetAreaPoints(int areaHashId)
	{
		return GetAreaPoints(in GetAreaByHash(areaHashId));
	}

	public bool TryGetObstructionByHash(int hashId, out SoundObstructionRuntime obstruction)
	{
		if (m_obstructionHashToIndex.TryGetValue(hashId, out var value))
		{
			obstruction = Blob.obstructions[value];
			return true;
		}
		obstruction = default;
		return false;
	}

	public ref SoundObstructionRuntime GetObstructionByHash(int hashId)
	{
		int num = m_obstructionHashToIndex.get_Item(hashId);
		return ref Blob.obstructions[num];
	}

	public ReadOnlySpan<int> GetBlockSoundIndices(int blockId)
	{
		int blockIndex = m_existsBlocks.get_Item(blockId);
		return GetBlockSoundIndicesByIndex(blockIndex);
	}

	public ReadOnlySpan<int> GetBlockSoundIndicesByIndex(int blockIndex)
	{
		ref SoundBlockRuntime reference = ref Blob.blocks[blockIndex];
		return new ReadOnlySpan<int>(Blob.blockSoundIndices, reference.soundStart, reference.soundCount);
	}

	public ReadOnlySpan<int> GetBlockAreaIndices(int blockId)
	{
		int blockIndex = m_existsBlocks.get_Item(blockId);
		return GetBlockAreaIndicesByIndex(blockIndex);
	}

	public ReadOnlySpan<int> GetBlockAreaIndicesByIndex(int blockIndex)
	{
		ref SoundBlockRuntime reference = ref Blob.blocks[blockIndex];
		return new ReadOnlySpan<int>(Blob.blockAreaIndices, reference.areaStart, reference.areaCount);
	}

	public ReadOnlySpan<int> GetBlockObstructionIndices(int blockId)
	{
		int blockIndex = m_existsBlocks.get_Item(blockId);
		return GetBlockObstructionIndicesByIndex(blockIndex);
	}

	public ReadOnlySpan<int> GetBlockObstructionIndicesByIndex(int blockIndex)
	{
		ref SoundBlockRuntime reference = ref Blob.blocks[blockIndex];
		return new ReadOnlySpan<int>(Blob.blockObstructionIndices, reference.obstructionStart, reference.obstructionCount);
	}

	public ReadOnlySpan<MultiSoundGroupRuntime> GetBlockMultiGroups(int blockId)
	{
		int num = m_existsBlocks.get_Item(blockId);
		ref SoundBlockRuntime reference = ref Blob.blocks[num];
		return new ReadOnlySpan<MultiSoundGroupRuntime>(Blob.multiSoundGroups, reference.multiGroupStart, reference.multiGroupCount);
	}

	public ReadOnlySpan<int> GetMultiGroupSoundIndices(in MultiSoundGroupRuntime group)
	{
		return new ReadOnlySpan<int>(Blob.multiGroupSoundIndices, group.soundStart, group.soundCount);
	}

	public ReadOnlySpan<SoundRuntime> GetMultiGroupSounds(in MultiSoundGroupRuntime group)
	{
		return new ReadOnlySpan<SoundRuntime>(Blob.sounds, group.soundStart, group.soundCount);
	}

	public void Clear()
	{
		Blob = null;
		m_existsBlocks.Clear();
		m_soundHashToIndex.Clear();
		m_areaHashToIndex.Clear();
		m_obstructionHashToIndex.Clear();
		m_levelNameToIndex.Clear();
	}
}
