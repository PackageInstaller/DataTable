using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FormationHelper
{
	public const ControllerId OnlineTeamLeaderControllerId = ControllerId.ControllerId_AttackPlayer0;

	public static bool IsFriendAidFunctionOpen(bool p1 = false)
	{
		if (BattleStaticVar.isOnlineBattle || BattleStaticVar.isTeamUpMode || BattleStaticVar.IsReviewBattle)
		{
			return false;
		}
		if (BattleHelper._0024Zvb())
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FriendAssist, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendAssistance);
			}
			return false;
		}
		int p3;
		return GameStaticVar.gamePlayer._0024QKd(out p3);
	}

	public static CharInstanceInfo GetCharInstanceInfo(StaticActor p1)
	{
		return p1?._0024OMD();
	}

	public static int GetBattleAssistId(StaticActor p1)
	{
		if (!p1._0024uKC())
		{
			return 0;
		}
		return p1._0024TKC().get_Item(0);
	}

	public static bool CheckIsGray(ref List<int> p1, ConfigDataBattleAssistActiveCondInfo p2, out int p3, bool p4 = true)
	{
		p3 = 0;
		if (p1 == null || p1.Count == 0 || p2 == null)
		{
			return true;
		}
		int checkoutId = 0;
		switch (p2.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
			p1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Career == (CareerType)p2.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
			p1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Gender == (ActorGender)p2.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
			p1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).ActorSign == (ActorSign)p2.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter:
			p1.ForEach((int num) =>
			{
				if (num == p2.CondParam1 || CharacterHelper.GetRelationalBasicCharacterId(num) == p2.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			p1.ForEach((int num) =>
			{
				if (BattleAssistHelper._0024eEb(num))
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
		{
			ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(p2.CondParam1);
			CheckIsGray(ref p1, configDataBattleAssistActiveCondInfo, out checkoutId, p4: false);
			if (checkoutId == 0)
			{
				configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(p2.CondParam2);
				CheckIsGray(ref p1, configDataBattleAssistActiveCondInfo, out checkoutId, p4: false);
			}
			if (checkoutId == 0)
			{
				configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(p2.CondParam3);
				CheckIsGray(ref p1, configDataBattleAssistActiveCondInfo, out checkoutId, p4: false);
			}
			break;
		}
		}
		p3 = checkoutId;
		if (p3 != 0)
		{
			if (p4)
			{
				p1.Remove(p3);
			}
			return false;
		}
		return true;
	}

	public static void SortFormationActors(List<FormationStaticActor> p1, bool p2, params FormationActorSortType[] p3)
	{
		p1.Sort((FormationStaticActor p4, FormationStaticActor p5) =>
		{
			int num = 0;
			if (p2)
			{
				num = CalSortResultByReinforce(p4, p5);
			}
			else
			{
				for (int i = 0; i < p3.Length; i++)
				{
					num += CalSortResultByType(p4, p5, p3[i]) << p3.Length - i;
				}
			}
			return num;
		});
	}

	public static int CalSortResultByType(FormationStaticActor p1, FormationStaticActor p2, FormationActorSortType p3)
	{
		int value = 0;
		bool flag = p1.CheckByState(FormationStaticActor.State.IsCurChar);
		bool flag2 = p2.CheckByState(FormationStaticActor.State.IsCurChar);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_WuDaoCup)
		{
			if (p3 == FormationActorSortType.ActorFormationNotLocked)
			{
				bool flag3 = !GameStaticVar.playerContext.IsLockedFormationCharId(p1.CharacterId);
				bool flag4 = !GameStaticVar.playerContext.IsLockedFormationCharId(p2.CharacterId);
				if (flag3 != flag4)
				{
					return flag4.CompareTo(flag3);
				}
			}
			bool flag5 = p1.CheckByState(FormationStaticActor.State.IsLeiZhu);
			bool flag6 = p2.CheckByState(FormationStaticActor.State.IsLeiZhu);
			if (flag5 != flag6)
			{
				return flag6.CompareTo(flag5);
			}
		}
		switch (p3)
		{
		case FormationActorSortType.BattlePower:
			value = p2.BattlePower - p1.BattlePower;
			break;
		case FormationActorSortType.Guide:
			if (Singleton<GuideManager>.HasInstance && Singleton<GuideManager>.Instance.isGuiding)
			{
				bool flag9 = Singleton<GuideManager>.Instance.NeedSortActorId(p1.CharacterId);
				bool flag10 = Singleton<GuideManager>.Instance.NeedSortActorId(p2.CharacterId);
				if (flag9 != flag10)
				{
					value = flag10.CompareTo(flag9);
				}
			}
			break;
		case FormationActorSortType.ActorSource:
		{
			int num2 = (int)p1.m_staticActor._0024qMD();
			int value4 = (int)p2.m_staticActor._0024qMD();
			value = -num2.CompareTo(value4);
			break;
		}
		case FormationActorSortType.IsEightDiagramAssistEye:
			if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
			{
				bool flag13 = EightDiagramUtils.IsAssistEyeInBattle(p1.CharacterId);
				bool flag14 = EightDiagramUtils.IsAssistEyeInBattle(p2.CharacterId);
				if (flag13 != flag14)
				{
					value = flag14.CompareTo(flag13);
				}
			}
			break;
		case FormationActorSortType.ActorFormationNotLocked:
		{
			bool flag15 = !GameStaticVar.playerContext.IsLockedFormationCharId(p1.CharacterId);
			bool flag16 = !GameStaticVar.playerContext.IsLockedFormationCharId(p2.CharacterId);
			if (flag15 != flag16)
			{
				value = flag16.CompareTo(flag15);
			}
			break;
		}
		case FormationActorSortType.IsGDLeader:
			if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
			{
				bool flag11 = GameStaticVar.gamePlayer._0024eyd(p1.CharacterId);
				bool flag12 = GameStaticVar.gamePlayer._0024eyd(p2.CharacterId);
				if (flag11 != flag12)
				{
					value = flag12.CompareTo(flag11);
				}
			}
			break;
		case FormationActorSortType.ActorRarity:
		{
			int value2 = (int)p1.m_staticActor._0024aGC();
			value = ((int)p2.m_staticActor._0024aGC()).CompareTo(value2);
			break;
		}
		case FormationActorSortType.ActorRelic:
		{
			bool value5 = BattleHelper._0024cVb(p1.CharacterId);
			value = BattleHelper._0024cVb(p2.CharacterId).CompareTo(value5);
			break;
		}
		case FormationActorSortType.ActorSortOrder:
		{
			ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(p1.CharacterId);
			ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality2 = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(p2.CharacterId);
			int num = configDataCharacterPropertyQuality?.Sort ?? int.MaxValue;
			int value3 = configDataCharacterPropertyQuality2?.Sort ?? int.MaxValue;
			value = num.CompareTo(value3);
			break;
		}
		case FormationActorSortType.IsSpActor:
		{
			int p4 = GameStaticVar.gamePlayer._0024FmD();
			bool flag7 = GDTribulationMainUtil.IsSPCharacter(p4, p1.m_staticActor);
			bool flag8 = GDTribulationMainUtil.IsSPCharacter(p4, p2.m_staticActor);
			if (flag7 != flag8)
			{
				value = flag8.CompareTo(flag7);
			}
			break;
		}
		}
		return Mathf.Clamp(value, -1, 1);
	}

	public static int CalSortResultByReinforce(FormationStaticActor p1, FormationStaticActor p2)
	{
		bool flag = p1.m_staticActor._0024aiC().Any();
		bool flag2 = p2.m_staticActor._0024aiC().Any();
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		bool flag3 = p1.m_staticActor._0024YHC();
		bool flag4 = p2.m_staticActor._0024YHC();
		if (flag3 != flag4)
		{
			return flag4.CompareTo(flag3);
		}
		return p2.BattlePower.CompareTo(p1.BattlePower);
	}

	public static bool IsOnlineTeamLeader(ControllerId p1)
	{
		if (BattleHelper._0024uvb() && (p1 == ControllerId.ControllerId_AttackPlayer0 || p1 == ControllerId.ControllerId_DefendPlayer0))
		{
			return true;
		}
		if (BattleStaticVar.isTeamUpMode && p1 == ControllerId.ControllerId_AttackPlayer0)
		{
			return true;
		}
		return false;
	}
}
