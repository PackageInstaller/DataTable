using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CollisionSoundTag : MonoBehaviour
{
	public string soundName = string.Empty;

	public string enterEventName = string.Empty;

	public string exitEventName = string.Empty;

	public string enterAuxBus = string.Empty;

	public string enterGroup = string.Empty;

	public string enterState = string.Empty;

	public string exitAuxBus = string.Empty;

	public string exitGroup = string.Empty;

	public string exitState = string.Empty;

	public VString SoundNameVString;

	public VString EnterEventVString;

	public VString ExitEventVString;

	public EColliderDefinitionType colliderType = EColliderDefinitionType.Default;

	public ECollisionForceBehavior collisionForceBehavior;

	public VString EnterAuxBusVString;

	public VString EnterGroupVString;

	public VString EnterStateVString;

	public VString ExitAuxBusVString;

	public VString ExitGroupVString;

	public VString ExitStateVString;

	public bool isTerrain;

	public bool needDisposePlayExit;

	public bool isRegionGroup;

	public bool isEnterNoneState;

	public bool isExitNoneState;

	private void Awake()
	{
		if (!string.IsNullOrEmpty(soundName) && !soundName.Equals("null"))
		{
			SoundNameVString = soundName.ToVString();
			soundName = null;
		}
		if (!string.IsNullOrEmpty(enterEventName))
		{
			EnterEventVString = enterEventName.ToVString();
			enterEventName = null;
		}
		if (!string.IsNullOrEmpty(exitEventName))
		{
			ExitEventVString = exitEventName.ToVString();
			exitEventName = null;
		}
		if (!string.IsNullOrEmpty(enterAuxBus))
		{
			EnterAuxBusVString = enterAuxBus.ToVString();
			enterAuxBus = null;
		}
		if (!string.IsNullOrEmpty(enterGroup))
		{
			isRegionGroup = enterGroup.EndsWith("_Region");
			EnterGroupVString = enterGroup.ToVString();
			enterGroup = null;
		}
		if (!string.IsNullOrEmpty(enterState))
		{
			isEnterNoneState = enterState.EndsWith("_None");
			EnterStateVString = enterState.ToVString();
			enterState = null;
		}
		if (!string.IsNullOrEmpty(exitAuxBus))
		{
			ExitAuxBusVString = exitAuxBus.ToVString();
			exitAuxBus = null;
		}
		if (!string.IsNullOrEmpty(exitGroup))
		{
			isRegionGroup = exitGroup.EndsWith("_Region");
			ExitGroupVString = exitGroup.ToVString();
			exitGroup = null;
		}
		if (!string.IsNullOrEmpty(exitState))
		{
			isExitNoneState = exitState.EndsWith("_None");
			ExitStateVString = exitState.ToVString();
			exitState = null;
		}
	}

	public void SetColliderType(EColliderDefinitionType type)
	{
		if (type == EColliderDefinitionType.DefaultNull)
		{
			type = EColliderDefinitionType.Default;
		}
		colliderType = type;
	}

	public void AddTriggerEnterAudioData(TriggerAudioDataType type, VString nameVString)
	{
		switch (type)
		{
		case TriggerAudioDataType.AuxBus:
			EnterAuxBusVString = nameVString;
			break;
		case TriggerAudioDataType.GroupName:
			isRegionGroup = nameVString.value.EndsWith("_Region");
			EnterGroupVString = nameVString;
			break;
		case TriggerAudioDataType.EventName:
			EnterEventVString = nameVString;
			break;
		case TriggerAudioDataType.SateName:
			isEnterNoneState = nameVString.value.EndsWith("_None");
			EnterStateVString = nameVString;
			break;
		}
	}

	public void AddTriggerExitAudioData(TriggerAudioDataType type, VString nameVString)
	{
		switch (type)
		{
		case TriggerAudioDataType.AuxBus:
			ExitAuxBusVString = nameVString;
			break;
		case TriggerAudioDataType.GroupName:
			isRegionGroup = nameVString.value.EndsWith("_Region");
			ExitGroupVString = nameVString;
			break;
		case TriggerAudioDataType.EventName:
			ExitEventVString = nameVString;
			break;
		case TriggerAudioDataType.SateName:
			isExitNoneState = nameVString.value.EndsWith("_None");
			ExitStateVString = nameVString;
			break;
		}
	}

	public void Reset()
	{
		colliderType = EColliderDefinitionType.Default;
		collisionForceBehavior = ECollisionForceBehavior.NoForceBehavior;
		isTerrain = false;
		SoundNameVString = default;
		needDisposePlayExit = false;
		EnterEventVString = default;
		ExitEventVString = default;
		EnterAuxBusVString = default;
		EnterGroupVString = default;
		EnterStateVString = default;
		ExitAuxBusVString = default;
		ExitGroupVString = default;
		ExitStateVString = default;
		isRegionGroup = false;
		isEnterNoneState = false;
		isExitNoneState = false;
	}
}
