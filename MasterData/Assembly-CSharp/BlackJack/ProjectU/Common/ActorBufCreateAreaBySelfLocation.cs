using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateAreaBySelfLocation : ActorBufBase
{
	private readonly List<BattleGrid> _0024wH = new List<BattleGrid>();

	private readonly List<BattleActorBase> _0024WH = new List<BattleActorBase>();

	private readonly ActorBufEffectTargetsCollectorByArea _0024xH;

	private BattleGrid _0024XH;

	private bool _0024yH;

	private bool _0024YH;

	public ActorBufCreateAreaBySelfLocation(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024xH = new ActorBufEffectTargetsCollectorByArea(this, _1.FuncParams.get_Item(1), _1.FuncParams.get_Item(2));
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024XH = _1._0024SFC();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(m_confInfo.FuncParams.get_Item(0));
		if (_0024XH != null && configDataBufRangeToForm != null)
		{
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)_1)._0024nsC()._0024buC(_0024XH, configDataBufRangeToForm.FormType, _1._0024LFC());
			if (listUsePool != null)
			{
				foreach (BattleGrid item in listUsePool)
				{
					if (item != null && !_0024wH.Contains(item))
					{
						_0024wH.Add(item);
					}
				}
				listUsePool._0024if();
			}
		}
		_0024El()._0024bfd(this);
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		base._0024CKC(_1);
		_0024CM();
	}

	public IEnumerable<BattleGrid> _0024bM()
	{
		return _0024wH;
	}

	public bool _0024BM(BattleGrid _1)
	{
		if (_1 != null)
		{
			return _0024wH.Contains(_1);
		}
		return false;
	}

	public bool _0024cM()
	{
		if (_0024XH == null || _0024El()._0024tEd(_0024XH._0024DH()) != _0024XH)
		{
			return true;
		}
		if (m_confInfo.FuncParams.get_Item(4) == 1)
		{
			if (!m_owner._0024MFC() && !m_owner._0024ojC())
			{
				return !_0024BM(m_owner._0024SFC());
			}
			return true;
		}
		return false;
	}

	public override bool _0024zkC()
	{
		if (!_0024yH && !_0024cM())
		{
			return base._0024zkC();
		}
		return false;
	}

	public void _0024CM()
	{
		if (_0024yH || _0024YH)
		{
			return;
		}
		if (_0024cM())
		{
			m_owner._0024fGC(this);
			return;
		}
		_0024YH = true;
		try
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			if (_0024zkC())
			{
				_0024xH._0024RkC();
				_0024xH._0024UlC();
				list.AddRange(_0024xH._0024vlC());
			}
			foreach (BattleActorBase item in new List<BattleActorBase>(_0024WH))
			{
				if (!list.Contains(item) && (!item._0024MFC() || !_0024zkC()))
				{
					item._0024XgC(this);
					_0024WH.Remove(item);
				}
			}
			foreach (BattleActorBase item2 in list)
			{
				if (_0024yH)
				{
					break;
				}
				if (!_0024WH.Contains(item2))
				{
					_0024WH.Add(item2);
				}
				if (item2._0024xgC(this) == null)
				{
					item2._0024EGC(m_confInfo.FuncParams.get_Item(3), 1, -1, BufSrcType.AreaApply, m_owner, null, null, this);
					if (_0024yH)
					{
						item2._0024XgC(this);
					}
				}
			}
		}
		finally
		{
			_0024YH = false;
		}
	}

	public override void _0024LkC()
	{
		if (_0024yH)
		{
			return;
		}
		_0024yH = true;
		_0024El()._0024Bfd(this);
		foreach (BattleActorBase item in new List<BattleActorBase>(_0024WH))
		{
			item._0024XgC(this);
		}
		_0024WH.Clear();
		base._0024LkC();
		if (m_confInfo.FuncParams.get_Item(5) > 0)
		{
			m_owner._0024EGC(m_confInfo.FuncParams.get_Item(5), 1, -1, BufSrcType.BuffApply, m_owner, null, null, this, false, null, true, false);
		}
	}
}
