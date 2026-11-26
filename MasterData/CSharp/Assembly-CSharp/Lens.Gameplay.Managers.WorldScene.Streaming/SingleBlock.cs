using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SingleBlock : BaseCacheData<SingleBlock>
{
	private SoundRuntimeContext m_context;

	private SoundGroupStreaming m_owner;

	private int m_baseBlockId;

	private string m_sceneName;

	private string m_platformName;

	private readonly HashSet<int> m_playedSoundHashes = new HashSet<int>();

	private readonly HashSet<int> m_playedObstructionHashes = new HashSet<int>();

	private readonly HashSet<int> m_playedGroupIds = new HashSet<int>();

	private readonly HashSet<int> m_playedCurveHashes = new HashSet<int>();

	public void Init(string sceneName, string platformName, int baseBlockId, SoundRuntimeContext context, SoundGroupStreaming owner)
	{
		m_context = context;
		m_owner = owner;
		m_baseBlockId = baseBlockId;
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_playedSoundHashes.Clear();
		m_playedObstructionHashes.Clear();
		m_playedGroupIds.Clear();
		m_playedCurveHashes.Clear();
		ReadOnlySpan<int> blockSoundIndices = m_context.GetBlockSoundIndices(m_baseBlockId);
		for (int i = 0; i < blockSoundIndices.Length; i++)
		{
			int num = blockSoundIndices.get_Item(i);
			if (m_owner.IsLevelActive(m_context.Blob.sounds[num].levelIndex))
			{
				int hashId = m_context.Blob.sounds[num].hashId;
				if (m_playedSoundHashes.Add(hashId))
				{
					WorldSceneSoundManager.Play(m_sceneName, m_platformName, hashId);
				}
			}
		}
		ReadOnlySpan<int> blockObstructionIndices = m_context.GetBlockObstructionIndices(m_baseBlockId);
		for (int j = 0; j < blockObstructionIndices.Length; j++)
		{
			int num2 = blockObstructionIndices.get_Item(j);
			if (m_owner.IsLevelActive(m_context.Blob.obstructions[num2].levelIndex))
			{
				int hashId2 = m_context.Blob.obstructions[num2].hashId;
				if (m_playedObstructionHashes.Add(hashId2))
				{
					WorldSceneSoundManager.AddObstructionBounds(m_sceneName, m_platformName, hashId2);
				}
			}
		}
		ReadOnlySpan<MultiSoundGroupRuntime> blockMultiGroups = m_context.GetBlockMultiGroups(m_baseBlockId);
		for (int k = 0; k < blockMultiGroups.Length; k++)
		{
			MultiSoundGroupRuntime multiSoundsGroupInfo = blockMultiGroups.get_Item(k);
			if (m_owner.IsLevelActive(multiSoundsGroupInfo.levelIndex) && m_playedGroupIds.Add(multiSoundsGroupInfo.groupId))
			{
				WorldSceneSoundManager.SetMultiPositionSoundData(m_sceneName, m_platformName, ref multiSoundsGroupInfo);
			}
		}
		ReadOnlySpan<int> blockCurveIndices = m_context.GetBlockCurveIndices(m_baseBlockId);
		for (int l = 0; l < blockCurveIndices.Length; l++)
		{
			int curveIndex = blockCurveIndices.get_Item(l);
			ref CurveRuntimeInfo curveByIndex = ref m_context.GetCurveByIndex(curveIndex);
			if (m_owner.IsLevelActive(curveByIndex.levelIndex) && m_playedCurveHashes.Add(curveByIndex.curveHash))
			{
				WorldSceneSoundManager.SetCurveMultiSoundData(m_sceneName, m_platformName, ref curveByIndex);
			}
		}
	}

	public void OnLevelActiveChanged(int levelIndex, bool enable)
	{
		if (m_context == null || m_owner == null)
		{
			return;
		}
		ReadOnlySpan<int> blockSoundIndices = m_context.GetBlockSoundIndices(m_baseBlockId);
		for (int i = 0; i < blockSoundIndices.Length; i++)
		{
			int num = blockSoundIndices.get_Item(i);
			if (m_context.Blob.sounds[num].levelIndex != levelIndex)
			{
				continue;
			}
			int hashId = m_context.Blob.sounds[num].hashId;
			if (enable)
			{
				if (m_playedSoundHashes.Add(hashId))
				{
					WorldSceneSoundManager.Play(m_sceneName, m_platformName, hashId);
				}
			}
			else if (m_playedSoundHashes.Remove(hashId))
			{
				WorldSceneSoundManager.Stop(hashId);
			}
		}
		ReadOnlySpan<int> blockObstructionIndices = m_context.GetBlockObstructionIndices(m_baseBlockId);
		for (int j = 0; j < blockObstructionIndices.Length; j++)
		{
			int num2 = blockObstructionIndices.get_Item(j);
			if (m_context.Blob.obstructions[num2].levelIndex != levelIndex)
			{
				continue;
			}
			int hashId2 = m_context.Blob.obstructions[num2].hashId;
			if (enable)
			{
				if (m_playedObstructionHashes.Add(hashId2))
				{
					WorldSceneSoundManager.AddObstructionBounds(m_sceneName, m_platformName, hashId2);
				}
			}
			else if (m_playedObstructionHashes.Remove(hashId2))
			{
				WorldSceneSoundManager.RemoveObstructionBounds(hashId2);
			}
		}
		ReadOnlySpan<MultiSoundGroupRuntime> blockMultiGroups = m_context.GetBlockMultiGroups(m_baseBlockId);
		for (int k = 0; k < blockMultiGroups.Length; k++)
		{
			MultiSoundGroupRuntime multiSoundsGroupInfo = blockMultiGroups.get_Item(k);
			if (multiSoundsGroupInfo.levelIndex != levelIndex)
			{
				continue;
			}
			if (enable)
			{
				if (m_playedGroupIds.Add(multiSoundsGroupInfo.groupId))
				{
					WorldSceneSoundManager.SetMultiPositionSoundData(m_sceneName, m_platformName, ref multiSoundsGroupInfo);
				}
			}
			else if (m_playedGroupIds.Remove(multiSoundsGroupInfo.groupId))
			{
				WorldSceneSoundManager.RemoveMultiPositionSoundData(multiSoundsGroupInfo);
			}
		}
		ReadOnlySpan<int> blockCurveIndices = m_context.GetBlockCurveIndices(m_baseBlockId);
		for (int l = 0; l < blockCurveIndices.Length; l++)
		{
			int curveIndex = blockCurveIndices.get_Item(l);
			ref CurveRuntimeInfo curveByIndex = ref m_context.GetCurveByIndex(curveIndex);
			if (curveByIndex.levelIndex != levelIndex)
			{
				continue;
			}
			if (enable)
			{
				if (m_playedCurveHashes.Add(curveByIndex.curveHash))
				{
					WorldSceneSoundManager.SetCurveMultiSoundData(m_sceneName, m_platformName, ref curveByIndex);
				}
			}
			else if (m_playedCurveHashes.Remove(curveByIndex.curveHash))
			{
				WorldSceneSoundManager.RemoveCurveMultiSoundData(ref curveByIndex);
			}
		}
	}

	public void Clear()
	{
		foreach (int playedSoundHash in m_playedSoundHashes)
		{
			WorldSceneSoundManager.Stop(playedSoundHash);
		}
		foreach (int playedObstructionHash in m_playedObstructionHashes)
		{
			WorldSceneSoundManager.RemoveObstructionBounds(playedObstructionHash);
		}
		foreach (int playedGroupId in m_playedGroupIds)
		{
			RemoveMultiPositionSoundDataByGroupId(playedGroupId);
		}
		foreach (int playedCurveHash in m_playedCurveHashes)
		{
			RemoveCurveMultiSoundDataByHash(playedCurveHash);
		}
		m_playedSoundHashes.Clear();
		m_playedObstructionHashes.Clear();
		m_playedGroupIds.Clear();
		m_playedCurveHashes.Clear();
	}

	private void RemoveMultiPositionSoundDataByGroupId(int groupId)
	{
		ReadOnlySpan<MultiSoundGroupRuntime> blockMultiGroups = m_context.GetBlockMultiGroups(m_baseBlockId);
		for (int i = 0; i < blockMultiGroups.Length; i++)
		{
			if (blockMultiGroups.get_Item(i).groupId == groupId)
			{
				WorldSceneSoundManager.RemoveMultiPositionSoundData(blockMultiGroups.get_Item(i));
				break;
			}
		}
	}

	private void RemoveCurveMultiSoundDataByHash(int curveHash)
	{
		ReadOnlySpan<int> blockCurveIndices = m_context.GetBlockCurveIndices(m_baseBlockId);
		for (int i = 0; i < blockCurveIndices.Length; i++)
		{
			ref CurveRuntimeInfo curveByIndex = ref m_context.GetCurveByIndex(blockCurveIndices.get_Item(i));
			if (curveByIndex.curveHash == curveHash)
			{
				WorldSceneSoundManager.RemoveCurveMultiSoundData(ref curveByIndex);
				break;
			}
		}
	}
}
