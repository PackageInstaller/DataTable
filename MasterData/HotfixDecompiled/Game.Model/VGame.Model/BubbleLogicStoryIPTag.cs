namespace VGame.Model
{
	public class BubbleLogicStoryIPTag : LogicStoryIPTagBase<CultivationBubbleLogicStoryData>
	{
		public override int GetKey(CultivationBubbleLogicStoryData item)
		{
			return (int)((CultivationBubbleLogicStoryData)(item)).Owner;
		}
	}
}
