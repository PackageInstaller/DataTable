using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查防御塔死亡", 0)]
[Category("关卡Trigger/防御塔")]
public class Flow_Condition_CheckTurretDead : Flow_Condition_Base
{
	[Header("防御塔唯一id")]
	public int UniqueId;

	public override string name => $"检查防御塔死亡 UniqueId : {UniqueId}";
}
