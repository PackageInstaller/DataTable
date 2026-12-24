namespace VGame.YIUI.Common
{
	public sealed class Btn_PopBig : Btn_PopBigBase
	{
		private System.Action OnClickAction;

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
			OnClickAction = null;
		}

		protected override void OnEventConfirmAction()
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
				System.Action onClickAction = OnClickAction;
				if (onClickAction == null)
				{
					action = onClickAction;
					num = 0;
				}
				else
				{
					action = onClickAction;
					num = 1;
				}
			}
		}

		public void SetOnClickAction(System.Action action)
		{
			OnClickAction = action;
		}
	}
}
