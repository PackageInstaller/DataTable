#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public sealed class LevelModuleDataImpl_DriftPlatform : LevelModuleDataImplBase
{
	protected override bool TryGetEventName(Entity _entity, out string _eventName)
	{
		if (mWorld.IsStandalone)
		{
			_eventName = string.Empty;
			return false;
		}
		DriftPlatformNetDataComponent component = _entity.GetComponent<DriftPlatformNetDataComponent, Game>();
		if (component == null)
		{
			Log.Error("[DataProcess][DynamicData]RegisterEntity TryGetEventName Error!!! DriftPlatformNetDataComponent Is Null!!!");
			_eventName = string.Empty;
			return false;
		}
		_eventName = component.EventName;
		return true;
	}
}
