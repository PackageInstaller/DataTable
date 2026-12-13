using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkillRange : ActorBufBase, IActorBufWithCountLimit
{
	public ActorBufExtraSkillRange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024PcC(this);
		}
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		if (m_srcActorChar == null)
		{
			return;
		}
		m_srcActorChar.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_srcActorChar == battleActorBase)
			{
				m_srcActorChar.EventOnActorRetreat -= _0024VO;
				m_owner._0024JcC(this);
			}
		};
	}

	public override void _0024pFC()
	{
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024qcC(this);
		}
		base._0024pFC();
	}

	private void _0024VO(BattleActorBase _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_srcActorChar == _1)
		{
			m_srcActorChar.EventOnActorRetreat -= _0024VO;
			m_owner._0024JcC(this);
		}
	}

	protected SkillFormType _0024wO()
	{
		return (SkillFormType)m_confInfo.FuncParams.get_Item(0);
	}

	public void _0024WO<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new()
	{
		if (!_0024XO(_1) || (_1 && !_0024xO()))
		{
			return;
		}
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024tNC();
		BattleGrid battleGrid = m_owner._0024WbC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(battleActorEnv, battleGrid, _0024wO());
		foreach (BattleGrid grid in listUsePool)
		{
			if ((_1 == null || _1(grid, m_owner)) && !_1.Exists((T val) => val._0024Oad() == grid))
			{
				T item = new T();
				item._0024oad(grid);
				_1.Add(item);
			}
		}
		listUsePool._0024Hf();
	}

	public int _0024AGC()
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

	protected bool _0024XO(int _1)
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return true;
		}
		for (int i = 3; i < m_confInfo.FuncParams.Count; i++)
		{
			if (m_confInfo.FuncParams.get_Item(i) == _1)
			{
				return true;
			}
		}
		return false;
	}
}
