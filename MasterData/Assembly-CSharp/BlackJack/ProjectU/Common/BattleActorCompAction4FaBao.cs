using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4FaBao : BattleActorCompAction, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	public BattleActorCompAction4FaBao(IBattleActorCharCompOwner _1)
		: base(_1)
	{
	}

	public new bool _0024KjC()
	{
		return false;
	}

	public new bool _0024mjC()
	{
		return true;
	}

	public new bool _0024MjC()
	{
		return false;
	}

	public new bool _0024zGC(bool _1 = true)
	{
		return true;
	}

	public new bool _0024njC()
	{
		return false;
	}

	public new bool _0024NjC()
	{
		return true;
	}

	public new void _0024pjC()
	{
	}

	public new void _0024rjC(bool _1 = true)
	{
	}

	public new void _0024RjC()
	{
	}

	public new void _0024sjC(bool _1)
	{
	}

	public new bool _0024SjC()
	{
		return false;
	}

	public new bool _0024tjC()
	{
		return false;
	}

	public new void _0024TjC()
	{
	}

	public override void _0024yQC(int _1)
	{
		if (m_owner is BattleActorFaBao battleActorFaBao)
		{
			battleActorFaBao._0024GFC()?._0024SuC(_1);
		}
	}

	public new void _0024UQC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public new void _0024vQC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public new void _0024VQC(int _1, bool _1 = false)
	{
	}

	public new void _0024XQC(int _1, IEnumerable<int> _1)
	{
	}

	public new void _0024WQC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
	}

	public new void _0024xQC(int _1)
	{
	}

	public new void _0024wQC(int _1)
	{
	}

	public new void _0024brC()
	{
	}

	public override void _0024erC(string _1 = "")
	{
	}

	public new void _0024drC()
	{
	}
}
