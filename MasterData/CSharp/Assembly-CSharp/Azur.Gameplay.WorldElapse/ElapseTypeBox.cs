namespace Azur.Gameplay.WorldElapse;

public struct ElapseTypeBox
{
	public ETimePauseTypeFlag flag;

	public EWorldElapseState type;

	public bool Equals(ETimePauseTypeFlag _flag, EWorldElapseState _type)
	{
		if (flag == _flag)
		{
			return type == _type;
		}
		return false;
	}
}
