using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnDeath(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private class ReplaceActorItem
	{
		public int m_weight;

		public int m_charId;

		public int m_teamType;
	}

	[CompilerGenerated]
	private BattleActorChar _0024bj;

	private List<ReplaceActorItem> _0024Bj = new List<ReplaceActorItem>();

	private int _0024cj;

	private int _0024Cj;

	protected bool m_inheritGodDemon;

	protected int m_inheritProperty;

	public BattleActorChar StashedActor
	{
		[CompilerGenerated]
		get
		{
			return _0024bj;
		}
		[CompilerGenerated]
		set
		{
			_0024bj = value;
		}
	}

	protected override void _0024HkC()
	{
		IsBreakWhenOwnerIsDead = false;
		try
		{
			_0024Cj = m_confInfo.FuncParams.get_Item(0);
			int num = _0024kmC();
			int num2 = num;
			while (num + 2 < m_confInfo.FuncParams.Count)
			{
				int num3 = m_confInfo.FuncParams.get_Item(num++);
				int charId = m_confInfo.FuncParams.get_Item(num++);
				int teamType = m_confInfo.FuncParams.get_Item(num++);
				ReplaceActorItem item = new ReplaceActorItem
				{
					m_weight = _0024cj,
					m_charId = charId,
					m_teamType = teamType
				};
				_0024Bj.Add(item);
				_0024cj += num3;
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
			DebugUtility._0024rdb("ActorBufReplaceOnDeath::init fail bufId:{0} exception:{1}", _0024wK(), ex);
		}
	}

	protected override void _0024ikC()
	{
		BattleActorBase  = null;
		m_owner._0024OjC();
		bool flag = false;
		if (StashedActor == null)
		{
			int num = _0024El()._0024Pfd(_0024cj);
			ReplaceActorItem replaceActorItem = null;
			foreach (ReplaceActorItem item in _0024Bj)
			{
				if (num >= item.m_weight)
				{
					replaceActorItem = item;
					break;
				}
			}
			if (replaceActorItem != null)
			{
				BattleGrid[,] array = _0024El()._0024idd();
				Grid2D grid2D = m_owner._0024lFC();
				List<BattleGrid> destGrids = new List<BattleGrid>();
				int num2 = replaceActorItem.m_charId;
				ConfigDataFacilitieInfo facilitieInfo = null;
				if (_0024LmC())
				{
					facilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(replaceActorItem.m_charId);
					if (facilitieInfo == null)
					{
						DebugUtility._0024rdb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail facilitieId:{0}", replaceActorItem.m_charId);
						return;
					}
					num2 = facilitieInfo.CharacterID;
				}
				ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024QCd();
				GridUtility._0024ef(array, grid2D, 1, (BattleGrid battleGrid2) =>
				{
					if (_0024LmC())
					{
						if (BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid2._0024DH(), facilitieInfo, null, map, null, BattleActorSourceType.Summon, m_owner))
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
					Dictionary<PropertiesId, Fix64> _2 = null;
					PropertyUtil._0024Rf(out _2, m_owner, m_inheritProperty);
					Grid2D grid2D2 = destGrids.get_Item(0)._0024DH();
					int _3;
					if (_0024LmC())
					{
						if (!_0024El()._0024efd(replaceActorItem.m_charId, 0, 10000, 7, m_owner._0024FFC(), grid2D2.m_x, grid2D2.m_y, 0, out , out _3, m_owner, m_inheritGodDemon, _2))
						{
							DebugUtility._0024rdb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail errCode:{0}", _3);
						}
						else if ( is BattleActorFacilitie battleActorFacilitie)
						{
							battleActorFacilitie._0024OBA(m_owner);
							int num3 = _0024mmC();
							if (num3 > 1)
							{
								battleActorFacilitie._0024bcA(num3);
							}
						}
					}
					else
					{
						int num4 = ((replaceActorItem.m_teamType == -1) ? ((int)m_owner._0024gFC()) : replaceActorItem.m_teamType);
						int num5 = _0024KmC();
						if (!_0024El()._0024dfd(replaceActorItem.m_charId, _0024lmC(), 10000, num4, num5, grid2D2.m_x, grid2D2.m_y, _2, out , out _3, m_owner, m_inheritGodDemon))
						{
							DebugUtility._0024rdb("ActorBufReplaceOnDeath::OnTriggerAction SummonActor fail errCode:{0}", _3);
						}
						else
						{
							._0024eEC();
						}
					}
				}
			}
		}
		else
		{
			Grid2D loc = m_owner._0024lFC();
			BattleGrid battleGrid = _0024El()._0024tEd(loc);
			if (battleGrid != null)
			{
				BattleActorChar srcActor = battleGrid._0024JH();
				if (srcActor != null && srcActor != StashedActor)
				{
					BattleGrid[,] array2 = _0024El()._0024idd();
					List<BattleGrid> destGrids2 = new List<BattleGrid>();
					GridUtility._0024ef(array2, loc, 1, (BattleGrid battleGrid2) =>
					{
						if (battleGrid2 != null && Grid2D._0024bfb(battleGrid2._0024DH(), loc))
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
						Grid2D grid2D3 = destGrids2.First()._0024DH();
						_0024El()._0024fed(srcActor, grid2D3);
						DebugUtility._0024qdb("ActorBufReplaceOnDeath, move:{0}({1}) from {2} to {3}", srcActor._0024AFC(), srcActor._0024MIC(), loc, grid2D3);
					}
					else
					{
						DebugUtility._0024qdb("ActorBufReplaceOnDeath, failed to find grid for:{0}({1}) at {2}", srcActor._0024AFC(), srcActor._0024MIC(), loc);
					}
				}
			}
			if (Grid2D._0024Bfb(StashedActor._0024lFC(), loc))
			{
				DebugUtility._0024qdb("ActorBufReplaceOnDeath, move stashed actor from:{0} to {1}", StashedActor._0024lFC(), loc);
				StashedActor._0024kFC(loc);
			}
			_0024El()._0024bed(StashedActor);
			int num6 = _0024nmC();
			if (num6 == 2)
			{
				num6 = (StashedActor._0024HFC() ? 1 : 0);
			}
			StashedActor._0024EEC(_0024MmC());
			if (!StashedActor._0024bGC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				StashedActor._0024iEC();
				if (num6 == 0)
				{
					StashedActor._0024zfC(0);
					StashedActor._0024ljC(_1: true);
					flag = true;
				}
			}
			 = StashedActor;
		}
		_0024El()._0024Cab();
		if ( != null)
		{
			_0024El()._0024pab(m_owner, , _0024yr(), _1: true);
		}
		if (StashedActor != null)
		{
			StashedActor._0024TI();
		}
		if (flag)
		{
			._0024aab();
		}
		if ( != null)
		{
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove( as BattleActorChar);
			_0024El()._0024rfd(battleEventOnActorMove);
		}
		_0024El()._0024Lfd();
		_0024El()._0024Cab();
	}

	protected virtual int _0024kmC()
	{
		return 1;
	}

	protected virtual int _0024MmC()
	{
		return -1;
	}

	protected virtual int _0024nmC()
	{
		return 1;
	}

	protected virtual bool _0024LmC()
	{
		return false;
	}

	protected virtual int _0024mmC()
	{
		return 1;
	}

	protected virtual int _0024KmC()
	{
		return 0;
	}

	protected virtual int _0024lmC()
	{
		return m_owner._0024bFC();
	}

	private int _0024yr()
	{
		return _0024Cj;
	}
}
