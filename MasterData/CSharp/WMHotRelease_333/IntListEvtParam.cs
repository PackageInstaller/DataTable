using System.Collections.Generic;

public class IntListEvtParam : IParam
{
	public List<int> param = new List<int>();

	public override void Clear()
	{
		param.Clear();
	}
}
