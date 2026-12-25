using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeFacilitieStateOnGroundBuf : ActorBufBase
{
	private BattleActorFacilitie _0024pH;

	private BattleCompFightBase _0024PH;

	private GroundBufCategory _0024qH;

	private int _0024QH;

	private bool _0024rH;

	private bool _0024RH;

	public ActorBufChangeFacilitieStateOnGroundBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024pH = p1 as BattleActorFacilitie;
		if (_0024pH == null)
		{
			return;
		}
		if (m_confInfo.FuncParams.Count < 2 || !_0024pH.Config.States.Contains(m_confInfo.FuncParams.get_Item(1)) || ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(m_confInfo.FuncParams.get_Item(1)) == null)
		{
			DebugUtility._0024WDb("ChangeFacilitieStateOnGroundBuf invalid params, bufId:{0}, facilitieId:{1}", _0024wK(), _0024pH.Config.ID);
			return;
		}
		_0024qH = (GroundBufCategory)m_confInfo.FuncParams.get_Item(0);
		_0024QH = m_confInfo.FuncParams.get_Item(1);
		_0024PH = (BattleCompFightBase)((BattleBase)_0024El())._0024VDd();
		_0024rH = true;
		_0024pH.EventOnChangePos += () =>
		{
			if (_0024rH && !_0024RH && _0024pH._0024Di() && !_0024pH._0024iGC() && !_0024pH._0024kkC() && _0024pH.CurrentState != null && _0024pH.CurrentState.Config.ID != _0024QH && _0024WlC())
			{
				bool flag = false;
				foreach (BattleGrid occupyGrid in _0024pH.OccupyGrids)
				{
					flag = true;
					BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
					if (battleActorGroundBuf == null || battleActorGroundBuf._0024iGC() || battleActorGroundBuf._0024kkC() || !battleActorGroundBuf.Config.Categories.Contains(_0024qH))
					{
						return;
					}
				}
				if (flag)
				{
					_0024RH = true;
					try
					{
						_0024pH._0024wBA(_0024QH);
						_0024nm();
						_0024El()._0024Ngd();
					}
					finally
					{
						_0024RH = false;
					}
				}
			}
		};
		BattleCompFightBase battleCompFightBase = _0024PH;
		battleCompFightBase.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Combine(battleCompFightBase.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar battleActorChar) =>
		{
			if (_0024rH)
			{
				if (battleActorChar == _0024pH)
				{
					_0024Mm();
				}
				else if (battleActorChar is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.Categories.Contains(_0024qH))
				{
					foreach (BattleGrid occupyGrid2 in _0024pH.OccupyGrids)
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

	public override void _0024jlC()
	{
		if (_0024rH)
		{
			_0024pH.EventOnChangePos -= () =>
			{
				if (_0024rH && !_0024RH && _0024pH._0024Di() && !_0024pH._0024iGC() && !_0024pH._0024kkC() && _0024pH.CurrentState != null && _0024pH.CurrentState.Config.ID != _0024QH && _0024WlC())
				{
					bool flag = false;
					foreach (BattleGrid occupyGrid in _0024pH.OccupyGrids)
					{
						flag = true;
						BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
						if (battleActorGroundBuf == null || battleActorGroundBuf._0024iGC() || battleActorGroundBuf._0024kkC() || !battleActorGroundBuf.Config.Categories.Contains(_0024qH))
						{
							return;
						}
					}
					if (flag)
					{
						_0024RH = true;
						try
						{
							_0024pH._0024wBA(_0024QH);
							_0024nm();
							_0024El()._0024Ngd();
						}
						finally
						{
							_0024RH = false;
						}
					}
				}
			};
			BattleCompFightBase battleCompFightBase = _0024PH;
			battleCompFightBase.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Remove(battleCompFightBase.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar p1) =>
			{
				if (_0024rH)
				{
					if (p1 == _0024pH)
					{
						_0024Mm();
					}
					else if (p1 is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.Categories.Contains(_0024qH))
					{
						foreach (BattleGrid occupyGrid2 in _0024pH.OccupyGrids)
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
		_0024rH = false;
		base._0024jlC();
	}

	private void _0024mm(BattleActorChar p1)
	{
		if (!_0024rH)
		{
			return;
		}
		if (p1 == _0024pH)
		{
			_0024Mm();
		}
		else
		{
			if (!(p1 is BattleActorGroundBuf battleActorGroundBuf) || !battleActorGroundBuf.Config.Categories.Contains(_0024qH))
			{
				return;
			}
			foreach (BattleGrid occupyGrid in _0024pH.OccupyGrids)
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
		if (!_0024rH || _0024RH || !_0024pH._0024Di() || _0024pH._0024iGC() || _0024pH._0024kkC() || _0024pH.CurrentState == null || _0024pH.CurrentState.Config.ID == _0024QH || !_0024WlC())
		{
			return;
		}
		bool flag = false;
		foreach (BattleGrid occupyGrid in _0024pH.OccupyGrids)
		{
			flag = true;
			BattleActorGroundBuf battleActorGroundBuf = occupyGrid._0024OH();
			if (battleActorGroundBuf == null || battleActorGroundBuf._0024iGC() || battleActorGroundBuf._0024kkC() || !battleActorGroundBuf.Config.Categories.Contains(_0024qH))
			{
				return;
			}
		}
		if (!flag)
		{
			return;
		}
		_0024RH = true;
		try
		{
			_0024pH._0024wBA(_0024QH);
			_0024nm();
			_0024El()._0024Ngd();
		}
		finally
		{
			_0024RH = false;
		}
	}

	private void _0024nm()
	{
		BattleFacilitieState currentState = _0024pH.CurrentState;
		if (_0024pH._0024iGC() || _0024pH._0024kkC() || currentState == null || currentState.Config.ID != _0024QH || currentState.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_Enter)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGrid occupyGrid in _0024pH.OccupyGrids)
		{
			BattleActorChar battleActorChar = occupyGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC() && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		foreach (BattleActorChar item in list)
		{
			if (_0024pH._0024iGC() || _0024pH._0024kkC() || _0024pH.CurrentState != currentState)
			{
				break;
			}
			if (!item._0024iGC() && !item._0024kkC())
			{
				_0024pH._0024xBA(item, p2: false);
			}
		}
	}
}
