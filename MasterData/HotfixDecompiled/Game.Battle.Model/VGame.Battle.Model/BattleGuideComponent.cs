namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class BattleGuideComponent : Entity, IAwake, IFixedUpdate, IUpdate, IDestroy
	{
		public Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> _guideMap;

		public static Dictionary<int, BattleGuide> roundStaticGuides = new Dictionary<int, BattleGuide> { 
		{
			((cfg.Constant.TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0ForceStopRound,
			new BattleGuide
			{
				Type = (EBattleGuideType)2,
				Timing = (EBattleGuideTiming)(1)
			}
		} };

		public Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> GuideMap => _guideMap;

		public static IReadOnlyDictionary<int, BattleGuide> StaticRoundGuides => roundStaticGuides;
	}
}
