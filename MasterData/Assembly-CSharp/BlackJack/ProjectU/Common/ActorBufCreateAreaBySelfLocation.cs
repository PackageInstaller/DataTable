using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateAreaBySelfLocation : ActorBufBase
{
	private readonly List<BattleGrid> _0024WH = new List<BattleGrid>();

	private readonly List<BattleActorBase> _0024xH = new List<BattleActorBase>();

	private readonly ActorBufEffectTargetsCollectorByArea _0024XH;

	private BattleGrid _0024yH;

	private bool _0024YH;

	private bool _0024zH;

	public ActorBufCreateAreaBySelfLocation(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024XH = new ActorBufEffectTargetsCollectorByArea(this, p2.FuncParams.get_Item(1), p2.FuncParams.get_Item(2));
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024yH = p1._0024oGC();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(m_confInfo.FuncParams.get_Item(0));
		if (_0024yH != null && configDataBufRangeToForm != null)
		{
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)p1)._0024LtC()._0024BvC(_0024yH, configDataBufRangeToForm.FormType, p1._0024hGC());
			if (listUsePool != null)
			{
				foreach (BattleGrid item in listUsePool)
				{
					if (item != null && !_0024WH.Contains(item))
					{
						_0024WH.Add(item);
					}
				}
				listUsePool._0024if();
			}
		}
		_0024El()._0024dgd(this);
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		base._0024aLC(p1);
		_0024CM();
	}

	public IEnumerable<BattleGrid> _0024bM()
	{
		return _0024WH;
	}

	public bool _0024BM(BattleGrid p1)
	{
		if (p1 != null)
		{
			return _0024WH.Contains(p1);
		}
		return false;
	}

	public bool _0024cM()
	{
		if (_0024yH == null || _0024El()._0024vFd(_0024yH._0024DH()) != _0024yH)
		{
			return true;
		}
		if (m_confInfo.FuncParams.get_Item(4) == 1)
		{
			if (!m_owner._0024iGC() && !m_owner._0024kkC())
			{
				return !_0024BM(m_owner._0024oGC());
			}
			return true;
		}
		return false;
	}

	public override bool _0024WlC()
	{
		if (!_0024YH && !_0024cM())
		{
			return base._0024WlC();
		}
		return false;
	}

	public void _0024CM()
	{
		if (_0024YH || _0024zH)
		{
			return;
		}
		if (_0024cM())
		{
			m_owner._0024bHC(this);
			return;
		}
		_0024zH = true;
		try
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			if (_0024WlC())
			{
				_0024XH._0024plC();
				_0024XH._0024smC();
				list.AddRange(_0024XH._0024SmC());
			}
			foreach (BattleActorBase item in new List<BattleActorBase>(_0024xH))
			{
				if (!list.Contains(item) && (!item._0024iGC() || !_0024WlC()))
				{
					item._0024ThC(this);
					_0024xH.Remove(item);
				}
			}
			foreach (BattleActorBase item2 in list)
			{
				if (_0024YH)
				{
					break;
				}
				if (!_0024xH.Contains(item2))
				{
					_0024xH.Add(item2);
				}
				if (item2._0024thC(this) == null)
				{
					item2._0024AHC(m_confInfo.FuncParams.get_Item(3), 1, -1, BufSrcType.AreaApply, m_owner, null, null, this);
					if (_0024YH)
					{
						item2._0024ThC(this);
					}
				}
			}
		}
		finally
		{
			_0024zH = false;
		}
	}

	public override void _0024jlC()
	{
		if (_0024YH)
		{
			return;
		}
		_0024YH = true;
		_0024El()._0024Dgd(this);
		foreach (BattleActorBase item in new List<BattleActorBase>(_0024xH))
		{
			item._0024ThC(this);
		}
		_0024xH.Clear();
		base._0024jlC();
		if (m_confInfo.FuncParams.get_Item(5) > 0)
		{
			m_owner._0024AHC(m_confInfo.FuncParams.get_Item(5), 1, -1, BufSrcType.BuffApply, m_owner, null, null, this, p9: false, null, p11: true, p12: false);
		}
	}
}
