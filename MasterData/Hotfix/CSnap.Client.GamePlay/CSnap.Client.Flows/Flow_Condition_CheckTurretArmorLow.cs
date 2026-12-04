using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查防御塔护甲低于", 0)]
[Category("关卡Trigger/防御塔")]
public class Flow_Condition_CheckTurretArmorLow : Flow_Condition_Base
{
	[Header("防御塔唯一id")]
	public int UniqueId;

	[Header("护甲百分百")]
	public int ArmorRate;

	[Header("添加或取消监听")]
	public bool AddOrRemove = true;

	public override string name
	{
		get
		{
			if (AddOrRemove)
			{
				return $"检查防御塔护甲低于{ArmorRate}% UniqueId : {UniqueId}";
			}
			return $"取消检查防御塔血量低于{ArmorRate}% UniqueId : {UniqueId}";
		}
	}
}
