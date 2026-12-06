using UnityEngine;

namespace Utage;

public class AdvCommandCharacterCustomColor : AdvCommand
{
	private Color mainColor;

	private Color subColor;

	public AdvCommandCharacterCustomColor(StringGridRow row)
		: base(row)
	{
		mainColor = ParseCellOptional(AdvColumnName.Arg1, Color.white);
		subColor = ParseCellOptional(AdvColumnName.Arg2, Color.white);
	}

	public override void DoCommand(AdvEngine engine)
	{
		AdvCharacterGrayOutController component = engine.gameObject.GetComponent<AdvCharacterGrayOutController>();
		if (component != null)
		{
			component.MainColor = mainColor;
			component.SubColor = subColor;
		}
	}
}
