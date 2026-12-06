namespace Utage;

public class AdvCommandPlayCharAnim : AdvCommand
{
	private string name;

	private string stateName;

	public AdvCommandPlayCharAnim(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "");
		stateName = ParseCellOptional(AdvColumnName.Arg2, "");
	}

	public override void DoCommand(AdvEngine engine)
	{
		AdvGraphicGroup characterManager = engine.GraphicManager.CharacterManager;
		if (!string.IsNullOrEmpty(name))
		{
			AdvGraphicObject advGraphicObject = characterManager.FindObject(name);
			if (advGraphicObject != null)
			{
				advGraphicObject.TargetObject.ChangeAnimationState(stateName, 0f, 0f);
			}
		}
	}
}
