using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ChainEffectInfo : ClassPoolObj
{
	public int ActorId { get; private set; }

	public Transform FromTrans { get; private set; }

	public Transform ToTrans { get; private set; }

	public BattleLineRender LineRender { get; private set; }

	public void Initialize(int p1, Transform p2, Transform p3, BattleLineRender p4)
	{
		ActorId = p1;
		FromTrans = p2;
		ToTrans = p3;
		LineRender = p4;
	}

	public bool IsValid()
	{
		if (FromTrans == null)
		{
			return false;
		}
		if (ToTrans == null)
		{
			return false;
		}
		if (LineRender == null)
		{
			return false;
		}
		return true;
	}
}
