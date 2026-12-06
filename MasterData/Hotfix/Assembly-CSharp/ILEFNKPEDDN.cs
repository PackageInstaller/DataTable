using System.ComponentModel;

public enum ILEFNKPEDDN
{
	[Description("默认")]
	Default = -1,
	[Description("玩家")]
	Player = 0,
	[Description("敌方常规")]
	Enemy_Normal = 1,
	[Description("敌方精英")]
	Enemy_Elite = 2,
	[Description("敌方boss")]
	Enemy_Boss = 3,
	[Description("机器人")]
	Robot = 100
}
