namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_MainBg : Item_MainBgBase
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

		public void SetData(int teamId)
		{
			((Item_MainBgBase)(this)).ApplyStateBgColor((Item_MainBgBase.EBgColor)(GloryMemoryTeamColorHelper.GetColorState((teamId))));
		}
	}
}
