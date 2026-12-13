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

	protected override void _0024lFC()
	{
		IsBreakWhenOwnerIsDead = false;
		try
		{
			_0024Cj = m_confInfo.FuncParams.get_Item(0);
			int num = _0024NHC();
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
			DebugUtility._0024Pdb("ActorBufReplaceOnDeath::init fail bufId:{0} exception:{1}", _0024wK(), ex);
		}
	}

	protected override void _0024LFC()
	{
		BattleActorBase  = null;
		m_owner._0024SEC();
		bool flag = false;
		if (StashedActor == null)
		{
			int num = _0024El()._0024NAd(_0024cj);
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
				BattleGrid[,] array = _0024El()._0024gYC();
				Grid2D grid2D = m_owner._0024pbC();
				List<BattleGrid> destGrids = new List<BattleGrid>();
				int num2 = replaceActorItem.m_charId;
				ConfigDataFacilitieInfo facilitieInfo = null;
				if (_0024pHC())
				{
					facilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(replaceActorItem.m_charId);
					if (facilitieInfo == null)
					{
						DebugUtility._0024Pdb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail facilitieId:{0}", replaceActorItem.m_charId);
						return;
					}
					num2 = facilitieInfo.CharacterID;
				}
				ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024OyC();
				GridUtility._0024Df(array, grid2D, 1, (BattleGrid battleGrid2) =>
				{
					if (_0024pHC())
					{
						if (BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid2._0024dH(), facilitieInfo, null, map, null, BattleActorSourceType.Summon, m_owner))
						{
							destGrids.Add(battleGrid2);
							return true;
						}
					}
					else if (battleGrid2 != null && battleGrid2._0024jH() == null && battleGrid2._0024FH(charInfo.MoveType))
					{
						destGrids.Add(battleGrid2);
						return true;
					}
					return false;
				});
				if (destGrids.Any())
				{
					Dictionary<PropertiesId, Fix64> _2 = null;
					PropertyUtil._0024rf(out _2, m_owner, m_inheritProperty);
					Grid2D grid2D2 = destGrids.get_Item(0)._0024dH();
					int _3;
					if (_0024pHC())
					{
						if (!_0024El()._0024cAd(replaceActorItem.m_charId, 0, 10000, 7, m_owner._0024JbC(), grid2D2.m_x, grid2D2.m_y, 0, out , out _3, m_owner, m_inheritGodDemon, _2))
						{
							DebugUtility._0024Pdb("ActorBufReplaceOnDeath::OnTriggerAction SummonFacility fail errCode:{0}", _3);
						}
						else if ( is BattleActorFacilitie battleActorFacilitie)
						{
							battleActorFacilitie._0024rBA(m_owner);
							int num3 = _0024PHC();
							if (num3 > 1)
							{
								battleActorFacilitie._0024DcA(num3);
							}
						}
					}
					else
					{
						int num4 = ((replaceActorItem.m_teamType == -1) ? ((int)m_owner._0024kbC()) : replaceActorItem.m_teamType);
						int num5 = _0024oHC();
						if (!_0024El()._0024bAd(replaceActorItem.m_charId, _0024OHC(), 10000, num4, num5, grid2D2.m_x, grid2D2.m_y, _2, out , out _3, m_owner, m_inheritGodDemon))
						{
							DebugUtility._0024Pdb("ActorBufReplaceOnDeath::OnTriggerAction SummonActor fail errCode:{0}", _3);
						}
						else
						{
							._0024IaC();
						}
					}
				}
			}
		}
		else
		{
			Grid2D loc = m_owner._0024pbC();
			BattleGrid battleGrid = _0024El()._0024rad(loc);
			if (battleGrid != null)
			{
				BattleActorChar srcActor = battleGrid._0024jH();
				if (srcActor != null && srcActor != StashedActor)
				{
					BattleGrid[,] array2 = _0024El()._0024gYC();
					List<BattleGrid> destGrids2 = new List<BattleGrid>();
					GridUtility._0024Df(array2, loc, 1, (BattleGrid battleGrid2) =>
					{
						if (battleGrid2 != null && Grid2D._0024ZEb(battleGrid2._0024dH(), loc))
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
						Grid2D grid2D3 = destGrids2.First()._0024dH();
						_0024El()._0024dZC(srcActor, grid2D3);
						DebugUtility._0024Odb("ActorBufReplaceOnDeath, move:{0}({1}) from {2} to {3}", srcActor._0024EbC(), srcActor._0024QeC(), loc, grid2D3);
					}
					else
					{
						DebugUtility._0024Odb("ActorBufReplaceOnDeath, failed to find grid for:{0}({1}) at {2}", srcActor._0024EbC(), srcActor._0024QeC(), loc);
					}
				}
			}
			if (Grid2D._0024afb(StashedActor._0024pbC(), loc))
			{
				DebugUtility._0024Odb("ActorBufReplaceOnDeath, move stashed actor from:{0} to {1}", StashedActor._0024pbC(), loc);
				StashedActor._0024obC(loc);
			}
			_0024El()._0024zzC(StashedActor);
			int num6 = _0024QHC();
			if (num6 == 2)
			{
				num6 = (StashedActor._0024LbC() ? 1 : 0);
			}
			StashedActor._0024jaC(_0024qHC());
			if (!StashedActor._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				StashedActor._0024MaC();
				if (num6 == 0)
				{
					StashedActor._0024dbC(0);
					StashedActor._0024pEC(_1: true);
					flag = true;
				}
			}
			 = StashedActor;
		}
		_0024El()._0024bab();
		if ( != null)
		{
			_0024El()._0024Nab(m_owner, , _0024Yr(), _1: true);
		}
		if (StashedActor != null)
		{
			StashedActor._0024TI();
		}
		if (flag)
		{
			._0024YZA();
		}
		if ( != null)
		{
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove( as BattleActorChar);
			_0024El()._0024pAd(battleEventOnActorMove);
		}
		_0024El()._0024JAd();
		_0024El()._0024bab();
	}

	protected virtual int _0024NHC()
	{
		return 1;
	}

	protected virtual int _0024qHC()
	{
		return -1;
	}

	protected virtual int _0024QHC()
	{
		return 1;
	}

	protected virtual bool _0024pHC()
	{
		return false;
	}

	protected virtual int _0024PHC()
	{
		return 1;
	}

	protected virtual int _0024oHC()
	{
		return 0;
	}

	protected virtual int _0024OHC()
	{
		return m_owner._0024fbC();
	}

	private int _0024Yr()
	{
		return _0024Cj;
	}
}
