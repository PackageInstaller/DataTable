namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationScheduleWatchViewBase : BaseView
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationScheduleWatchView";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/CultivationScheduleWatchView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComCultivationScheduleWatchViewAnimator { get; private set; }

		public Btn_Common_Big u_UIButton_Confirm { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleWatchViewBase)(this)).u_ComCultivationScheduleWatchViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationScheduleWatchViewAnimator")));
			((CultivationScheduleWatchViewBase)(this)).u_UIButton_Confirm = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Button_Confirm")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
