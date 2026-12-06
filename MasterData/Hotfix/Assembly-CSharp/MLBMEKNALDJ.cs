using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class MLBMEKNALDJ : DarKovEnemyBtActionBase
{
	internal const string NGGBDBMCJFK = "full_body";

	private string AHFLJEIEBKP = "full_body";

	protected override string PGCPEMEDFHF => "run_forward_with_pistol_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("body_part", (JsonData)AHFLJEIEBKP);
		return jsonData;
	}
}
