using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查防御塔血量低于", 0)]
[Category("关卡Trigger/防御塔")]
public class Flow_Condition_CheckTurretHpLow : Flow_Condition_Base
{
	[Name("防御塔唯一id", 0)]
	public int UniqueId;

	[Name("血量百分百", 0)]
	public int HpRate;

	[Name("添加或取消监听", 0)]
	public bool AddOrRemove = true;

	public override string name
	{
		get
		{
			if (AddOrRemove)
			{
				return $"检查防御塔血量低于{HpRate}% UniqueId : {UniqueId}";
			}
			return $"取消检查防御塔血量低于{HpRate}% UniqueId : {UniqueId}";
		}
	}
}
