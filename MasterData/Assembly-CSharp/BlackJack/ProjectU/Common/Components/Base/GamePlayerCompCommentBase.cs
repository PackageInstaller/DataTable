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
		m_dcBase = _0024kPB()._0024GLd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024EkD(int _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024XPe(_1);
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

	public bool _0024fkD(int _1, ulong _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		PlayerCharCommentEntry playerCharCommentEntry = m_dcBase._0024XPe(_1);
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

	public bool _0024FkD(int _1, out int _1)
	{
		_1 = 0;
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return true;
	}

	public bool _0024gkD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		return m_dcBase._0024xPe(dateTime);
	}
}
