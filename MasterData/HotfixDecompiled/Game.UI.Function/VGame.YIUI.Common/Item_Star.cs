namespace VGame.YIUI.Common
{
	public sealed class Item_Star : Item_StarBase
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

		public void SetState(bool bOn)
		{
			switch ((!bOn) ? 0 : 1)
			{
			default:
				((UIStateBinder)(((Item_StarBase)(this)).u_ComImg_StarUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
				break;
			case 0:
				((UIStateBinder)(((Item_StarBase)(this)).u_ComImg_StarUIStateBinder)).ApplyState((1));
				break;
			}
		}
	}
}
