namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatEndItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/Item/ChatEndItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatEndItem";

		public Image u_ComImageLineImage;

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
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

		public void OnRelease()
		{
		}
	}
}
