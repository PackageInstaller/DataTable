public class Gun88mmAIActionState : AIIdleState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.VirtualMoveEnd)
		{
			ISPGMode iSPGMode = _ai as ISPGMode;
			iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.SetUp);
			_unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack);
			_unit.view.PlayAnim(AnimState.erect);
		}
	}
}
