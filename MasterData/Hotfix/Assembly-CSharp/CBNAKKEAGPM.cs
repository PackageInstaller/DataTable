using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class CBNAKKEAGPM : DarKovEnemyBtActionBase
{
	public float GODMDPFOCAI;

	public float KGCBJMOJIPA;

	protected override string PGCPEMEDFHF => "es_sprint_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("maxRot", (JsonData)GODMDPFOCAI);
		jsonData.get_Item("params").set_Item("minRot", (JsonData)KGCBJMOJIPA);
		return jsonData;
	}

	public CBNAKKEAGPM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
