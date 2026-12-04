using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[RequireComponent(typeof(CSnapGameFrameworkClient))]
public class CSnapGameLaunchDataClientStandalone : MonoBehaviour
{
	public const string ConfigName = "DSTestGameLaunchData";

	[Header("是否开启测试功能")]
	[SerializeField]
	public bool IsOpenTestMode;

	[Header("模拟角色ID")]
	[SerializeField]
	public List<TestRoleData> RoleDataList = new List<TestRoleData>();

	[Header("模拟怪物")]
	[SerializeField]
	public List<TestMonsterData> MonsterDataList = new List<TestMonsterData>();

	[Header("阵营ID")]
	[SerializeField]
	public uint GroupId = 2u;

	[Header("模式ID+场景ID 八位数（只用于单机，其他模式填写无效）")]
	public uint EditorTestMapId = 10091004u;

	[NonSerialized]
	public StandloneLaunchDatas Datas;
}
