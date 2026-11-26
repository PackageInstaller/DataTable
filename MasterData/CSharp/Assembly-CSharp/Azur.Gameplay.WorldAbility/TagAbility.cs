using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldAbility;

public class TagAbility : ITagAbility
{
	private AbilityTagSettingData m_setting;

	private IGameplayTagManagerOperate m_tagManager;

	private int m_sourceRid;

	private int m_targetRid;

	private ulong m_SourceUnitId;

	private ulong m_TargetUnitId;

	private int m_rid;

	private string m_abilityName;

	private CommonActionExecutor m_actionExecutor;

	public bool Init(string abilityPath, AbilityTagSettingData setting, IGameplayTagManagerOperate tagManager)
	{
		m_tagManager = tagManager;
		m_abilityName = abilityPath;
		m_setting = setting;
		if (m_setting.CancelTags == null && m_setting.BlockedTags == null && m_setting.OwnedTags == null)
		{
			return m_setting.ActionList != null;
		}
		return true;
	}

	public bool OnDispose()
	{
		m_actionExecutor?.Dispose();
		m_actionExecutor = null;
		return true;
	}

	public void SetAbilityRid(int rid, int sourceRid, int targetRid)
	{
		m_rid = rid;
		m_sourceRid = sourceRid;
		m_targetRid = targetRid;
	}

	public void SetAbilityRid(int rid, ulong sourceRid, ulong targetRid)
	{
		m_rid = rid;
		m_SourceUnitId = sourceRid;
		m_TargetUnitId = targetRid;
	}

	public int GetTargetRid()
	{
		return m_targetRid;
	}

	public ulong GetSourceUnitId()
	{
		return m_SourceUnitId;
	}

	public ulong GetTargetUnitId()
	{
		return m_TargetUnitId;
	}

	public int GetSourceRid()
	{
		return m_sourceRid;
	}

	public int GetAbilityRid()
	{
		return m_rid;
	}

	public string GetAbilityName()
	{
		return m_abilityName;
	}

	public IReadOnlyList<GameplayTag> GetTargetBlockedTag()
	{
		return m_setting.BlockedTags;
	}

	public IReadOnlyList<GameplayTag> GetTargetCancelTag()
	{
		return m_setting.CancelTags;
	}

	IReadOnlyList<GameplayTag> ITagAbility.GetOwnedTags()
	{
		return GetOwnedTags();
	}

	public bool IsOwnedTag(GameplayTag tag)
	{
		return CheckOwned(tag);
	}

	private bool CheckParent(GameplayTag tag, GameplayTag parentTag)
	{
		if (!m_tagManager.GetTagNodeOperate(tag, out var tagNode))
		{
			return false;
		}
		if (tagNode.ParentHashCodes.Contains(parentTag.HashCode))
		{
			return true;
		}
		return false;
	}

	private IReadOnlyList<GameplayTag> GetOwnedTags()
	{
		return m_setting.OwnedTags;
	}

	private bool CheckOwned(GameplayTag tag)
	{
		if (GetOwnedTags().Contains(tag))
		{
			return true;
		}
		for (int i = 0; i < GetOwnedTags().Count; i++)
		{
			if (CheckParent(GetOwnedTags().get_Item(i), tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTag(GameplayTag tag)
	{
		if (GetOwnedTags().Contains(tag))
		{
			return true;
		}
		return false;
	}

	public bool HasTagAndParent(GameplayTag tag)
	{
		for (int i = 0; i < GetOwnedTags().Count; i++)
		{
			if (GetOwnedTags().get_Item(i).HasTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTagParent(GameplayTag tag)
	{
		for (int i = 0; i < GetOwnedTags().Count; i++)
		{
			if (GetOwnedTags().get_Item(i).HashCode != tag.HashCode && GetOwnedTags().get_Item(i).HasTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTagChild(GameplayTag tag)
	{
		for (int i = 0; i < GetOwnedTags().Count; i++)
		{
			if (GetOwnedTags().get_Item(i).HashCode != tag.HashCode && tag.HasTag(GetOwnedTags().get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void OnActivation()
	{
		CreateExecutor();
	}

	public void OnRestore()
	{
		CreateExecutor();
	}

	public void OnCancel()
	{
		ReleaseExecutor();
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_actionExecutor != null)
		{
			m_actionExecutor.Update(deltaTime);
		}
	}

	public bool CanUpdate()
	{
		List<CommonActionDataBase> actionList = m_setting.ActionList;
		if (actionList == null)
		{
			return false;
		}
		return actionList.Count > 0;
	}

	private void CreateExecutor()
	{
		ReleaseExecutor();
		List<CommonActionDataBase> actionList = m_setting.ActionList;
		if (actionList == null || actionList.Count <= 0)
		{
			return;
		}
		m_actionExecutor = PoolManager.Instance.FastGet<CommonActionExecutor>();
		foreach (CommonActionDataBase action in m_setting.ActionList)
		{
			m_actionExecutor.Init(action);
		}
		m_actionExecutor.SetBlackBoard("entityId", m_targetRid);
		m_actionExecutor.Start();
	}

	private void ReleaseExecutor()
	{
		if (m_actionExecutor != null)
		{
			m_actionExecutor.Dispose();
			PoolManager.Instance.FastRecycle(m_actionExecutor);
			m_actionExecutor = null;
		}
	}
}
