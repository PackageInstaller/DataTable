namespace VGame.YIUI.InBattleDialogue
{
	[Invoke(0)]
	public class Set_InBattleDialogActive : AInvokeHandler<Evt_Set_InBattleDialogActive>
	{
		public override void Handle(Evt_Set_InBattleDialogActive a)
		{
			((BindableProperty<bool>)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_InBattleDialogueComponent>().IsActive)).Value = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
		}
	}
}
