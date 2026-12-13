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

	public void Initialize(int _1, Transform _1, Transform _1, BattleLineRender _1)
	{
		ActorId = _1;
		FromTrans = _1;
		ToTrans = _1;
		LineRender = _1;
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
