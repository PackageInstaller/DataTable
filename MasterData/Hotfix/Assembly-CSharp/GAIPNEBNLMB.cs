using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class GAIPNEBNLMB : DarKovEnemyBtActionBase
{
	public string KPIEJIAKKIB;

	protected override string PGCPEMEDFHF => "try_enter_combat_action";

	public GAIPNEBNLMB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = jsonData.get_Item("params");
		if (string.IsNullOrWhiteSpace(KPIEJIAKKIB))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatAction 导出失败：_combatBtFullName 为空，无法导出 bt_key");
		}
		jsonData2.set_Item("combatFullName", (JsonData)KPIEJIAKKIB);
		jsonData2.set_Item("bt_key", (JsonData)KPIEJIAKKIB);
		return jsonData;
	}
}
