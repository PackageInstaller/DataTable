namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationNewInquiryUnlockedTipsEvent : AEvent<Evt_CultivationNewInquiryUnlocked>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Evt_CultivationNewInquiryUnlocked evt;
		}

		protected override void Run(Scene scene, Evt_CultivationNewInquiryUnlocked evt)
		{
			int num = 1;
			<>c__DisplayClass0_0 CS$<>8__locals4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					CS$<>8__locals4 = new <>c__DisplayClass0_0();
					CS$<>8__locals4.evt = evt;
					if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (CS$<>8__locals4.evt.CmdId)))
					{
						break;
					}
					return;
				case 0:
					TipsAction7();
					return;
				}
				num = 0;
			}
		}
	}
}
