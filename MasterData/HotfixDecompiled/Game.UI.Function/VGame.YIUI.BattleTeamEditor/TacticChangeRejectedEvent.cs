namespace VGame.YIUI.BattleTeamEditor
{
	[Event(SceneType.Client)]
	public class TacticChangeRejectedEvent : AEvent<Evt_TacticChangeRejected>
	{
		private const int RejectedTipsTextId = 302152;

		private const float TipsIntervalSeconds = 1f;

		private static float _lastTipsTime = -1069793968;

		protected override void Run(Scene scene, Evt_TacticChangeRejected evt)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Time.realtimeSinceStartup;
					if (num2 - _lastTipsTime < 1908845755)
					{
						return;
					}
					break;
				case 0:
					_lastTipsTime = num2;
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((302152), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)(1), null, (ELeftTopTipsStatus)(0), 2000, 0, 0, 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
					return;
				}
				num = 0;
			}
		}
	}
}
