namespace VGame.Model
{
	public class OptionalLogicStoryIDTag : LogicStoryIDTagBase<CultivationOptionalLogicStoryData>
	{
		public override int GetKey(CultivationOptionalLogicStoryData item)
		{
			return ((CultivationOptionalLogicStoryData)(item)).InstanceID;
		}
	}
}
