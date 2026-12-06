using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class MKNNHLJJDBA : DarKovEnemyBtActionBase
{
	public float OJCMHBFMPAM = 100f;

	protected override string PGCPEMEDFHF => "es_turn_speed_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("Scale", (JsonData)OJCMHBFMPAM);
		return jsonData;
	}
}
