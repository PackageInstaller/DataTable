namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_Strategy_buff : Item_Strategy_buffBase
	{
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

		public void SetBuffData(EBuffRarity buffRarity, EBuffSide side, string icon)
		{
			((Item_Strategy_buffBase)(this)).ApplyStateBuffRarity((Item_Strategy_buffBase.EBuffRarity)((int)buffRarity));
			((Item_Strategy_buffBase)(this)).ApplyStateBuffSide((Item_Strategy_buffBase.EBuffSide)((int)side));
			((ETTask)(((Image)(((Item_Strategy_buffBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}
	}
}
