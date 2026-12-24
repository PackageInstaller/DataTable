namespace VGame.YIUI.CultivationMenuMain
{
	public sealed class Item_MenuSubBtn : Item_MenuSubBtnBase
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
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				System.Action onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 0;
				}
				else
				{
					action = onClick;
					num = 1;
				}
			}
		}

		public void SetData(string text, System.Action onClick, EBtnColor btnColor)
		{
			((Item_MenuSubBtnBase)(this)).ApplyStateBtnColor((Item_MenuSubBtnBase.EBtnColor)((int)btnColor));
			((TMP_Text)(((Item_MenuSubBtnBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(text);
			_onClick = onClick;
		}
	}
}
