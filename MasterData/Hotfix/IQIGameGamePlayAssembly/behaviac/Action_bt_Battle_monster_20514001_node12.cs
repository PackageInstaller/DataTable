namespace behaviac;

[GeneratedTypeMetaInfo]
internal class Action_bt_Battle_monster_20514001_node12 : Action
{
	private int method_p0;

	private int method_p1;

	public Action_bt_Battle_monster_20514001_node12()
	{
		m_resultOption = EBTStatus.BT_SUCCESS;
		method_p0 = 30003;
		method_p1 = 100;
	}

	protected override EBTStatus update_impl(Agent pAgent, EBTStatus childStatus)
	{
		((BattleAgent)pAgent).AddPriority(method_p0, method_p1);
		return EBTStatus.BT_SUCCESS;
	}
}
