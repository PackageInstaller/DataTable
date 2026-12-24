namespace VGame.YIUI.Phone
{
	public sealed class ChatWithdrawItem : ChatWithdrawItemBase, IUIBasePoolable, IChatItem
	{
		public ChatItemData ChatItemData { get; set; }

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

		public void OnRelease()
		{
		}

		public void SetData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ChatWithdrawItem)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(((ChatWithdrawItemBase)(this)).u_ComSystemTextTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatWithdrawItem)(this)).ChatItemData.PhoneMsg))));
					return;
				}
				num = 1;
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}
	}
}
