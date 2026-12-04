using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[RequireComponent(typeof(CSnapGameFrameworkClient))]
public class CSnapGameLaunchData_Editor3C : MonoBehaviour
{
	private uint MsId = 88888888u;

	[Header("编辑器测试场景地图名称:短路径")]
	public string TestSceneName;

	[Header("编辑器测试出生点")]
	public Vector3 TestSpawnPoint;

	[Header("模拟角色ID")]
	[SerializeField]
	public List<TestRoleData> RoleDataList = new List<TestRoleData>();

	public BattlePlayerSyncInfo SimulateBattlePlayerSyncInfo()
	{
		BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
		{
			PlayerId = DSConnectionBlackBoard.PlayerId,
			PlayerName = string.Empty,
			GroupId = 1u,
			GroupIndex = 1u,
			IsAIPlayer = false
		};
		for (int i = 0; i < RoleDataList.Count; i++)
		{
			TestRoleData testRoleData = RoleDataList.get_Item(i);
			if (testRoleData != null && testRoleData.RoleID != 0)
			{
				RoleInfo item = new RoleInfo
				{
					RoleId = testRoleData.RoleID,
					RoleSkinID = testRoleData.RoleSkin.skinId,
					Level = 1
				};
				battlePlayerSyncInfo.RoleInfos.Add(item);
			}
		}
		return battlePlayerSyncInfo;
	}
}
