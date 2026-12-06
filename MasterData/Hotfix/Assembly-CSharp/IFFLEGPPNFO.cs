using BehaviorDesigner.Runtime.Tasks;
using LitJson;

[TaskCategory("新暗区")]
public class IFFLEGPPNFO : GLIIJHFNMJD
{
	public bool CFMALDDCKEM;

	public float DHKFCPINIDA = 15f;

	protected override string EDMLKLAIHBN => "es_can_attack_target";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("IsIgnoreObstacle", (JsonData)CFMALDDCKEM);
		jsonData.get_Item("params").set_Item("MinAngle", (JsonData)DHKFCPINIDA);
		return jsonData;
	}
}
