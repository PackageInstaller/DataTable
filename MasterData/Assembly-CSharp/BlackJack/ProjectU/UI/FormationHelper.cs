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

	public static bool IsFriendAidFunctionOpen(bool _1 = false)
	{
		if (BattleStaticVar.isOnlineBattle || BattleStaticVar.isTeamUpMode || BattleStaticVar.IsReviewBattle)
		{
			return false;
		}
		if (BattleHelper._0024NUb())
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FriendAssist, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendAssistance);
			}
			return false;
		}
		int _3;
		return GameStaticVar.gamePlayer._0024Mfd(out _3);
	}

	public static CharInstanceInfo GetCharInstanceInfo(StaticActor _1)
	{
		return _1?._0024oGD();
	}

	public static int GetBattleAssistId(StaticActor _1)
	{
		if (!_1._0024aFC())
		{
			return 0;
		}
		return _1._0024ZfC().get_Item(0);
	}

	public static bool CheckIsGray(ref List<int> _1, ConfigDataBattleAssistActiveCondInfo _1, out int _1, bool _1 = true)
	{
		_1 = 0;
		if (_1 == null || _1.Count == 0 || _1 == null)
		{
			return true;
		}
		int checkoutId = 0;
		switch (_1.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
			_1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Career == (CareerType)_1.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
			_1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Gender == (ActorGender)_1.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
			_1.ForEach((int num) =>
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).ActorSign == (ActorSign)_1.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter:
			_1.ForEach((int num) =>
			{
				if (num == _1.CondParam1 || CharacterHelper.GetRelationalBasicCharacterId(num) == _1.CondParam1)
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			_1.ForEach((int num) =>
			{
				if (BattleAssistHelper._0024xDb(num))
				{
					checkoutId = num;
				}
			});
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
		{
			ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(_1.CondParam1);
			CheckIsGray(ref _1, configDataBattleAssistActiveCondInfo, out checkoutId, _1: false);
			if (checkoutId == 0)
			{
				configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(_1.CondParam2);
				CheckIsGray(ref _1, configDataBattleAssistActiveCondInfo, out checkoutId, _1: false);
			}
			if (checkoutId == 0)
			{
				configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(_1.CondParam3);
				CheckIsGray(ref _1, configDataBattleAssistActiveCondInfo, out checkoutId, _1: false);
			}
			break;
		}
		}
		_1 = checkoutId;
		if (_1 != 0)
		{
			if (_1)
			{
				_1.Remove(_1);
			}
			return false;
		}
		return true;
	}

	public static void SortFormationActors(List<FormationStaticActor> _1, bool _1, params FormationActorSortType[] _1)
	{
		_1.Sort((FormationStaticActor formationStaticActor, FormationStaticActor formationStaticActor2) =>
		{
			int num = 0;
			if (_1)
			{
				num = CalSortResultByReinforce(formationStaticActor, formationStaticActor2);
			}
			else
			{
				for (int i = 0; i < _1.Length; i++)
				{
					num += CalSortResultByType(formationStaticActor, formationStaticActor2, _1[i]) << _1.Length - i;
				}
			}
			return num;
		});
	}

	public static int CalSortResultByType(FormationStaticActor _1, FormationStaticActor _1, FormationActorSortType _1)
	{
		int value = 0;
		bool flag = _1.CheckByState(FormationStaticActor.State.IsCurChar);
		bool flag2 = _1.CheckByState(FormationStaticActor.State.IsCurChar);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_WuDaoCup)
		{
			if (_1 == FormationActorSortType.ActorFormationNotLocked)
			{
				bool flag3 = !GameStaticVar.playerContext.IsLockedFormationCharId(_1.CharacterId);
				bool flag4 = !GameStaticVar.playerContext.IsLockedFormationCharId(_1.CharacterId);
				if (flag3 != flag4)
				{
					return flag4.CompareTo(flag3);
				}
			}
			bool flag5 = _1.CheckByState(FormationStaticActor.State.IsLeiZhu);
			bool flag6 = _1.CheckByState(FormationStaticActor.State.IsLeiZhu);
			if (flag5 != flag6)
			{
				return flag6.CompareTo(flag5);
			}
		}
		switch (_1)
		{
		case FormationActorSortType.BattlePower:
			value = _1.BattlePower - _1.BattlePower;
			break;
		case FormationActorSortType.Guide:
			if (Singleton<GuideManager>.HasInstance && Singleton<GuideManager>.Instance.isGuiding)
			{
				bool flag9 = Singleton<GuideManager>.Instance.NeedSortActorId(_1.CharacterId);
				bool flag10 = Singleton<GuideManager>.Instance.NeedSortActorId(_1.CharacterId);
				if (flag9 != flag10)
				{
					value = flag10.CompareTo(flag9);
				}
			}
			break;
		case FormationActorSortType.ActorSource:
		{
			int num3 = (int)_1.m_staticActor._0024PGD();
			int value4 = (int)_1.m_staticActor._0024PGD();
			value = -num3.CompareTo(value4);
			break;
		}
		case FormationActorSortType.IsEightDiagramAssistEye:
			if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
			{
				bool flag13 = EightDiagramUtils.IsAssistEyeInBattle(_1.CharacterId);
				bool flag14 = EightDiagramUtils.IsAssistEyeInBattle(_1.CharacterId);
				if (flag13 != flag14)
				{
					value = flag14.CompareTo(flag13);
				}
			}
			break;
		case FormationActorSortType.ActorFormationNotLocked:
		{
			bool flag15 = !GameStaticVar.playerContext.IsLockedFormationCharId(_1.CharacterId);
			bool flag16 = !GameStaticVar.playerContext.IsLockedFormationCharId(_1.CharacterId);
			if (flag15 != flag16)
			{
				value = flag16.CompareTo(flag15);
			}
			break;
		}
		case FormationActorSortType.IsGDLeader:
			if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
			{
				bool flag11 = GameStaticVar.gamePlayer._0024ysd(_1.CharacterId);
				bool flag12 = GameStaticVar.gamePlayer._0024ysd(_1.CharacterId);
				if (flag11 != flag12)
				{
					value = flag12.CompareTo(flag11);
				}
			}
			break;
		case FormationActorSortType.ActorRarity:
		{
			int value2 = (int)_1.m_staticActor._0024IbC();
			value = ((int)_1.m_staticActor._0024IbC()).CompareTo(value2);
			break;
		}
		case FormationActorSortType.ActorRelic:
		{
			bool value5 = BattleHelper._0024qUb(_1.CharacterId);
			value = BattleHelper._0024qUb(_1.CharacterId).CompareTo(value5);
			break;
		}
		case FormationActorSortType.ActorSortOrder:
		{
			ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(_1.CharacterId);
			ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality2 = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(_1.CharacterId);
			int num2 = configDataCharacterPropertyQuality?.Sort ?? int.MaxValue;
			int value3 = configDataCharacterPropertyQuality2?.Sort ?? int.MaxValue;
			value = num2.CompareTo(value3);
			break;
		}
		case FormationActorSortType.IsSpActor:
		{
			int num = GameStaticVar.gamePlayer._0024fgD();
			bool flag7 = GDTribulationMainUtil.IsSPCharacter(num, _1.m_staticActor);
			bool flag8 = GDTribulationMainUtil.IsSPCharacter(num, _1.m_staticActor);
			if (flag7 != flag8)
			{
				value = flag8.CompareTo(flag7);
			}
			break;
		}
		}
		return Mathf.Clamp(value, -1, 1);
	}

	public static int CalSortResultByReinforce(FormationStaticActor _1, FormationStaticActor _1)
	{
		bool flag = _1.m_staticActor._0024ICC().Any();
		bool flag2 = _1.m_staticActor._0024ICC().Any();
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		bool flag3 = _1.m_staticActor._0024hCC();
		bool flag4 = _1.m_staticActor._0024hCC();
		if (flag3 != flag4)
		{
			return flag4.CompareTo(flag3);
		}
		return _1.BattlePower.CompareTo(_1.BattlePower);
	}

	public static bool IsOnlineTeamLeader(ControllerId _1)
	{
		if (BattleHelper._0024iUb() && (_1 == ControllerId.ControllerId_AttackPlayer0 || _1 == ControllerId.ControllerId_DefendPlayer0))
		{
			return true;
		}
		if (BattleStaticVar.isTeamUpMode && _1 == ControllerId.ControllerId_AttackPlayer0)
		{
			return true;
		}
		return false;
	}
}
