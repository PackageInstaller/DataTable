namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailHeadGroup : BattleDetailHeadGroupBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((Animator)(((BattleDetailHeadGroupBase)(this)).u_ComBattleDetailHeadGroupAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
