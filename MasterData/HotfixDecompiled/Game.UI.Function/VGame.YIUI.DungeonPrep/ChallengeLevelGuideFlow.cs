namespace VGame.YIUI.DungeonPrep
{
	public sealed class ChallengeLevelGuideFlow : DungeonGuideFlow
	{
		private bool _summaryReached;

		public override bool IsTabHidden(Item_PrgTabBase.ETabSeq seq)
		{
						goto __obf_state_651_default;
			__obf_state_651_5:
				return seq == (Item_PrgTabBase.ETabSeq)ExprUtility.Add((2018297415), (-2018297411));
			__obf_state_651_3:
				if (seq != (Item_PrgTabBase.ETabSeq)2)
				{
					goto __obf_state_651_2;
				}
				goto IL_00b1;
			__obf_state_651_1:
				if (!_summaryReached)
				{
					goto __obf_state_651_3;
				}
				goto IL_0066;
			__obf_state_651_2:
				if (seq != (Item_PrgTabBase.ETabSeq)3)
				{
					goto __obf_state_651_5;
				}
				goto IL_00b1;
			__obf_state_651_6:
				return (byte)(1) != 0;
			__obf_state_651_default:
				if (!((DungeonGuideFlow)(this)).HasCache)
				{
					goto __obf_state_651_1;
				}
				goto IL_0066;
			__obf_state_651_0:
				{
					return (byte)(0) != 0;
				}
			IL_00b1:
				goto __obf_state_651_6;
			IL_0066:
				goto __obf_state_651_0;


		}

		public override void OnSummaryOpened()
		{
			_summaryReached = (byte)(1) != 0;
		}
	}
}
