using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldAbility;

public class TagAbilityOperation : IClass
{
	private IGameplayTagContainerOperate m_tagContainerOperate;

	private ITagAbilityOperationCallback m_callback;

	private HashSet<int> m_allAbilityList;

	private HashSet<int> m_sourceAbilityList;

	private HashSet<int> m_targetAbilityList;

	private HashSet<int> m_sourceActivationAbilityList;

	private HashSet<int> m_targetActivationAbilityList;

	private Dictionary<int, List<int>> m_sourceAbilityBlockedToRidDict;

	private Dictionary<int, List<int>> m_targetAbilityBlockedToRidDict;

	private Dictionary<GameplayTag, List<int>> m_targetTagToAbilityDict;

	private HashSet<int> m_updateAbilityList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(IGameplayTagContainerOperate tagContainerOperate, ITagAbilityOperationCallback callback)
	{
		m_tagContainerOperate = tagContainerOperate;
		m_callback = callback;
		m_allAbilityList = new HashSet<int>();
		m_sourceAbilityList = new HashSet<int>();
		m_targetAbilityList = new HashSet<int>();
		m_sourceActivationAbilityList = new HashSet<int>();
		m_targetActivationAbilityList = new HashSet<int>();
		m_sourceAbilityBlockedToRidDict = new Dictionary<int, List<int>>();
		m_targetAbilityBlockedToRidDict = new Dictionary<int, List<int>>();
		m_targetTagToAbilityDict = new Dictionary<GameplayTag, List<int>>();
		m_updateAbilityList = new HashSet<int>();
	}

	private bool GetAbility(int rid, out ITagAbility tagAbility)
	{
		return AzurWorld.AbsMgr.GetAbility(rid, out tagAbility);
	}

