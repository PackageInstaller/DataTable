namespace VGame.YIUI.PVPMainEntrance
{
	public class YIUI_PVPMainEntranceComponent : Entity, IAwake, IDestroy
	{
		public BindableProperty<int> RemainFreeCount = new BindableProperty<int>(ExprUtility.Multiply((-1691519837), (0)));

		public BindableProperty<int> MaxFreeCount = new BindableProperty<int>(ExprUtility.Multiply((-1691519837), (0)));

		public BindableProperty<bool> IsArenaOngoing = new BindableProperty<bool>((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

		public BindableProperty<int> ChestGrade = new BindableProperty<int>(1);
	}
}
