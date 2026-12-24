namespace VGame.Model
{
	public class StageLogicStoryIDTag : LogicStoryIDTagBase<CultivationStageLogicStoryData>
	{
		public override int GetKey(CultivationStageLogicStoryData item)
		{
			return ((CultivationStageLogicStoryData)(item)).InstanceID;
		}
	}
}
