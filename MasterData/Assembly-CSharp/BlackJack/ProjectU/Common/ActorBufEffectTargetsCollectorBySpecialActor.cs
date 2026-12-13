using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActor : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024Ji = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024ki = new List<Grid2D>();

	private readonly int _0024Ki;

	private readonly int _0024li;

	private readonly List<BattleGrid> _0024Li = new List<BattleGrid>();

	public ActorBufEffectTargetsCollectorBySpecialActor(ActorBufBase _1, int _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
		_0024Ki = _1;
		_0024li = _1;
	}

	public override void _0024RkC()
	{
		_0024Ji.Clear();
		_0024ki.Clear();
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleActorChar item in _0024YlC())
		{
			if (ActorBufTargetFilter._0024vT(m_buf._0024al(), item, _0024li, m_buf))
			{
				list.Add(item._0024SFC());
				_0024Li.Add(item._0024SFC());
			}
		}
		foreach (BattleGrid item2 in list)
		{
			ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024Ki);
			if (configDataBufRangeToForm == null)
			{
				continue;
			}
			if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item3 in battleActorEnv._0024qUC())
				{
					if (item3 != null && !_0024Ji.Contains(item3))
					{
						_0024Ji.Add(item3);
						_0024ki.Add(item3._0024lFC());
					}
				}
				continue;
			}
			BattleDir value = m_buf._0024al()._0024mFC(item2._0024DH());
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024nsC()._0024buC(item2, configDataBufRangeToForm.FormType, value);
			foreach (BattleGrid item4 in listUsePool)
			{
				if (item4 != null)
				{
					BattleActorChar battleActorChar = _0024zlC(item4);
					if (battleActorChar != null && !_0024Ji.Contains(battleActorChar))
					{
						_0024Ji.Add(battleActorChar);
					}
					_0024ki.Add(item4._0024DH());
				}
			}
			listUsePool._0024if();
		}
		_0024zo(_0024Ji);
	}

	public override List<Grid2D> _0024ZkC()
	{
		return _0024ki;
	}

	public List<BattleGrid> _0024eO()
	{
		return _0024Li;
	}

	protected virtual IEnumerable<BattleActorChar> _0024YlC()
	{
		return m_buf._0024El()._0024qUC();
	}

	protected virtual BattleActorChar _0024zlC(BattleGrid _1)
	{
		return _1._0024JH();
	}
}
