using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufFixBufOnBufAttach : ActorBufBase, IActorBufTriggerableWhenAttachBuf
{
	private bool _0024si;

	public ActorBufFixBufOnBufAttach(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	private void _0024zO(ActorBufBase p1)
	{
		if (_0024si)
		{
			return;
		}
		ActorBufBase actorBufBase = p1._0024Cl();
		if ((actorBufBase != null && ((actorBufBase._0024WK() == _0024WK() && actorBufBase._0024al() == _0024al()) || actorBufBase is ActorBufRankUpBuf2OtherBuf || actorBufBase is ActorBufFixBufOnBufAttach)) || (_0024Ap() != 0 && !p1._0024dl(_0024ap())))
		{
			return;
		}
		_0024si = true;
		try
		{
			ActorBufBase actorBufBase2 = p1;
			if (_0024bp() != 0)
			{
				DebugUtility._0024VDb("ActorBufFixBufOnBufAttach ChangeBufRank bufId:{0} owner={1}", actorBufBase2._0024wK(), m_confInfo.ID);
				actorBufBase2 = _0024ZO(actorBufBase2);
			}
			if (actorBufBase2 == null)
			{
				return;
			}
			int num = _0024Bp();
			if (num != 0)
			{
				DebugUtility._0024VDb("ActorBufFixBufOnBufAttach ChangeLifeTime bufId:{0} owner={1}", actorBufBase2._0024wK(), m_confInfo.ID);
				if (num > 0)
				{
					actorBufBase2._0024ylC(num);
					return;
				}
				actorBufBase2._0024Gl(-num);
				m_owner._0024KHC(actorBufBase2, p2: false);
			}
		}
		finally
		{
			_0024si = false;
		}
	}

	private ActorBufBase _0024ZO(ActorBufBase p1)
	{
		if (m_owner._0024lhC(p1._0024WK()) == null)
		{
			return p1;
		}
		int num = ActorBufHelper._0024Sp(p1._0024wK(), _0024bp());
		if (num == p1._0024wK())
		{
			return p1;
		}
		int p2 = p1._0024Fl();
		BuffExtraLifeTimeSetByThisInfoWhenAttach p3 = new BuffExtraLifeTimeSetByThisInfoWhenAttach(p1._0024Il());
		m_owner._0024bHC(p1);
		m_owner._0024AHC(num, p1._0024xK(), p2, p1.SrcType, p1._0024bl(), p1._0024Bl(), p1._0024cl(), this, p1._0024Zl(), p3);
		return m_owner._0024ihC(num);
	}

	private List<BufCategory> _0024ap()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Ap());
		if (configDataBufCategorySetInfo != null)
		{
			return configDataBufCategorySetInfo.Categories;
		}
		return EnumerableEmptyRefs.EmptyBufCategoryList;
	}

	private int _0024Ap()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024bp()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Bp()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public void _0024rlC(ActorBufBase p1)
	{
		if (_0024WlC())
		{
			_0024zO(p1);
		}
	}

	public int _0024RlC()
	{
		return 0;
	}
}
