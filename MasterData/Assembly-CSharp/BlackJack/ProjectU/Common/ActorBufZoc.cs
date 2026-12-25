using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufZoc(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4)
{
	private List<BattleGrid> _0024uj = new List<BattleGrid>();

	private int _0024yU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024YU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected bool _0024zU()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	public void _0024ZU()
	{
		_0024Av();
		IBattleActorEnv battleActorEnv = _0024El();
		BattleGrid battleGrid = _0024al()._0024oGC();
		bool flag = !_0024zU() && _0024al()._0024LI();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024yU());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleGrid item in battleActorEnv._0024EaC())
			{
				if (item != null)
				{
					_0024uj.Add(item);
				}
			}
			return;
		}
		if (!flag)
		{
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024LtC()._0024BvC(battleGrid, configDataBufRangeToForm.FormType, _0024al()._0024hGC());
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					_0024uj.Add(item2);
				}
			}
			listUsePool._0024if();
			return;
		}
		List<GridOffset> list = SkillFormHelper._0024Ey(configDataBufRangeToForm.FormType, _0024al()._0024hGC());
		IEnumerable<BattleGrid> enumerable = battleGrid._0024LH();
		foreach (BattleGrid item3 in enumerable)
		{
			foreach (GridOffset item4 in list)
			{
				BattleGrid battleGrid2 = battleActorEnv._0024eaC(item3._0024PfC() + item4.X, item3._0024qfC() + item4.Y);
				if (battleGrid2 != null && battleGrid2 != battleGrid && !enumerable.Contains(battleGrid2) && !_0024uj.Contains(battleGrid2))
				{
					_0024uj.Add(battleGrid2);
				}
			}
		}
	}

	public List<BattleGrid> _0024av()
	{
		return _0024uj;
	}

	public void _0024Av()
	{
		_0024uj.Clear();
	}

	public void _0024bv()
	{
		if (!_0024WlC())
		{
			return;
		}
		_0024ZU();
		foreach (BattleGrid item in _0024av())
		{
			ZocInfo p = new ZocInfo(_0024YU(), m_owner, this);
			item._0024VH(p);
		}
	}
}
