namespace VGame.YIUI.DungeonPrep
{
	public sealed class FirstEnterGuideFlow : DungeonGuideFlow
	{
		public override bool IsApplicable(bool isStory, bool isMatchCommission)
		{
			return (byte)(1) != 0;
		}

		public override bool IsTabHidden(Item_PrgTabBase.ETabSeq seq)
		{
						goto __obf_state_650_default;
			__obf_state_650_default:
				if (seq != (Item_PrgTabBase.ETabSeq)2)
				{
					goto __obf_state_650_3;
				}
				goto IL_0026;
			__obf_state_650_1:
				return seq == (Item_PrgTabBase.ETabSeq)(4);
			__obf_state_650_3:
				if (seq != (Item_PrgTabBase.ETabSeq)3)
				{
					goto __obf_state_650_1;
				}
				goto IL_0026;
			__obf_state_650_0:
				{
					return (byte)(1) != 0;
				}
			IL_0026:
				goto __obf_state_650_0;


		}
	}
}
