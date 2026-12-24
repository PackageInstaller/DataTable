namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class UICultivationShowBattleRewardCardsEvent : AEvent<Evt_UI_CultivationShowBattleRewardCards>
	{
		protected override void Run(Scene scene, Evt_UI_CultivationShowBattleRewardCards evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.CardNames == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<string>.Enumerator enumerator = evt.CardNames.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							string current = enumerator.Current;
							UIHelper.ShowTipsLeftTop_30075((new LeftTopTipsArgs(ZString.Format((string)(Lang.GetText((300764), (((byte)(0))) != 0)), (string)(current)), (ELeftTopTips)2, (ELeftTopTipsIcon)9, null, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, 0, 0, 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}
	}
}
