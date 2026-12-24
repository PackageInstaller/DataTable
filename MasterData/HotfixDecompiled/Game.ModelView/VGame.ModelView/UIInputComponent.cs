namespace VGame.ModelView
{
	public class UIInputComponent : Entity, IAwake
	{
		public Dictionary<int, UIInputInfo> InputMap { get; } = new Dictionary<int, UIInputInfo>();
	}
}
