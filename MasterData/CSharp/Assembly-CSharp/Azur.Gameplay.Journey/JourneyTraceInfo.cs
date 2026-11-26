using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Journey;

public sealed class JourneyTraceInfo
{
	public int journeyTaskId;

	public int journeyTargetId;

	public string desc;

	public int currentCount;

	public int needCount;

	public int jumpId;

	public int traceType;

	public List<int> traceParam;

	public bool canTrace = true;

	public string blockDesc;

	public string traceSceneText;

	public EJourneyTraceTargetType targetType;

	public EJourneyWorldTraceMode worldTraceMode;

	public int sceneId;

	public bool isCurrentScene;

	public Vector3 position;

	public int homeBuildingGroupId;

	public int homeBuildingId;

	public uint wishUid;

	public uint productId;

	public uint productCount;

	public int itemId;

	public string name;

	public string icon;

	public List<JourneyTraceMaterialInfo> materials;

	public string GetTraceSceneText()
	{
		return traceSceneText ?? string.Empty;
	}
}
