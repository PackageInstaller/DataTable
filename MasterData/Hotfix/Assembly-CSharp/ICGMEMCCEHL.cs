using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class ICGMEMCCEHL : DarKovEnemyBtActionBase
{
	internal const float CAIHOAABIIH = 0f;

	internal const long KMCGFOJBGIN = 1000L;

	internal const long MHENOGNONKC = 5000L;

	public float IGEDOLECMIK;

	public long FCNGJNDHNHO = 1000L;

	public long PIGFPEHOIME = 5000L;

	protected override string PGCPEMEDFHF => "es_share_target_to_friendly_in_range";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("share_radius", (JsonData)IGEDOLECMIK);
		jsonData.get_Item("params").set_Item("cooldown_ms", (JsonData)FCNGJNDHNHO);
		jsonData.get_Item("params").set_Item("omniscience_duration_add_ms", (JsonData)PIGFPEHOIME);
		return jsonData;
	}
}
