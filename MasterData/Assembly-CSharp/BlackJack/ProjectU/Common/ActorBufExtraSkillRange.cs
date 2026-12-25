using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkillRange : ActorBufBase, IActorBufWithCountLimit
{
	public ActorBufExtraSkillRange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024hHC(this);
		}
	}

	protected override void _0024flC()
	{
		base._0024flC();
		if (m_srcActorChar == null)
		{
			return;
		}
		m_srcActorChar.EventOnActorRetreat += (BattleActorBase p1) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_srcActorChar == p1)
			{
				m_srcActorChar.EventOnActorRetreat -= _0024VO;
				m_owner._0024bHC(this);
			}
		};
	}

	public override void _0024jlC()
	{
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024HHC(this);
		}
		base._0024jlC();
	}

	private void _0024VO(BattleActorBase p1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_srcActorChar == p1)
		{
			m_srcActorChar.EventOnActorRetreat -= _0024VO;
			m_owner._0024bHC(this);
		}
	}

	protected SkillFormType _0024wO()
	{
		return (SkillFormType)m_confInfo.FuncParams.get_Item(0);
	}

	public void _0024WO<T>(ref List<T> p1, Func<BattleGrid, BattleActorChar, bool> p2, bool p3, int p4) where T : IBattleGridWrapper, new()
	{
		if (!_0024XO(p4) || (p3 && !_0024xO()))
		{
			return;
		}
		IBattleActorEnv p5 = ((IBattleActorCompOwner)m_owner)._0024OtC();
		BattleGrid p6 = m_owner._0024oGC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p5, p6, _0024wO());
		foreach (BattleGrid grid in listUsePool)
		{
			if ((p2 == null || p2(grid, m_owner)) && !p1.Exists((T val) => val._0024SFd() == grid))
			{
				T item = new T();
				item._0024sFd(grid);
				p1.Add(item);
			}
		}
		listUsePool._0024if();
	}

	public int _0024ULC()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 1;
	}

	protected bool _0024xO()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) != 0;
		}
		return false;
	}

	protected bool _0024XO(int p1)
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return true;
		}
		for (int i = 3; i < m_confInfo.FuncParams.Count; i++)
		{
			if (m_confInfo.FuncParams.get_Item(i) == p1)
			{
				return true;
			}
		}
		return false;
	}
}
