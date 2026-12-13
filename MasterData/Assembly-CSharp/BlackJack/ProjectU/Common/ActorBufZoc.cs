using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufZoc(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1)
{
	private List<BattleGrid> _0024Tj = new List<BattleGrid>();

	private int _0024WU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024xU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected bool _0024XU()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	public void _0024yU()
	{
		_0024zU();
		IBattleActorEnv battleActorEnv = _0024El();
		BattleGrid battleGrid = _0024al()._0024SFC();
		bool flag = !_0024XU() && _0024al()._0024LI();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024WU());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleGrid item in battleActorEnv._0024Jzc())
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
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024nsC()._0024buC(battleGrid, configDataBufRangeToForm.FormType, _0024al()._0024LFC());
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					_0024Tj.Add(item2);
				}
			}
			listUsePool._0024if();
			return;
		}
		List<GridOffset> list = SkillFormHelper._0024cy(configDataBufRangeToForm.FormType, _0024al()._0024LFC());
		IEnumerable<BattleGrid> enumerable = battleGrid._0024LH();
		foreach (BattleGrid item3 in enumerable)
		{
			foreach (GridOffset item4 in list)
			{
				BattleGrid battleGrid2 = battleActorEnv._0024jzc(item3._0024ueC() + item4.X, item3._0024UeC() + item4.Y);
				if (battleGrid2 != null && battleGrid2 != battleGrid && !enumerable.Contains(battleGrid2) && !_0024Tj.Contains(battleGrid2))
				{
					_0024Tj.Add(battleGrid2);
				}
			}
		}
	}

	public List<BattleGrid> _0024YU()
	{
		return _0024Tj;
	}

	public void _0024zU()
	{
		_0024Tj.Clear();
	}

	public void _0024ZU()
	{
		if (!_0024zkC())
		{
			return;
		}
		_0024yU();
		foreach (BattleGrid item in _0024YU())
		{
			ZocInfo zocInfo = new ZocInfo(_0024xU(), m_owner, this);
			item._0024VH(zocInfo);
		}
	}
}
