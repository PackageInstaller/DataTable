using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class SecretsDailySweepHomeBuilding : HomeBuilding, ISecretsDailySweepHomeBuilding, IHomeBuilding
{
	public SecretsDailySweepHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
	}

	public SecretsDailySweepHomeBuilding()
	{
	}
}
