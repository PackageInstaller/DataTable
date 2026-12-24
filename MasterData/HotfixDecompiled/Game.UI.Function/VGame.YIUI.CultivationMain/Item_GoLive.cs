namespace VGame.YIUI.CultivationMain
{
	public sealed class Item_GoLive : Item_GoLiveBase
	{
		private System.Action _clickCallback;

		protected override void Initialize()
		{
			((TMP_Text)(((Item_GoLiveBase)(this)).u_ComText_MainTextMeshProUGUI)).text = (string)(Lang.GetText((300828), (((byte)(0))) != 0));
			((TMP_Text)(((Item_GoLiveBase)(this)).u_ComText_ArrangeTextMeshProUGUI)).text = (string)(Lang.GetText((300829), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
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

		protected override void OnEventClickAction()
		{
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
				System.Action clickCallback = _clickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 0;
				}
				else
				{
					action = clickCallback;
					num = 2;
				}
			}
		}

		public void SetData(System.Action action)
		{
			_clickCallback = action;
		}
	}
}
