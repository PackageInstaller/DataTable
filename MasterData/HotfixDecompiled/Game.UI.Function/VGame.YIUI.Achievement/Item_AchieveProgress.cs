namespace VGame.YIUI.Achievement
{
	public sealed class Item_AchieveProgress : Item_AchieveProgressBase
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

		public void UpdateData(OverViewItemData data)
		{
			((UIDataValueBase<string>)(((Item_AchieveProgressBase)(this)).u_DataName)).SetValue((string)(data.Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((UIDataValueBase<int>)(((Item_AchieveProgressBase)(this)).u_DataNeedValue)).SetValue((data.NeedValue), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIDataValueBase<int>)(((Item_AchieveProgressBase)(this)).u_DataCurrentValue)).SetValue((data.CurrentValue), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}
	}
}
