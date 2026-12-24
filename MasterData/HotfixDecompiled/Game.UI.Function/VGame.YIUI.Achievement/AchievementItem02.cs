namespace VGame.YIUI.Achievement
{
	public sealed class AchievementItem02 : AchievementItem02Base
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(OverViewItemData overViewItemData)
		{
			((UIDataValueBase<string>)(((AchievementItem02Base)(this)).u_DataName)).SetValue((string)(overViewItemData.Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
			((UIDataValueBase<int>)(((AchievementItem02Base)(this)).u_DataCurrentValue)).SetValue((overViewItemData.CurrentValue), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((UIDataValueBase<int>)(((AchievementItem02Base)(this)).u_DataNeedValue)).SetValue((overViewItemData.NeedValue), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public ETTask OnCloseTween()
		{
			return ((Animator)(((AchievementItem02Base)(this)).u_ComAchievementItem02Animator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0);
		}
	}
}
