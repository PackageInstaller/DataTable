using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class TestRoleData
{
	public uint RoleID;

	public List<uint> WeaponIDs;

	public uint BulletID;

	public string AdditionalDatas;

	public SkinInfo RoleSkin = new SkinInfo();

	public SkinInfo WeaponSkin = new SkinInfo();

	public SkinInfo MeleeWeaponSkin = new SkinInfo();

	public List<DecorationInfo> DecorationInfos = new List<DecorationInfo>();

	public List<int> TestEmotesAnimList = new List<int>();

	public int TestTrailingEffectId;

	public uint BuffID1;

	public uint BuffID2;

	public uint BuffID3;

	public List<DSTestRoleOverrideProperty> OverridePropertys = new List<DSTestRoleOverrideProperty>();

	public TestRoleData()
	{
	}

	public TestRoleData(uint roleID, List<uint> weaponIDs, uint groupID)
	{
		RoleID = roleID;
		WeaponIDs = weaponIDs;
	}
}
