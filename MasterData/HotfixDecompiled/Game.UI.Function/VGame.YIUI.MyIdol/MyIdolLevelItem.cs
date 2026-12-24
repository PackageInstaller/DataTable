namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolLevelItem : MyIdolLevelItemBase
	{
		private System.Action _callBack;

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

		protected override void OnEventClickCloseAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				System.Action callBack = _callBack;
				_callBack = null;
				if (callBack == null)
				{
					action = callBack;
					num = 0;
				}
				else
				{
					action = callBack;
					num = 2;
				}
			}
		}

		public void SetData(int preLevel, int nextLevel, System.Action callBack)
		{
			_callBack = callBack;
			((TMP_Text)(((MyIdolLevelItemBase)(this)).u_ComTxt_Num_1TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (preLevel)));
			((TMP_Text)(((MyIdolLevelItemBase)(this)).u_ComTxt_Num_2TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (nextLevel)));
		}
	}
}
