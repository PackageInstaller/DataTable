using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class SouShenUIUtility
{
	public const int DefaultAreaId = 10;

	private static readonly HashSet<string> EventProcessBlockSet = new HashSet<string>();

	public static int LastEnterOrDefaultAreaId
	{
		get
		{
			int lastEnterAreaId = Singleton<SouShenLocalDataManager>.Instance.LastEnterAreaId;
			if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(lastEnterAreaId) == null)
			{
				return 10;
			}
			return lastEnterAreaId;
		}
	}

	public static event Action EventOnProcessBlockClear;

	public static event Action EventOnProcessBlock;

	public static void AddEventProcessBlock(string p1)
	{
		if (!EventProcessBlockSet.Contains(p1))
		{
			EventProcessBlockSet.Add(p1);
			Debug.Log("SouShenUIUtility.AddEventProcessBlock: " + p1);
			if (EventProcessBlockSet.Count == 1 && EventOnProcessBlock != null)
			{
				Debug.Log("SouShenUIUtility EventOnProcessBlock.Invoke");
				EventOnProcessBlock();
			}
		}
	}

	public static void RemoveEventProcessBlock(string p1)
	{
		if (EventProcessBlockSet.Contains(p1))
		{
			EventProcessBlockSet.Remove(p1);
			Debug.Log("SouShenUIUtility.RemoveEventProcessBlock: " + p1);
			if (EventProcessBlockSet.Count == 0 && EventOnProcessBlockClear != null)
			{
				Debug.Log("SouShenUIUtility EventOnProcessBlockClear.Invoke");
				EventOnProcessBlockClear();
			}
		}
	}

	public static bool HaveProcessBlock()
	{
		return EventProcessBlockSet.Count > 0;
	}

	public static void ClearProcessBlock()
	{
		EventProcessBlockSet.Clear();
	}

	public static bool IsSouShenActivityOpen(bool p1 = false)
	{
		bool result = true;
		if (!IsSouShenOpen(p1))
		{
			result = false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_ManHuang);
		if (activityInfo == null || activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static bool IsSouShenOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShen, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShen);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SouShen, p2: false))
		{
			result = false;
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		MentorVolumeUITask.UpdateRedPoint();
		HallUtils.UpdateRedPoint();
		TravelMissionUITask.UpdateRedPoint();
	}

	public static void EnterLastSouMap(UIIntent p1, Action p2)
	{
		int areaId = LastEnterOrDefaultAreaId;
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(areaId);
		if (configDataSouShenExploreAreaInfo != null)
		{
			ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataSouShenExploreAreaInfo.CutInVideoID);
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SouShenMapUITask.StartUITask(p1, areaId, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void EnterSouShenMap(UIIntent p1, Action p2)
	{
		int areaId = LastEnterOrDefaultAreaId;
		ConfigDataSouShenExploreAreaInfo areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(areaId);
		Action normalEnterAction = () =>
		{
			if (!Singleton<SouShenLocalDataManager>.Instance.InHall)
			{
				SouShenMapUITask.StartUITask(p1, areaId, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
					if (p2 != null)
					{
						p2();
					}
				});
			}
			else
			{
				HallUITask.StartMapTask(p1, p2);
			}
		};
		Action firstEnterAction = () =>
		{
			if (!HasAreaFirstEventPass(areaId))
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(areaId);
				ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(configDataSouShenExploreAreaInfo.FirstEventId);
				if (configDataSouShenExploreEventInfo != null)
				{
					StartEventBattle(configDataSouShenExploreEventInfo, () =>
					{
						normalEnterAction();
					});
					return;
				}
			}
			normalEnterAction();
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ConfigDataCutInVideo configDataCutInVideo = ((areaConfig != null) ? ConfigDataLoader.Instance.GetConfigDataCutInVideo(areaConfig.CutInVideoID) : null);
			if (!HasAreaFirstEventPass(areaId) && configDataCutInVideo != null)
			{
				YunShanBigMapUIUtil.PlayPv(configDataCutInVideo.ID, firstEnterAction);
			}
			else
			{
				firstEnterAction();
			}
		});
	}

	public static bool HasAreaAnyEventPass(int p1)
	{
		foreach (ConfigDataSouShenExploreEventInfo item in ConfigDataLoader.Instance.GetAllConfigDataSouShenExploreEventInfoEx())
		{
			if (item.Area == p1 && CheckEventFinished(item.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAreaFirstEventPass(int p1)
	{
		return CheckEventFinished(ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(p1).FirstEventId);
	}

	public static float Distance(Vector3 p1, Vector3 p2)
	{
		p1.y = 0f;
		p2.y = 0f;
		return Vector3.Distance(p1, p2);
	}

	public static bool CheckEventFinished(int p1)
	{
		if (p1 != 0)
		{
			return GameStaticVar.gamePlayer._0024vFe(p1);
		}
		return true;
	}

	public static void StartSouShenBattle(int p1, Action p2 = null)
	{
		BattleCardGameHelper.StartSouShenBattleHappening(GameStaticVar.gamePlayer._0024kKd(), p1, null, p2);
	}

	public static void StartEventBattle(ConfigDataSouShenExploreEventInfo p1, Action p2 = null)
	{
		new SouShenEventStartBattleNetTask(p1.ID).Send((SouShenEventStartBattleNetTask souShenEventStartBattleNetTask) =>
		{
			if (souShenEventStartBattleNetTask.Result == 0)
			{
				ConfigDataDialogueInfo p3 = ((p1.DialogBeforeId > 0) ? ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogBeforeId) : null);
				int p4 = ((CurrentIsNight() && p1.Param2 > 0) ? p1.Param2 : p1.Param1);
				BattleCardGameHelper.StartSouShenBattleHappening(GameStaticVar.gamePlayer._0024kKd(), p4, p3, () =>
				{
					CancelBattle();
					if (CommonUITask.Instance != null)
					{
						p2();
					}
				});
			}
			else
			{
				CancelBattle();
				if (CommonUITask.Instance != null)
				{
					p2();
				}
			}
		});
	}

	public static void CancelBattle()
	{
		GameStaticVar.playerContext.SendBattleCancelReq();
	}

	public static bool CurrentIsNight()
	{
		return GameStaticVar.gamePlayer._0024dFe()?.DayPeriod.IsNight() ?? false;
	}

	public static bool IsNight(this SouShenDayPeriod p1)
	{
		if (p1 != SouShenDayPeriod.SouShenDayPeriod_Evening)
		{
			return p1 == SouShenDayPeriod.SouShenDayPeriod_MidNight;
		}
		return true;
	}

	public static Dictionary<int, int> GetOverflowCardDic()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SouShenMonsterCard item in GameStaticVar.gamePlayer._0024tcD())
		{
			int num = item._0024sdD() - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num > 0)
			{
				dictionary.set_Item(item.ID, num);
			}
		}
		foreach (SouShenSpellCard item2 in GameStaticVar.gamePlayer._0024ucD())
		{
			int num2 = item2._0024sdD() - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num2 > 0)
			{
				dictionary.set_Item(item2.ID, num2);
			}
		}
		return dictionary;
	}

	public static GameObject InstantiateByPath(string p1, Transform p2)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, p2);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localScale = Vector3.one;
		Util.RemoveCloneFromGameObjectName(gameObject2);
		return gameObject2;
	}

	public static GameObject InstantiateFromPool(string p1, Transform p2)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (gameObject == null)
		{
			return null;
		}
		Transform transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(p1, gameObject.transform, p2, CharResType.SouShenCharacter);
		if (transform == null)
		{
			return null;
		}
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		Util.RemoveCloneFromGameObjectName(transform.gameObject);
		return transform.gameObject;
	}

	public static void DestroyToPool(GameObject p1)
	{
		if (!(p1 == null))
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(p1.transform);
		}
	}

	public static bool ResetEventRandomValue(int p1)
	{
		if (Singleton<SouShenLocalDataManager>.Instance.GetRandomValueByEventId(p1, out var p2, out var p3))
		{
			Singleton<SouShenLocalDataManager>.Instance.SaveRandomValueByEventId(p1, p2, p3 + UnityEngine.Random.Range(1, p2));
			Singleton<SouShenLocalDataManager>.Instance.FlushSave();
			return true;
		}
		return false;
	}

	public static void ShowSkillDescByInfoTool(int p1, Text p2, Text p3, Text p4, Text p5, GameObject p6, GameObject p7, GameObject p8, GameObject p9)
	{
		p6.SetActiveSafely(p2: false);
		p7.SetActiveSafely(p2: false);
		p8.SetActiveSafely(p2: false);
		p9.SetActiveSafely(p2: false);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(cardEffect);
			if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				num = configDataSouShenEffectInfo.P1;
			}
		}
		if (num != 0)
		{
			SkillTypeEnum p10 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			SkillUIInfo skillUIInfo = new SkillUIInfo(num, p10);
			if (p2 != null)
			{
				p6.SetActiveSafely(p2: true);
				p2.text = skillUIInfo.m_cdValue;
			}
			if (p3 != null)
			{
				p7.SetActiveSafely(p2: true);
				p3.text = skillUIInfo.m_typeValue;
			}
			if (p4 != null)
			{
				p8.SetActiveSafely(p2: true);
				p4.text = skillUIInfo.m_rangeValue;
			}
			if (p5 != null)
			{
				p9.SetActiveSafely(p2: true);
				p5.text = skillUIInfo.m_selectRangleValue;
			}
		}
		else
		{
			ConfigDataSouShenTagDesc configDataSouShenTagDesc = ConfigDataLoader.Instance.GetConfigDataSouShenTagDesc((int)configDataSouShenSpellCardInfo.InitTag);
			p7.SetActiveSafely(p2: true);
			if (p3 != null)
			{
				p3.text = ((configDataSouShenTagDesc != null) ? configDataSouShenTagDesc.Desc : "-");
			}
			p8.SetActiveSafely(p2: true);
			if (p4 != null)
			{
				p4.text = (string.IsNullOrEmpty(configDataSouShenSpellCardInfo.RangeDesc) ? "-" : configDataSouShenSpellCardInfo.RangeDesc);
			}
		}
	}

	public static void ShowRefinerSkillDescByInfoTool(ControllerId p1, Text p2, Text p3, Text p4, Text p5, GameObject p6, GameObject p7, GameObject p8, GameObject p9)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024EVC(p1)._0024MHA();
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			ShowRefinerSkillDescByInfoTool(configDataSouShenMonsterRefinerInfo.ID, p2, p3, p4, p5, p6, p7, p8, p9);
		}
	}

	public static void ShowRefinerSkillDescByInfoTool(int p1, Text p2, Text p3, Text p4, Text p5, GameObject p6, GameObject p7, GameObject p8, GameObject p9)
	{
		p6.SetActiveSafely(p2: false);
		p7.SetActiveSafely(p2: false);
		p8.SetActiveSafely(p2: false);
		p9.SetActiveSafely(p2: false);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (int spellEffect in configDataSouShenMonsterRefinerInfo.SpellEffects)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(spellEffect);
			if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				num = configDataSouShenEffectInfo.P1;
			}
		}
		if (num != 0)
		{
			SkillTypeEnum p10 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			SkillUIInfo skillUIInfo = new SkillUIInfo(num, p10);
			if (p2 != null)
			{
				p6.SetActiveSafely(p2: true);
				int spellCoolDown = configDataSouShenMonsterRefinerInfo.SpellCoolDown;
				p2.text = ((spellCoolDown != 0) ? $"{spellCoolDown.ToString()}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}" : "-");
			}
			if (p3 != null)
			{
				p7.SetActiveSafely(p2: true);
				p3.text = skillUIInfo.m_typeValue;
			}
			if (p4 != null)
			{
				p8.SetActiveSafely(p2: true);
				p4.text = skillUIInfo.m_rangeValue;
			}
			if (p5 != null)
			{
				p9.SetActiveSafely(p2: true);
				p5.text = skillUIInfo.m_selectRangleValue;
			}
		}
		else if (configDataSouShenMonsterRefinerInfo.SpellEffects.Count != 0)
		{
			p6.SetActiveSafely(p2: true);
			int spellCoolDown2 = configDataSouShenMonsterRefinerInfo.SpellCoolDown;
			p2.text = ((spellCoolDown2 != 0) ? $"{spellCoolDown2.ToString()}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}" : "-");
		}
	}

	public static bool IsCastSkillSpellCard(int p1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return false;
		}
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(cardEffect).EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsRefinerHasSpellEffect(int p1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return false;
		}
		if (configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty())
		{
			return false;
		}
		return true;
	}

	public static StaticActor GetCharacterCardStaticActor(int p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024NcD(p2, p1) is StaticActor result)
		{
			return result;
		}
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int p3 = 0;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(configDataSouShenCharacterCardInfo.CharacterId);
		if (staticActor != null)
		{
			p3 = staticActor._0024JJC();
		}
		return SouShenCharacterHelper._0024hkB(configDataSouShenCharacterCardInfo.CharacterId, p3, SouShenCardGroupEditUtil.GetCardCost(p1, ENSouShenCardGroupCardType.Character) * 100) as StaticActor;
	}

	public static bool IsCrossWeek(DateTime p1, DateTime p2)
	{
		return UnnaturalTimeCalculator._0024CNb(p1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour) != UnnaturalTimeCalculator._0024CNb(p2, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
	}

	public static ENSouShenCardGroupCardType GetENCardType(SouShenCardType p1)
	{
		return p1 switch
		{
			SouShenCardType.SouShenCardType_Spell => ENSouShenCardGroupCardType.Spell, 
			SouShenCardType.SouShenCardType_Monster => ENSouShenCardGroupCardType.Monster, 
			SouShenCardType.SouShenCardType_Character => ENSouShenCardGroupCardType.Character, 
			_ => ENSouShenCardGroupCardType.Refiner, 
		};
	}

	public static bool ShowNewChapterTag()
	{
		if (!DateTime.TryParse(ConfigDataSouShenConstInfo.ConstValue.NewChapterStartTimeStr, out var result) || !DateTime.TryParse(ConfigDataSouShenConstInfo.ConstValue.NewChapterEndTimeStr, out var result2))
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime >= result && currServerTime <= result2)
		{
			return true;
		}
		return false;
	}
}
