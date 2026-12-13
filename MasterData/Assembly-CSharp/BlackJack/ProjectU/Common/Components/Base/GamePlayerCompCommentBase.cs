using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCommentBase : GamePlayerCompBase, IGamePlayerCompCommentBase, IGamePlayerComp, IGamePlayerCommentBase
{
	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected ICommentDataContainerBase m_dcBase;

	protected GamePlayerCompCommentBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024fQB()._0024Jqd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024UpD(int _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024Rwe(_1);
		if (playerCharCommentEntry == null)
		{
			return true;
		}
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(157).Value;
		if (playerCharCommentEntry.CommentedInstanceIds.Count >= value)
		{
			_1 = 6301;
			return false;
		}
		return true;
	}

	public bool _0024vpD(int _1, ulong _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024Rwe(_1);
		if (playerCharCommentEntry == null)
		{
			return true;
		}
		if (playerCharCommentEntry.CommentedInstanceIds.Contains(_1))
		{
			_1 = 6302;
			return false;
		}
		return true;
	}

	public bool _0024VpD(int _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return true;
	}

	public bool _0024wpD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		return m_dcBase._0024rwe(dateTime);
	}
}
