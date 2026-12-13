using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class ActorBufTargetFilter
{
	public static int _0024TT(IBattleActorEnv _1, BattleActorChar _1, int _1, int _1, ActorBufBase _1, bool _1 = false)
	{
		int num = 0;
		BattleGrid battleGrid = _1._0024WbC();
		ListUsePool<BattleActorChar> listUsePool = _1._0024LZC()._0024jf(1);
		List<BattleActorChar> _2 = listUsePool;
		try
		{
			_0024UT(_1, battleGrid, _1, ref _2, _1);
			foreach (BattleActorChar item in _2)
			{
				if (_1 == 0 || _0024VT(_1, item, _1, _1))
				{
					num++;
				}
			}
			return num;
		}
		finally
		{
			listUsePool._0024Hf();
		}
	}

	public static List<BattleActorChar> _0024uT(IBattleActorEnv _1, BattleActorChar _1, int _1, int _1, int _1, bool _1, Predicate<BattleActorChar> _1, ActorBufBase _1)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		int num = 0;
		BattleGrid battleGrid = _1._0024WbC();
		List<BattleActorChar> _2 = new List<BattleActorChar>();
		_0024UT(_1, battleGrid, _1, ref _2);
		foreach (BattleActorChar item in _2)
		{
			if ((_1 == 0 || _0024VT(_1, item, _1, _1)) && (_1 || item != _1) && (_1 == null || _1(item)) && !list.Contains(item))
			{
				list.Add(item);
				num++;
			}
		}
		if (_1 != 0)
		{
			int num2 = 0;
			int num3 = 0;
			ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(_1);
			if (configDataActorBufTargetFilterInfo != null)
			{
				num2 = configDataActorBufTargetFilterInfo.SortProp;
				num3 = configDataActorBufTargetFilterInfo.SortOrder;
			}
			if (num2 != 0)
			{
				BattleActorCollector._0024tcb(_1, list, num2, num3);
			}
		}
		if (_1 != -1 && num > _1 && _1 > 0)
		{
			list = list.GetRange(0, _1);
		}
		return list.ConvertAll((BattleActorBase battleActorBase) => battleActorBase as BattleActorChar);
	}

	private static void _0024UT(IBattleActorEnv _1, BattleGrid _1, int _1, ref List<BattleActorChar> _1, bool _1 = false)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_1);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_1)
		{
			list = _1._0024gAd();
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _1._0024NqC())
			{
				_0024vT(item, ref _1);
			}
			if (list.Count <= 0)
			{
				return;
			}
			{
				foreach (BattleActorBase item2 in list)
				{
					_0024vT(item2, ref _1);
				}
				return;
			}
		}
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_1, _1, configDataBufRangeToForm.FormType);
		foreach (BattleGrid grid in listUsePool)
		{
			if (grid == null)
			{
				continue;
			}
			_0024vT(grid._0024jH(), ref _1);
			if (list.Count > 0)
			{
				_0024vT(list.FirstOrDefault((BattleActorBase battleActorBase) => Grid2D._0024ZEb(battleActorBase._0024pbC(), grid._0024dH())), ref _1);
			}
		}
		listUsePool._0024Hf();
	}

	private static void _0024vT(BattleActorBase _1, ref List<BattleActorChar> _1)
	{
		if (_1 is BattleActorChar battleActorChar && !battleActorChar._0024QbC() && !_1.Contains(battleActorChar))
		{
			_1.Add(battleActorChar);
		}
	}

	public static bool _0024VT(BattleActorBase _1, BattleActorBase _1, int _1, ActorBufBase _1, bool _1 = true, BattleActorBase _1 = null)
	{
		ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(_1);
		if (configDataActorBufTargetFilterInfo == null)
		{
			DebugUtility._0024Pdb("Missing filterId:" + _1);
			return false;
		}
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if ((configDataActorBufTargetFilterInfo.SetBufSrcAsFilterSrc == 1) & _1)
		{
			if (_1 != null)
			{
				BattleActorChar battleActorChar = _1._0024bl();
				if (battleActorChar != null)
				{
					return _0024VT(battleActorChar, _1, _1, _1, false);
				}
			}
			else if (_1 != null)
			{
				return _0024VT(_1, _1, _1, null, _1: false, _1);
			}
		}
		if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeList.Count > 0)
		{
			foreach (BufTargetFilterTargetType castTargetFilterType in configDataActorBufTargetFilterInfo.CastTargetFilterTypeList)
			{
				switch (castTargetFilterType)
				{
				case BufTargetFilterTargetType.BufTargetFilterTargetType_Friendly:
					if (!BattleTeamTypeRelationship._0024FyA(_1, _1))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotFriendly:
					if (BattleTeamTypeRelationship._0024FyA(_1, _1))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_MyMaster:
					if (_1.MasterID != _1._0024EbC())
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_MySummons:
					if (_1._0024EbC() != _1.MasterID)
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_AnySummons:
					if (_1.MasterID <= 0)
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_Facilitie:
					if (!(_1 is BattleActorFacilitie battleActorFacilitie))
					{
						return false;
					}
					if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Count > 0 && !configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorFacilitie.FacilitieId))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_GroundBuf:
					if (!(_1 is BattleActorGroundBuf))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_PlayerOrNPC:
				{
					BattleActorPlayer obj = _1 as BattleActorPlayer;
					BattleActorNpc battleActorNpc = _1 as BattleActorNpc;
					if (obj == null && battleActorNpc == null)
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotMyMaster:
					if (_1.MasterID == _1._0024EbC())
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IncludeCharList:
				{
					BattleActorChar battleActorChar4 = _1 as BattleActorChar;
					if (!configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorChar4._0024QeC()))
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotIncludeCharList:
				{
					BattleActorChar battleActorChar3 = _1 as BattleActorChar;
					if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorChar3._0024QeC()))
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IsBehindTarget:
					if (!_0024XT(_1, _1, configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IsInSkillRange:
				{
					BattleActorChar battleActorChar2 = _1 as BattleActorChar;
					if (!_0024yT(_1, battleActorChar2, configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList))
					{
						return false;
					}
					break;
				}
				}
			}
		}
		else if (configDataActorBufTargetFilterInfo.CastTargetFilterType != -1)
		{
			if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 0)
			{
				if (!BattleTeamTypeRelationship._0024FyA(_1, _1))
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 1)
			{
				if (BattleTeamTypeRelationship._0024FyA(_1, _1))
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 3)
			{
				if (_1.MasterID != _1._0024EbC())
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 4)
			{
				if (_1._0024EbC() != _1.MasterID)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 5)
			{
				if (_1.MasterID <= 0)
				{
					return false;
				}
				BattleActorPlayer obj2 = _1 as BattleActorPlayer;
				BattleActorNpc battleActorNpc2 = _1 as BattleActorNpc;
				if (obj2 == null && battleActorNpc2 == null)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 6)
			{
				if (!(_1 is BattleActorFacilitie))
				{
					return false;
				}
				if (_1._0024EbC() != _1.MasterID)
				{
					return false;
				}
			}
		}
		if (!configDataActorBufTargetFilterInfo.IsIncludeSelf && _1 == _1)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Gender.Count > 0 && !configDataActorBufTargetFilterInfo.Gender.Contains(_1._0024HbC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ActorSign.Count > 0 && !configDataActorBufTargetFilterInfo.ActorSign.Contains(_1._0024gbC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Ethnic.Count > 0 && !configDataActorBufTargetFilterInfo.Ethnic.Contains(_1._0024GbC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Career.Count > 0 && !configDataActorBufTargetFilterInfo.Career.Contains(_1._0024ibC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Clique.Count > 0)
		{
			bool flag = false;
			foreach (CliqueType item in _1._0024hbC())
			{
				if (configDataActorBufTargetFilterInfo.Clique.Contains(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.MoveType != 0)
		{
			if (!(_1 is BattleActorChar battleActorChar5))
			{
				return false;
			}
			if (configDataActorBufTargetFilterInfo.MoveType == 1)
			{
				if (!battleActorChar5._0024kI())
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 2)
			{
				if (battleActorChar5._0024jI() != MoveType.MoveType_QingKuang)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 3)
			{
				if (!battleActorChar5._0024kI() && battleActorChar5._0024jI() != MoveType.MoveType_QingKuang)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 4 && battleActorChar5._0024kI())
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.Compare2Target.Count > 0)
		{
			int num = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(0);
			int num2 = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(1);
			int num3 = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(2);
			int num4 = PropertyCompare._0024kf(num, _1, configDataActorBufTargetFilterInfo.Compare2TargetParams);
			int num5 = (int)((long)PropertyCompare._0024kf(num, _1, configDataActorBufTargetFilterInfo.Compare2TargetParams) * (long)num3 / 10000);
			if (!PropertyCompare._0024mf((PropertyCompare.CompareOperator)num2, num4, num5))
			{
				return false;
			}
			if (configDataActorBufTargetFilterInfo.Compare2Target.Count > 3)
			{
				int num6 = (int)((long)PropertyCompare._0024kf(configDataActorBufTargetFilterInfo.Compare2Target.get_Item(3), _1, configDataActorBufTargetFilterInfo.Compare2TargetParams) * (long)num3 / 10000);
				if (!PropertyCompare._0024mf((PropertyCompare.CompareOperator)num2, num4, num6))
				{
					return false;
				}
			}
		}
		if (configDataActorBufTargetFilterInfo.CharPropCompare2Target.Count > 0 && !_0024xT(_1, _1, configDataActorBufTargetFilterInfo))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 0)
		{
			int num7 = configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(0);
			int num8 = configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(1);
			bool flag2 = configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 2 && configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(2) != 0;
			if (!_1._0024HcC(num7, num8, flag2))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnContainsBufCategory.Count > 0)
		{
			int num9 = configDataActorBufTargetFilterInfo.UnContainsBufCategory.get_Item(0);
			int num10 = configDataActorBufTargetFilterInfo.UnContainsBufCategory.get_Item(1);
			bool flag3 = configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 2 && configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(2) != 0;
			if (_1._0024HcC(num9, num10, flag3))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.ContainBufIDAndIsAttachBySelf != 0)
		{
			bool flag4 = false;
			foreach (ActorBufBase item2 in _1._0024uBC())
			{
				if (item2._0024wK() == configDataActorBufTargetFilterInfo.ContainBufIDAndIsAttachBySelf && _1 == item2._0024bl())
				{
					flag4 = true;
					break;
				}
			}
			if (!flag4)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnContainBufIDAndIsAttachBySelf != 0)
		{
			bool flag5 = false;
			foreach (ActorBufBase item3 in _1._0024uBC())
			{
				if (item3._0024wK() == configDataActorBufTargetFilterInfo.UnContainBufIDAndIsAttachBySelf && _1 == item3._0024bl())
				{
					flag5 = true;
					break;
				}
			}
			if (flag5)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.ContainBufID != 0 && _1._0024QBC(configDataActorBufTargetFilterInfo.ContainBufID) == null)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.UnContainBufID != 0 && _1._0024QBC(configDataActorBufTargetFilterInfo.UnContainBufID) != null)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ContainBufIDAndLevel.Count > 0 && !_0024WT(_1, configDataActorBufTargetFilterInfo))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.HpPercent.Count > 0)
		{
			int num11 = configDataActorBufTargetFilterInfo.HpPercent.get_Item(0);
			int hpPercent = _1.GetHpPercent();
			int num12 = configDataActorBufTargetFilterInfo.HpPercent.get_Item(1);
			if (!PropertyCompare._0024mf((PropertyCompare.CompareOperator)num11, hpPercent, num12))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsActionEnd > 0)
		{
			bool flag6 = !_1._0024LbC();
			if (configDataActorBufTargetFilterInfo.IsActionEnd == 1 && !flag6)
			{
				return false;
			}
			if ((configDataActorBufTargetFilterInfo.IsActionEnd == 2) & flag6)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.GroundBuf.Count > 0)
		{
			IBattleActorCompGridCtx battleActorCompGridCtx = ((IBattleActorCompOwner)_1)._0024vNC();
			if (battleActorCompGridCtx == null)
			{
				return false;
			}
			BattleGrid battleGrid = battleActorCompGridCtx._0024WbC();
			if (battleGrid == null)
			{
				return false;
			}
			bool flag7 = false;
			BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024oH();
			if (battleActorGroundBuf != null)
			{
				for (int i = 0; i < configDataActorBufTargetFilterInfo.GroundBuf.Count; i++)
				{
					if (battleActorGroundBuf.Config.ID == configDataActorBufTargetFilterInfo.GroundBuf.get_Item(i))
					{
						flag7 = true;
						break;
					}
				}
			}
			if (!flag7 && battleGrid._0024nH())
			{
				foreach (BattleGrid item4 in battleGrid._0024lH())
				{
					battleActorGroundBuf = item4._0024oH();
					if (battleActorGroundBuf == null)
					{
						continue;
					}
					for (int j = 0; j < configDataActorBufTargetFilterInfo.GroundBuf.Count; j++)
					{
						if (battleActorGroundBuf.Config.ID == configDataActorBufTargetFilterInfo.GroundBuf.get_Item(j))
						{
							flag7 = true;
							break;
						}
					}
					if (flag7)
					{
						break;
					}
				}
			}
			if (!flag7)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnGroundBuf.Count > 0)
		{
			IBattleActorCompGridCtx battleActorCompGridCtx2 = ((IBattleActorCompOwner)_1)._0024vNC();
			if (battleActorCompGridCtx2 != null)
			{
				BattleGrid battleGrid2 = battleActorCompGridCtx2._0024WbC();
				if (battleGrid2 != null)
				{
					BattleActorGroundBuf battleActorGroundBuf2 = battleGrid2._0024oH();
					if (battleActorGroundBuf2 != null)
					{
						for (int k = 0; k < configDataActorBufTargetFilterInfo.UnGroundBuf.Count; k++)
						{
							if (battleActorGroundBuf2.Config.ID == configDataActorBufTargetFilterInfo.UnGroundBuf.get_Item(k))
							{
								return false;
							}
						}
					}
					if (battleGrid2._0024nH())
					{
						foreach (BattleGrid item5 in battleGrid2._0024lH())
						{
							battleActorGroundBuf2 = item5._0024oH();
							if (battleActorGroundBuf2 == null)
							{
								continue;
							}
							for (int l = 0; l < configDataActorBufTargetFilterInfo.UnGroundBuf.Count; l++)
							{
								if (battleActorGroundBuf2.Config.ID == configDataActorBufTargetFilterInfo.UnGroundBuf.get_Item(l))
								{
									return false;
								}
							}
						}
					}
				}
			}
		}
		if (configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.Count > 0)
		{
			int num13 = configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.get_Item(0);
			int num14 = configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.get_Item(1);
			if (!PropertyCompare._0024Lf(num13, _1._0024LCC(), num14))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.Count > 0)
		{
			int num15 = configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.get_Item(0);
			int num16 = configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.get_Item(1);
			if (!PropertyCompare._0024Lf(num15, _1._0024KCC(), num16))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets > 0)
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			ActorSkillBase currentContextSkill = _1._0024OBC().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				list.AddRange(currentContextSkill._0024ZeA());
				bool flag8 = list.Contains(_1);
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets == 1 && !flag8)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets == 2) & flag8)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets == 1)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets > 0)
		{
			List<BattleActorBase> list2 = new List<BattleActorBase>();
			ActorSkillBase currentContextSkill2 = _1._0024OBC().CurrentContextSkill;
			if (currentContextSkill2 != null)
			{
				list2.AddRange(currentContextSkill2._0024dEA());
				bool flag9 = list2.Contains(_1);
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets == 1 && !flag9)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets == 2) & flag9)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets == 1)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect > 0)
		{
			ActorSkillBase currentContextSkill3 = _1._0024OBC().CurrentContextSkill;
			if (currentContextSkill3 != null && currentContextSkill3._0024bEA() != null)
			{
				bool flag10 = currentContextSkill3._0024bEA() == _1;
				bool flag11 = false;
				if (currentContextSkill3._0024BEA() != null)
				{
					flag11 = currentContextSkill3._0024BEA() == _1;
				}
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect == 1)
				{
					if (!flag10 && !flag11)
					{
						return false;
					}
				}
				else if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect == 2 && (flag10 | flag11))
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect == 1)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsActionInitiator > 0)
		{
			BattleActorChar actionInitiator = _1._0024OBC().ActionInitiator;
			if (actionInitiator != null)
			{
				bool flag12 = actionInitiator == _1;
				if (configDataActorBufTargetFilterInfo.IsActionInitiator == 1 && !flag12)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.IsActionInitiator == 2) & flag12)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.IsActionInitiator == 1)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.TargetIsCountlessTiesEndpoint > 0 && configDataActorBufTargetFilterInfo.TargetIsCountlessTiesEndpoint == 1)
		{
			BattleActorChar battleActorChar6 = _1 as BattleActorChar;
			BattleActorChar battleActorChar7 = _1 as BattleActorChar;
			if (battleActorChar6 == null || battleActorChar7 == null)
			{
				return false;
			}
			if (!battleActorChar6._0024jfC())
			{
				return false;
			}
			if (!battleActorChar7._0024JfC())
			{
				return false;
			}
			List<BattleActorChar> list3 = battleActorChar6._0024IfC(battleActorChar6._0024WbC());
			if (list3 == null)
			{
				return false;
			}
			bool flag13 = false;
			foreach (BattleActorChar item6 in list3)
			{
				if (item6 == battleActorChar7)
				{
					flag13 = true;
					break;
				}
			}
			if (!flag13)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack > 0)
		{
			ActorSkillBase currentContextSkill4 = _1._0024OBC().CurrentContextSkill;
			if (currentContextSkill4 != null && currentContextSkill4._0024RCA())
			{
				if (currentContextSkill4._0024boC() == _1)
				{
					return false;
				}
				Grid2D? grid2D = currentContextSkill4._0024PeA();
				if (!grid2D.HasValue)
				{
					return false;
				}
				if (!currentContextSkill4._0024ZeA().Contains(_1) && configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 1)
				{
					return false;
				}
				Grid2D grid2D2 = currentContextSkill4._0024boC()._0024WbC()._0024dH();
				Grid2D grid2D3 = Grid2D._0024Cfb(grid2D2, grid2D.Value);
				bool flag14 = Grid2D._0024Bfb(_1._0024pbC(), _1._0024pbC(), grid2D2, grid2D3);
				if (!flag14 && _1._0024WbC()._0024nH())
				{
					foreach (BattleGrid item7 in _1._0024WbC()._0024lH())
					{
						flag14 = Grid2D._0024Bfb(_1._0024pbC(), item7._0024dH(), grid2D2, grid2D3);
						if (flag14)
						{
							break;
						}
					}
				}
				if (!flag14 && _1._0024WbC()._0024nH())
				{
					foreach (BattleGrid item8 in _1._0024WbC()._0024lH())
					{
						flag14 = Grid2D._0024Bfb(item8._0024dH(), _1._0024pbC(), grid2D2, grid2D3);
						if (flag14)
						{
							break;
						}
					}
				}
				if (configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 1 && !flag14)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 2) & flag14)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 1)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.TargetIsSrcActorOfThisBuff > 0)
		{
			BattleActorBase battleActorBase = ((_1 != null) ? _1._0024bl() : _1);
			if (battleActorBase == null)
			{
				return false;
			}
			bool flag15 = battleActorBase._0024EbC() == _1._0024EbC();
			if (configDataActorBufTargetFilterInfo.TargetIsSrcActorOfThisBuff == 1 && !flag15)
			{
				return false;
			}
			if ((configDataActorBufTargetFilterInfo.TargetIsSrcActorOfThisBuff == 2) & flag15)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsCheckTargetBeAttackDamageFlag && !_0024wT(_1, _1, (DamageFlag)configDataActorBufTargetFilterInfo.TargetBeAttackDamageFlagCond, configDataActorBufTargetFilterInfo.TargetBeAttackDamageSkillSrc))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.SignRestraint != -2)
		{
			ActorSign actorSign = _1._0024gbC();
			ActorSign actorSign2 = _1._0024gbC();
			if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) != configDataActorBufTargetFilterInfo.SignRestraint)
			{
				return false;
			}
		}
		return true;
	}

	private static bool _0024wT(BattleActorBase _1, BattleActorBase _1, DamageFlag _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		FightCtx fightCtx = _1._0024OBC();
		if (fightCtx == null)
		{
			return false;
		}
		if ((_1 & 1) != 0)
		{
			AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
			if (fightCtx.ActiveSkill != null && fightCtx.ActiveSkill._0024boC() == _1 && activeSkillAttackInfo != null)
			{
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024UyA())
				{
					if (item != null)
					{
						DamageInfo damageInfo = item.m_damageInfo;
						if (damageInfo != null && damageInfo.m_destActor == _1 && ((uint)damageInfo.m_damageFlag & (uint)_1) == (uint)_1)
						{
							return true;
						}
					}
				}
			}
		}
		if ((_1 & 2) != 0 && fightCtx.MapPassiveSkillAttackInfos.TryGetValue(_1._0024EbC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item2 in value._0024UyA())
			{
				if (item2 != null)
				{
					DamageInfo damageInfo2 = item2.m_damageInfo;
					if (damageInfo2 != null && damageInfo2.m_destActor == _1 && ((uint)damageInfo2.m_damageFlag & (uint)_1) == (uint)_1)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool _0024WT(BattleActorBase _1, ConfigDataActorBufTargetFilterInfo _1)
	{
		if (_1.ContainBufIDAndLevel.Count < 3)
		{
			DebugUtility._0024Pdb("Invalid ContainBufIDAndLevel, filterId:" + _1.ID);
			return false;
		}
		int num = _1.ContainBufIDAndLevel.get_Item(0);
		int num2 = _1.ContainBufIDAndLevel.get_Item(1);
		int num3 = _1.ContainBufIDAndLevel.get_Item(2);
		foreach (ActorBufBase item in _1._0024uBC())
		{
			if (item._0024wK() == num && PropertyCompare._0024Lf(num2, item._0024xK(), num3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024xT(BattleActorBase _1, BattleActorBase _1, ConfigDataActorBufTargetFilterInfo _1)
	{
		int num = _1.CharPropCompare2Target.get_Item(0);
		int num2 = _1.CharPropCompare2Target.get_Item(1);
		bool flag = false;
		switch (num)
		{
		case 1:
			flag = _1._0024HbC() == _1._0024HbC();
			break;
		case 2:
			flag = _1._0024gbC() == _1._0024gbC();
			break;
		case 3:
			flag = _1._0024GbC() == _1._0024GbC();
			break;
		case 4:
			flag = _1._0024ibC() == _1._0024ibC();
			break;
		case 5:
		{
			bool flag2 = false;
			foreach (CliqueType item in _1._0024hbC())
			{
				if (_1._0024hbC().Contains(item))
				{
					flag2 = true;
					break;
				}
			}
			flag = flag2;
			break;
		}
		default:
			return false;
		}
		return num2 switch
		{
			0 => flag, 
			1 => !flag, 
			_ => false, 
		};
	}

	private static bool _0024XT(BattleActorBase _1, BattleActorBase _1, List<int> _1)
	{
		ActorSkillBase activeSkill = _1._0024OBC().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		Grid2D? grid2D = activeSkill._0024PeA();
		if (!grid2D.HasValue)
		{
			return false;
		}
		bool flag = Grid2D._0024cfb(_1._0024pbC(), _1._0024pbC(), grid2D.Value);
		if (!flag && _1._0024WbC()._0024nH())
		{
			foreach (BattleGrid item2 in _1._0024WbC()._0024lH())
			{
				flag = Grid2D._0024cfb(item2._0024dH(), _1._0024pbC(), grid2D.Value);
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag && _1._0024WbC()._0024nH())
		{
			foreach (BattleGrid item3 in _1._0024WbC()._0024lH())
			{
				flag = Grid2D._0024cfb(_1._0024pbC(), item3._0024dH(), grid2D.Value);
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		if (_1.Count == 0)
		{
			return true;
		}
		int item = Grid2D._0024YEb(_1._0024pbC(), _1._0024pbC());
		return _1.Contains(item);
	}

	private static bool _0024yT(BattleActorBase _1, BattleActorChar _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		ActorSkillBase activeSkill = _1._0024OBC().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		bool flag = false;
		BattleGrid battleGrid = _1._0024WbC();
		List<BattleGrid> list = activeSkill._0024cEA();
		if (_1._0024LI())
		{
			foreach (BattleGrid item in battleGrid._0024lH())
			{
				if (list.Contains(item))
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			flag = list.Contains(battleGrid);
		}
		int num = _1.get_Item(0);
		if ((num == 1) & flag)
		{
			return true;
		}
		if (num == 2 && !flag)
		{
			return true;
		}
		return false;
	}
}
