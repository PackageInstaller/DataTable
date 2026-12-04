using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using cfg.common;

namespace Flux;

[Serializable]
public class XCPointDistributionEvent : XCEvent
{
	public FPointDistributionEventData Data;

	public XCPointDistributionEvent(FPointDistributionEvent fevent)
	{
		Data = fevent.Data;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		List<PointWrapper> list = CollectionPool<List<PointWrapper>, PointWrapper>.Get();
		list.Clear();
		PointDistributionConfig pointDistributionConfig = skillOwner.OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPointDistributionConfig.Get(Data.pointDistributionId);
		if (pointDistributionConfig != null && PointDistributionUtils.GetTemplatePoints(skillOwner.OwnerWorld, skillOwner.OwnerEntityId, list, Data.pointDistributionId, (EPointDistributionSortType)pointDistributionConfig.SortType, EPointDistributionFilterType.None, pointDistributionConfig.SortParamA > 0, pointDistributionConfig.SortParamB > 0, Data.Arg0, Data.bDrawDebug, Data.DrawDuration))
		{
			context.AddPointList(Data.dataId, list);
		}
	}
}
