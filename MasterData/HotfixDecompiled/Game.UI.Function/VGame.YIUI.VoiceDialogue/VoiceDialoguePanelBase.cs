namespace VGame.YIUI.VoiceDialogue
{
	public abstract class VoiceDialoguePanelBase : BasePanel
	{
		public const string PkgName = "VoiceDialogue";

		public const string ResName = "VoiceDialoguePanel";

		public const string ResLoadPath = "VGameUI/VoiceDialogue/Prefabs/VoiceDialoguePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)3;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
