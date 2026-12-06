using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class PCEPLIEDBJL : DarKovEnemyBtActionBase
{
	public bool GDBJPPCKFCB;

	public long MGJOPOHDIBB;

	protected override string PGCPEMEDFHF => "suppress_vision_action";

	public PCEPLIEDBJL()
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
		jsonData.get_Item("params").set_Item("squad_scope", (JsonData)GDBJPPCKFCB);
		jsonData.get_Item("params").set_Item("duration_ms", (JsonData)MGJOPOHDIBB);
		return jsonData;
	}
}
