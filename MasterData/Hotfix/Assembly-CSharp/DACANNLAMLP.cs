using BehaviorDesigner.Runtime.Tasks;
using LitJson;

[TaskCategory("新暗区")]
public class DACANNLAMLP : MHDFJGDLHKK
{
	public long APGFJHKNJJO;

	public const string FGKBDPGEDFA = "cooldown_decorator";

	public override string JHIGGHJAAOF()
	{
		return "cooldown_decorator";
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = new JsonData();
		jsonData.set_Item("cooldown", jsonData2);
		jsonData2.set_Item("cooldown_ms", (JsonData)(APGFJHKNJJO * 1000));
		return jsonData;
	}
}
