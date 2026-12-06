using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class CIGGGCMIHAO : DarKovEnemyBtActionBase
{
	public bool JKPOIDKCIKH = true;

	protected override string PGCPEMEDFHF => "es_set_lock_state_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("IsLockState", (JsonData)JKPOIDKCIKH);
		return jsonData;
	}
}
