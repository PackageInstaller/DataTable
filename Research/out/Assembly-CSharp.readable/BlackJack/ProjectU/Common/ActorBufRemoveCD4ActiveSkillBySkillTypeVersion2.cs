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

	public ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		int num = _0024IlC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024wtC() == m_owner._0024fiC() || !item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024Gr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024xtC() > 0)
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
					if (item._0024xtC() > 0)
					{
						return true;
					}
				}
				else if (Mode == 2)
				{
					if (item._0024xtC() <= 0)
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

	protected override void _0024FlC()
	{
		if (!this._0024gU())
		{
			return;
		}
		int num = 0;
		List<int> list = new List<int>();
		ShuffleTools._0024Wf(((IBattleActorCompOwner)m_owner)._0024OtC(), m_owner._0024biC().ToList(), out var p);
		if (SortRuleBySkillConfCd > 0)
		{
			int random = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(100);
			if (SortRuleBySkillConfCd == 1)
			{
				p.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024JCA() != actorSkillBase3._0024JCA())
					{
						if (actorSkillBase2._0024JCA() <= actorSkillBase3._0024JCA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024wtC() - actorSkillBase3._0024wtC()) : (actorSkillBase3._0024wtC() - actorSkillBase2._0024wtC());
				});
			}
			else if (SortRuleBySkillConfCd == 2)
			{
				p.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024JCA() != actorSkillBase3._0024JCA())
					{
						if (actorSkillBase2._0024JCA() >= actorSkillBase3._0024JCA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024wtC() - actorSkillBase3._0024wtC()) : (actorSkillBase3._0024wtC() - actorSkillBase2._0024wtC());
				});
			}
		}
		else if (SortRuleBySkillCurCd > 0)
		{
			int random2 = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(100);
			if (SortRuleBySkillCurCd == 1)
			{
				p.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024xtC() != actorSkillBase3._0024xtC())
					{
						if (actorSkillBase2._0024xtC() <= actorSkillBase3._0024xtC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024wtC() - actorSkillBase3._0024wtC()) : (actorSkillBase3._0024wtC() - actorSkillBase2._0024wtC());
				});
			}
			else if (SortRuleBySkillCurCd == 2)
			{
				p.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024xtC() != actorSkillBase3._0024xtC())
					{
						if (actorSkillBase2._0024xtC() >= actorSkillBase3._0024xtC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024wtC() - actorSkillBase3._0024wtC()) : (actorSkillBase3._0024wtC() - actorSkillBase2._0024wtC());
				});
			}
		}
		foreach (ActorSkillBase item in p)
		{
			if (MaxCount > 0 && num >= MaxCount)
			{
				break;
			}
			if (item._0024wtC() == m_owner._0024fiC() || list.Contains(item._0024wtC()) || !item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024Gr()))
			{
				continue;
			}
			if (Mode == 0)
			{
				if (item._0024xtC() <= 0)
				{
					continue;
				}
			}
			else if (Mode == 2)
			{
				if (item._0024xtC() > 0)
				{
					continue;
				}
			}
			else
			{
				_ = Mode;
				_ = 1;
			}
			ActorSkillBase actorSkillBase = m_owner._0024piC(item._0024wtC());
			if (actorSkillBase != null)
			{
				actorSkillBase._0024ytC(_0024IlC());
				if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024wtC()))
				{
					((IBattleActorCharCompOwner)m_owner)._0024ntC()._0024XRC(item._0024wtC());
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024wtC());
					List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
					list.AddRange(homologySkillChildIdsByParentId);
				}
			}
			num++;
		}
	}

	public virtual int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Gr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
