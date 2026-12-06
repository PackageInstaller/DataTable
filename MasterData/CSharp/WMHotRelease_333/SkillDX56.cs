public class SkillDX56 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		StoryTriggerBornPointBuff storyTriggerBornPointBuff = new StoryTriggerBornPointBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(storyTriggerBornPointBuff);
		storyTriggerBornPointBuff.Execute(performData);
	}
}
