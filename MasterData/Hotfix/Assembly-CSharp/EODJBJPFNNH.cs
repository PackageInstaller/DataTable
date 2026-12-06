using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public sealed class EODJBJPFNNH : DarKovEnemyBtActionBase
{
	public const string NDIOJCFPGNI = "es_face_moving_target_action";

	public float OLOOOHHBJGI;

	public int BBKBPALNKDM = 12000;

	public bool IFLNMAGKJEI;

	protected override string PGCPEMEDFHF => "es_face_moving_target_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("prediction_distance", (JsonData)OLOOOHHBJGI);
		jsonData.get_Item("params").set_Item("max_wait_ms", (JsonData)BBKBPALNKDM);
		jsonData.get_Item("params").set_Item("skip_failed_target", (JsonData)IFLNMAGKJEI);
		return jsonData;
	}
}
