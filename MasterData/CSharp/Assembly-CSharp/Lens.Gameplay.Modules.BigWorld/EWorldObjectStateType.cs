using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Obsolete("同步玩法状态时,使用int值直接设置玩法step,不再使用此enum")]
public enum EWorldObjectStateType
{
	[InspectorName("通用同步状态0")]
	CommonState0 = 0,
	[InspectorName("通用同步状态1")]
	CommonState1 = 1,
	[InspectorName("通用同步状态2")]
	CommonState2 = 2,
	[InspectorName("通用同步状态3")]
	CommonState3 = 3,
	[InspectorName("通用同步状态4")]
	CommonState4 = 4,
	[InspectorName("通用同步状态5")]
	CommonState5 = 5,
	[InspectorName("通用同步状态6")]
	CommonState6 = 6,
	[InspectorName("通用同步状态7")]
	CommonState7 = 7,
	[InspectorName("通用同步状态8")]
	CommonState8 = 8,
	[InspectorName("通用同步状态9")]
	CommonState9 = 9,
	[InspectorName("通用同步状态10")]
	CommonState10 = 10,
	[InspectorName("最大玩法步数")]
	MaxStateStep = 60,
	[InspectorName("前置状态100")]
	BeforState100 = 100,
	[InspectorName("前置状态101")]
	BeforState101 = 101,
	[InspectorName("前置状态102")]
	BeforState102 = 102,
	[InspectorName("前置状态103")]
	BeforState103 = 103,
	[InspectorName("前置状态104")]
	BeforState104 = 104,
	[InspectorName("前置状态105")]
	BeforState105 = 105,
	[InspectorName("前置状态106")]
	BeforState106 = 106,
	[InspectorName("前置状态107")]
	BeforState107 = 107,
	[InspectorName("前置状态108")]
	BeforState108 = 108,
	[InspectorName("前置状态109")]
	BeforState109 = 109,
	[InspectorName("中间状态110")]
	CenterState110 = 110,
	[InspectorName("中间状态111")]
	CenterState111 = 111,
	[InspectorName("中间状态112")]
	CenterState112 = 112,
	[InspectorName("中间状态113")]
	CenterState113 = 113,
	[InspectorName("中间状态114")]
	CenterState114 = 114,
	[InspectorName("中间状态115")]
	CenterState115 = 115,
	[InspectorName("中间状态116")]
	CenterState116 = 116,
	[InspectorName("中间状态117")]
	CenterState117 = 117,
	[InspectorName("中间状态118")]
	CenterState118 = 118,
	[InspectorName("中间状态119")]
	CenterState119 = 119,
	[InspectorName("结束状态120")]
	AfterState120 = 120,
	[InspectorName("结束状态121")]
	AfterState121 = 121,
	[InspectorName("结束状态122")]
	AfterState122 = 122,
	[InspectorName("结束状态123")]
	AfterState123 = 123,
	[InspectorName("结束状态124")]
	AfterState124 = 124,
	[InspectorName("结束状态125")]
	AfterState125 = 125,
	[InspectorName("结束状态126")]
	AfterState126 = 126,
	[InspectorName("结束状态127")]
	AfterState127 = 127,
	[InspectorName("结束状态128")]
	AfterState128 = 128,
	[InspectorName("结束状态129")]
	AfterState129 = 129,
	[InspectorName("无状态或未开始")]
	NoneStateOrNotStart = 500000,
	[InspectorName("未开始")]
	NotStart = 500001,
	[InspectorName("开始但未结束(非计时可用)")]
	StartNotOver = 500002,
	[InspectorName("结束但未领奖")]
	OverAndNotReward = 500003,
	[InspectorName("已经领奖")]
	RewardAndOver = 500004
}
