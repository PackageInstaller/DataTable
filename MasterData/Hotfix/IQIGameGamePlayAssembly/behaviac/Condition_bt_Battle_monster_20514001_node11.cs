using IQIGame.Onigao.Logic;

namespace behaviac;

[GeneratedTypeMetaInfo]
internal class Condition_bt_Battle_monster_20514001_node11 : Condition
{
	private float opl_p0;

	private ETargetRelation opl_p1;

	private ETargetRelation opl_p2;

	private float opl_p3;

	public Condition_bt_Battle_monster_20514001_node11()
	{
		opl_p0 = 0f;
		opl_p1 = ETargetRelation.Self;
		opl_p2 = ETargetRelation.OurSide;
		opl_p3 = 0.3f;
	}

	protected override EBTStatus update_impl(Agent pAgent, EBTStatus childStatus)
	{
		int num = ((BattleAgent)pAgent).CountHPBelow(opl_p0, opl_p1, opl_p2, opl_p3);
		int num2 = 1;
		if (num < num2)
		{
			return EBTStatus.BT_FAILURE;
		}
		return EBTStatus.BT_SUCCESS;
	}
}
