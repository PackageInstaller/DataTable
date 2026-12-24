namespace VGame.YIUI.LeftTopTips
{
	public interface ILeftTopTipsItem
	{
		ELeftTopTips SelfEType { get; }

		ETTask InitializeData(LeftTopTipsDataBase data);

		ETTask ShowEffect();

		void Reset();

		void ReleaseSelf();

		void SetOnHideAnim(Action<RectTransform> onHideAnim);

		void SetOnRelease(Action<RectTransform> onRelease);
	}
}
