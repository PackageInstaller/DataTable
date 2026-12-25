namespace BlackJack.ProjectU.Common;

public class DefaultSkillDamageFactorProvider : ISkillDamageFactorProvider
{
	private readonly int[] _0024RP = new int[8];

	public int _0024YLC(SkillDamageFactorType p1)
	{
		return _0024RP[(int)p1];
	}

	public void _0024mhA(SkillDamageFactorType p1, int p2)
	{
		_0024RP[(int)p1] = p2;
	}
}
