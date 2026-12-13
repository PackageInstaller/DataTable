using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeFacilitieStateOnGroundBuf : ActorBufBase
{
	private BattleActorFacilitie _0024OH;

	private BattleCompFightBase _0024pH;

	private GroundBufCategory _0024PH;

	private int _0024qH;

	private bool _0024QH;

	private bool _0024rH;

	public ActorBufChangeFacilitieStateOnGroundBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024OH = _1 as BattleActorFacilitie;
		if (_0024OH == null)
		{
			return;
		}
		if (m_confInfo.FuncParams.Count < 2 || !_0024OH.Config.States.Contains(m_confInfo.FuncParams.get_Item(1)) || ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(m_confInfo.FuncParams.get_Item(1)) == null)
		{
			DebugUtility._0024rdb("ChangeFacilitieStateOnGroundBuf invalid params, bufId:{0}, facilitieId:{1}", _0024wK(), _0024OH.Config.ID);
			return;
		}
		_0024PH = (GroundBufCategory)m_confInfo.FuncParams.get_Item(0);
		_0024qH = m_confInfo.FuncParams.get_Item(1);
		_0024pH = (BattleCompFightBase)((BattleBase)_0024El())._0024TCd();
		_0024QH = true;
		_0024OH.EventOnChangePos += () =>
		{
			if (_0024QH && !_0024rH && _0024OH._0024Di() && !_0024OH._0024MFC() && !_0024OH._0024ojC() && _0024OH.CurrentState != null && _0024OH.CurrentState.Config.ID != _0024qH && _0024zkC())
			{
				bool flag = false;
				foreach (BattleGrid occupyGrid in _0024OH.OccupyGrids)
				{
					flag = true;
					BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
					if (battleActorGroundBuf == null || battleActorGroundBuf._0024MFC() || battleActorGroundBuf._0024ojC() || !battleActorGroundBuf.Config.Categories.Contains(_0024PH))
					{
						return;
					}
				}
				if (flag)
				{
					_0024rH = true;
					try
					{
						_0024OH._0024rBA(_0024qH);
						_0024nm();
						_0024El()._0024Lfd();
					}
					finally
					{
						_0024rH = false;
					}
				}
			}
		};
		BattleCompFightBase battleCompFightBase = _0024pH;
		battleCompFightBase.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Combine(battleCompFightBase.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar battleActorChar) =>
		{
			if (_0024QH)
			{
				if (battleActorChar == _0024OH)
				{
					_0024Mm();
				}
				else if (battleActorChar is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.Categories.Contains(_0024PH))
				{
					foreach (BattleGrid occupyGrid2 in _0024OH.OccupyGrids)
					{
						if (occupyGrid2._0024OH() == battleActorGroundBuf)
						{
							_0024Mm();
							break;
						}
					}
				}
			}
		}));
		_0024Mm();
	}

	public override void _0024LkC()
	{
		if (_0024QH)
		{
			_0024OH.EventOnChangePos -= () =>
			{
				if (_0024QH && !_0024rH && _0024OH._0024Di() && !_0024OH._0024MFC() && !_0024OH._0024ojC() && _0024OH.CurrentState != null && _0024OH.CurrentState.Config.ID != _0024qH && _0024zkC())
				{
					bool flag = false;
					foreach (BattleGrid occupyGrid in _0024OH.OccupyGrids)
					{
						flag = true;
						BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
						if (battleActorGroundBuf == null || battleActorGroundBuf._0024MFC() || battleActorGroundBuf._0024ojC() || !battleActorGroundBuf.Config.Categories.Contains(_0024PH))
						{
							return;
						}
					}
					if (flag)
					{
						_0024rH = true;
						try
						{
							_0024OH._0024rBA(_0024qH);
							_0024nm();
							_0024El()._0024Lfd();
						}
						finally
						{
							_0024rH = false;
						}
					}
				}
			};
			BattleCompFightBase battleCompFightBase = _0024pH;
			battleCompFightBase.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Remove(battleCompFightBase.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar battleActorChar) =>
			{
				if (_0024QH)
				{
					if (battleActorChar == _0024OH)
					{
						_0024Mm();
					}
					else if (battleActorChar is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.Categories.Contains(_0024PH))
					{
						foreach (BattleGrid occupyGrid2 in _0024OH.OccupyGrids)
						{
							if (occupyGrid2._0024OH() == battleActorGroundBuf)
							{
								_0024Mm();
								break;
							}
						}
					}
				}
			}));
		}
		_0024QH = false;
		base._0024LkC();
	}

	private void _0024mm(BattleActorChar _1)
	{
		if (!_0024QH)
		{
			return;
		}
		if (_1 == _0024OH)
		{
			_0024Mm();
		}
		else
		{
			if (!(_1 is BattleActorGroundBuf battleActorGroundBuf) || !battleActorGroundBuf.Config.Categories.Contains(_0024PH))
			{
				return;
			}
			foreach (BattleGrid occupyGrid in _0024OH.OccupyGrids)
			{
				if (occupyGrid._0024OH() == battleActorGroundBuf)
				{
					_0024Mm();
					break;
				}
			}
		}
	}

	private void _0024Mm()
	{
		if (!_0024QH || _0024rH || !_0024OH._0024Di() || _0024OH._0024MFC() || _0024OH._0024ojC() || _0024OH.CurrentState == null || _0024OH.CurrentState.Config.ID == _0024qH || !_0024zkC())
		{
			return;
		}
		bool flag = false;
		foreach (BattleGrid occupyGrid in _0024OH.OccupyGrids)
		{
			flag = true;
			BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
			if (battleActorGroundBuf == null || battleActorGroundBuf._0024MFC() || battleActorGroundBuf._0024ojC() || !battleActorGroundBuf.Config.Categories.Contains(_0024PH))
			{
				return;
			}
		}
		if (!flag)
		{
			return;
		}
		_0024rH = true;
		try
		{
			_0024OH._0024rBA(_0024qH);
			_0024nm();
			_0024El()._0024Lfd();
		}
		finally
		{
			_0024rH = false;
		}
	}

	private void _0024nm()
	{
		BattleFacilitieState currentState = _0024OH.CurrentState;
		if (_0024OH._0024MFC() || _0024OH._0024ojC() || currentState == null || currentState.Config.ID != _0024qH || currentState.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_Enter)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGrid occupyGrid in _0024OH.OccupyGrids)
		{
			BattleActorChar battleActorChar = occupyGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC() && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		foreach (BattleActorChar item in list)
		{
			if (_0024OH._0024MFC() || _0024OH._0024ojC() || _0024OH.CurrentState != currentState)
			{
				break;
			}
			if (!item._0024MFC() && !item._0024ojC())
			{
				_0024OH._0024sBA(item, _1: false);
			}
		}
	}
}
