using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnDeath(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private class ReplaceActorItem
	{
		public int m_weight;

		public int m_charId;

		public int m_teamType;
	}

	[CompilerGenerated]
	private BattleActorChar _0024Bj;

	private List<ReplaceActorItem> _0024cj = new List<ReplaceActorItem>();

	private int _0024Cj;

	private int _0024dj;

	protected bool m_inheritGodDemon;

	protected int m_inheritProperty;

	public BattleActorChar StashedActor
	{
		[CompilerGenerated]
		get
		{
			return _0024Bj;
		}
		[CompilerGenerated]
		set
		{
			_0024Bj = value;
		}
	}

	protected override void _0024flC()
	{
		IsBreakWhenOwnerIsDead = false;
		try
		{
			_0024dj = m_confInfo.FuncParams.get_Item(0);
			int num = _0024HnC();
			int num2 = num;
			while (num + 2 < m_confInfo.FuncParams.Count)
			{
				int num3 = m_confInfo.FuncParams.get_Item(num++);
				int charId = m_confInfo.FuncParams.get_Item(num++);
				int teamType = m_confInfo.FuncParams.get_Item(num++);
				ReplaceActorItem item = new ReplaceActorItem
				{
					m_weight = _0024Cj,
					m_charId = charId,
					m_teamType = teamType
				};
				_0024cj.Add(item);
				_0024Cj += num3;
				num2 += 3;
			}
			if (m_confInfo.FuncParams.Count > num2)
			{
				m_inheritGodDemon = m_confInfo.FuncParams.get_Item(num2) > 0;
			}
			if (m_confInfo.FuncParams.Count > num2 + 1)
			{
				m_inheritProperty = m_confInfo.FuncParams.get_Item(num2 + 1);
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb("ActorBufReplaceOnDeath::init fail bufId:{0} exception:{1}", _0024wK(), ex);
		}
	}

	protected override void _0024FlC()
	{
		BattleActorBase p = null;
		m_owner._0024KkC();
		bool flag = false;
		if (StashedActor == null)
		{
			int num = _0024El()._0024Rgd(_0024Cj);
			ReplaceActorItem replaceActorItem = null;
			foreach (ReplaceActorItem item in _0024cj)
			{
				if (num >= item.m_weight)
				{
					replaceActorItem = item;
					break;
				}
			}
			if (replaceActorItem != null)
			{
				BattleGrid[,] p2 = _0024El()._0024ked();
				Grid2D p3 = m_owner._0024GGC();
				List<BattleGrid> destGrids = new List<BattleGrid>();
				int p4 = replaceActorItem.m_charId;
				ConfigDataFacilitieInfo facilitieInfo = null;
				if (_0024jnC())
				{
					facilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(replaceActorItem.m_charId);
					if (facilitieInfo == null)
					{
						DebugUtility._0024WDb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail facilitieId:{0}", replaceActorItem.m_charId);
						return;
					}
					p4 = facilitieInfo.CharacterID;
				}
				ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4);
				IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024SDd();
				GridUtility._0024ef(p2, p3, 1, (BattleGrid battleGrid2) =>
				{
					if (_0024jnC())
					{
						if (BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid2._0024DH(), facilitieInfo, null, map, null, BattleActorSourceType.Summon, m_owner))
						{
							destGrids.Add(battleGrid2);
							return true;
						}
					}
					else if (battleGrid2 != null && battleGrid2._0024JH() == null && battleGrid2._0024gH(charInfo.MoveType))
					{
						destGrids.Add(battleGrid2);
						return true;
					}
					return false;
				});
				if (destGrids.Any())
				{
					Dictionary<PropertiesId, Fix64> p5 = null;
					PropertyUtil._0024Rf(out p5, m_owner, m_inheritProperty);
					Grid2D grid2D = destGrids.get_Item(0)._0024DH();
					int p6;
					if (_0024jnC())
					{
						if (!_0024El()._0024ggd(replaceActorItem.m_charId, 0, 10000, 7, m_owner._0024bGC(), grid2D.m_x, grid2D.m_y, 0, out p, out p6, m_owner, m_inheritGodDemon, p5))
						{
							DebugUtility._0024WDb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail errCode:{0}", p6);
						}
						else if (p is BattleActorFacilitie battleActorFacilitie)
						{
							battleActorFacilitie._0024TBA(m_owner);
							int num2 = _0024JnC();
							if (num2 > 1)
							{
								battleActorFacilitie._0024gcA(num2);
							}
						}
					}
					else
					{
						int p7 = ((replaceActorItem.m_teamType == -1) ? ((int)m_owner._0024BGC()) : replaceActorItem.m_teamType);
						int p8 = _0024inC();
						if (!_0024El()._0024fgd(replaceActorItem.m_charId, _0024InC(), 10000, p7, p8, grid2D.m_x, grid2D.m_y, p5, out p, out p6, m_owner, m_inheritGodDemon))
						{
							DebugUtility._0024WDb("ActorBufReplaceOnDeath::OnTriggerAction SummonActor fail errCode:{0}", p6);
						}
						else
						{
							p._0024ZfC();
						}
					}
				}
			}
		}
		else
		{
			Grid2D loc = m_owner._0024GGC();
			BattleGrid battleGrid = _0024El()._0024vFd(loc);
			if (battleGrid != null)
			{
				BattleActorChar srcActor = battleGrid._0024JH();
				if (srcActor != null && srcActor != StashedActor)
				{
					BattleGrid[,] p9 = _0024El()._0024ked();
					List<BattleGrid> destGrids2 = new List<BattleGrid>();
					GridUtility._0024ef(p9, loc, 1, (BattleGrid battleGrid2) =>
					{
						if (battleGrid2 != null && Grid2D._0024hFb(battleGrid2._0024DH(), loc))
						{
							return false;
						}
						if (srcActor._0024NI(battleGrid2))
						{
							destGrids2.Add(battleGrid2);
							return true;
						}
						return false;
					});
					if (destGrids2.Any())
					{
						Grid2D grid2D2 = destGrids2.First()._0024DH();
						_0024El()._0024hfd(srcActor, grid2D2);
						DebugUtility._0024VDb("ActorBufReplaceOnDeath, move:{0}({1}) from {2} to {3}", srcActor._0024wgC(), srcActor._0024IJC(), loc, grid2D2);
					}
					else
					{
						DebugUtility._0024VDb("ActorBufReplaceOnDeath, failed to find grid for:{0}({1}) at {2}", srcActor._0024wgC(), srcActor._0024IJC(), loc);
					}
				}
			}
			if (Grid2D._0024HFb(StashedActor._0024GGC(), loc))
			{
				DebugUtility._0024VDb("ActorBufReplaceOnDeath, move stashed actor from:{0} to {1}", StashedActor._0024GGC(), loc);
				StashedActor._0024FGC(loc);
			}
			_0024El()._0024dfd(StashedActor);
			int num3 = _0024KnC();
			if (num3 == 2)
			{
				num3 = (StashedActor._0024dGC() ? 1 : 0);
			}
			StashedActor._0024aFC(_0024knC());
			if (!StashedActor._0024xhC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				StashedActor._0024DFC();
				if (num3 == 0)
				{
					StashedActor._0024UgC(0);
					StashedActor._0024hkC(p1: true);
					flag = true;
				}
			}
			p = StashedActor;
		}
		_0024El()._0024hAb();
		if (p != null)
		{
			_0024El()._0024TAb(m_owner, p, _0024zr(), p5: true);
		}
		if (StashedActor != null)
		{
			StashedActor._0024TI();
		}
		if (flag)
		{
			p._0024EAb(p);
		}
		if (p != null)
		{
			BattleEventOnActorMove p10 = new BattleEventOnActorMove(p as BattleActorChar);
			_0024El()._0024tgd(p10);
		}
		_0024El()._0024Ngd();
		_0024El()._0024hAb();
	}

	protected virtual int _0024HnC()
	{
		return 1;
	}

	protected virtual int _0024knC()
	{
		return -1;
	}

	protected virtual int _0024KnC()
	{
		return 1;
	}

	protected virtual bool _0024jnC()
	{
		return false;
	}

	protected virtual int _0024JnC()
	{
		return 1;
	}

	protected virtual int _0024inC()
	{
		return 0;
	}

	protected virtual int _0024InC()
	{
		return m_owner._0024WgC();
	}

	private int _0024zr()
	{
		return _0024dj;
	}
}
