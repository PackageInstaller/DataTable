namespace VGame.YIUI.Common
{
	public sealed class CommonPopup_2 : CommonPopup_2Base, IHideAnimatable
	{
		private const string HideAnimName = "UI_CommonPopup_2_Hide";

		public System.Action ClosePanelAction;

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
			ClosePanelAction = null;
		}

		protected override void OnEventClosePanelAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				System.Action closePanelAction = ClosePanelAction;
				if (closePanelAction == null)
				{
					action = closePanelAction;
					num = 2;
				}
				else
				{
					action = closePanelAction;
					num = 0;
				}
			}
		}

		protected override void OnEventCloseAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				System.Action closePanelAction = ClosePanelAction;
				if (closePanelAction == null)
				{
					action = closePanelAction;
					num = 2;
				}
				else
				{
					action = closePanelAction;
					num = 0;
				}
			}
		}

		public void PlayHideAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CommonPopup_2Base)(this)).u_ComCommonPopup_2Animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Animator)(((CommonPopup_2Base)(this)).u_ComCommonPopup_2Animator)).PlayAnimation((string)("UI_CommonPopup_2_Hide"));
					return;
				}
				num = 1;
			}
		}
	}
}
