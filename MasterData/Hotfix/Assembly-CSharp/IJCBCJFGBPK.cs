using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class IJCBCJFGBPK : DarKovEnemyBtActionBase
{
	public const string NDIOJCFPGNI = "es_keep_distance_battle_action";

	public float NOLHGOOINKH;

	public float NPIFIJPLBBO = 45f;

	public float EOBJHFLCJMO = 5f;

	public bool CPOOPANEHEL = true;

	public float CBIPICCPJMI = 2f;

	public float FMDKOLNEFHC = 4f;

	public float MGGBJPHMOOK;

	public bool JCDPMHFJAJO;

	protected override string PGCPEMEDFHF => "es_keep_distance_battle_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("random_min_angle", (JsonData)NOLHGOOINKH);
		jsonData.get_Item("params").set_Item("random_max_angle", (JsonData)NPIFIJPLBBO);
		jsonData.get_Item("params").set_Item("random_interval", (JsonData)EOBJHFLCJMO);
		jsonData.get_Item("params").set_Item("is_back_off", (JsonData)CPOOPANEHEL);
		jsonData.get_Item("params").set_Item("random_min_range", (JsonData)CBIPICCPJMI);
		jsonData.get_Item("params").set_Item("random_max_range", (JsonData)FMDKOLNEFHC);
		jsonData.get_Item("params").set_Item("max_move_distance", (JsonData)MGGBJPHMOOK);
		jsonData.get_Item("params").set_Item("wait_reach_target", (JsonData)JCDPMHFJAJO);
		return jsonData;
	}
}
