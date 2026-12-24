namespace VGame.YIUI.Achievement
{
	public sealed class Item_GoodsNew : Item_GoodsNewBase
	{
		private const string AnimEventDone = "Done";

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

		public void InitializeByItemId(int itemId, int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId)) == null)
					{
						return;
					}
					break;
				case 0:
					((Item_CommonItem_1)(((Item_GoodsNewBase)(this)).u_UIItem_CommonItem_1)).UpdateDormFavorData((itemId), (count), (((byte)(1))) != 0, (((byte)(0))) != 0);
					((Item_CommonItem_1)(((Item_GoodsNewBase)(this)).u_UIItem_CommonItem_1)).HideRedPoint();
					return;
				}
				num = 0;
			}
		}

		public void InitializeData(cfg.Achievement.Reward data)
		{
			((Item_GoodsNew)(this)).InitializeByItemId((((cfg.Achievement.Reward)(data)).ItemId), (((cfg.Achievement.Reward)(data)).Count));
		}

		public void ChangeStatus(bool playAnim = true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_GoodsNewBase)(this)).u_ComBg_MaskRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					if (playAnim)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("Done")))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		public void ChangeStatus2()
		{
			((GameObject)(((UnityEngine.Component)(((Item_GoodsNewBase)(this)).u_ComBg_MaskRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}
	}
}
