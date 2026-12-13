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

	public static void AddEventProcessBlock(string _1)
	{
		if (!EventProcessBlockSet.Contains(_1))
		{
			EventProcessBlockSet.Add(_1);
			Debug.Log("SouShenUIUtility.AddEventProcessBlock: " + _1);
			if (EventProcessBlockSet.Count == 1 && EventOnProcessBlock != null)
			{
				Debug.Log("SouShenUIUtility EventOnProcessBlock.Invoke");
				EventOnProcessBlock();
			}
		}
	}

	public static void RemoveEventProcessBlock(string _1)
	{
		if (EventProcessBlockSet.Contains(_1))
		{
			EventProcessBlockSet.Remove(_1);
			Debug.Log("SouShenUIUtility.RemoveEventProcessBlock: " + _1);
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

	public static bool IsSouShenActivityOpen(bool _1 = false)
	{
		bool result = true;
		if (!IsSouShenOpen(_1))
		{
			result = false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_ManHuang);
		if (activityInfo == null || activityInfo._0024iCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static bool IsSouShenOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SouShen, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShen);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SouShen, _1: false))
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

	public static void EnterLastSouMap(UIIntent _1, Action _1)
	{
		int areaId = LastEnterOrDefaultAreaId;
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(areaId);
		if (configDataSouShenExploreAreaInfo != null)
		{
			ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataSouShenExploreAreaInfo.CutInVideoID);
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SouShenMapUITask.StartUITask(_1, areaId, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void EnterSouShenMap(UIIntent _1, Action _1)
	{
		int areaId = LastEnterOrDefaultAreaId;
		ConfigDataSouShenExploreAreaInfo areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(areaId);
		Action normalEnterAction = () =>
		{
			if (!Singleton<SouShenLocalDataManager>.Instance.InHall)
			{
				SouShenMapUITask.StartUITask(_1, areaId, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else
			{
				HallUITask.StartMapTask(_1, _1);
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

	public static bool HasAreaAnyEventPass(int _1)
	{
		foreach (ConfigDataSouShenExploreEventInfo item in ConfigDataLoader.Instance.GetAllConfigDataSouShenExploreEventInfoEx())
		{
			if (item.Area == _1 && CheckEventFinished(item.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAreaFirstEventPass(int _1)
	{
		return CheckEventFinished(ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(_1).FirstEventId);
	}

	public static float Distance(Vector3 _1, Vector3 _1)
	{
		_1.y = 0f;
		_1.y = 0f;
		return Vector3.Distance(_1, _1);
	}

	public static bool CheckEventFinished(int _1)
	{
		if (_1 != 0)
		{
			return GameStaticVar.gamePlayer._0024OzD(_1);
		}
		return true;
	}

	public static void StartSouShenBattle(int _1, Action _1 = null)
	{
		BattleCardGameHelper.StartSouShenBattleHappening(GameStaticVar.gamePlayer._0024gfd(), _1, null, _1);
	}

	public static void StartEventBattle(ConfigDataSouShenExploreEventInfo _1, Action _1 = null)
	{
		new SouShenEventStartBattleNetTask(_1.ID).Send((SouShenEventStartBattleNetTask souShenEventStartBattleNetTask) =>
		{
			if (souShenEventStartBattleNetTask.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ((_1.DialogBeforeId > 0) ? ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogBeforeId) : null);
				int num = ((CurrentIsNight() && _1.Param2 > 0) ? _1.Param2 : _1.Param1);
				BattleCardGameHelper.StartSouShenBattleHappening(GameStaticVar.gamePlayer._0024gfd(), num, configDataDialogueInfo, () =>
				{
					CancelBattle();
					if (CommonUITask.Instance != null)
					{
						_1();
					}
				});
			}
			else
			{
				CancelBattle();
				if (CommonUITask.Instance != null)
				{
					_1();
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
		return GameStaticVar.gamePlayer._0024WYD()?.DayPeriod.IsNight() ?? false;
	}

	public static bool IsNight(this SouShenDayPeriod _1)
	{
		if (_1 != SouShenDayPeriod.SouShenDayPeriod_Evening)
		{
			return _1 == SouShenDayPeriod.SouShenDayPeriod_MidNight;
		}
		return true;
	}

	public static Dictionary<int, int> GetOverflowCardDic()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SouShenMonsterCard item in GameStaticVar.gamePlayer._0024hWd())
		{
			int num = item._0024gXd() - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num > 0)
			{
				dictionary.set_Item(item.ID, num);
			}
		}
		foreach (SouShenSpellCard item2 in GameStaticVar.gamePlayer._0024iWd())
		{
			int num2 = item2._0024gXd() - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num2 > 0)
			{
				dictionary.set_Item(item2.ID, num2);
			}
		}
		return dictionary;
	}

	public static GameObject InstantiateByPath(string _1, Transform _1)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, _1);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localScale = Vector3.one;
		Util.RemoveCloneFromGameObjectName(gameObject2);
		return gameObject2;
	}

	public static GameObject InstantiateFromPool(string _1, Transform _1)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
		if (gameObject == null)
		{
			return null;
		}
		Transform transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(_1, gameObject.transform, _1, CharResType.SouShenCharacter);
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

	public static void DestroyToPool(GameObject _1)
	{
		if (!(_1 == null))
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(_1.transform);
		}
	}

	public static bool ResetEventRandomValue(int _1)
	{
		if (Singleton<SouShenLocalDataManager>.Instance.GetRandomValueByEventId(_1, out var _2, out var _3))
		{
			Singleton<SouShenLocalDataManager>.Instance.SaveRandomValueByEventId(_1, _2, _3 + UnityEngine.Random.Range(1, _2));
			Singleton<SouShenLocalDataManager>.Instance.FlushSave();
			return true;
		}
		return false;
	}

	public static void ShowSkillDescByInfoTool(int _1, Text _1, Text _1, Text _1, Text _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1)
	{
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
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
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			SkillUIInfo skillUIInfo = new SkillUIInfo(num, skillTypeEnum);
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_cdValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_typeValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_rangeValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_selectRangleValue;
			}
		}
		else
		{
			ConfigDataSouShenTagDesc configDataSouShenTagDesc = ConfigDataLoader.Instance.GetConfigDataSouShenTagDesc((int)configDataSouShenSpellCardInfo.InitTag);
			_1.SetActiveSafely(_1: true);
			if (_1 != null)
			{
				_1.text = ((configDataSouShenTagDesc != null) ? configDataSouShenTagDesc.Desc : "-");
			}
			_1.SetActiveSafely(_1: true);
			if (_1 != null)
			{
				_1.text = (string.IsNullOrEmpty(configDataSouShenSpellCardInfo.RangeDesc) ? "-" : configDataSouShenSpellCardInfo.RangeDesc);
			}
		}
	}

	public static void ShowRefinerSkillDescByInfoTool(ControllerId _1, Text _1, Text _1, Text _1, Text _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024BqC(_1)._0024bHA();
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			ShowRefinerSkillDescByInfoTool(configDataSouShenMonsterRefinerInfo.ID, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	public static void ShowRefinerSkillDescByInfoTool(int _1, Text _1, Text _1, Text _1, Text _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1)
	{
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		_1.SetActiveSafely(_1: false);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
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
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			SkillUIInfo skillUIInfo = new SkillUIInfo(num, skillTypeEnum);
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				int spellCoolDown = configDataSouShenMonsterRefinerInfo.SpellCoolDown;
				_1.text = ((spellCoolDown != 0) ? $"{spellCoolDown.ToString()}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}" : "-");
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_typeValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_rangeValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(_1: true);
				_1.text = skillUIInfo.m_selectRangleValue;
			}
		}
		else if (configDataSouShenMonsterRefinerInfo.SpellEffects.Count != 0)
		{
			_1.SetActiveSafely(_1: true);
			int spellCoolDown2 = configDataSouShenMonsterRefinerInfo.SpellCoolDown;
			_1.text = ((spellCoolDown2 != 0) ? $"{spellCoolDown2.ToString()}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}" : "-");
		}
	}

	public static bool IsCastSkillSpellCard(int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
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

	public static bool IsRefinerHasSpellEffect(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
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

	public static StaticActor GetCharacterCardStaticActor(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024BWd(_1, _1) is StaticActor result)
		{
			return result;
		}
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int num = 0;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(configDataSouShenCharacterCardInfo.CharacterId);
		if (staticActor != null)
		{
			num = staticActor._0024ReC();
		}
		return SouShenCharacterHelper._0024MIB(configDataSouShenCharacterCardInfo.CharacterId, num, SouShenCardGroupEditUtil.GetCardCost(_1, ENSouShenCardGroupCardType.Character) * 100) as StaticActor;
	}

	public static bool IsCrossWeek(DateTime _1, DateTime _1)
	{
		return UnnaturalTimeCalculator._0024tMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour) != UnnaturalTimeCalculator._0024tMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
	}

	public static ENSouShenCardGroupCardType GetENCardType(SouShenCardType _1)
	{
		return _1 switch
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
