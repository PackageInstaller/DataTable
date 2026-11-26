namespace Lens.Gameplay.UI;

public class GameEventData_CrossIndustry : GameEventData
{
	public override bool GetRedState()
	{
		IsUnlock();
		return false;
	}
}
