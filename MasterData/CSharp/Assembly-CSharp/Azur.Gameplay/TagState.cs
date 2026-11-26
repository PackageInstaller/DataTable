using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class TagState : ITagState, IClass
{
	protected TagStateMachine machine;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public TagStateData stateData { get; private set; }

	public GlobalTagContainer tagContainer { get; private set; }

	public ETagStateFsmType preFsmType => machine.preType;

	public ETagStateFsmType curFsmType => machine.curType;

	public bool inActive => curFsmType == ETagStateFsmType.Active;

	public event Action onActive;

	public event Action<EStateEndType> onDeactive;

	public void Init(TagStateData stateData, GlobalTagContainer tagContainer)
	{
		this.stateData = stateData;
		this.tagContainer = tagContainer;
		machine = ClassManager.Get<TagStateMachine>();
		machine.Init(this);
	}

	public ETagStateFsmType CheckFsmType()
	{
		if (CheckBlockedByTags())
		{
			return ETagStateFsmType.Inactive;
		}
		if (CheckDependenceTags())
		{
			return ETagStateFsmType.Dependence;
		}
		if (CheckWaitTags())
		{
			return ETagStateFsmType.Wait;
		}
		return ETagStateFsmType.Active;
	}

	public bool TryActive()
	{
		if (curFsmType != ETagStateFsmType.Inactive)
		{
			return true;
		}
		return InternalActive();
	}

	public bool InternalActive()
	{
		ETagStateFsmType eTagStateFsmType = CheckFsmType();
		machine.ChangeState(eTagStateFsmType);
		if (eTagStateFsmType == ETagStateFsmType.Active)
		{
			onActive?.Invoke();
		}
		return eTagStateFsmType != ETagStateFsmType.Inactive;
	}

	public void Deactive(EStateEndType endType = EStateEndType.Completed)
	{
		if (machine.ChangeState(ETagStateFsmType.Inactive))
		{
			onDeactive?.Invoke(endType);
		}
	}

	public void AddOwnedTags()
	{
		foreach (GameplayTag ownedTag in stateData.ownedTags)
		{
			tagContainer.AddTag(ownedTag, this);
		}
	}

	public void RemoveOwnedTags()
	{
		foreach (GameplayTag ownedTag in stateData.ownedTags)
		{
			tagContainer.RemoveTag(ownedTag, this);
		}
	}

	protected virtual bool CheckBlockedByTags()
	{
		List<GameplayTag> blockedByTags = stateData.blockedByTags;
		for (int i = 0; i < blockedByTags.Count; i++)
		{
			if (tagContainer.HasTag(blockedByTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool CheckOwnedTags()
	{
		List<GameplayTag> ownedTags = stateData.ownedTags;
		for (int i = 0; i < ownedTags.Count; i++)
		{
			if (tagContainer.HasTag(ownedTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool CheckCanBeCanceledTags()
	{
		List<GameplayTag> canBeCanceledByTags = stateData.canBeCanceledByTags;
		for (int i = 0; i < canBeCanceledByTags.Count; i++)
		{
			if (tagContainer.HasTag(canBeCanceledByTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool CheckDependenceTags()
	{
		List<GameplayTag> dependenceTags = stateData.dependenceTags;
		for (int i = 0; i < dependenceTags.Count; i++)
		{
			if (!tagContainer.HasTag(dependenceTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool CheckWaitTags()
	{
		List<GameplayTag> waitTags = stateData.waitTags;
		for (int i = 0; i < waitTags.Count; i++)
		{
			if (tagContainer.HasTag(waitTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool ContainsOwned(GameplayTag tag)
	{
		return Find(stateData.ownedTags, tag);
	}

	public bool ContainsDependence(GameplayTag tag)
	{
		return Find(stateData.dependenceTags, tag);
	}

	public bool ContainsBlocked(GameplayTag tag)
	{
		return Find(stateData.blockedByTags, tag);
	}

	public bool ContainsWait(GameplayTag tag)
	{
		return Find(stateData.waitTags, tag);
	}

	public bool ContainsCanBeCanceled(GameplayTag tag)
	{
		return Find(stateData.canBeCanceledByTags, tag);
	}

	private bool Find(List<GameplayTag> tags, GameplayTag tag)
	{
		for (int i = 0; i < tags.Count; i++)
		{
			if (tags.get_Item(i).HashCode == tag.HashCode)
			{
				return true;
			}
		}
		return false;
	}

	public void OnReset()
	{
		ClassManager.Free(machine);
		onActive = null;
		onDeactive = null;
		machine = null;
		stateData = null;
		tagContainer = null;
	}

	public TagStateLuaExecutor GetLuaExecutor()
	{
		return new TagStateLuaExecutor(this);
	}
}
