using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2 : ActorBufTriggerable, IActorBufRemoveCD
{
	protected int Mode => m_confInfo.FuncParams.get_Item(2);

	protected int MaxCount => m_confInfo.FuncParams.get_Item(3);

	protected int SortRuleBySkillConfCd
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 4)
			{
				return 0;
			}
			return m_confInfo.FuncParams.get_Item(4);
		}
	}

	protected int SortRuleBySkillCurCd
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 5)
			{
				return 0;
			}
			return m_confInfo.FuncParams.get_Item(5);
		}
	}

	public ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024rkC()
	{
		if (!base._0024rkC())
		{
			return false;
		}
		int num = _0024lkC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024XsC() == m_owner._0024jhC() || !item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024Fr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024YsC() > 0)
				{
					return true;
				}
			}
			else
			{
				if (num >= 0)
				{
					continue;
				}
				if (Mode == 0)
				{
					if (item._0024YsC() > 0)
					{
						return true;
					}
				}
				else if (Mode == 2)
				{
					if (item._0024YsC() <= 0)
					{
						return true;
					}
				}
				else if (Mode == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void _0024ikC()
	{
		if (!this._0024EU())
		{
			return;
		}
		int num = 0;
		List<int> list = new List<int>();
		ShuffleTools._0024Wf(((IBattleActorCompOwner)m_owner)._0024qsC(), m_owner._0024fhC().ToList(), out var );
		if (SortRuleBySkillConfCd > 0)
		{
			int random = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(100);
			if (SortRuleBySkillConfCd == 1)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024ECA() != actorSkillBase3._0024ECA())
					{
						if (actorSkillBase2._0024ECA() <= actorSkillBase3._0024ECA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024XsC() - actorSkillBase3._0024XsC()) : (actorSkillBase3._0024XsC() - actorSkillBase2._0024XsC());
				});
			}
			else if (SortRuleBySkillConfCd == 2)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024ECA() != actorSkillBase3._0024ECA())
					{
						if (actorSkillBase2._0024ECA() >= actorSkillBase3._0024ECA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024XsC() - actorSkillBase3._0024XsC()) : (actorSkillBase3._0024XsC() - actorSkillBase2._0024XsC());
				});
			}
		}
		else if (SortRuleBySkillCurCd > 0)
		{
			int random2 = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(100);
			if (SortRuleBySkillCurCd == 1)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024YsC() != actorSkillBase3._0024YsC())
					{
						if (actorSkillBase2._0024YsC() <= actorSkillBase3._0024YsC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024XsC() - actorSkillBase3._0024XsC()) : (actorSkillBase3._0024XsC() - actorSkillBase2._0024XsC());
				});
			}
			else if (SortRuleBySkillCurCd == 2)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024YsC() != actorSkillBase3._0024YsC())
					{
						if (actorSkillBase2._0024YsC() >= actorSkillBase3._0024YsC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024XsC() - actorSkillBase3._0024XsC()) : (actorSkillBase3._0024XsC() - actorSkillBase2._0024XsC());
				});
			}
		}
		foreach (ActorSkillBase item in )
		{
			if (MaxCount > 0 && num >= MaxCount)
			{
				break;
			}
			if (item._0024XsC() == m_owner._0024jhC() || list.Contains(item._0024XsC()) || !item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024Fr()))
			{
				continue;
			}
			if (Mode == 0)
			{
				if (item._0024YsC() <= 0)
				{
					continue;
				}
			}
			else if (Mode == 2)
			{
				if (item._0024YsC() > 0)
				{
					continue;
				}
			}
			else
			{
				_ = Mode;
				_ = 1;
			}
			ActorSkillBase actorSkillBase = m_owner._0024thC(item._0024XsC());
			if (actorSkillBase != null)
			{
				actorSkillBase._0024ZsC(_0024lkC());
				if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024XsC()))
				{
					((IBattleActorCharCompOwner)m_owner)._0024OsC()._0024zQC(item._0024XsC());
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024XsC());
					List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
					list.AddRange(homologySkillChildIdsByParentId);
				}
			}
			num++;
		}
	}

	public virtual int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
