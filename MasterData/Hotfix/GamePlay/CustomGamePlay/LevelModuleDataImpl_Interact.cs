#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public sealed class LevelModuleDataImpl_Interact : LevelModuleDataImplBase
{
	public struct InteractPublicCD
	{
		public uint PlayerId;

		public string EventTime;
	}

	public Dictionary<InteractPublicCD, float> InteractPublicCDData = new Dictionary<InteractPublicCD, float>();

	public Dictionary<string, float> PublicCDEditorCfgDic = new Dictionary<string, float>();

	protected override void OnInit()
	{
		base.OnInit();
		OriginalSceneConfigRecord_Interact originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(mWorld, EModuleCfgType.Interact);
		PublicCDEditorCfgDic = new Dictionary<string, float>(originalSceneConfig.PublicCDEditorCfgDic);
	}

	protected override void OnReset()
	{
		InteractPublicCDData.Clear();
		PublicCDEditorCfgDic.Clear();
	}

	protected override bool TryGetEventName(Entity _entity, out string _eventName)
	{
		if (mWorld.IsStandalone)
		{
			_eventName = string.Empty;
			return false;
		}
		InteractNetDataComponent component = _entity.GetComponent<InteractNetDataComponent>();
		if (component == null)
		{
			Log.Error("[DataProcess][DynamicData]RegisterEntity TryGetEventName Error!!! InteractNetDataComponent Is Null!!!");
			_eventName = string.Empty;
			return false;
		}
		_eventName = component.EventName;
		return true;
	}

	public void AddPublicCDData(uint playerId, string eventName)
	{
		PublicCDEditorCfgDic.TryGetValue(eventName, out var value);
		if (value <= 0f)
		{
			return;
		}
		float num = mWorld.CommandFrameTime + value;
		InteractPublicCD key = new InteractPublicCD
		{
			PlayerId = playerId,
			EventTime = eventName
		};
		if (InteractPublicCDData.TryGetValue(key, out var value2))
		{
			if (num > value2)
			{
				InteractPublicCDData[key] = num;
			}
		}
		else
		{
			InteractPublicCDData.Add(key, num);
		}
	}

	public void RemovePublicCDData(uint playerId, string eventName)
	{
		InteractPublicCD key = new InteractPublicCD
		{
			PlayerId = playerId,
			EventTime = eventName
		};
		InteractPublicCDData.Remove(key);
	}

	public bool CheckPublicCD(uint playerId, string eventName)
	{
		InteractPublicCD key = new InteractPublicCD
		{
			PlayerId = playerId,
			EventTime = eventName
		};
		if (InteractPublicCDData.TryGetValue(key, out var value))
		{
			bool flag = mWorld.CommandFrameTime >= value;
			if (flag)
			{
				InteractPublicCDData.Remove(key);
			}
			return flag;
		}
		return true;
	}
}
