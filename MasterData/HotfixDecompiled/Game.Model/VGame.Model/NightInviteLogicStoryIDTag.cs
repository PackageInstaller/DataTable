namespace VGame.Model
{
	public class NightInviteLogicStoryIDTag : LogicStoryIDTagBase<CultivationNightInviteLogicStoryData>
	{
		public override int GetKey(CultivationNightInviteLogicStoryData item)
		{
			return ((CultivationNightInviteLogicStoryData)(item)).InstanceID;
		}
	}
}
