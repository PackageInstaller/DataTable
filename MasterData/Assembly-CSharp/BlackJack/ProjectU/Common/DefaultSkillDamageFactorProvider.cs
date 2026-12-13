namespace BlackJack.ProjectU.Common;

public class DefaultSkillDamageFactorProvider : ISkillDamageFactorProvider
{
	private readonly int[] _0024HP = new int[8];

	public int _0024blC(SkillDamageFactorType _1)
	{
		return _0024HP[(int)_1];
	}

	public void _0024XGA(SkillDamageFactorType _1, int _1)
	{
		_0024HP[(int)_1] = _1;
	}
}
