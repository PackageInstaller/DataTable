using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Flux;
using UnityEngine.Events;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class MonsterEntityActor4ClientDelegateHandler : IResetable
{
	private Entity _ownerEntity;

	private World _ownerWorld;

	private MonsterEntityActor4Client _monsterEntityActor4;

	public ComponentEvent OnAddHateTargetComponentData;

	public ComponentEvent OnModifyHateTargetComponentData;

	public OnPropertyChange OnCheckArmorDestroy;

	public OnPropertyChange OnLeftArmHealthChange;

	public OnPropertyChange OnRightArmHealthChange;

	public OnPropertyChange OnLeftLegHealthChange;

	public OnPropertyChange OnRightLegHealthChange;

	public OnPropertyChange OnExtraHealthChange;

	public OnPropertyChange OnHeadHealthChange;

	public OnPropertyChange OnHealthChange;

	public OnPropertyChange OnArmorChange;

	public Action<float, float, int> OnNormalPartHealthChange;

	public Action<AbilityBase> OnAbilityDeActive;

	public UnityAction<XCEventsRunner> OnSKillDestroy;

	public Action<IUserAsset, object> ActionfterLoadAnimationClipAction;

	public MonsterEntityActor4ClientDelegateHandler()
	{
		OnAddHateTargetComponentData = OnAddHateTargetComponentDataHandler;
		OnModifyHateTargetComponentData = OnModifyHateTargetComponentDataHandler;
		OnCheckArmorDestroy = OnCheckArmorDestroyHandler;
		OnLeftArmHealthChange = OnLeftArmHealthChangeHandler;
		OnRightArmHealthChange = OnRightArmHealthChangeHandler;
		OnLeftLegHealthChange = OnLeftLegHealthChangeHandler;
		OnRightLegHealthChange = OnRightLegHealthChangeHandler;
		OnExtraHealthChange = OnExtraHealthChangeHandler;
		OnHeadHealthChange = OnHeadHealthChangeHandler;
		OnHealthChange = OnHealthChangeHandler;
		OnArmorChange = OnArmorChangeHandler;
		OnNormalPartHealthChange = OnNormalPartHealthChangeHandler;
		OnAbilityDeActive = OnAbilityDeActiveHandler;
		OnSKillDestroy = OnSKillDestroyHandler;
		ActionfterLoadAnimationClipAction = ActionfterLoadAnimationClipActionHandler;
	}

	public void Initialize(World world, Entity ownerEntity, MonsterEntityActor4Client entityActor)
	{
		_ownerWorld = world;
		_ownerEntity = ownerEntity;
		_monsterEntityActor4 = entityActor;
	}

	public void Reset()
	{
		_ownerWorld = null;
		_ownerEntity = null;
		_monsterEntityActor4 = null;
	}

	protected void OnAddHateTargetComponentDataHandler(Entity entity, BaseComponent data)
	{
		if (data is HateTargetComponent { HateTargetID: >0u } hateTargetComponent)
		{
			_monsterEntityActor4.PlayTurretHitTargetVfx(hateTargetComponent.HateTargetID);
		}
	}

	protected void OnModifyHateTargetComponentDataHandler(Entity entity, BaseComponent data)
	{
		if (data is HateTargetComponent hateTargetComponent)
		{
			_monsterEntityActor4.PlayTurretHitTargetVfx(hateTargetComponent.HateTargetID);
		}
	}

	public void OnCheckArmorDestroyHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (oldValue > 0f && newValue <= 0f)
		{
			_monsterEntityActor4.OnArmorDestroyCall(newValue);
		}
	}

	protected void OnArmorChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.None);
	}

	protected virtual void OnLeftArmHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.LeftArm);
	}

	protected virtual void OnLeftLegHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.LeftLeg);
	}

	protected virtual void OnRightArmHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.RightArm);
	}

	protected virtual void OnRightLegHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.RightLeg);
	}

	protected virtual void OnExtraHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.Extra);
	}

	protected virtual void OnHeadHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.Head);
	}

	protected virtual void OnHealthChangeHandler(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.None);
	}

	protected void OnNormalPartHealthChangeHandler(float oldValue, float newValue, int normalPartID)
	{
		_monsterEntityActor4.ApplyBodyPartEvent(oldValue, newValue, EFireColliderHardness.NormalPart, normalPartID);
	}

	private void OnAbilityDeActiveHandler(AbilityBase abilityBase)
	{
		_monsterEntityActor4.OnAbilityDeActive(abilityBase);
	}

	private void OnSKillDestroyHandler(XCEventsRunner runner)
	{
		_monsterEntityActor4?.OnSKillDestroy(runner);
	}

	private void ActionfterLoadAnimationClipActionHandler(IUserAsset userAsset, object para)
	{
		_monsterEntityActor4?.AfterLoadAnimationClip(userAsset, para);
	}
}
