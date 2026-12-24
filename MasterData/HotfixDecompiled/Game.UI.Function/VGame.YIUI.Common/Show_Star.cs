namespace VGame.YIUI.Common
{
	public sealed class Show_Star : Show_StarBase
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

		public void SetStarLevel(int starLevel)
		{
			((UIStateBinder)(((Show_StarBase)(this)).u_ComStarCount)).ApplyState((starLevel - ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		public void SetRarity(int rarity)
		{
			((UIStateBinder)(((Show_StarBase)(this)).u_ComRarity)).ApplyState((rarity));
		}

		public void SetMaxLv(int maxLv)
		{
			((UIStateBinder)(((Show_StarBase)(this)).u_ComMaxStarLv)).ApplyState((maxLv - (1)));
		}
	}
}
