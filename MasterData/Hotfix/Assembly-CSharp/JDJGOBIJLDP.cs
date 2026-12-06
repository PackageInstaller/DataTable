using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class JDJGOBIJLDP : DarKovEnemyBtActionBase
{
	internal const long MHENOGNONKC = 5000L;

	internal const long MNPHCCCGKCN = 100L;

	public long PIGFPEHOIME = 5000L;

	public long DAMCDMMKJAD = 100L;

	protected override string PGCPEMEDFHF => "prepare_combat_runtime_context_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("omniscience_duration_add_ms", (JsonData)PIGFPEHOIME);
		jsonData.get_Item("params").set_Item("threat_switch_ratio_add", (JsonData)DAMCDMMKJAD);
		return jsonData;
	}
}
