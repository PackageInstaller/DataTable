using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class ActorBufTargetFilter
{
	public static int _0024UT(IBattleActorEnv p1, BattleActorChar p2, int p3, int p4, ActorBufBase p5, bool p6 = false)
	{
		int num = 0;
		BattleGrid p7 = p2._0024oGC();
		ListUsePool<BattleActorChar> listUsePool = p1._0024Pfd()._0024Jf(1);
		List<BattleActorChar> p8 = listUsePool;
		try
		{
			_0024VT(p1, p7, p3, ref p8, p6);
			foreach (BattleActorChar item in p8)
			{
				if (p4 == 0 || _0024vx(p2, item, p4, p5))
				{
					num++;
				}
			}
			return num;
		}
		finally
		{
			listUsePool._0024if();
		}
	}

	public static List<BattleActorChar> _0024vT(IBattleActorEnv p1, BattleActorChar p2, int p3, int p4, int p5, bool p6, Predicate<BattleActorChar> p7, ActorBufBase p8, BattleGrid p9 = null, Grid2D? p10 = null)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		int num = 0;
		p9 = p9 ?? p2._0024oGC();
		List<BattleActorChar> p11 = new List<BattleActorChar>();
		_0024VT(p1, p9, p3, ref p11);
		foreach (BattleActorChar item in p11)
		{
			if ((p4 == 0 || _0024vx(p2, item, p4, p8, p5: true, null, p10)) && (p6 || item != p2) && (p7 == null || p7(item)) && !list.Contains(item))
			{
				list.Add(item);
				num++;
			}
		}
		if (p4 != 0)
		{
			int num2 = 0;
			int p12 = 0;
			ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(p4);
			if (configDataActorBufTargetFilterInfo != null)
			{
				num2 = configDataActorBufTargetFilterInfo.SortProp;
				p12 = configDataActorBufTargetFilterInfo.SortOrder;
			}
			if (num2 != 0)
			{
				BattleActorCollector._0024ZCb(p2, list, num2, p12);
			}
		}
		if (p5 != -1 && num > p5 && p5 > 0)
		{
			list = list.GetRange(0, p5);
		}
		return list.ConvertAll((BattleActorBase battleActorBase) => battleActorBase as BattleActorChar);
	}

	private static void _0024VT(IBattleActorEnv p1, BattleGrid p2, int p3, ref List<BattleActorChar> p4, bool p5 = false)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p3);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (p5)
		{
			list = p1._0024kgd();
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in p1._0024QVC())
			{
				_0024wT(item, ref p4);
			}
			if (list.Count <= 0)
			{
				return;
			}
			{
				foreach (BattleActorBase item2 in list)
				{
					_0024wT(item2, ref p4);
				}
				return;
			}
		}
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p1, p2, configDataBufRangeToForm.FormType);
		foreach (BattleGrid grid in listUsePool)
		{
			if (grid == null)
			{
				continue;
			}
			_0024wT(grid._0024JH(), ref p4);
			if (list.Count > 0)
			{
				_0024wT(list.FirstOrDefault((BattleActorBase battleActorBase) => Grid2D._0024hFb(battleActorBase._0024GGC(), grid._0024DH())), ref p4);
			}
		}
		listUsePool._0024if();
	}

	private static void _0024wT(BattleActorBase p1, ref List<BattleActorChar> p2)
	{
		if (p1 is BattleActorChar battleActorChar && !battleActorChar._0024iGC() && !p2.Contains(battleActorChar))
		{
			p2.Add(battleActorChar);
		}
	}

	public static bool _0024vx(BattleActorBase p1, BattleActorBase p2, int p3, ActorBufBase p4, bool p5 = true, BattleActorBase p6 = null, Grid2D? p7 = null, IEnumerable<BattleActorBase> p8 = null)
	{
		ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(p3);
		if (configDataActorBufTargetFilterInfo == null)
		{
			DebugUtility._0024WDb("Missing filterId:" + p3);
			return false;
		}
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if ((configDataActorBufTargetFilterInfo.SetBufSrcAsFilterSrc == 1) & p5)
		{
			if (p4 != null)
			{
				BattleActorChar battleActorChar = p4._0024bl();
				if (battleActorChar != null)
				{
					return _0024vx(battleActorChar, p2, p3, p4, p5: false, null, p7, p8);
				}
			}
			else if (p6 != null)
			{
				return _0024vx(p6, p2, p3, null, p5: false, p6, p7, p8);
			}
		}
		if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeList.Count > 0)
		{
			foreach (BufTargetFilterTargetType castTargetFilterType in configDataActorBufTargetFilterInfo.CastTargetFilterTypeList)
			{
				switch (castTargetFilterType)
				{
				case BufTargetFilterTargetType.BufTargetFilterTargetType_Friendly:
					if (!BattleTeamTypeRelationship._0024bYA(p1, p2))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotFriendly:
					if (BattleTeamTypeRelationship._0024bYA(p1, p2))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_MyMaster:
					if (p1.MasterID != p2._0024wgC())
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_MySummons:
					if (p1._0024wgC() != p2.MasterID)
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_AnySummons:
					if (p2.MasterID <= 0)
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_Facilitie:
					if (!(p2 is BattleActorFacilitie battleActorFacilitie))
					{
						return false;
					}
					if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Count > 0 && !configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorFacilitie.FacilitieId))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_GroundBuf:
					if (!(p2 is BattleActorGroundBuf))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_PlayerOrNPC:
				{
					BattleActorPlayer obj = p2 as BattleActorPlayer;
					BattleActorNpc battleActorNpc = p2 as BattleActorNpc;
					if (obj == null && battleActorNpc == null)
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotMyMaster:
					if (p1.MasterID == p2._0024wgC())
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IncludeCharList:
				{
					BattleActorChar battleActorChar3 = p2 as BattleActorChar;
					if (!configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorChar3._0024IJC()))
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_NotIncludeCharList:
				{
					BattleActorChar battleActorChar2 = p2 as BattleActorChar;
					if (configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList.Contains(battleActorChar2._0024IJC()))
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IsBehindTarget:
					if (!_0024YT(p1, p2, configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList, p7))
					{
						return false;
					}
					break;
				case BufTargetFilterTargetType.BufTargetFilterTargetType_HasDivineWeaponSkill:
				{
					RepeatedField<int> castTargetFilterTypeParamList = configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList;
					if (castTargetFilterTypeParamList.Count > 1 || (castTargetFilterTypeParamList.Count == 1 && castTargetFilterTypeParamList.get_Item(0) != 0 && castTargetFilterTypeParamList.get_Item(0) != 1))
					{
						return false;
					}
					bool flag = castTargetFilterTypeParamList.Count == 1 && castTargetFilterTypeParamList.get_Item(0) == 1;
					if (p2._0024WT() == flag)
					{
						return false;
					}
					break;
				}
				case BufTargetFilterTargetType.BufTargetFilterTargetType_IsInSkillRange:
				{
					BattleActorChar p9 = p2 as BattleActorChar;
					if (!_0024zT(p1, p9, configDataActorBufTargetFilterInfo.CastTargetFilterTypeParamList))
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
				if (!BattleTeamTypeRelationship._0024bYA(p1, p2))
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 1)
			{
				if (BattleTeamTypeRelationship._0024bYA(p1, p2))
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 3)
			{
				if (p1.MasterID != p2._0024wgC())
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 4)
			{
				if (p1._0024wgC() != p2.MasterID)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 5)
			{
				if (p2.MasterID <= 0)
				{
					return false;
				}
				BattleActorPlayer obj2 = p2 as BattleActorPlayer;
				BattleActorNpc battleActorNpc2 = p2 as BattleActorNpc;
				if (obj2 == null && battleActorNpc2 == null)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.CastTargetFilterType == 6)
			{
				if (!(p2 is BattleActorFacilitie))
				{
					return false;
				}
				if (p1._0024wgC() != p2.MasterID)
				{
					return false;
				}
			}
		}
		if (!configDataActorBufTargetFilterInfo.IsIncludeSelf && p1 == p2)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Gender.Count > 0 && !configDataActorBufTargetFilterInfo.Gender.Contains(p2._0024zgC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ActorSign.Count > 0 && !configDataActorBufTargetFilterInfo.ActorSign.Contains(p2._0024XgC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Ethnic.Count > 0 && !configDataActorBufTargetFilterInfo.Ethnic.Contains(p2._0024ygC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Career.Count > 0 && !configDataActorBufTargetFilterInfo.Career.Contains(p2._0024ZgC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.Clique.Count > 0)
		{
			bool flag2 = false;
			foreach (CliqueType item in p2._0024YgC())
			{
				if (configDataActorBufTargetFilterInfo.Clique.Contains(item))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.MoveType != 0)
		{
			if (!(p2 is BattleActorChar battleActorChar4))
			{
				return false;
			}
			if (configDataActorBufTargetFilterInfo.MoveType == 1)
			{
				if (!battleActorChar4._0024kI())
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 2)
			{
				if (battleActorChar4._0024jI() != MoveType.MoveType_QingKuang)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 3)
			{
				if (!battleActorChar4._0024kI() && battleActorChar4._0024jI() != MoveType.MoveType_QingKuang)
				{
					return false;
				}
			}
			else if (configDataActorBufTargetFilterInfo.MoveType == 4 && battleActorChar4._0024kI())
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.Compare2Target.Count > 0)
		{
			int p10 = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(0);
			int p11 = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(1);
			int num = configDataActorBufTargetFilterInfo.Compare2Target.get_Item(2);
			int p12 = PropertyCompare._0024Kf(p10, p1, configDataActorBufTargetFilterInfo.Compare2TargetParams);
			int p13 = (int)((long)PropertyCompare._0024Kf(p10, p2, configDataActorBufTargetFilterInfo.Compare2TargetParams) * (long)num / 10000);
			if (!PropertyCompare._0024Mf((PropertyCompare.CompareOperator)p11, p12, p13))
			{
				return false;
			}
			if (configDataActorBufTargetFilterInfo.Compare2Target.Count > 3)
			{
				int p14 = (int)((long)PropertyCompare._0024Kf(configDataActorBufTargetFilterInfo.Compare2Target.get_Item(3), p2, configDataActorBufTargetFilterInfo.Compare2TargetParams) * (long)num / 10000);
				if (!PropertyCompare._0024Mf((PropertyCompare.CompareOperator)p11, p12, p14))
				{
					return false;
				}
			}
		}
		if (configDataActorBufTargetFilterInfo.CharPropCompare2Target.Count > 0 && !_0024yT(p1, p2, configDataActorBufTargetFilterInfo))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 0)
		{
			int p15 = configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(0);
			int p16 = configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(1);
			bool p17 = configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 2 && configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(2) != 0;
			if (!p2._0024zhC(p15, p16, p17))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnContainsBufCategory.Count > 0)
		{
			int p18 = configDataActorBufTargetFilterInfo.UnContainsBufCategory.get_Item(0);
			int p19 = configDataActorBufTargetFilterInfo.UnContainsBufCategory.get_Item(1);
			bool p20 = configDataActorBufTargetFilterInfo.ContainsBufCategory.Count > 2 && configDataActorBufTargetFilterInfo.ContainsBufCategory.get_Item(2) != 0;
			if (p2._0024zhC(p18, p19, p20))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.ContainBufIDAndIsAttachBySelf != 0)
		{
			bool flag3 = false;
			foreach (ActorBufBase item2 in p2._0024LhC())
			{
				if (item2._0024wK() == configDataActorBufTargetFilterInfo.ContainBufIDAndIsAttachBySelf && p1 == item2._0024bl())
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnContainBufIDAndIsAttachBySelf != 0)
		{
			bool flag4 = false;
			foreach (ActorBufBase item3 in p2._0024LhC())
			{
				if (item3._0024wK() == configDataActorBufTargetFilterInfo.UnContainBufIDAndIsAttachBySelf && p1 == item3._0024bl())
				{
					flag4 = true;
					break;
				}
			}
			if (flag4)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.ContainBufID != 0 && p2._0024ihC(configDataActorBufTargetFilterInfo.ContainBufID) == null)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.UnContainBufID != 0 && p2._0024ihC(configDataActorBufTargetFilterInfo.UnContainBufID) != null)
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.ContainBufIDAndLevel.Count > 0 && !_0024XT(p2, configDataActorBufTargetFilterInfo))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.HpPercent.Count > 0)
		{
			int p21 = configDataActorBufTargetFilterInfo.HpPercent.get_Item(0);
			int hpPercent = p2.GetHpPercent();
			int p22 = configDataActorBufTargetFilterInfo.HpPercent.get_Item(1);
			if (!PropertyCompare._0024Mf((PropertyCompare.CompareOperator)p21, hpPercent, p22))
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsActionEnd > 0)
		{
			bool flag5 = !p2._0024dGC();
			if (configDataActorBufTargetFilterInfo.IsActionEnd == 1 && !flag5)
			{
				return false;
			}
			if ((configDataActorBufTargetFilterInfo.IsActionEnd == 2) & flag5)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.GroundBuf.Count > 0)
		{
			IBattleActorCompGridCtx battleActorCompGridCtx = ((IBattleActorCompOwner)p2)._0024QtC();
			if (battleActorCompGridCtx == null)
			{
				return false;
			}
			BattleGrid battleGrid = battleActorCompGridCtx._0024oGC();
			if (battleGrid == null)
			{
				return false;
			}
			bool flag6 = false;
			BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
			if (battleActorGroundBuf != null)
			{
				for (int i = 0; i < configDataActorBufTargetFilterInfo.GroundBuf.Count; i++)
				{
					if (battleActorGroundBuf.Config.ID == configDataActorBufTargetFilterInfo.GroundBuf.get_Item(i))
					{
						flag6 = true;
						break;
					}
				}
			}
			if (!flag6 && battleGrid._0024NH())
			{
				foreach (BattleGrid item4 in battleGrid._0024LH())
				{
					battleActorGroundBuf = item4._0024OH();
					if (battleActorGroundBuf == null)
					{
						continue;
					}
					for (int j = 0; j < configDataActorBufTargetFilterInfo.GroundBuf.Count; j++)
					{
						if (battleActorGroundBuf.Config.ID == configDataActorBufTargetFilterInfo.GroundBuf.get_Item(j))
						{
							flag6 = true;
							break;
						}
					}
					if (flag6)
					{
						break;
					}
				}
			}
			if (!flag6)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.UnGroundBuf.Count > 0)
		{
			IBattleActorCompGridCtx battleActorCompGridCtx2 = ((IBattleActorCompOwner)p2)._0024QtC();
			if (battleActorCompGridCtx2 != null)
			{
				BattleGrid battleGrid2 = battleActorCompGridCtx2._0024oGC();
				if (battleGrid2 != null)
				{
					BattleActorGroundBuf battleActorGroundBuf2 = battleGrid2._0024OH();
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
					if (battleGrid2._0024NH())
					{
						foreach (BattleGrid item5 in battleGrid2._0024LH())
						{
							battleActorGroundBuf2 = item5._0024OH();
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
		if (configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.Count > 0 && !PropertyCompare._0024mf(configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.get_Item(0), p3: configDataActorBufTargetFilterInfo.SumNumberOfSkillNotInCD.get_Item(1), p2: p2._0024diC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.Count > 0 && !PropertyCompare._0024mf(configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.get_Item(0), p3: configDataActorBufTargetFilterInfo.SumNumberOfSkillInCD.get_Item(1), p2: p2._0024ciC()))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets > 0)
		{
			ActorSkillBase actorSkillBase = ((p8 == null) ? p1._0024ghC().CurrentContextSkill : null);
			if (p8 != null || actorSkillBase != null)
			{
				bool flag7 = p8?.Contains(p2) ?? actorSkillBase._0024cEA().Contains(p2);
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets == 1 && !flag7)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.InCurrentContextSkillAffectTargets == 2) & flag7)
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
			List<BattleActorBase> list = new List<BattleActorBase>();
			ActorSkillBase currentContextSkill = p1._0024ghC().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				list.AddRange(currentContextSkill._0024FEA());
				bool flag8 = list.Contains(p2);
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets == 1 && !flag8)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.InCurrentContextSkillExtraLogicAffectTargets == 2) & flag8)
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
			ActorSkillBase currentContextSkill2 = p1._0024ghC().CurrentContextSkill;
			if (currentContextSkill2 != null && currentContextSkill2._0024DEA() != null)
			{
				bool flag9 = currentContextSkill2._0024DEA() == p2;
				bool flag10 = false;
				if (currentContextSkill2._0024eEA() != null)
				{
					flag10 = currentContextSkill2._0024eEA() == p2;
				}
				if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect == 1)
				{
					if (!flag9 && !flag10)
					{
						return false;
					}
				}
				else if (configDataActorBufTargetFilterInfo.InCurrentContextSkillGridSelect == 2 && (flag9 | flag10))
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
			BattleActorChar actionInitiator = p1._0024ghC().ActionInitiator;
			if (actionInitiator != null)
			{
				bool flag11 = actionInitiator == p2;
				if (configDataActorBufTargetFilterInfo.IsActionInitiator == 1 && !flag11)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.IsActionInitiator == 2) & flag11)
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
			BattleActorChar battleActorChar5 = p1 as BattleActorChar;
			BattleActorChar battleActorChar6 = p2 as BattleActorChar;
			if (battleActorChar5 == null || battleActorChar6 == null)
			{
				return false;
			}
			if (!battleActorChar5._0024dKC())
			{
				return false;
			}
			if (!battleActorChar6._0024DKC())
			{
				return false;
			}
			List<BattleActorChar> list2 = battleActorChar5._0024CKC(battleActorChar5._0024oGC());
			if (list2 == null)
			{
				return false;
			}
			bool flag12 = false;
			foreach (BattleActorChar item6 in list2)
			{
				if (item6 == battleActorChar6)
				{
					flag12 = true;
					break;
				}
			}
			if (!flag12)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack > 0)
		{
			ActorSkillBase currentContextSkill3 = p1._0024ghC().CurrentContextSkill;
			if (currentContextSkill3 != null && currentContextSkill3._0024uCA())
			{
				if (currentContextSkill3._0024WtC() == p1)
				{
					return false;
				}
				Grid2D? grid2D = currentContextSkill3._0024seA();
				if (!grid2D.HasValue)
				{
					return false;
				}
				if (!currentContextSkill3._0024cEA().Contains(p1) && configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 1)
				{
					return false;
				}
				Grid2D grid2D2 = currentContextSkill3._0024WtC()._0024oGC()._0024DH();
				Grid2D p23 = Grid2D._0024kFb(grid2D2, grid2D.Value);
				bool flag13 = Grid2D._0024jFb(p1._0024GGC(), p2._0024GGC(), grid2D2, p23);
				if (!flag13 && p2._0024oGC()._0024NH())
				{
					foreach (BattleGrid item7 in p2._0024oGC()._0024LH())
					{
						flag13 = Grid2D._0024jFb(p1._0024GGC(), item7._0024DH(), grid2D2, p23);
						if (flag13)
						{
							break;
						}
					}
				}
				if (!flag13 && p1._0024oGC()._0024NH())
				{
					foreach (BattleGrid item8 in p1._0024oGC()._0024LH())
					{
						flag13 = Grid2D._0024jFb(item8._0024DH(), p2._0024GGC(), grid2D2, p23);
						if (flag13)
						{
							break;
						}
					}
				}
				if (configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 1 && !flag13)
				{
					return false;
				}
				if ((configDataActorBufTargetFilterInfo.IsBehindMeWhenDirectionSkillAttack == 2) & flag13)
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
			BattleActorBase battleActorBase = ((p4 != null) ? p4._0024bl() : p6);
			if (battleActorBase == null)
			{
				return false;
			}
			bool flag14 = battleActorBase._0024wgC() == p2._0024wgC();
			if (configDataActorBufTargetFilterInfo.TargetIsSrcActorOfThisBuff == 1 && !flag14)
			{
				return false;
			}
			if ((configDataActorBufTargetFilterInfo.TargetIsSrcActorOfThisBuff == 2) & flag14)
			{
				return false;
			}
		}
		if (configDataActorBufTargetFilterInfo.IsCheckTargetBeAttackDamageFlag && !_0024xT(p1, p2, (DamageFlag)configDataActorBufTargetFilterInfo.TargetBeAttackDamageFlagCond, configDataActorBufTargetFilterInfo.TargetBeAttackDamageSkillSrc))
		{
			return false;
		}
		if (configDataActorBufTargetFilterInfo.SignRestraint != -2)
		{
			ActorSign p24 = p1._0024XgC();
			ActorSign p25 = p2._0024XgC();
			if (ActorSignMultHelper.GetActorSignRestraint(p24, p25) != configDataActorBufTargetFilterInfo.SignRestraint)
			{
				return false;
			}
		}
		return true;
	}

	private static bool _0024xT(BattleActorBase p1, BattleActorBase p2, DamageFlag p3, int p4)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == null)
		{
			return false;
		}
		FightCtx fightCtx = p2._0024ghC();
		if (fightCtx == null)
		{
			return false;
		}
		if ((p4 & 1) != 0)
		{
			AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
			if (fightCtx.ActiveSkill != null && fightCtx.ActiveSkill._0024WtC() == p1 && activeSkillAttackInfo != null)
			{
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
				{
					if (item != null)
					{
						DamageInfo damageInfo = item.m_damageInfo;
						if (damageInfo != null && damageInfo.m_destActor == p2 && ((uint)damageInfo.m_damageFlag & (uint)p3) == (uint)p3)
						{
							return true;
						}
					}
				}
			}
		}
		if ((p4 & 2) != 0 && fightCtx.MapPassiveSkillAttackInfos.TryGetValue(p1._0024wgC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item2 in value._0024qYA())
			{
				if (item2 != null)
				{
					DamageInfo damageInfo2 = item2.m_damageInfo;
					if (damageInfo2 != null && damageInfo2.m_destActor == p2 && ((uint)damageInfo2.m_damageFlag & (uint)p3) == (uint)p3)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool _0024XT(BattleActorBase p1, ConfigDataActorBufTargetFilterInfo p2)
	{
		if (p2.ContainBufIDAndLevel.Count < 3)
		{
			DebugUtility._0024WDb("Invalid ContainBufIDAndLevel, filterId:" + p2.ID);
			return false;
		}
		int num = p2.ContainBufIDAndLevel.get_Item(0);
		int p3 = p2.ContainBufIDAndLevel.get_Item(1);
		int p4 = p2.ContainBufIDAndLevel.get_Item(2);
		foreach (ActorBufBase item in p1._0024LhC())
		{
			if (item._0024wK() == num && PropertyCompare._0024mf(p3, item._0024xK(), p4))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024yT(BattleActorBase p1, BattleActorBase p2, ConfigDataActorBufTargetFilterInfo p3)
	{
		int num = p3.CharPropCompare2Target.get_Item(0);
		int num2 = p3.CharPropCompare2Target.get_Item(1);
		bool flag = false;
		switch (num)
		{
		case 1:
			flag = p1._0024zgC() == p2._0024zgC();
			break;
		case 2:
			flag = p1._0024XgC() == p2._0024XgC();
			break;
		case 3:
			flag = p1._0024ygC() == p2._0024ygC();
			break;
		case 4:
			flag = p1._0024ZgC() == p2._0024ZgC();
			break;
		case 5:
		{
			bool flag2 = false;
			foreach (CliqueType item in p2._0024YgC())
			{
				if (p1._0024YgC().Contains(item))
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

	private static bool _0024YT(BattleActorBase p1, BattleActorBase p2, List<int> p3, Grid2D? p4)
	{
		Grid2D? grid2D = p4;
		if (!grid2D.HasValue)
		{
			ActorSkillBase activeSkill = p1._0024ghC().ActiveSkill;
			if (activeSkill == null)
			{
				return false;
			}
			grid2D = activeSkill._0024seA();
		}
		if (!grid2D.HasValue)
		{
			return false;
		}
		bool flag = Grid2D._0024JFb(p2._0024GGC(), p1._0024GGC(), grid2D.Value);
		if (!flag && p2._0024oGC()._0024NH())
		{
			foreach (BattleGrid item2 in p2._0024oGC()._0024LH())
			{
				flag = Grid2D._0024JFb(item2._0024DH(), p1._0024GGC(), grid2D.Value);
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag && p1._0024oGC()._0024NH())
		{
			foreach (BattleGrid item3 in p1._0024oGC()._0024LH())
			{
				flag = Grid2D._0024JFb(p2._0024GGC(), item3._0024DH(), grid2D.Value);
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
		if (p3.Count == 0)
		{
			return true;
		}
		int item = Grid2D._0024gFb(p1._0024GGC(), p2._0024GGC());
		return p3.Contains(item);
	}

	private static bool _0024zT(BattleActorBase p1, BattleActorChar p2, List<int> p3)
	{
		if (p3.Count == 0)
		{
			return false;
		}
		ActorSkillBase activeSkill = p1._0024ghC().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		bool flag = false;
		BattleGrid battleGrid = p2._0024oGC();
		List<BattleGrid> list = activeSkill._0024EEA();
		if (p2._0024LI())
		{
			foreach (BattleGrid item in battleGrid._0024LH())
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
		int num = p3.get_Item(0);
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
