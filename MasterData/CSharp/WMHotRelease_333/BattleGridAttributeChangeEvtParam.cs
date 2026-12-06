using System.Collections.Generic;

public class BattleGridAttributeChangeEvtParam : IParam
{
	public GridVector grid;

	public int currentAttribute;

	private List<string> concatLisr = new List<string>();
}
