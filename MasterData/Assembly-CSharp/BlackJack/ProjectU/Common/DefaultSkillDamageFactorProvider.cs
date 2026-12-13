namespace BlackJack.ProjectU.Common;

public class DefaultSkillDamageFactorProvider : ISkillDamageFactorProvider
{
	private readonly int[] _0024nP = new int[8];

	public int _0024EGC(SkillDamageFactorType _1)
	{
		return _0024nP[(int)_1];
	}

	public void _0024AhA(SkillDamageFactorType _1, int _1)
	{
		_0024nP[(int)_1] = _1;
	}
}