	public bool SourceReleaseTagAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var _))
		{
			return false;
		}
		AddSourceAbilityRid(abilityRid);
		AddSourceActivationAbility(abilityRid);
		m_callback.OnSourceRelease(abilityRid);
		return true;
	}

	public bool TargetAddTagAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		if (!m_callback.IsTarget(tagAbility))
		{
			return false;
		}
		if (!CheckTargetPreAddAbility(abilityRid))
		{
			m_callback.OnTargetAddResult(abilityRid, isResult: false);
			return false;
		}
		m_callback.OnTargetAddResult(abilityRid, isResult: true);
		List<int> blockedList = AzurCollectionPool<List<int>, int>.Get();
		if (!CheckTargetPreActivationAbility(abilityRid, ref blockedList))
		{
			RecodeActivationAbility(abilityRid);
			RecodeBlockedAbility(abilityRid, blockedList);
			blockedList.Clear();
			AzurCollectionPool<List<int>, int>.Release(blockedList);
			return false;
		}
		blockedList.Clear();
		AzurCollectionPool<List<int>, int>.Release(blockedList);
		if (!ActivationAbility(abilityRid))
		{
			return false;
		}
		return true;
	}

	public bool TargetRemoveTagAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var _))
		{
			return false;
		}
		if (!DetachAbility(abilityRid))
		{
			return false;
		}
		return true;
	}

	public bool HasActiveAbility(string abilityPath)
	{
		if (m_targetActivationAbilityList == null || m_targetActivationAbilityList.Count == 0)
		{
			return false;
		}
		foreach (int targetActivationAbility in m_targetActivationAbilityList)
		{
			if (GetAbility(targetActivationAbility, out var tagAbility) && tagAbility.GetAbilityName() == abilityPath)
			{
				return true;
			}
		}
		return false;
	}

	public void OnUpdate(float deltaTime)
	{
		foreach (int updateAbility in m_updateAbilityList)
		{
			if (GetAbility(updateAbility, out var tagAbility))
			{
				tagAbility.OnUpdate(deltaTime);
			}
		}
	}

	private bool ActivationAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var _))
		{
			MJLog.LogError("ActivationAbility 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		Dictionary<int, List<int>> blockedAbilityDict = AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		List<int> restoreAbilityList = AzurCollectionPool<List<int>, int>.Get();
		List<int> cancelAbilityList = AzurCollectionPool<List<int>, int>.Get();
		RecodeActivationAbility(abilityRid);
		TargetBlockedAbilityToActivationRid(abilityRid, ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		TargetCancelAbilityByActivationRid(abilityRid, ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		SetBlockAndCancelAndBlockedData(ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		return true;
	}

	private void RecodeActivationAbility(int abilityRid)
	{
		AddAbility(abilityRid);
		AddActivationAbilityRid(abilityRid);
		AddTagToAbilityRid(abilityRid);
		DispatchActivation(abilityRid);
	}

	private void DispatchActivation(int abilityRid)
	{
		if (GetAbility(abilityRid, out var tagAbility))
		{
			if (tagAbility.CanUpdate())
			{
				AddUpdateAbilityRid(abilityRid);
			}
			tagAbility.OnActivation();
			m_callback.OnTargetActivated(abilityRid);
		}
	}

	private bool DetachAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var _))
		{
			MJLog.LogError("DetachAbility 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		if (!CheckAllAbilityByRid(abilityRid))
		{
			return false;
		}
		Dictionary<int, List<int>> blockedAbilityDict = AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		List<int> restoreAbilityList = AzurCollectionPool<List<int>, int>.Get();
		List<int> cancelAbilityList = AzurCollectionPool<List<int>, int>.Get();
		cancelAbilityList.Add(abilityRid);
		TargetRestoreAbilityByDetachRid(abilityRid, ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		RecodeDetachAbility(abilityRid);
		cancelAbilityList.Remove(abilityRid);
		SetBlockAndCancelAndBlockedData(ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		return true;
	}

	private void RecodeDetachAbility(int abilityRid)
	{
		RemoveAbility(abilityRid);
		RemoveActivationAbilityRid(abilityRid);
		RemoveBlockedAbilityRid(abilityRid);
		RemoveBlockedAbilityToBlockedRid(abilityRid);
		RemoveTagToAbilityRid(abilityRid);
		m_callback.OnTargetDetached(abilityRid);
	}

	private bool TargetBlockedAbilityToActivationRid(int abilityRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			MJLog.LogError("TargetBlockedAbilityToActivationRid 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		if (!CheckAllAbilityByRid(abilityRid))
		{
			MJLog.LogError("在AllAbility里找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		IReadOnlyList<GameplayTag> targetBlockedTag = tagAbility.GetTargetBlockedTag();
		if (targetBlockedTag == null || targetBlockedTag.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < targetBlockedTag.Count; i++)
		{
			if (!TargetBlockedAbilityToTag(abilityRid, targetBlockedTag.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		return true;
	}

	private bool TargetBlockedAbilityToTag(int blockAbilityRid, GameplayTag tag, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		List<int> abilityList = AzurCollectionPool<List<int>, int>.Get();
		GetTargetActivationChildAndCurrentRidByTag(tag, ref abilityList);
		for (int i = 0; i < abilityList.Count; i++)
		{
			if (!CheckBlockAbility(abilityList.get_Item(i), restoreAbilityList))
			{
				return false;
			}
			if (!blockedAbilityDict.TryGetValue(abilityList.get_Item(i), out var value))
			{
				value = new List<int>();
				blockedAbilityDict.Add(abilityList.get_Item(i), value);
			}
			value.Add(blockAbilityRid);
			TargetRestoreAbilityByBlockedRid(abilityList.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
		}
		AzurCollectionPool<List<int>, int>.Release(abilityList);
		return true;
	}

	private bool TargetBlockedAbilityToRestoreRid(int abilityRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			MJLog.LogError("TargetBlockedAbilityToRestoreRid 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		IReadOnlyList<GameplayTag> targetBlockedTag = tagAbility.GetTargetBlockedTag();
		if (targetBlockedTag == null || targetBlockedTag.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < targetBlockedTag.Count; i++)
		{
			if (!TargetBlockedAbilityToTag(abilityRid, targetBlockedTag.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		return true;
	}

	private void RecodeBlockedAbility(int abilityRid, List<int> blockedAbilityRidList)
	{
		for (int i = 0; i < blockedAbilityRidList.Count; i++)
		{
			AddBlockedAbilityData(abilityRid, blockedAbilityRidList.get_Item(i));
		}
		RemoveActivationAbilityRid(abilityRid);
		RemoveBlockedAbilityToBlockedRid(abilityRid);
		RemoveTagToAbilityRid(abilityRid);
		DispatchBlocked(abilityRid);
	}

	private void DispatchBlocked(int abilityRid)
	{
		m_callback.OnTargetBlocked(abilityRid);
	}

	private bool TargetRestoreAbilityByDetachRid(int cancelRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		return TargetRestoreAbilityByBlockedRid(cancelRid, ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList);
	}

	private bool TargetRestoreAbilityByCancelRid(int cancelRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!m_targetAbilityBlockedToRidDict.TryGetValue(cancelRid, out var value))
		{
			return true;
		}
		if (!GetAbility(cancelRid, out var _))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			int num = value.get_Item(i);
			if (CheckAbilityRestore(num, blockedAbilityDict, cancelAbilityList) && !restoreAbilityList.Contains(num))
			{
				restoreAbilityList.Add(num);
			}
		}
		return true;
	}

	private bool TargetRestoreAbilityByBlockedRid(int blockedRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!GetAbility(blockedRid, out var tagAbility))
		{
			MJLog.LogError("TargetRestoreAbilityByBlockedRid 找不到ability abilityRid:{0}", blockedRid, ELogModule.TagAbility);
			return false;
		}
		if (!CheckAllAbilityByRid(blockedRid))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> targetBlockedTag = tagAbility.GetTargetBlockedTag();
		if (targetBlockedTag == null || targetBlockedTag.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < targetBlockedTag.Count; i++)
		{
			if (!TargetRestoreAbilityByTag(targetBlockedTag.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		return true;
	}

	private bool TargetRestoreAbilityByTag(GameplayTag tag, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		List<int> blockedAbilityList = AzurCollectionPool<List<int>, int>.Get();
		GetTargetBlockedRidsByChildAndCurrentTag(tag, ref blockedAbilityList);
		for (int i = 0; i < blockedAbilityList.Count; i++)
		{
			if (CheckAbilityRestore(blockedAbilityList.get_Item(i), blockedAbilityDict, cancelAbilityList))
			{
				if (!restoreAbilityList.Contains(blockedAbilityList.get_Item(i)))
				{
					restoreAbilityList.Add(blockedAbilityList.get_Item(i));
				}
				if (!TargetBlockedAbilityToRestoreRid(blockedAbilityList.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
				{
					return false;
				}
				if (!TargetCancelAbilityByRestoreRid(blockedAbilityList.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
				{
					return false;
				}
			}
		}
		AzurCollectionPool<List<int>, int>.Release(blockedAbilityList);
		return true;
	}

	private bool CheckAbilityRestore(int abilityRid, Dictionary<int, List<int>> blockedAbilityDict, List<int> cancelAbilityList)
	{
		if (!CheckRestoreAbility(abilityRid, blockedAbilityDict, cancelAbilityList))
		{
			return false;
		}
		if (!m_targetAbilityBlockedToRidDict.TryGetValue(abilityRid, out var value))
		{
			return true;
		}
		if (value.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (!blockedAbilityDict.ContainsKey(value.get_Item(i)) && !cancelAbilityList.Contains(value.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private bool RecodeRestoreAbility(int abilityRid)
	{
		AddActivationAbilityRid(abilityRid);
		RemoveBlockedAbilityRid(abilityRid);
		AddTagToAbilityRid(abilityRid);
		DispatchRestore(abilityRid);
		return true;
	}

	private void DispatchRestore(int abilityRid)
	{
		if (GetAbility(abilityRid, out var tagAbility))
		{
			if (tagAbility.CanUpdate())
			{
				AddUpdateAbilityRid(abilityRid);
			}
			tagAbility.OnRestore();
			m_callback.OnTargetRestored(abilityRid);
		}
	}

	private bool TargetCancelAbilityByActivationRid(int abilityRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			MJLog.LogError("TargetCancelAbilityByActivationRid 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		if (!CheckAllAbilityByRid(abilityRid))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> targetCancelTag = tagAbility.GetTargetCancelTag();
		if (targetCancelTag == null || targetCancelTag.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < targetCancelTag.Count; i++)
		{
			if (!TargetCancelAbilityByTag(targetCancelTag.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		return true;
	}

	private bool TargetCancelAbilityByRestoreRid(int abilityRid, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> targetCancelTag = tagAbility.GetTargetCancelTag();
		if (targetCancelTag == null || targetCancelTag.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < targetCancelTag.Count; i++)
		{
			if (!TargetCancelAbilityByTag(targetCancelTag.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		return true;
	}

	private bool TargetCancelAbilityByTag(GameplayTag tag, ref Dictionary<int, List<int>> blockedAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		List<int> abilityList = AzurCollectionPool<List<int>, int>.Get();
		GetTargetAllAbilityRidByChildAndCurrentTag(tag, ref abilityList);
		for (int i = 0; i < abilityList.Count; i++)
		{
			if (!cancelAbilityList.Contains(abilityList.get_Item(i)))
			{
				cancelAbilityList.Add(abilityList.get_Item(i));
			}
			if (!TargetRestoreAbilityByCancelRid(abilityList.get_Item(i), ref blockedAbilityDict, ref restoreAbilityList, ref cancelAbilityList))
			{
				return false;
			}
		}
		AzurCollectionPool<List<int>, int>.Release(abilityList);
		return true;
	}

	private bool RecodeCancelAbility(int abilityRid)
	{
		RemoveAbility(abilityRid);
		RemoveActivationAbilityRid(abilityRid);
		RemoveBlockedAbilityRid(abilityRid);
		RemoveBlockedAbilityToBlockedRid(abilityRid);
		RemoveTagToAbilityRid(abilityRid);
		DispatchCancel(abilityRid);
		return true;
	}

	private void DispatchCancel(int abilityRid)
	{
		if (GetAbility(abilityRid, out var tagAbility))
		{
			tagAbility.OnCancel();
			m_callback.OnTargetCancelled(abilityRid);
		}
	}

	private bool SetBlockAndCancelAndBlockedData(ref Dictionary<int, List<int>> blockAbilityDict, ref List<int> restoreAbilityList, ref List<int> cancelAbilityList)
	{
		int num = blockAbilityDict.Count + restoreAbilityList.Count + cancelAbilityList.Count;
		if (num > 50)
		{
			MJLog.LogError("【TagAbility-循环依赖警告】处理的 ability 数量异常，可能存在循环依赖！blocked:{0}, restore:{1}, cancel:{2}, total:{3}", blockAbilityDict.Count, restoreAbilityList.Count, cancelAbilityList.Count, num, ELogModule.TagAbility);
			blockAbilityDict.Clear();
			restoreAbilityList.Clear();
			cancelAbilityList.Clear();
			AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(blockAbilityDict);
			AzurCollectionPool<List<int>, int>.Release(restoreAbilityList);
			AzurCollectionPool<List<int>, int>.Release(cancelAbilityList);
			return false;
		}
		foreach (KeyValuePair<int, List<int>> item in blockAbilityDict)
		{
			RecodeBlockedAbility(item.Key, item.Value);
		}
		for (int i = 0; i < restoreAbilityList.Count; i++)
		{
			RecodeRestoreAbility(restoreAbilityList.get_Item(i));
		}
		for (int j = 0; j < cancelAbilityList.Count; j++)
		{
			RecodeCancelAbility(cancelAbilityList.get_Item(j));
		}
		blockAbilityDict.Clear();
		restoreAbilityList.Clear();
		cancelAbilityList.Clear();
		AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(blockAbilityDict);
		AzurCollectionPool<List<int>, int>.Release(restoreAbilityList);
		AzurCollectionPool<List<int>, int>.Release(cancelAbilityList);
		return true;
	}

	private bool AddBlockedAbilityData(int abilityRid, int blockedRid)
	{
		if (!m_targetAbilityBlockedToRidDict.TryGetValue(abilityRid, out var value))
		{
			value = new List<int>();
			m_targetAbilityBlockedToRidDict.Add(abilityRid, value);
		}
		if (!value.Contains(blockedRid))
		{
			value.Add(blockedRid);
		}
		return true;
	}

	private bool RemoveBlockedAbilityRid(int abilityRid)
	{
		return m_targetAbilityBlockedToRidDict.Remove(abilityRid);
	}

	private bool RemoveBlockedAbilityToBlockedRid(int blockedRid)
	{
		foreach (KeyValuePair<int, List<int>> item in m_targetAbilityBlockedToRidDict)
		{
			item.Value.Remove(blockedRid);
		}
		return true;
	}

	private bool AddActivationAbilityRid(int abilityRid)
	{
		m_targetActivationAbilityList.Add(abilityRid);
		return true;
	}

	private bool RemoveActivationAbilityRid(int abilityRid)
	{
		return m_targetActivationAbilityList.Remove(abilityRid);
	}

	private bool AddAbility(int abilityRid)
	{
		if (m_allAbilityList.Contains(abilityRid))
		{
			MJLog.LogError("AddAbility abilityRid:{0} 已经存在", abilityRid, ELogModule.TagAbility);
			return false;
		}
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			MJLog.LogError("AddAbility 找不到ability abilityRid:{0}", abilityRid, ELogModule.TagAbility);
			return false;
		}
		m_allAbilityList.Add(abilityRid);
		if (m_callback.IsTarget(tagAbility) && !m_targetAbilityList.Contains(abilityRid))
		{
			m_targetAbilityList.Add(abilityRid);
		}
		if (m_callback.IsSource(tagAbility) && !m_sourceAbilityList.Contains(abilityRid))
		{
			m_sourceAbilityList.Add(abilityRid);
		}
		return true;
	}

	private bool RemoveAbility(int abilityRid)
	{
		m_allAbilityList.Remove(abilityRid);
		m_targetAbilityList.Remove(abilityRid);
		m_sourceAbilityList.Remove(abilityRid);
		RemoveUpdateAbilityRid(abilityRid);
		return true;
	}

	private bool AddTagToAbilityRid(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> ownedTags = tagAbility.GetOwnedTags();
		if (ownedTags == null)
		{
			return false;
		}
		for (int i = 0; i < ownedTags.Count; i++)
		{
			if (!m_targetTagToAbilityDict.TryGetValue(ownedTags.get_Item(i), out var value))
			{
				value = new List<int>();
				m_targetTagToAbilityDict.Add(ownedTags.get_Item(i), value);
			}
			value.Add(abilityRid);
			if (value.Count == 1)
			{
				m_tagContainerOperate.AddTag(ownedTags.get_Item(i));
			}
		}
		return true;
	}

	private bool RemoveTagToAbilityRid(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> ownedTags = tagAbility.GetOwnedTags();
		if (ownedTags == null)
		{
			return false;
		}
		for (int i = 0; i < ownedTags.Count; i++)
		{
			if (m_targetTagToAbilityDict.TryGetValue(ownedTags.get_Item(i), out var value))
			{
				value.Remove(abilityRid);
				if (value.Count == 0)
				{
					m_tagContainerOperate.RemoveTag(ownedTags.get_Item(i));
				}
			}
		}
		return true;
	}

	private bool AddSourceAbilityRid(int abilityRid)
	{
		if (m_sourceAbilityList.Contains(abilityRid))
		{
			return false;
		}
		m_sourceAbilityList.Add(abilityRid);
		return true;
	}

	private bool AddSourceActivationAbility(int abilityRid)
	{
		if (m_sourceActivationAbilityList.Contains(abilityRid))
		{
			return false;
		}
		m_sourceActivationAbilityList.Add(abilityRid);
		return true;
	}

	private void AddUpdateAbilityRid(int abilityRid)
	{
		m_updateAbilityList.Add(abilityRid);
	}

	private void RemoveUpdateAbilityRid(int abilityRid)
	{
		m_updateAbilityList.Remove(abilityRid);
	}

	private bool CheckAbilityRidHasTagAndParent(int abilityRid, GameplayTag tag)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		return tagAbility.HasTagAndParent(tag);
	}

	private bool GetTargetAllAbilityRidByChildAndCurrentTag(GameplayTag tag, ref List<int> abilityList)
	{
		foreach (int targetAbility in m_targetAbilityList)
		{
			if (CheckAbilityRidHasTagAndParent(targetAbility, tag))
			{
				abilityList.Add(targetAbility);
			}
		}
		return true;
	}

	private bool GetTargetActivationChildAndCurrentRidByTag(GameplayTag tag, ref List<int> abilityList)
	{
		foreach (int targetActivationAbility in m_targetActivationAbilityList)
		{
			if (CheckAbilityRidHasTagAndParent(targetActivationAbility, tag))
			{
				abilityList.Add(targetActivationAbility);
			}
		}
		return true;
	}

	private bool GetTargetBlockedRidsByChildAndCurrentTag(GameplayTag tag, ref List<int> blockedAbilityList)
	{
		foreach (KeyValuePair<int, List<int>> item in m_targetAbilityBlockedToRidDict)
		{
			if (CheckAbilityRidHasTagAndParent(item.Key, tag))
			{
				blockedAbilityList.Add(item.Key);
			}
		}
		return true;
	}

	private bool CheckAllAbilityByRid(int abilityRid)
	{
		return m_allAbilityList.Contains(abilityRid);
	}

	private bool CheckBlockAbility(int abilityRid, List<int> restoreAbilityList)
	{
		if (restoreAbilityList.Contains(abilityRid))
		{
			return false;
		}
		return true;
	}

	private bool CheckRestoreAbility(int abilityRid, Dictionary<int, List<int>> blockedAbilityDict, List<int> cancelAbilityList)
	{
		if (blockedAbilityDict.ContainsKey(abilityRid) || cancelAbilityList.Contains(abilityRid))
		{
			return false;
		}
		return true;
	}

	private bool CheckTargetPreAddAbility(int abilityRid)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> ownedTags = tagAbility.GetOwnedTags();
		if (ownedTags == null || ownedTags.Count == 0)
		{
			return false;
		}
		foreach (int targetActivationAbility in m_targetActivationAbilityList)
		{
			if (!GetAbility(targetActivationAbility, out var tagAbility2))
			{
				return false;
			}
			IReadOnlyList<GameplayTag> targetCancelTag = tagAbility2.GetTargetCancelTag();
			if (targetCancelTag == null || targetCancelTag.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < targetCancelTag.Count; i++)
			{
				for (int j = 0; j < ownedTags.Count; j++)
				{
					if (ownedTags.get_Item(j).HasTag(targetCancelTag.get_Item(i)))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool CheckTargetPreActivationAbility(int abilityRid, ref List<int> blockedList)
	{
		if (!GetAbility(abilityRid, out var tagAbility))
		{
			return false;
		}
		IReadOnlyList<GameplayTag> ownedTags = tagAbility.GetOwnedTags();
		if (ownedTags == null || ownedTags.Count == 0)
		{
			return false;
		}
		bool flag = false;
		foreach (int targetActivationAbility in m_targetActivationAbilityList)
		{
			if (!GetAbility(targetActivationAbility, out var tagAbility2))
			{
				return false;
			}
			IReadOnlyList<GameplayTag> targetBlockedTag = tagAbility2.GetTargetBlockedTag();
			if (targetBlockedTag == null || targetBlockedTag.Count == 0)
			{
				continue;
			}
			bool flag2 = false;
			for (int i = 0; i < targetBlockedTag.Count; i++)
			{
				for (int j = 0; j < ownedTags.Count; j++)
				{
					if (ownedTags.get_Item(j).HasTag(targetBlockedTag.get_Item(i)))
					{
						flag2 = true;
						flag = true;
						blockedList.Add(targetActivationAbility);
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
		}
		return !flag;
	}

	public void OnReset()
	{
		m_allAbilityList?.Clear();
		m_sourceAbilityList?.Clear();
		m_targetAbilityList?.Clear();
		m_sourceActivationAbilityList?.Clear();
		m_targetActivationAbilityList?.Clear();
		m_sourceAbilityBlockedToRidDict?.Clear();
		m_targetAbilityBlockedToRidDict?.Clear();
		m_targetTagToAbilityDict?.Clear();
		m_updateAbilityList?.Clear();
		m_tagContainerOperate?.ClearAllTags();
		m_tagContainerOperate = null;
		m_callback = null;
	}
}
