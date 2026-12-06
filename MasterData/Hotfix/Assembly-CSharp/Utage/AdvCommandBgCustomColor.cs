using UnityEngine;

namespace Utage;

public class AdvCommandBgCustomColor : AdvCommand
{
	private Color color;

	public AdvCommandBgCustomColor(StringGridRow row)
		: base(row)
	{
		color = ParseCellOptional(AdvColumnName.Arg1, Color.white);
	}

	public override void DoCommand(AdvEngine engine)
	{
		AdvCharacterGrayOutController component = engine.gameObject.GetComponent<AdvCharacterGrayOutController>();
		if (component != null)
		{
			component.BgMainColor = color;
		}
	}
}
