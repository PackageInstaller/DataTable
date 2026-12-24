namespace VGame.YIUI.NpcTalk
{
	public class YIUI_NpcTalkComponent : Entity, IAwake, IDestroy
	{
		public BindableProperty<bool> IsActive = new BindableProperty<bool>((byte)(0) != 0);

		public bool Active
		{
			get
			{
				return ((BindableProperty<bool>)(IsActive)).Value;
			}
			set
			{
				((BindableProperty<bool>)(IsActive)).Value = ((value ? ((byte)1) : ((byte)0))) != 0;
			}
		}
	}
}
