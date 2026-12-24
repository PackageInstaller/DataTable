namespace VGame.YIUI.Common
{
	public sealed class Item_Goods : Item_GoodsBase
	{
		private ItemData _data;

		public void InitializeData(ItemData data)
		{
			int num = 2;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Warning((string)(ZString.Format((string)("构造失败!!ID{0}不存在"), (((ItemData)(_data)).ItemID))));
					return;
				default:
					_data = data;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(_data)).ItemID));
					num = ((cItemConf != null) ? 1 : 0);
					break;
				case 1:
					((UIDataValueBase<string>)(((Item_GoodsBase)(this)).u_DataName)).SetValue((string)(((CItemConf)(cItemConf)).Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<int>)(((Item_GoodsBase)(this)).u_DataNum)).SetValue(((int)((ItemData)(_data)).Count), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((Item_GoodsBase)(this)).u_ComIconImage)).SetImageSprite((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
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
