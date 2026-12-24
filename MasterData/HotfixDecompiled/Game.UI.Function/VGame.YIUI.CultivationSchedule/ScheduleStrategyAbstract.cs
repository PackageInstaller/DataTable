namespace VGame.YIUI.CultivationSchedule
{
	public abstract class ScheduleStrategyAbstract<TOwner, TData, TType> : IScheduleStrategy where TOwner : UIBase
	{
		protected Action<TData, RectTransform> ClickCallback;

		protected const string SelectShow = "UI_Item_ScheduleTopOption_ImgSelect_Show";

		protected const string SelectHide = "UI_Item_ScheduleTopOption_ImgSelect_Hide";

		protected ETCancellationToken _selectCancellationToken;

		protected TOwner Owner { get; }

		protected TData Data { get; private set; }

		protected abstract TType ScheduleType { get; }

		protected ScheduleStrategyAbstract(TOwner owner, TData data, Action<TData, RectTransform> clickCallback)
		{
			Owner = owner;
			Data = data;
			ClickCallback = clickCallback;
		}

		public virtual void Rebind(TData data, Action<TData, RectTransform> clickCallback)
		{
			Data = data;
			ClickCallback = clickCallback;
		}

		public virtual void Update()
		{
		}

		public virtual void UpdateEntryState()
		{
		}

		public virtual void OnClickAction()
		{
		}

		public virtual void UpdatePressure()
		{
		}

		public virtual void UpdateEntryEnable()
		{
		}
	}
}
