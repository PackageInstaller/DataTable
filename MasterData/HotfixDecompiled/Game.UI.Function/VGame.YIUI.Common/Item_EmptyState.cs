namespace VGame.YIUI.Common
{
	public sealed class Item_EmptyState : Item_EmptyStateBase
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

		public void SetEmptyState(EmptyStateType emptyStateType, EmptyColorType emptyColorType = EmptyColorType.Black)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((UIStateBinder)(((Item_EmptyStateBase)(this)).u_ComState)).ApplyState(((int)emptyStateType));
					if (emptyStateType == (EmptyStateType)(1))
					{
						return;
					}
					break;
				case 0:
					((UIStateBinder)(((Item_EmptyStateBase)(this)).u_ComTwoColorStyle)).ApplyState(((int)emptyColorType));
					return;
				}
				num = 0;
			}
		}

		public void SetEmptyText(string text)
		{
			((TMP_Text)(((Item_EmptyStateBase)(this)).u_ComTxt_1TextMeshProUGUI)).text = (string)(text);
		}
	}
}
