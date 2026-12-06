using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovPlayerSpawnPointConfig
{
	[Tooltip("出生点唯一标识（关卡内唯一，不参与运行时逻辑）")]
	[Header("【Identity】")]
	public uint spawnId;

	[Tooltip("玩家出生的世界坐标")]
	[Header("【Transform】")]
	public Vector3 position;

	[Range(0f, 360f)]
	[Tooltip("单位：度（0~360），仅影响角色初始朝向")]
	public int rotationY;

	[Header("【Rule】")]
	public string unlockCondition;

	[Tooltip("玩家出生点随机权重，最小有效值为 1")]
	public uint spawnWeight = 1u;

	[Tooltip("是否将该出生点加入关卡随机出生点候选列表")]
	public bool isRandom = true;

	[Tooltip("选择该出生点时互斥的撤离点实例 ID 列表")]
	public List<uint> exfilList = new List<uint>();

	[Tooltip("策划备注信息（不参与任何运行时逻辑）")]
	[Header("【Meta】")]
	[TextArea(2, 4)]
	public string comment;
}
