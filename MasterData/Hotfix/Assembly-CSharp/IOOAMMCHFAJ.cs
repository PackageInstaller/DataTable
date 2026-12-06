using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class IOOAMMCHFAJ : DarKovEnemyBtActionBase
{
	public bool GDBJPPCKFCB;

	public long ILGADINMCMH = 15000L;

	protected override string PGCPEMEDFHF => "clear_combat_threat_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("squad_scope", (JsonData)GDBJPPCKFCB);
		jsonData.get_Item("params").set_Item("return_timeout_ms", (JsonData)ILGADINMCMH);
		return jsonData;
	}
}
