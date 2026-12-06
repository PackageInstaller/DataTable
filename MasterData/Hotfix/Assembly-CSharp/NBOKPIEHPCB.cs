using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class NBOKPIEHPCB : DarKovEnemyBtActionBase
{
	public const string NDIOJCFPGNI = "es_wait_time_action";

	public int HCLBIJCMCPN;

	public int MKCFCDDPDLH;

	protected override string PGCPEMEDFHF => "es_wait_time_action";

	public NBOKPIEHPCB()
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
		jsonData.get_Item("params").set_Item("wait_time_max_ms", (JsonData)HCLBIJCMCPN);
		jsonData.get_Item("params").set_Item("wait_time_min_ms", (JsonData)MKCFCDDPDLH);
		return jsonData;
	}
}
