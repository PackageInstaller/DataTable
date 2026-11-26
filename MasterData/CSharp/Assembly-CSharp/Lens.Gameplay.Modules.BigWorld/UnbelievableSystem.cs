using System.Collections.Generic;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class UnbelievableSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle _playerEntity;

	private EntityHandle controlEntity;

	private Dictionary<int, ulong> heroUniqueIdDic = new Dictionary<int, ulong>();

	private static readonly int[] ADD_ELEMENTIDLIST = new int[4] { 10099, 10098, 10097, 600007 };

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "UnbelievableSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		if (controlEntity != null && controlEntity.IsValid())
		{
			foreach (KeyValuePair<int, ulong> item in heroUniqueIdDic)
			{
				if (EntityManager.MainPlayer != null)
				{
					RemoveElement(EntityManager.MainPlayer, item.Value);
				}
				RemoveElement(controlEntity, item.Value);
			}
			if (controlEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
			{
				(controlEntity.entity as HeroEntity).handler.onHeroRebornWithModleHandle.Remove(OnReborn);
			}
		}
		controlEntity = null;
		heroUniqueIdDic.Clear();
		_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Remove(SetMainControl);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		_playerEntity = entity;
		_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(SetMainControl);
		SetMainControl();
	}

	public IElement AddElement(EntityHandle entity, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		element2.SetExecutor(entity, entity, entity);
		element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
		entity.GetEntity<AliveEntity>().Execute(element2);
		return element2;
	}

	public void RemoveElement(EntityHandle entity, ulong uniqueId)
	{
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.uniqueId = uniqueId;
		entity?.entity?.Transmit(ETransmitType.FreeElementByUnqueID, filterElementTransmitArgs);
	}

	private void SetMainControl(EntityHandle lastEntity = null, EntityHandle nextEntity = null)
	{
		if (controlEntity != null)
		{
			foreach (KeyValuePair<int, ulong> item in heroUniqueIdDic)
			{
				RemoveElement(controlEntity, item.Value);
				if (EntityManager.MainPlayer != null)
				{
					RemoveElement(EntityManager.MainPlayer, item.Value);
				}
			}
			heroUniqueIdDic.Clear();
			if (controlEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
			{
				(controlEntity.entity as HeroEntity).handler.onHeroRebornWithModleHandle.Remove(OnReborn);
			}
		}
		controlEntity = _playerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
		if (controlEntity != null && controlEntity.IsValid())
		{
			for (int i = 0; i < ADD_ELEMENTIDLIST.Length; i++)
			{
				heroUniqueIdDic.Add(ADD_ELEMENTIDLIST[i], AddElement(controlEntity, ADD_ELEMENTIDLIST[i]).uniqueId);
			}
			if (controlEntity.entity.data.entityType == EEntityType.Hero)
			{
				(controlEntity.entity as HeroEntity).handler.onHeroRebornWithModleHandle.Add(OnReborn);
			}
		}
	}

	public void OnReborn()
	{
		foreach (KeyValuePair<int, ulong> item in heroUniqueIdDic)
		{
			RemoveElement(controlEntity, item.Value);
		}
		heroUniqueIdDic.Clear();
		for (int i = 0; i < ADD_ELEMENTIDLIST.Length; i++)
		{
			heroUniqueIdDic.Add(ADD_ELEMENTIDLIST[i], AddElement(controlEntity, ADD_ELEMENTIDLIST[i]).uniqueId);
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}
}
