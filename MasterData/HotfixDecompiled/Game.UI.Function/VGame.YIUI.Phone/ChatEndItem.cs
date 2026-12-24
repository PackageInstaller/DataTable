namespace VGame.YIUI.Phone
{
	public sealed class ChatEndItem : ChatEndItemBase, IUIBasePoolable, IChatItem
	{
		public ChatItemData ChatItemData { get; set; }

		public new GameObject OwnerGameObject { get; }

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

		public void SetData()
		{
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

		public void OnRelease()
		{
		}
	}
}
