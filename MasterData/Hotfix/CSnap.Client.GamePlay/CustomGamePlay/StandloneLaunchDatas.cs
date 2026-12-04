using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class StandloneLaunchDatas
{
	public bool IsOpenTest;

	public uint EditorTestMapId;

	[SerializeField]
	public List<TestRoleData> RoleDataList = new List<TestRoleData>();

	[SerializeField]
	public List<TestMonsterData> MonsterDataList = new List<TestMonsterData>();

	public uint GroupId = 2u;

	public StandloneLaunchDatas(bool isOpenTest, uint editorTestMapId, List<TestRoleData> roleDataList, List<TestMonsterData> monsterDataList, uint groupId)
	{
		IsOpenTest = isOpenTest;
		RoleDataList.AddRange(roleDataList);
		MonsterDataList.AddRange(monsterDataList);
		GroupId = groupId;
		EditorTestMapId = editorTestMapId;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[DSLaunchDatas]Json:isOpenTest:{IsOpenTest}");
		for (int i = 0; i < RoleDataList.Count; i++)
		{
			TestRoleData testRoleData = RoleDataList.get_Item(i);
			stringBuilder.AppendFormat($",RoleID:{testRoleData.RoleID},WeaponID:{testRoleData.WeaponIDs},BulletID:{testRoleData.BulletID},BuffID1:{testRoleData.BuffID1},BuffID2:{testRoleData.BuffID2}," + $"BuffID3:{testRoleData.BuffID3},additionalDatas:{testRoleData.AdditionalDatas}");
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}
}
