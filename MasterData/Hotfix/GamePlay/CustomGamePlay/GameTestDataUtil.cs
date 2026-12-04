using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public static class GameTestDataUtil
{
	public const uint ConstRoleID = 2001001001u;

	public const uint ConstMainWeaponID = 111010001u;

	public const uint ConstBulletID = 8003u;

	public static List<TestRoleData> GetRoleList(World world)
	{
		DSLaunchData dSLaunchData = LevelUtils.GetDSLaunchData(world);
		if (dSLaunchData != null && dSLaunchData.testRoleList.Count > 0)
		{
			return dSLaunchData.testRoleList;
		}
		return new List<TestRoleData>(1)
		{
			new TestRoleData(2001001001u, new List<uint>(111030001), 2u)
		};
	}

	public static bool GetRoleInfo(World world, uint roleId, out TestRoleData roleInfo)
	{
		roleInfo = new TestRoleData();
		DSLaunchData dSLaunchData = LevelUtils.GetDSLaunchData(world);
		if (dSLaunchData != null && dSLaunchData.testRoleList.Count > 0)
		{
			foreach (TestRoleData testRole in dSLaunchData.testRoleList)
			{
				if (testRole.RoleID == roleId)
				{
					roleInfo = testRole;
					return true;
				}
			}
		}
		TbRoleBase tbRoleBase = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase;
		if (tbRoleBase != null)
		{
			roleInfo.RoleID = roleId;
			roleInfo.WeaponIDs.Clear();
			foreach (int item in tbRoleBase.Get((int)roleId).InitEquip)
			{
				roleInfo.WeaponIDs.Add((uint)item);
			}
			_ = roleInfo.WeaponIDs.Count;
			return true;
		}
		return false;
	}
}
