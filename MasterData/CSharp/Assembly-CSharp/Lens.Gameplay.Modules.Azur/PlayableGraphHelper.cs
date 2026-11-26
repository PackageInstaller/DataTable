using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public static class PlayableGraphHelper
{
	public static PlayableUnit GetPlayableUnit(IGraphTarget graphTarget, out PlayableObject playableObject)
	{
		playableObject = null;
		PlayableUnit playableUnit = graphTarget?.GetTarget<PlayableUnit>();
		if (playableUnit == null)
		{
			playableObject = graphTarget?.GetTarget<PlayableObject>();
			if (playableObject != null)
			{
				playableUnit = playableObject.belongUnit;
			}
		}
		if (playableUnit == null)
		{
			PlayableObjectBase playableObjectBase = graphTarget?.GetTarget<PlayableObjectBase>();
			if (playableObjectBase != null)
			{
				playableUnit = playableObjectBase.belongUnit;
			}
		}
		return playableUnit;
	}

	public static PlayableUnit GetPlayableUnitWithIPlayableObject(IGraphTarget graphTarget, out IPlayableObject iPlayableObject)
	{
		iPlayableObject = null;
		PlayableUnit playableUnit = graphTarget?.GetTarget<PlayableUnit>();
		if (playableUnit == null)
		{
			iPlayableObject = graphTarget?.GetTarget<PlayableObjectBase>();
			if (iPlayableObject != null)
			{
				playableUnit = iPlayableObject.belongUnit;
			}
		}
		if (playableUnit == null)
		{
			iPlayableObject = graphTarget?.GetTarget<PlayableObject>();
			if (iPlayableObject != null)
			{
				playableUnit = iPlayableObject.belongUnit;
			}
		}
		return playableUnit;
	}

	public static bool TryGetPlayableUnit(IGraphTarget graphTarget, out PlayableUnit playableUnit, out IPlayableObject playableObject)
	{
		playableObject = null;
		playableUnit = graphTarget?.GetTarget<PlayableUnit>();
		if (playableUnit == null)
		{
			playableObject = graphTarget?.GetTarget<PlayableObjectBase>();
			if (playableObject == null)
			{
				playableObject = graphTarget?.GetTarget<PlayableObject>();
			}
			if (playableObject != null)
			{
				playableUnit = playableObject.belongUnit;
			}
		}
		return playableUnit != null;
	}

	public static bool GetTargetIndex(PlayableTargetType targetType, IGraphTarget graphTarget, int inputPlayableObjectIndex, out int index)
	{
		index = -1;
		switch (targetType)
		{
		case PlayableTargetType.PlayableCurrent:
		{
			if (graphTarget?.GetTarget<PlayableUnit>() != null)
			{
				index = -1;
				break;
			}
			IPlayableObject playableObject2 = graphTarget?.GetTarget<PlayableObject>();
			if (playableObject2 == null)
			{
				playableObject2 = graphTarget?.GetTarget<PlayableObjectBase>();
			}
			if (playableObject2 != null)
			{
				index = playableObject2.id;
				break;
			}
			return false;
		}
		case PlayableTargetType.PlayableObject:
			if (inputPlayableObjectIndex >= 0)
			{
				PlayableUnit playableUnit = GetPlayableUnit(graphTarget, out var _);
				if (playableUnit == null)
				{
					return false;
				}
				if (playableUnit.useNewPlayableFramework)
				{
					if (playableUnit.TryGetPlayableObject(inputPlayableObjectIndex, out var _))
					{
						index = inputPlayableObjectIndex;
						return true;
					}
					return false;
				}
				if (playableUnit.FindPlayableObject(inputPlayableObjectIndex) != null)
				{
					index = inputPlayableObjectIndex;
					return true;
				}
			}
			index = -1;
			return false;
		default:
			index = -1;
			break;
		}
		return true;
	}

	public static void PlayableTriggerEvent(IGraphTarget graphTarget, PlayableTargetType targetType, int eventId, int index, int dataInt = 0, string dataStr = "", float dataFloat = 0f, PlayableObject playableObj = null, string tag = "")
	{
		if (!TryGetPlayableUnit(graphTarget, out var playableUnit, out var playableObject))
		{
			MJLog.LogError("PlayableUnit is null", ELogModule.Playable);
			return;
		}
		if (playableUnit.node == null)
		{
			MJLog.LogError("PlayableUnitNode is null", ELogModule.Playable);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (targetType == PlayableTargetType.PlayableObject)
		{
			if (index >= 0 && (playableUnit.FindPlayableObject(index) != null || playableUnit.TryGetPlayableObject(index, out var _)))
			{
				hashSet.Add(index);
			}
			if (!string.IsNullOrEmpty(tag))
			{
				foreach (PlayableObject item in playableUnit.FindPlayableObjects(tag))
				{
					hashSet.Add(item.id);
				}
				foreach (PlayableObjectBase item2 in playableUnit.TryGetPlayableObjects(tag))
				{
					hashSet.Add(item2.id);
				}
			}
			if (playableObj != null)
			{
				hashSet.Add(playableObj.id);
			}
		}
		else
		{
			if (!GetTargetIndex(targetType, graphTarget, -1, out var index2))
			{
				return;
			}
			hashSet.Add(index2);
		}
		foreach (int item3 in hashSet)
		{
			PlayableObjectData playableObjectData = ClassManager.Get<PlayableObjectData>();
			playableObjectData.fromId = playableObject?.id ?? (-1);
			playableObjectData.dataInt = dataInt;
			playableObjectData.dataFloat = dataFloat;
			playableObjectData.dataStr = dataStr;
			playableUnit.node.DoCustomEvent(item3, eventId, playableObjectData);
			ClassManager.Free(playableObjectData);
		}
	}
}
