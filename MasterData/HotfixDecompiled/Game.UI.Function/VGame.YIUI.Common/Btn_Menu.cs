namespace VGame.YIUI.Common
{
	public sealed class Btn_Menu : Btn_MenuBase
	{
		private System.Action _onClick;

		protected override void Initialize()
		{
			((Btn_MenuBase)(this)).ApplyStateBtnState((Btn_MenuBase.EBtnState)(0));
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
			_onClick = null;
		}

		protected override void OnEventOpenMenuAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 2;
				}
				else
				{
					action = onClick;
					num = 1;
				}
			}
		}

		public void SetOnClick(System.Action onClick)
		{
			_onClick = onClick;
		}

		public void RemoveClick(System.Action onClick)
		{
			_onClick = (System.Action)Delegate.Remove(_onClick, onClick);
		}

		public void SetState(EBtnState state)
		{
			((Btn_MenuBase)(this)).ApplyStateBtnState((Btn_MenuBase.EBtnState)((int)state));
		}
	}
}
