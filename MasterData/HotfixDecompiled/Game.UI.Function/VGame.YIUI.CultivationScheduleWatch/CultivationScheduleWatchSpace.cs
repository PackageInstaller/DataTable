namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationScheduleWatchSpace : CultivationScheduleWatchSpaceBase, ICultivationWatchItem, IUIElement<ICultivationWatchItemData>
	{
		public ICultivationWatchItemData Data { get; set; }

		public GameObject Owner => OwnerGameObject;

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

		public void Update(int idx)
		{
		}

		public void SetData(ICultivationWatchItemData data, int idx)
		{
			((CultivationScheduleWatchSpace)(this)).Data = (ICultivationWatchItemData)(data);
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
		}
	}
}
