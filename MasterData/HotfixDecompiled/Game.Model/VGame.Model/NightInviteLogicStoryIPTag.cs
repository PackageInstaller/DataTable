namespace VGame.Model
{
	public class NightInviteLogicStoryIPTag : LogicStoryIPTagBase<CultivationNightInviteLogicStoryData>
	{
		public override int GetKey(CultivationNightInviteLogicStoryData item)
		{
			return (int)((CultivationNightInviteLogicStoryData)(item)).Owner;
		}
	}
}
