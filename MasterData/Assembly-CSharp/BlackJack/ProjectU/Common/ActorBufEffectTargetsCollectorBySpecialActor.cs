using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActor : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024ki = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024Ki = new List<Grid2D>();

	private readonly int _0024li;

	private readonly int _0024Li;

	private readonly List<BattleGrid> _0024mi = new List<BattleGrid>();

	public ActorBufEffectTargetsCollectorBySpecialActor(ActorBufBase p1, int p2, int p3, int p4 = 0, int p5 = 0)
		: base(p1, p4, p5)
	{
		_0024li = p3;
		_0024Li = p2;
	}

	public override void _0024plC()
	{
		_0024ki.Clear();
		_0024Ki.Clear();
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleActorChar item in _0024wmC())
		{
			if (ActorBufTargetFilter._0024vx(m_buf._0024al(), item, _0024Li, m_buf))
			{
				list.Add(item._0024oGC());
				_0024mi.Add(item._0024oGC());
			}
		}
		foreach (BattleGrid item2 in list)
		{
			ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024li);
			if (configDataBufRangeToForm == null)
			{
				continue;
			}
			if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item3 in battleActorEnv._0024QVC())
				{
					if (item3 != null && !_0024ki.Contains(item3))
					{
						_0024ki.Add(item3);
						_0024Ki.Add(item3._0024GGC());
					}
				}
				continue;
			}
			BattleDir value = m_buf._0024al()._0024HGC(item2._0024DH());
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024LtC()._0024BvC(item2, configDataBufRangeToForm.FormType, value);
			foreach (BattleGrid item4 in listUsePool)
			{
				if (item4 != null)
				{
					BattleActorChar battleActorChar = _0024WmC(item4);
					if (battleActorChar != null && !_0024ki.Contains(battleActorChar))
					{
						_0024ki.Add(battleActorChar);
					}
					_0024Ki.Add(item4._0024DH());
				}
			}
			listUsePool._0024if();
		}
		_0024zo(_0024ki);
	}

	public override List<Grid2D> _0024xlC()
	{
		return _0024Ki;
	}

	public List<BattleGrid> _0024eO()
	{
		return _0024mi;
	}

	protected virtual IEnumerable<BattleActorChar> _0024wmC()
	{
		return m_buf._0024El()._0024QVC();
	}

	protected virtual BattleActorChar _0024WmC(BattleGrid p1)
	{
		return p1._0024JH();
	}
}
