namespace VGame.YIUI.Phone
{
	public sealed class FriendHeadIconItem : FriendHeadIconItemBase, IUIElement<PhoneDirectory>
	{
		public void SetData(PhoneDirectory data, int idx)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrWhiteSpace(((PhoneDirectory)(data)).Icon))
					{
						return;
					}
					break;
				case 0:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((FriendHeadIconItemBase)(this)).u_ComFriendHeadIconItemRawImage), (string)(((PhoneDirectory)(data)).Icon), (string)("FriendHeadIconItem"), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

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
	}
}
