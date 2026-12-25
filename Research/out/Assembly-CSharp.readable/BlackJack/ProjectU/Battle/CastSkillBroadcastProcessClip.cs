using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class CastSkillBroadcastProcessClip : ProcessClip
{
	public bool isBegin;

	public int srcId;

	public Grid2D destLocation;

	protected override void OnStartClip()
	{
		if (isBegin)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.CombatFlow_OnCastSkillBegin, srcId, destLocation);
		}
		else
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.CombatFlow_OnCastSkillEnd);
		}
		End();
	}
}
