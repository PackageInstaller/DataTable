namespace VGame.YIUI.Phone
{
	public interface IChatItem
	{
		ChatItemData ChatItemData { get; set; }

		void SetData();

		float GetSize();

		void UpdateSize(float height);

		void SetIdx(int idx);

		void OnRelease();
	}
}
