using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Azur.Gameplay.Sound;

public class WorldWwiseSourceDataContainer : MonoBehaviour
{
	[SerializeField]
	public List<WorldWwiseSourceData> wwiseSourceDatas = new List<WorldWwiseSourceData>();

	private void Start()
	{
		if (wwiseSourceDatas.Count == 0)
		{
			return;
		}
		CollisionSoundTag component = transform.gameObject.GetComponent<CollisionSoundTag>();
		if (component == null)
		{
			return;
		}
		foreach (WorldWwiseSourceData wwiseSourceData in wwiseSourceDatas)
		{
			if (wwiseSourceData.wwiseTriggerType == WwiseTriggerType.OnTriggerEnter)
			{
				if (!string.IsNullOrEmpty(wwiseSourceData.eventName))
				{
					component.AddTriggerEnterAudioData(TriggerAudioDataType.EventName, wwiseSourceData.eventName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.auxBusName))
				{
					component.AddTriggerEnterAudioData(TriggerAudioDataType.AuxBus, wwiseSourceData.auxBusName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.groupName))
				{
					component.AddTriggerEnterAudioData(TriggerAudioDataType.GroupName, wwiseSourceData.groupName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.stateName))
				{
					component.AddTriggerEnterAudioData(TriggerAudioDataType.SateName, wwiseSourceData.stateName.ToVString());
				}
			}
			else if (wwiseSourceData.wwiseTriggerType == WwiseTriggerType.OnTriggerExit)
			{
				if (!string.IsNullOrEmpty(wwiseSourceData.eventName))
				{
					component.AddTriggerExitAudioData(TriggerAudioDataType.EventName, wwiseSourceData.eventName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.auxBusName))
				{
					component.AddTriggerExitAudioData(TriggerAudioDataType.AuxBus, wwiseSourceData.auxBusName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.groupName))
				{
					component.AddTriggerExitAudioData(TriggerAudioDataType.GroupName, wwiseSourceData.groupName.ToVString());
				}
				if (!string.IsNullOrEmpty(wwiseSourceData.stateName))
				{
					component.AddTriggerExitAudioData(TriggerAudioDataType.SateName, wwiseSourceData.stateName.ToVString());
				}
			}
		}
	}
}
