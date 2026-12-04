using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[RequireComponent(typeof(CSnapGameFrameworkClient))]
public class CSnapGameLaunchDataClientFiringRange : MonoBehaviour
{
	[Header("关卡ID 8位ID")]
	public uint MsId = 20021005u;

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
					Level = 1
				};
				battlePlayerSyncInfo.RoleInfos.Add(item);
			}
		}
		return battlePlayerSyncInfo;
	}
}
