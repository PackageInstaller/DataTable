using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum EntityDynamicParamType
{
	None,
	PatrolPath,
	TriggerRect,
	[Tooltip("跳台")]
	Ledge,
	[Tooltip("电梯")]
	Elevator,
	[Obsolete]
	ElevatorDoor,
	[Tooltip("陷阱")]
	EntitySwitchState,
	[Tooltip("房子")]
	House,
	[Tooltip("区域")]
	Area,
	CheckPoint,
	QuestList,
	BindEffect,
	StoryDialog,
	Audio,
	ShowCondition,
	PushEntity,
	CustomGroundInfo,
	MonsterTeamGroup,
	MapRoom
}
