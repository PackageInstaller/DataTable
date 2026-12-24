namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class VGameOdinPopupAttr : PropertyAttribute
	{
		public readonly string listMethod;

		public readonly string emptyText;

		public readonly string onChange;

		public readonly string onHoverEnter;

		public readonly string onHoverExit;

		public VGameOdinPopupAttr(string listMethod, string emptyText = "(空)", string onChange = null, string onHoverEnter = null, string onHoverExit = null)
		{
			this.listMethod = listMethod;
			this.emptyText = emptyText;
			this.onChange = onChange;
			this.onHoverEnter = onHoverEnter;
			this.onHoverExit = onHoverExit;
		}
	}
}
