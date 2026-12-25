using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCommentBase : GamePlayerCompBase, IGamePlayerCompCommentBase, IGamePlayerComp, IGamePlayerCommentBase
{
	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected ICommentDataContainerBase m_dcBase;

	protected GamePlayerCompCommentBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Comment";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024Lrd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024WqD(int p1, out int p2)
	{
		p2 = 0;
		if (m_compCharacterBase._0024snD(p1) == null)
		{
			p2 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024GXe(p1);
		if (playerCharCommentEntry == null)
		{
			return true;
		}
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(157).Value;
		if (playerCharCommentEntry.CommentedInstanceIds.Count >= value)
		{
			p2 = 6301;
			return false;
		}
		return true;
	}

	public bool _0024xqD(int p1, ulong p2, out int p3)
	{
		p3 = 0;
		if (m_compCharacterBase._0024snD(p1) == null)
		{
			p3 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024GXe(p1);
		if (playerCharCommentEntry == null)
		{
			return true;
		}
		if (playerCharCommentEntry.CommentedInstanceIds.Contains(p2))
		{
			p3 = 6302;
			return false;
		}
		return true;
	}

	public bool _0024XqD(int p1, out int p2)
	{
		p2 = 0;
		if (m_compCharacterBase._0024snD(p1) == null)
		{
			p2 = 3200;
			return false;
		}
		return true;
	}

	public bool _0024yqD()
	{
		DateTime p = m_compBasicCtxBase._0024PUd();
		return m_dcBase._0024gXe(p);
	}
}
