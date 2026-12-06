using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class JIHLENIFKBL : DarKovEnemyBtActionBase
{
	public enum DFILLMJBEMK
	{
		Target,
		Player,
		DubiousPoint
	}

	public DFILLMJBEMK GPKFJNBHPEA;

	protected override string PGCPEMEDFHF => "es_look_forward_target";

	public JIHLENIFKBL()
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
		jsonData.get_Item("params").set_Item("TargetType", (JsonData)GPKFJNBHPEA.ToString());
		return jsonData;
	}
}
