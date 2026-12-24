namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatLineItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatLineItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatLineItem";

		public Image u_ComImageLineImage;

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
		}

		public void OnRelease()
		{
		}

		public void SetData()
		{
		}

		public float GetSize()
		{
			return ((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}
	}
}
