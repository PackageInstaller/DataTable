using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导单机创建玩家", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnRole : Flow_Guide_Action_UIBase
{
	[Header("单机玩家角色1")]
	public int RoleId1 = 2001001001;

	[Header("单机玩家角色2")]
	public int RoleId2 = 2001002001;

	[Header("单机玩家角色3")]
	public int RoleId3 = 2001003001;

	[Header("玩家出生点")]
	public float3 SpawnPos;

	[Header("玩家出生朝向")]
	public float3 SpawnRot;

	[Header("角色所属组id")]
	public int GroupId;

	[Header("角色所属组index")]
	public int GroupIndex;

	[Header("角色名称")]
	public string PlayerName = "";

	[Header("角色1")]
	public RoleInfo Role1 = new RoleInfo();

	[Header("角色2")]
	public RoleInfo Role2 = new RoleInfo();

	[Header("角色3")]
	public RoleInfo Role3 = new RoleInfo();

	public override string name
	{
		get
		{
			string text = "";
			if (RoleId1 > 0)
			{
				text = text + RoleId1 + " ";
			}
			if (RoleId2 > 0)
			{
				text = text + RoleId2 + " ";
			}
			if (RoleId3 > 0)
			{
				text += RoleId3;
			}
			return "引导单机创建角色" + $" \n 玩家角色信息:{text} \n 玩家组别信息 Id:{GroupId} Index:{GroupIndex}\n 出生点 {SpawnPos} 朝向{SpawnRot}";
		}
	}

	public override void Invoke()
	{
	}
}
