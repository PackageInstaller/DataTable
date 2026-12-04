using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum EntityShowCondQuestState
{
	[InspectorName("进行中")]
	Accepted,
	[InspectorName("未接取")]
	NotAcceptYet,
	[InspectorName("已放弃")]
	GivenUp,
	[InspectorName("已提交")]
	Committed
}
