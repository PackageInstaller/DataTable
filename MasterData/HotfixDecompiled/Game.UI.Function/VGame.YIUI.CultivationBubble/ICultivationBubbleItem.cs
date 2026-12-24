namespace VGame.YIUI.CultivationBubble
{
	public interface ICultivationBubbleItem
	{
		ICultivationBubbleTag Data { get; set; }

		GameObject Owner { get; }

		void Update();

		void SetAnchoredPosition(Vector2 position);

		ETTask PlayShowAnimation();

		ETTask PlayHideAnimation();
	}
}
