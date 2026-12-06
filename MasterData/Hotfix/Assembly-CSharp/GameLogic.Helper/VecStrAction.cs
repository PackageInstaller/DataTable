using System;

namespace GameLogic.Helper;

[Serializable]
public class VecStrAction
{
	public string x;

	public Action action;

	public static VecStrAction zero => new VecStrAction("", null);

	public VecStrAction(string in_x, Action in_action)
	{
		x = in_x;
		action = in_action;
	}

	public bool Equals(VecStr2 other)
	{
		return x == other.x;
	}
}
