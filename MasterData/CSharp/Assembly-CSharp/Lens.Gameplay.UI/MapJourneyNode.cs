using Azur.Gameplay.Journey;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class MapJourneyNode : MapNode
{
	public JourneyTraceInfo TraceInfo { get; private set; }

	public MapJourneyNode()
	{
	}

	public MapJourneyNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public void InitTraceInfo(JourneyTraceInfo traceInfo)
	{
		TraceInfo = traceInfo;
		type = 43;
		id = traceInfo.journeyTaskId;
		sceneId = traceInfo.sceneId;
		configPos = traceInfo.position;
		name = GetTraceName(traceInfo);
		desc = traceInfo.desc ?? string.Empty;
		iconPath = GetTraceIcon(traceInfo);
		iconBg = GetTraceIconBg();
		iconBgResize = true;
	}

	private static string GetTraceName(JourneyTraceInfo traceInfo)
	{
		if (!string.IsNullOrEmpty(traceInfo.name))
		{
			return traceInfo.name;
		}
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(traceInfo.journeyTaskId);
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.title.value;
	}

	private static string GetTraceIcon(JourneyTraceInfo traceInfo)
	{
		if (!string.IsNullOrEmpty(traceInfo.icon))
		{
			return traceInfo.icon;
		}
		TDTaskType data = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(3, showErrorTips: false);
		if (!(data != null) || data.mapIcon == null || data.mapIcon.Length == 0)
		{
			return string.Empty;
		}
		return data.mapIcon[0];
	}

	private static string GetTraceIconBg()
	{
		TDTaskType data = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(3, showErrorTips: false);
		if (!(data != null) || data.mapIconBg == null || data.mapIconBg.Length == 0)
		{
			return string.Empty;
		}
		return data.mapIconBg[0];
	}

	public override void RefreshNodeTraceState()
	{
		if (TraceInfo == null || AzurWorld.JourneyMgr == null)
		{
			StopTraceEffect();
		}
		else if (AzurWorld.JourneyMgr.IsTracing(TraceInfo.journeyTargetId))
		{
			PlayTraceEffect();
		}
		else
		{
			StopTraceEffect();
		}
	}

	public override void RefreshLockState()
	{
		SetIsUnlock(isUnlock: true);
	}
}
