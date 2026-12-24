namespace VGame.YIUI.MonoUI.Phone
{
	public class FriendHeadIconItem_Mono : VGameMonoUIBase
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/FriendHeadIconItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "FriendHeadIconItem";

		public RawImage u_ComFriendHeadIconItemRawImage;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void SetData(PhoneDirectory data, int idx)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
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
				case 1:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComFriendHeadIconItemRawImage), (string)(((PhoneDirectory)(data)).Icon), (string)("FriendHeadIconItem_Mono"), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		protected override void Initialize()
		{
		}
	}
}
