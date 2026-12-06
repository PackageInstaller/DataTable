using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class AOOJPPGCGCN : DarKovEnemyBtActionBase
{
	public string JINDNEMBNLB = "DarKovSkillAniType.NormalSkill";

	public bool ENGEAPONLHI = true;

	public bool COKDIMDDDBF;

	protected override string PGCPEMEDFHF => "es_enity_ani_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("DarKovSkillAniType", (JsonData)JINDNEMBNLB);
		jsonData.get_Item("params").set_Item("IsFullBody", (JsonData)ENGEAPONLHI);
		jsonData.get_Item("params").set_Item("IsEntityAniPlaying", (JsonData)COKDIMDDDBF);
		return jsonData;
	}
}
