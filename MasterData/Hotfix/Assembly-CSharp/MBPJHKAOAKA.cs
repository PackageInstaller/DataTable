using BehaviorDesigner.Runtime.Tasks;
using LitJson;

[TaskCategory("新暗区")]
public class MBPJHKAOAKA : NNLJABKOJOH
{
	public float NMBLAKGLIMJ;

	public float LHFKKDIPDMC;

	protected override string GAHHEFMMLNF => FOHDCPBDIIP.FGKBDPGEDFA;

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("mean", (JsonData)NMBLAKGLIMJ);
		jsonData.get_Item("params").set_Item("stddev", (JsonData)LHFKKDIPDMC);
		return jsonData;
	}
}
