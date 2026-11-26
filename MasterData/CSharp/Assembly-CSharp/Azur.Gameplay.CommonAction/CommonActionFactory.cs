using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.CommonAction;

public class CommonActionFactory : BasePlay, ICommonActionFactory
{
	private Dictionary<Type, Type> m_DataToActionTypeDict;

	protected override void OnCreate()
	{
		m_DataToActionTypeDict = new Dictionary<Type, Type>();
		RegisterActionType<EntityPlayAnimationActionData, EntityPlayAnimationAction>();
		RegisterActionType<CreateEntityBySpawnerActionData, CreateEntityBySpawnerAction>();
		RegisterActionType<PlayAnimationByIndexActionData, PlayAnimationByIndexAction>();
		RegisterActionType<SerialGroupActionData, SerialGroupAction>();
		RegisterActionType<ParallelGroupActionData, ParallelGroupAction>();
		RegisterActionType<OverrideFSMParamActionData, OverrideFSMParamAction>();
		RegisterActionType<DynamicCreateEntityAndPlayAnimData, DynamicCreateEntityAndPlayAnim>();
		RegisterActionType<EEPEntityMoveActionData, EEPEntityMoveAction>();
		RegisterActionType<EEPEntityPlayMediaPackActionData, EEPEntityPlayMediaPackAction>();
		RegisterActionType<EEPEntityRotateToPointActionData, EEPEntityRotateToPointAction>();
		RegisterActionType<EEPEntityJumpToPointActionData, EEPEntityJumpToPointAction>();
		RegisterActionType<EEPPlayMonsterActionData, EEPPlayMonsterAction>();
		RegisterActionType<EEPCreateWorldUnitActionData, EEPCreateWorldUnitAction>();
		RegisterActionType<EEPParallelGroupActionData, EEPParallelGroupAction>();
		RegisterActionType<EEPSerialGroupActionData, EEPSerialGroupAction>();
		RegisterActionType<EEPRunningWaitProgressActionData, EEPRunningWaitProgressAction>();
		RegisterActionType<EEPChangeBehaviorTreeActionData, EEPChangeBehaviorTreeAction>();
		RegisterActionType<EEPWaitTimeActionData, EEPWaitTimeAction>();
		RegisterActionType<EEPCutEntityCampActionData, EEPCutEntityCampAction>();
		RegisterActionType<EEPCutEntitySceneTypeActionData, EEPCutEntitySceneTypeAction>();
		RegisterActionType<EEPReleaseControlActionData, EEPReleaseControlAction>();
		RegisterActionType<EEPAddGameplayTagActionData, EEPAddGameplayTagAction>();
		RegisterActionType<EEPRemoveGameplayTagActionData, EEPRemoveGameplayTagAction>();
		RegisterActionType<EEPSubGroupingParallelActionData, EEPSubGroupingParallelAction>();
		RegisterActionType<EEPSubGroupingSerialActionData, EEPSubGroupingSerialAction>();
		RegisterActionType<EEPRepeatGroupActionData, EEPRepeatGroupAction>();
		RegisterActionType<EEPRandomGroupActionData, EEPRandomGroupAction>();
		RegisterActionType<EEPEntityInteractGroupActionData, EEPEntityInteractGroupAction>();
		RegisterActionType<EEPEatBreakableActionData, EEPEatBreakableAction>();
		RegisterActionType<EEPBounceActionData, EEPBounceAction>();
		RegisterActionType<HandleEntityBuffData, HandleEntityBuff>();
		RegisterActionType<PlaySoundEventData, PlaySoundEvent>();
		RegisterActionType<PlayFreeDialogData, PlayFreeDialog>();
		RegisterActionType<PlayRandomFreeDialogData, PlayRandomFreeDialog>();
		RegisterActionType<ToggleObstacleCrossingData, ToggleObstacleCrossingAction>();
		RegisterActionType<FallStepTransportData, FallStepTransportAction>();
		RegisterActionType<PuzzleGuaranteeData, PuzzleGuaranteeAction>();
		RegisterActionType<HandleUnitDebugData, HandleUnitDebug>();
		RegisterActionType<AirshipBerthActionData, AirshipBerthAction>();
		RegisterActionType<AirshipMoveData, AirshipMoveAction>();
		RegisterActionType<OnLookTimelineControlData, OnLookTimelineControlAction>();
	}

	protected override void OnDispose()
	{
		m_DataToActionTypeDict?.Clear();
	}

	private void RegisterActionType<TData, TAction>() where TData : ICommonActionData where TAction : ICommonAction
	{
		m_DataToActionTypeDict.set_Item(typeof(TData), typeof(TAction));
	}

	public bool CreateAction(ICommonActionData data, out ICommonAction action, ICommonBlackBoard blackBoard, int entityGroupIndex = -1, List<int> inLimitedIndicesInGroup = null, int wholeGroupSize = -1, int wholeGroupRandomSeed = -1)
	{
		if (data == null)
		{
			action = null;
			return false;
		}
		Type type = data.GetType();
		if (!m_DataToActionTypeDict.TryGetValue(type, out var value))
		{
			value = FindActionTypeByBaseType(type);
			if (value == null)
			{
				action = null;
				return false;
			}
		}
		action = CreateActionInstance(value, data, blackBoard, entityGroupIndex, inLimitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
		return action != null;
	}

	public void Free(ICommonAction action)
	{
		ClassManager.Free(action);
	}

	private Type FindActionTypeByBaseType(Type dataType)
	{
		foreach (KeyValuePair<Type, Type> item in m_DataToActionTypeDict)
		{
			if (item.Key.IsAssignableFrom(dataType))
			{
				return item.Value;
			}
		}
		return null;
	}

	private ICommonAction CreateActionInstance(Type actionType, ICommonActionData data, ICommonBlackBoard blackBoard, int entityGroupIndex = -1, List<int> inLimitedIndicesInGroup = null, int wholeGroupSize = -1, int wholeGroupRandomSeed = -1)
	{
		try
		{
			ICommonAction commonAction = ClassManager.Get(actionType) as ICommonAction;
			commonAction.SetBlackBoard(blackBoard);
			if (commonAction is EEPCommonActionBase eEPCommonActionBase && data is EEPCommonActionDataBase data2)
			{
				eEPCommonActionBase.SetEntityGroup(data2, entityGroupIndex);
				eEPCommonActionBase.SetLimitedIndicesInGroup(data2, entityGroupIndex, inLimitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
			}
			commonAction?.Create(data);
			return commonAction;
		}
		catch (Exception ex)
		{
			MJLog.LogError("创建 Action 失败: {0}, 错误: {1}", actionType.Name, ex.Message, ELogModule.CommonAction);
			return null;
		}
	}
}
