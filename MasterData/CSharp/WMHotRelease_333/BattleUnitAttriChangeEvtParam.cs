using System.Collections.Generic;

public class BattleUnitAttriChangeEvtParam : IParam
{
	public int dynamicId;

	public int oldValue;

	public AttributeType AttriType;

	private List<string> concatList = new List<string>();
}
