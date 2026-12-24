namespace VGame.Model
{
	public class BubbleLogicStoryIDTag : LogicStoryIDTagBase<CultivationBubbleLogicStoryData>
	{
		public override int GetKey(CultivationBubbleLogicStoryData item)
		{
			return ((CultivationBubbleLogicStoryData)(item)).InstanceID;
		}
	}
}
