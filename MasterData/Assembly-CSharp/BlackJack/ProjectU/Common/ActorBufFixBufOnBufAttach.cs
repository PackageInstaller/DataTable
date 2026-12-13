using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufFixBufOnBufAttach : ActorBufBase, IActorBufTriggerableWhenAttachBuf
{
	private bool _0024Ri;

	public ActorBufFixBufOnBufAttach(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	private void _0024zO(ActorBufBase _1)
	{
		if (_0024Ri)
		{
			return;
		}
		ActorBufBase actorBufBase = _1._0024Cl();
		if ((actorBufBase != null && ((actorBufBase._0024WK() == _0024WK() && actorBufBase._0024al() == _0024al()) || actorBufBase is ActorBufRankUpBuf2OtherBuf)) || (_0024Ap() != 0 && !_1._0024dl(_0024ap())))
		{
			return;
		}
		_0024Ri = true;
		ActorBufBase actorBufBase2 = _1;
		if (_0024bp() != 0)
		{
			DebugUtility._0024Odb("ActorBufFixBufOnBufAttach ChangeBufRank bufId:{0} owner={1}", actorBufBase2._0024wK(), m_confInfo.ID);
			actorBufBase2 = _0024ZO(actorBufBase2);
		}
		if (actorBufBase2 == null)
		{
			return;
		}
		int num = _0024Bp();
		if (num != 0)
		{
			DebugUtility._0024Odb("ActorBufFixBufOnBufAttach ChangeLifeTime bufId:{0} owner={1}", actorBufBase2._0024wK(), m_confInfo.ID);
			if (num > 0)
			{
				actorBufBase2._0024egC(num);
			}
			else
			{
				actorBufBase2._0024Gl(-num);
				m_owner._0024tcC(actorBufBase2, _1: false);
			}
		}
		_0024Ri = false;
	}

	private ActorBufBase _0024ZO(ActorBufBase _1)
	{
		if (m_owner._0024TBC(_1._0024WK()) == null)
		{
			return _1;
		}
		int num = ActorBufHelper._0024Sp(_1._0024wK(), _0024bp());
		if (num == _1._0024wK())
		{
			return _1;
		}
		m_owner._0024JcC(_1);
		m_owner._0024jcC(num, _1._0024xK(), _1._0024Fl(), _1.SrcType, _1._0024bl(), _1._0024Bl(), _1._0024cl(), _1._0024Cl(), _1._0024Zl());
		return m_owner._0024QBC(num);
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

	public void _0024xFC(ActorBufBase _1)
	{
		if (_0024CgC())
		{
			_0024zO(_1);
		}
	}

	public int _0024XFC()
	{
		return 0;
	}
}
