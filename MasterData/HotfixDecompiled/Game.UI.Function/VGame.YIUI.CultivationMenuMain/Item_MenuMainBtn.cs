namespace VGame.YIUI.CultivationMenuMain
{
	public sealed class Item_MenuMainBtn : Item_MenuMainBtnBase
	{
		private System.Action _onClick;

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

		protected override void OnEventClickAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 1;
				}
				else
				{
					action = onClick;
					num = 2;
				}
			}
		}

		public void SetData(string text, System.Action onClick, EBtnColor btnColor)
		{
			((Item_MenuMainBtnBase)(this)).ApplyStateBtnColor((Item_MenuMainBtnBase.EBtnColor)((int)btnColor));
			((TMP_Text)(((Item_MenuMainBtnBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(text);
			_onClick = onClick;
		}
	}
}
