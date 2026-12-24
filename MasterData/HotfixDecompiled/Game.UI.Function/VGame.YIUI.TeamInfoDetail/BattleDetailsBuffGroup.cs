namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailsBuffGroup : BattleDetailsBuffGroupBase
	{
		private System.Action _hideAllTipsAction;

		private Action<RectTransform, string, string> _showTipsAction;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((Animator)(((BattleDetailsBuffGroupBase)(this)).u_ComBattleDetailsBuffGroupAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetHideAllTipAction(System.Action hideAllTipsAction)
		{
			_hideAllTipsAction = hideAllTipsAction;
		}

		public void SetShowTipAction(Action<RectTransform, string, string> showTipsAction)
		{
			_showTipsAction = showTipsAction;
		}
	}
}
