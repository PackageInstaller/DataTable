using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufZoc(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1)
{
	private List<BattleGrid> _0024Tj = new List<BattleGrid>();

	private int _0024xU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024XU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected bool _0024yU()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	public void _0024YU()
	{
		_0024ZU();
		IBattleActorEnv battleActorEnv = _0024El();
		BattleGrid battleGrid = _0024al()._0024WbC();
		bool flag = !_0024yU() && _0024al()._0024LI();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024xU());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleGrid item in battleActorEnv._0024NUc())
			{
				if (item != null)
				{
					_0024Tj.Add(item);
				}
			}
			return;
		}
		if (!flag)
		{
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024qNC()._0024EPC(battleGrid, configDataBufRangeToForm.FormType, _0024al()._0024PbC());
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					_0024Tj.Add(item2);
				}
			}
			listUsePool._0024Hf();
			return;
		}
		List<GridOffset> list = SkillFormHelper._0024Cy(configDataBufRangeToForm.FormType, _0024al()._0024PbC());
		IEnumerable<BattleGrid> enumerable = battleGrid._0024lH();
		foreach (BattleGrid item3 in enumerable)
		{
			foreach (GridOffset item4 in list)
			{
				BattleGrid battleGrid2 = battleActorEnv._0024nUc(item3._0024YZc() + item4.X, item3._0024zZc() + item4.Y);
				if (battleGrid2 != null && battleGrid2 != battleGrid && !enumerable.Contains(battleGrid2) && !_0024Tj.Contains(battleGrid2))
				{
					_0024Tj.Add(battleGrid2);
				}
			}
		}
	}

	public List<BattleGrid> _0024zU()
	{
		return _0024Tj;
	}

	public void _0024ZU()
	{
		_0024Tj.Clear();
	}

	public void _0024av()
	{
		if (!_0024CgC())
		{
			return;
		}
		_0024YU();
		foreach (BattleGrid item in _0024zU())
		{
			ZocInfo zocInfo = new ZocInfo(_0024XU(), m_owner, this);
			item._0024vH(zocInfo);
		}
	}
}
