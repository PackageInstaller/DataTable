using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Framework.Core;

namespace Lens.Gameplay.Managers;

public class GlobalParamManager : Singleton<GlobalParamManager>
{
	public Dictionary<int, int> activityAttrDic = new Dictionary<int, int>();

	public Dictionary<int, int> mapIdWorldLvDic = new Dictionary<int, int>();

	public int worldLevel { get; private set; }

	public static void SetActivityAttr(int attrId, int value)
	{
		Singleton<GlobalParamManager>.p_instance.activityAttrDic.set_Item(attrId, value);
	}

	public static int GetActivityAttr(int attrId)
	{
		if (Singleton<GlobalParamManager>.p_instance.activityAttrDic.TryGetValue(attrId, out var value))
		{
			return value;
		}
		return 0;
	}

	public static void SetWorldLevel(int level)
	{
		if (level < 0)
		{
			MJLog.LogError("世界等级不能小于0");
			return;
		}
		int num = Singleton<GlobalParamManager>.p_instance.worldLevel;
		Singleton<GlobalParamManager>.p_instance.worldLevel = level;
		if (num != 0 && level != num)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnWorldLevelChange);
		}
	}

	public static void SetMapIdWorldLvDic(int mapId, int level)
	{
		if (level < 0)
		{
			MJLog.LogError("世界等级不能小于0");
			return;
		}
		int num = -1;
		if (Singleton<GlobalParamManager>.p_instance.mapIdWorldLvDic.ContainsKey(mapId))
		{
			num = Singleton<GlobalParamManager>.p_instance.mapIdWorldLvDic.get_Item(mapId);
		}
		Singleton<GlobalParamManager>.p_instance.mapIdWorldLvDic.set_Item(mapId, level);
		if (level != num)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnWorldLevelChange);
		}
	}

	public static int GetWorldLevel()
	{
		return Singleton<GlobalParamManager>.p_instance.worldLevel;
	}

	public static int GetWorldLvByMapId(int mapId)
	{
		int result = 1;
		if (Singleton<GlobalParamManager>.p_instance.mapIdWorldLvDic.ContainsKey(mapId))
		{
			result = Singleton<GlobalParamManager>.p_instance.mapIdWorldLvDic.get_Item(mapId);
		}
		return result;
	}

	public override void Reset()
	{
		base.Reset();
		worldLevel = 0;
		mapIdWorldLvDic.Clear();
		activityAttrDic.Clear();
	}
}
