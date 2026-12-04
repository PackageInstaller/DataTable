using IQIGame.Onigao.Logic;

namespace behaviac;

[GeneratedTypeMetaInfo]
internal class Condition_bt_Battle_monster_20514001_node7 : Condition
{
	private float opl_p0;

	private ETargetRelation opl_p1;

	private ETargetRelation opl_p2;

	public Condition_bt_Battle_monster_20514001_node7()
	{
		opl_p0 = 0f;
		opl_p1 = ETargetRelation.Self;
		opl_p2 = ETargetRelation.Enemy;
	}

	protected override EBTStatus update_impl(Agent pAgent, EBTStatus childStatus)
	{
		int num = ((BattleAgent)pAgent).CountUnit(opl_p0, opl_p1, opl_p2);
		int num2 = 3;
		if (num <= num2)
		{
			return EBTStatus.BT_FAILURE;
		}
		return EBTStatus.BT_SUCCESS;
	}
}
