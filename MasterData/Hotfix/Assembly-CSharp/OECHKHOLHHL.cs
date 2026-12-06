using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class OECHKHOLHHL : DarKovEnemyBtActionBase
{
	public enum OAGHKLKMBOI
	{
		Self,
		Team,
		AllTeamMember
	}

	public float PKCIBOMEANH;

	public NIFBKKPBNJD MFCBAOOFEAP;

	public OAGHKLKMBOI JCIBHECDFGC;

	public BCAMCNEKLDB EEOICIMDCFA;

	public long PLHHGJEBKKO;

	[Tooltip("非空时使用表达式结果作为操作数，优先于固定值和随机区间；延迟写入时在到期后求值。")]
	public string LHIEGPGCHIO = "";

	public float BDMJICFHMAI;

	public float MFIBBPIAKNG;

	protected override string PGCPEMEDFHF => "es_set_blackboard_value";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = jsonData.get_Item("params");
		jsonData2.set_Item("blackboard_type", (JsonData)JCIBHECDFGC.ToString());
		jsonData2.set_Item("key", (JsonData)(int)EEOICIMDCFA);
		jsonData2.set_Item("value", (JsonData)PLHHGJEBKKO);
		jsonData2.set_Item("value_expression", (JsonData)(LHIEGPGCHIO ?? ""));
		jsonData2.set_Item("max_random_value", (JsonData)BDMJICFHMAI);
		jsonData2.set_Item("min_random_value", (JsonData)MFIBBPIAKNG);
		jsonData2.set_Item("operate_type", (JsonData)MFCBAOOFEAP.ToString());
		jsonData2.set_Item("delay_time", (JsonData)PKCIBOMEANH);
		return jsonData;
	}
}
