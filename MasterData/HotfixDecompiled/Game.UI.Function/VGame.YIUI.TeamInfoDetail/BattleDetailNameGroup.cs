namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailNameGroup : BattleDetailNameGroupBase, IYIUIUpdate
	{
		private bool needRebuildLayout;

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

		public void SetName(string name)
		{
			((TMP_Text)(((BattleDetailNameGroupBase)(this)).u_ComTxt_Name_1TextMeshProUGUI)).text = (string)(name);
		}

		public void SetWillpower(int willpower)
		{
			((UIDataValue)(((BattleDetailNameGroupBase)(this)).u_DataLv)).Set((willpower), (((byte)(0))) != 0);
		}

		public void SetVTypeName(string vTypeName)
		{
			((TMP_Text)(((BattleDetailNameGroupBase)(this)).u_ComTxt_Name_3TextMeshProUGUI)).text = (string)(vTypeName);
		}

		public void SetScore(int score)
		{
			((UIDataValue)(((BattleDetailNameGroupBase)(this)).u_DataScore)).Set((score), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			needRebuildLayout = (byte)(1) != 0;
		}

		public void OnUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((BattleDetailNameGroupBase)(this)).u_ComBg_ComphValueRectTransform));
					needRebuildLayout = (byte)(0) != 0;
					return;
				}
				if (needRebuildLayout)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
