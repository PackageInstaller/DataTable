namespace VGame.YIUI.Phone
{
	public sealed class ChatSystemItem : ChatSystemItemBase, IUIBasePoolable, IChatItem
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
				case 2:
					((TMP_Text)(((ChatSystemItemBase)(this)).u_ComSystemTextTextMeshProUGUI)).text = (string)("空");
					return;
				default:
					num = ((((ChatSystemItem)(this)).ChatItemData == null) ? 2 : 1);
					break;
				case 1:
					((TMP_Text)(((ChatSystemItemBase)(this)).u_ComSystemTextTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatSystemItem)(this)).ChatItemData.PhoneMsg))));
					return;
				}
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
