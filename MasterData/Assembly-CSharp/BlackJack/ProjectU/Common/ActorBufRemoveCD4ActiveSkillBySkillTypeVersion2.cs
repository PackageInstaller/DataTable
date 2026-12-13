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

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		int num = _0024OFC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024AoC() == m_owner._0024NCC() || !item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024gr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024BoC() > 0)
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
					if (item._0024BoC() > 0)
					{
						return true;
					}
				}
				else if (Mode == 2)
				{
					if (item._0024BoC() <= 0)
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

	protected override void _0024LFC()
	{
		if (!this._0024fU())
		{
			return;
		}
		int num = 0;
		List<int> list = new List<int>();
		ShuffleTools._0024wf(((IBattleActorCompOwner)m_owner)._0024tNC(), m_owner._0024JCC().ToList(), out var );
		if (SortRuleBySkillConfCd > 0)
		{
			int random = ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(100);
			if (SortRuleBySkillConfCd == 1)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024hCA() != actorSkillBase3._0024hCA())
					{
						if (actorSkillBase2._0024hCA() <= actorSkillBase3._0024hCA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024AoC() - actorSkillBase3._0024AoC()) : (actorSkillBase3._0024AoC() - actorSkillBase2._0024AoC());
				});
			}
			else if (SortRuleBySkillConfCd == 2)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024hCA() != actorSkillBase3._0024hCA())
					{
						if (actorSkillBase2._0024hCA() >= actorSkillBase3._0024hCA())
						{
							return -1;
						}
						return 1;
					}
					return (random > 50) ? (actorSkillBase2._0024AoC() - actorSkillBase3._0024AoC()) : (actorSkillBase3._0024AoC() - actorSkillBase2._0024AoC());
				});
			}
		}
		else if (SortRuleBySkillCurCd > 0)
		{
			int random2 = ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(100);
			if (SortRuleBySkillCurCd == 1)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024BoC() != actorSkillBase3._0024BoC())
					{
						if (actorSkillBase2._0024BoC() <= actorSkillBase3._0024BoC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024AoC() - actorSkillBase3._0024AoC()) : (actorSkillBase3._0024AoC() - actorSkillBase2._0024AoC());
				});
			}
			else if (SortRuleBySkillCurCd == 2)
			{
				.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase3) =>
				{
					if (actorSkillBase2._0024BoC() != actorSkillBase3._0024BoC())
					{
						if (actorSkillBase2._0024BoC() >= actorSkillBase3._0024BoC())
						{
							return -1;
						}
						return 1;
					}
					return (random2 > 50) ? (actorSkillBase2._0024AoC() - actorSkillBase3._0024AoC()) : (actorSkillBase3._0024AoC() - actorSkillBase2._0024AoC());
				});
			}
		}
		foreach (ActorSkillBase item in )
		{
			if (MaxCount > 0 && num >= MaxCount)
			{
				break;
			}
			if (item._0024AoC() == m_owner._0024NCC() || list.Contains(item._0024AoC()) || !item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024gr()))
			{
				continue;
			}
			if (Mode == 0)
			{
				if (item._0024BoC() <= 0)
				{
					continue;
				}
			}
			else if (Mode == 2)
			{
				if (item._0024BoC() > 0)
				{
					continue;
				}
			}
			else
			{
				_ = Mode;
				_ = 1;
			}
			ActorSkillBase actorSkillBase = m_owner._0024XCC(item._0024AoC());
			if (actorSkillBase != null)
			{
				actorSkillBase._0024CoC(_0024OFC());
				if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024AoC()))
				{
					((IBattleActorCharCompOwner)m_owner)._0024RNC()._0024CMC(item._0024AoC());
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024AoC());
					List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
					list.AddRange(homologySkillChildIdsByParentId);
				}
			}
			num++;
		}
	}

	public virtual int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024gr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
