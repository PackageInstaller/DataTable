using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityBuddyMgrComponent : TReusableEvtComponent
{
	private static readonly int[] FollowPointAngle = new int[3] { 120, 240, 180 };

	private Dictionary<BuddyType, BaseBuddyEntity> _typeEntityMap = new Dictionary<BuddyType, BaseBuddyEntity>();

	private DictionaryBidirectional<BaseBuddyEntity, int> _occupiedFollowPointIndex = new DictionaryBidirectional<BaseBuddyEntity, int>();

	private bool _enabled;

	private AsyncLazy _initialization;

	public override uint MaxStore => 2u;

	public override void OnPoolReset()
	{
		MsgDispatcher.RemoveListener(MsgEventType.PetModelShowChange, OnPetModelShowChange);
		MsgDispatcher.RemoveListener(MsgEventType.PetChanged, OnPetModelShowChange);
		HideAllBuddy();
		_enabled = false;
	}

	private void HideAllBuddy()
	{
		_initialization = null;
		foreach (BaseBuddyEntity value in _typeEntityMap.Values)
		{
			value.Free();
		}
		_typeEntityMap.Clear();
		ClearOccupiedFollowPoint();
	}

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		MsgDispatcher.AddListener(MsgEventType.PetModelShowChange, OnPetModelShowChange);
		MsgDispatcher.AddListener(MsgEventType.PetChanged, OnPetModelShowChange);
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			InitializeAsync().Forget();
			break;
		case TComponentEvent.OnEntityObjectHided:
			HideAllBuddy();
			_enabled = false;
			break;
		case TComponentEvent.OnEntityChangeVehicle:
			if (arg is bool isOn)
			{
				OnMasterChangeVehicle(isOn);
			}
			break;
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (!_enabled)
		{
			return;
		}
		base.OnUpdate(deltaTime);
		foreach (KeyValuePair<BuddyType, BaseBuddyEntity> item in _typeEntityMap)
		{
			item.Value.OnUpdate(deltaTime);
		}
	}

	public void AddBuddy(BuddyType type, int physicalEntityCid, float modelScale)
	{
		AddBuddyAsync(type, physicalEntityCid, modelScale).Forget();
	}

	public UniTask InitializeAsync()
	{
		if (_initialization == null)
		{
			_initialization = UniTask.Lazy(InitializeInternalAsync);
		}
		return _initialization.Task;
	}

	private async UniTask InitializeInternalAsync()
	{
		ClearOccupiedFollowPoint();
		_enabled = true;
		HeroData playerAvatarHeroData = Singleton<PlayerModule>.Instance.GetPlayerAvatarHeroData();
		CfgSkin cfgSkin = TableCenter.skin.Get((playerAvatarHeroData.skinCid == 0) ? 100901 : playerAvatarHeroData.skinCid);
		UniTask uniTask = ((cfgSkin.DefaultSmallPet != 0) ? AddBuddyAsync(BuddyType.CharacterBound, cfgSkin.DefaultSmallPet, 1f) : UniTask.CompletedTask);
		UniTask uniTask2 = ((playerAvatarHeroData.showPet && GameDataCenter.PlayerData.allShowPet && GameDataCenter.PlayerData.pet.TryGetValue(playerAvatarHeroData.petId, out var outPet)) ? AddBuddyAsync(BuddyType.BattlePet, outPet.cfgData.EntityID, outPet.cfgData.EntityModelScale) : UniTask.CompletedTask);
		await UniTask.WhenAll(uniTask, uniTask2);
	}

	private UniTask AddBuddyAsync(BuddyType type, int physicalEntityCid, float modelScale)
	{
		if (_typeEntityMap.TryGetValue(type, out var value))
		{
			value.Free();
			_typeEntityMap.Remove(type);
		}
		BaseBuddyEntity baseBuddyEntity = ((type != BuddyType.CharacterBound) ? ((BaseBuddyEntity)ClassPool.Get<BuddySimpleEntity>()) : ((BaseBuddyEntity)ClassPool.Get<BuddyCharacterBoundEntity>()));
		baseBuddyEntity.Init(type, _entity, this);
		_typeEntityMap.Add(type, baseBuddyEntity);
		return baseBuddyEntity.Load(physicalEntityCid, modelScale);
	}

	public void RemoveBuddy(BuddyType type)
	{
		if (_typeEntityMap.TryGetValue(type, out var value))
		{
			ReleaseFollowPoint(value);
			value.Free();
			_typeEntityMap.Remove(type);
		}
	}

	private void OnPetModelShowChange()
	{
		RefreshBattlePetVisible();
	}

	public void RefreshBattlePetVisible()
	{
		HeroData playerAvatarHeroData = Singleton<PlayerModule>.Instance.GetPlayerAvatarHeroData();
		Pet outPet = null;
		if (playerAvatarHeroData.petId != 0L && GameDataCenter.PlayerData.pet.TryGetValue(playerAvatarHeroData.petId, out outPet) && playerAvatarHeroData.showPet && GameDataCenter.PlayerData.allShowPet)
		{
			if (!_typeEntityMap.TryGetValue(BuddyType.BattlePet, out var value) || value.cfgEntity.Id != outPet.cfgData.EntityID || value.modelScale != outPet.cfgData.EntityModelScale)
			{
				AddBuddy(BuddyType.BattlePet, outPet.cfgData.EntityID, outPet.cfgData.EntityModelScale);
			}
		}
		else
		{
			RemoveBuddy(BuddyType.BattlePet);
		}
	}

	public int ApplyForFollowPointAngle(BaseBuddyEntity buddy)
	{
		if (_occupiedFollowPointIndex.TryGetValue(buddy, out var value))
		{
			return FollowPointAngle[value];
		}
		float num = float.MaxValue;
		int num2 = 0;
		int num3 = -1;
		for (int i = 0; i < FollowPointAngle.Length - 1; i++)
		{
			int num4 = FollowPointAngle[i];
			if (!_occupiedFollowPointIndex.ContainsValue(i))
			{
				Vector3 vector = _entity.transform.position + Quaternion.Euler(0f, num4, 0f) * _entity.transform.forward * 0.7f;
				float sqrMagnitude = (buddy.transform.position - vector).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					num2 = num4;
					num3 = i;
				}
			}
		}
		if (num2 == 0 && !_occupiedFollowPointIndex.ContainsValue(FollowPointAngle.Length - 1))
		{
			num3 = FollowPointAngle.Length - 1;
			num2 = FollowPointAngle[num3];
		}
		_occupiedFollowPointIndex.Add(buddy, num3);
		return num2;
	}

	public void ReleaseFollowPoint(BaseBuddyEntity buddy)
	{
		_occupiedFollowPointIndex.Remove(buddy);
	}

	protected void ClearOccupiedFollowPoint()
	{
		_occupiedFollowPointIndex.Clear();
	}

	private void OnMasterChangeVehicle(bool isOn)
	{
		foreach (BaseBuddyEntity value in _typeEntityMap.Values)
		{
			value.OnMasterChangeVehicle(isOn);
		}
	}

	public void SetEnabled(bool value)
	{
		_enabled = value;
		foreach (BaseBuddyEntity value2 in _typeEntityMap.Values)
		{
			if (!value)
			{
				value2.StopNavigation();
			}
			value2.SetVisible(value);
		}
	}
}
