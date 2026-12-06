using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class HOAGCFKKEEO : DarKovEnemyBtActionBase
{
	internal const string NGGBDBMCJFK = "upper_body";

	private string AHFLJEIEBKP = "upper_body";

	protected override string PGCPEMEDFHF => "call_support_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("body_part", (JsonData)AHFLJEIEBKP);
		return jsonData;
	}
}
