using BehaviorDesigner.Runtime.Tasks;
using LitJson;

[TaskCategory("新暗区")]
public class JEJJLAOGAKI : MHDFJGDLHKK
{
	public int AOLKPMBDBEF;

	public int EIDHGGIIIFE;

	public int OHBEJBCGODB;

	public bool AMCNJGJCEMA;

	public const string FGKBDPGEDFA = "delay_decorator";

	public override string JHIGGHJAAOF()
	{
		return "delay_decorator";
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = new JsonData();
		jsonData.set_Item("delay", jsonData2);
		jsonData2.set_Item("delay_min_ms", (JsonData)AOLKPMBDBEF);
		jsonData2.set_Item("delay_max_ms", (JsonData)((EIDHGGIIIFE < AOLKPMBDBEF) ? AOLKPMBDBEF : EIDHGGIIIFE));
		jsonData2.set_Item("reset_ms", (JsonData)OHBEJBCGODB);
		jsonData2.set_Item("wait_status", (JsonData)(AMCNJGJCEMA ? "fail" : "running"));
		return jsonData;
	}
}
