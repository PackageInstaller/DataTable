namespace VGame.YIUI.BattlePrepare
{
	public sealed class Item_Realtion_Head : Item_Realtion_HeadBase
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

		public void SetCharacterConfigId(int configId)
		{
			((ETTask)(((Image)(((Item_Realtion_HeadBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
		}
	}
}
