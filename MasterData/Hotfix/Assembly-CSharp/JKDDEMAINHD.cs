using BehaviorDesigner.Runtime.Tasks;
using LitJson;

[TaskCategory("新暗区")]
public class JKDDEMAINHD : NNLJABKOJOH
{
	public long AHODKMPDNEP;

	public long HIDMHKCBMGC;

	protected override string GAHHEFMMLNF => CNLEGMOLGFF.FGKBDPGEDFA;

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("min", (JsonData)AHODKMPDNEP);
		jsonData.get_Item("params").set_Item("max", (JsonData)HIDMHKCBMGC);
		return jsonData;
	}
}
