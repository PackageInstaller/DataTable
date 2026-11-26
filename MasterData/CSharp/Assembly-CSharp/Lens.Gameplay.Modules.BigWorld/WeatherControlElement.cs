using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeatherControlElement : BaseElement
{
	private EEntityElementalType m_activeElementalType;

	private ConfigTWeatherControlElementParams m_weatherControlElementParams;

	private List<(ulong uniqueId, int entityId, ulong targetUUID)> m_childElements = new List<(ulong, int, ulong)>();

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		base.Execute();
		InjectWeatherElements();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
	}

	public override void OnReset()
	{
		int num;
		if (!isRemote)
		{
			if (Macro.IsBattleSimulator)
			{
				num = 1;
				goto IL_002b;
			}
			AliveData aliveData = p_executeData;
			if (aliveData != null)
			{
				num = (aliveData.isMainControl ? 1 : 0);
				if (num != 0)
				{
					goto IL_002b;
				}
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		goto IL_0031;
		IL_0031:
		ClearAllEffectsImmediately();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
		base.OnReset();
		if (num != 0)
		{
			foreach (var (num2, executorID, executorUUID) in m_childElements)
			{
				AliveElementSystem.FreeChildElementByUniqueID(num2, executorID, executorUUID);
			}
		}
		m_childElements.Clear();
		m_activeElementalType = EEntityElementalType.None;
		return;
		IL_002b:
		CollectExistingChildElements();
		goto IL_0031;
	}

	public void PrepareMirrorRemoval()
	{
		Unregister();
		isRemote = true;
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
		m_childElements.Clear();
	}

	protected override void OnSwitchToLocal()
	{
		base.OnSwitchToLocal();
		m_childElements.Clear();
		CollectExistingChildElements();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
	}

	protected override void OnSwitchToRemote()
	{
		base.OnSwitchToRemote();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
	}

	private void CollectExistingChildElements()
	{
		if (uniqueId == 0L)
		{
			return;
		}
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		if (allAliveEntity == null)
		{
			return;
		}
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			EntityHandle entityHandle = allAliveEntity.get_Item(i);
			if (!entityHandle.IsValid())
			{
				continue;
			}
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity == null)
			{
				continue;
			}
			List<BaseElement> existElements = entity.data.elementProperty.existElements;
			for (int j = 0; j < existElements.Count; j++)
			{
				BaseElement baseElement = existElements.get_Item(j);
				if (baseElement.free || baseElement.uniqueId == 0L || baseElement.parentUniqueId != uniqueId)
				{
					continue;
				}
				bool flag = false;
				for (int k = 0; k < m_childElements.Count; k++)
				{
					if (m_childElements.get_Item(k).Item1 == baseElement.uniqueId)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					m_childElements.Add((baseElement.uniqueId, entity.data.entityId, entity.data.UUID));
				}
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ParseBase(m_weatherControlElementParams = param.ReadAs<ConfigTWeatherControlElementParams>(), source, verifyInfo);
		TWeatherControlElementParams.EWeatherType weatherType = m_weatherControlElementParams.weatherType;
		m_activeElementalType = TWeatherControlElementParams.GetElementalType(weatherType);
		isLasting = true;
		combineType = ECombineType.Cover;
		forever = m_weatherControlElementParams.duration < 0;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = (float)m_weatherControlElementParams.duration / 1000f;
	}

	private void InjectWeatherElements()
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		if (allAliveEntity != null)
		{
			for (int i = 0; i < allAliveEntity.Count; i++)
			{
				EntityHandle entityHandle = allAliveEntity.get_Item(i);
				InjectElementsToEntity(entityHandle);
			}
		}
	}

	private void InjectElementsToEntity(EntityHandle entityHandle)
	{
		if (!entityHandle.IsValid())
		{
			return;
		}
		KiBoEntity entity = entityHandle.GetEntity<KiBoEntity>();
		if (entity != null)
		{
			KiBoCardProperty kiBoCardProperty = entity.data.kiBoCardProperty;
			if (kiBoCardProperty == null || kiBoCardProperty.state != KiBoCardProperty.State.Card)
			{
				ConfigArray<UObjectId> elementConfigs = (entity.data.elementProperty.HasTargetElementType(m_activeElementalType) ? m_weatherControlElementParams.matchElementDataList : m_weatherControlElementParams.notMatchElementDataList);
				InjectElementsToEntity(elementConfigs, entityHandle, entity.data.entityId);
				InjectElementsToEntity(m_weatherControlElementParams.unconditionalElementDataList, entityHandle, entity.data.entityId);
			}
		}
	}

	private void InjectElementsToEntity(ConfigArray<UObjectId> elementConfigs, EntityHandle targetHandle, int targetEntityId)
	{
		ulong item = (targetHandle.entity?.data as AliveData)?.UUID ?? 0;
		for (int i = 0; i < elementConfigs.Count; i++)
		{
			UObjectId uObjectId = elementConfigs[i];
			CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem
			};
			IElement element = ElementRuntimeTypeMap.ParseToElement(uObjectId);
			element.clearType |= EElementClearType.executorExitBattleFieldClear;
			element.SetExecutor(p_executor, targetHandle, p_executor, targetHandle);
			element?.Parse(ConfigUObjectTable.GetConfigObject(uObjectId), SkillSourceStruct.s_default, verifyInfo);
			element.parentUniqueId = uniqueId;
			m_childElements.Add((element.uniqueId, targetEntityId, item));
			targetHandle.entity.Execute(element);
		}
	}

	private void OnKiBoCardToBattle(BaseTriggerParams parameters)
	{
		if (parameters is KiboCardStateChangePrarams kiboCardStateChangePrarams)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(kiboCardStateChangePrarams.guid);
			InjectElementsToEntity(aliveEntityByUUID);
		}
	}
}
