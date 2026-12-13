using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class XiYouRogueUIUtil
{
	public static ConfigDataXiyouConstInfo ConstInfo => ConfigDataLoader.Instance.GetConfigDataXiyouConstInfo(1);

	public static float GetWayPointGroupRatio(int _1, int _1, int _1, float _1)
	{
		if (_1 > _1)
		{
			_1 = _1;
		}
		return (1f * (float)_1 - 1f + (float)_1 * _1) / (1f * (float)_1 * (float)_1);
	}

	public static void PlayEventVoice(int _1)
	{
		ConfigDataXiyouEventVoiceInfo configDataXiyouEventVoiceInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEventVoiceInfo(_1);
		if (configDataXiyouEventVoiceInfo == null)
		{
			Debug.LogError($"cannot find XiyouEventVoiceInfo config by id={_1}");
			return;
		}
		RepeatedField<string> voices = configDataXiyouEventVoiceInfo.Voices;
		int num = UnityEngine.Random.Range(0, voices.Count);
		string valueSafely = voices.GetValueSafely(num);
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		AudioPlayUtility.PlaySpeechSound(valueSafely);
	}

	public static int GetRelicTimeLimit(int _1)
	{
		return -1;
	}

	public static int GetRelicLeftTime(XiyouRelicInfo _1)
	{
		return -1;
	}

	public static int GetPlayerRelicCount(int _1)
	{
		List<XiyouRelicInfo> relicInfos = GameStaticVar.gamePlayer._0024TUD().RelicInfos;
		int num = 0;
		foreach (XiyouRelicInfo item in relicInfos)
		{
			if (item.m_id == _1)
			{
				num++;
			}
		}
		return num;
	}

	public static void OpenEventTask(UIIntent _1, XiyouEventInfo _1)
	{
		if (_1.EventType == XiyouEventType.XiyouEventType_Choose)
		{
			if (!(_1 is XiyouChooseEventInfo xiyouChooseEventInfo))
			{
				return;
			}
			ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(_1.EventId);
			if (configDataXiyouChooseEventInfo == null)
			{
				return;
			}
			bool flag = true;
			foreach (int xiyouEffect in configDataXiyouChooseEventInfo.XiyouEffectList)
			{
				ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(xiyouEffect);
				if (configDataXiyouChooseEffectInfo != null && (configDataXiyouChooseEffectInfo.EffectList.Count == 0 || configDataXiyouChooseEffectInfo.EffectList.Any((XiyouChooseEffectItemInfo xiyouChooseEffectItemInfo) => xiyouChooseEffectItemInfo.Type != XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				XiYouMonsterRefinerGradeUpUITask.StartUITask(_1, xiyouChooseEventInfo);
			}
			else
			{
				XiYouChooseEventUITask.StartUITask(_1, xiyouChooseEventInfo);
			}
		}
		else if (_1.EventType == XiyouEventType.XiyouEventType_Reward)
		{
			XiyouRewardEventInfo rewardEventInfo = _1 as XiyouRewardEventInfo;
			if (rewardEventInfo == null)
			{
				return;
			}
			if (rewardEventInfo.RewardItems.Count == 1 && rewardEventInfo.RewardItems.get_Item(0).Type == XiyouRewardType.XiyouRewardType_RelicChest)
			{
				XiYouRelicChooseUITask.StartUITask(_1, rewardEventInfo.RewardItems.get_Item(0).Relics, rewardEventInfo.RewardItems.get_Item(0).Count, (List<int> list, bool flag2) =>
				{
					if (list != null)
					{
						List<XiyouGetRewardReqParam> list2 = new List<XiyouGetRewardReqParam>(1);
						for (int i = 0; i < rewardEventInfo.RewardItems.get_Item(0).Count && i < list.Count; i++)
						{
							XiyouGetRewardReqParam xiyouGetRewardReqParam = Singleton<ClassPoolManager>.Instance.Fetch<XiyouGetRewardReqParam>();
							xiyouGetRewardReqParam.Index = 0;
							xiyouGetRewardReqParam.SubIndex = list.get_Item(i);
							list2.Add(xiyouGetRewardReqParam);
						}
						if (!flag2)
						{
							new XiYouWayPointRewardGetNetTask(list2).Send((XiYouWayPointRewardGetNetTask xiYouWayPointRewardGetNetTask) =>
							{
								if (xiYouWayPointRewardGetNetTask.Result == 0)
								{
									new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
									{
										if (xiYouWayPointEventCompleteNetTask.Result == 0)
										{
											Singleton<EventManager>.Instance._0024RNb(EventID.XiYouWayPointFinish);
										}
									});
								}
							});
						}
						else
						{
							new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
							{
								if (xiYouWayPointEventCompleteNetTask.Result == 0)
								{
									Singleton<EventManager>.Instance._0024RNb(EventID.XiYouWayPointFinish);
								}
							});
						}
					}
				});
			}
			else
			{
				XiYouSingleResultUITask.StartTask(rewardEventInfo);
			}
		}
		else if (_1.EventType == XiyouEventType.XiyouEventType_Shop)
		{
			if (_1 is XiyouShopEventInfo xiyouShopEventInfo)
			{
				XiYouRogueStoreUITask.StartUITask(_1, xiyouShopEventInfo);
			}
		}
		else if (_1.EventType == XiyouEventType.XiyouEventType_NormalBattle || _1.EventType == XiyouEventType.XiyouEventType_EliteBattle || _1.EventType == XiyouEventType.XiyouEventType_BossBattle)
		{
			if (!(_1 is XiyouBattleEventInfo xiyouBattleEventInfo))
			{
				Debug.LogError($"battleEventInfo==null eventId:{_1.EventId}");
			}
			else
			{
				StartEventBattle(xiyouBattleEventInfo);
			}
		}
		else
		{
			Debug.LogError($"未支持的事件类型 eventId:{_1.EventId} eventType:{_1.EventType}");
		}
	}

	public static void StartEventBattle(XiyouBattleEventInfo _1, Action _1 = null)
	{
		XiYouRogueStartBattleNetTask xiYouRogueStartBattleNetTask = new XiYouRogueStartBattleNetTask(_1.EventId);
		xiYouRogueStartBattleNetTask.EventOnStop += (Task task) =>
		{
			XiYouRogueStartBattleNetTask xiYouRogueStartBattleNetTask2 = task as XiYouRogueStartBattleNetTask;
			if (xiYouRogueStartBattleNetTask2.Result == 0)
			{
				try
				{
					ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(_1.EventId);
					Singleton<BattleManager>.Instance.StartBattle(configDataXiyouBattleEventInfo.BattleSceneId);
					return;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					CancelBattle();
					if (CommonUITask.Instance != null && _1 != null)
					{
						_1();
					}
					return;
				}
			}
			CommonUtility.ShowErroCodesStringInfoAndSpecial(xiYouRogueStartBattleNetTask2.Result);
			CancelBattle();
			if (CommonUITask.Instance != null && _1 != null)
			{
				_1();
			}
		};
		xiYouRogueStartBattleNetTask.Start();
	}

	public static void CancelBattle()
	{
		GameStaticVar.playerContext.SendBattleCancelReq();
	}

	public static bool IsVeteran()
	{
		int  = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_Xiyou, 100, out );
		if ( > 0)
		{
			return true;
		}
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024kkD(ConstInfo.VeteranCondition, out _2))
		{
			return true;
		}
		return false;
	}

	public static bool IsGamePass()
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024TUD();
		if (xiyouGameInfo != null && xiyouGameInfo.Level > xiyouGameInfo.MapInfo.WayPointGroupConfIdList.Count - 1)
		{
			return true;
		}
		return false;
	}

	public static int GetXiYouCardFinalCost(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return 0;
		}
		int num = configDataSouShenCardInfo.InitCost;
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			ConfigDataXiyouCardInfo configDataXiyouCardInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardInfo(_1);
			if (configDataXiyouCardInfo == null)
			{
				return num / 100;
			}
			ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ((configDataXiyouCardInfo.CharacterCardSkillInfoId > 0) ? ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(configDataXiyouCardInfo.CharacterCardSkillInfoId) : null);
			if (configDataSouShenNPCCardGroupCharInfo == null)
			{
				return num / 100;
			}
			if (configDataSouShenNPCCardGroupCharInfo.SkillId1 > 0)
			{
				num += SouShenCardGroupEditUtil.GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId1);
			}
			if (configDataSouShenNPCCardGroupCharInfo.SkillId2 > 0)
			{
				num += SouShenCardGroupEditUtil.GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId2);
			}
			if (configDataSouShenNPCCardGroupCharInfo.SkillId3 > 0)
			{
				num += SouShenCardGroupEditUtil.GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId3);
			}
		}
		return num / 100;
	}

	public static void ShowXiYouCardDetailPanel(int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			ConfigDataXiyouCardInfo configDataXiyouCardInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardInfo(_1);
			if (configDataXiyouCardInfo != null)
			{
				ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ((configDataXiyouCardInfo.CharacterCardSkillInfoId > 0) ? ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(configDataXiyouCardInfo.CharacterCardSkillInfoId) : null);
				if (configDataSouShenNPCCardGroupCharInfo != null)
				{
					List<int> list = new List<int>();
					List<int> list2 = new List<int>();
					List<int> list3 = new List<int>();
					if (configDataSouShenNPCCardGroupCharInfo.SkillId1 > 0)
					{
						list3.Add(configDataSouShenNPCCardGroupCharInfo.SkillId1);
					}
					if (configDataSouShenNPCCardGroupCharInfo.SkillId2 > 0)
					{
						list3.Add(configDataSouShenNPCCardGroupCharInfo.SkillId2);
					}
					if (configDataSouShenNPCCardGroupCharInfo.SkillId3 > 0)
					{
						list3.Add(configDataSouShenNPCCardGroupCharInfo.SkillId3);
					}
					foreach (int item in list3)
					{
						if (item < 64100001)
						{
							if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) != null)
							{
								list.Add(item);
							}
							else if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item) != null)
							{
								list2.Add(item);
							}
						}
						else if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item) != null)
						{
							list2.Add(item);
						}
						else if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) != null)
						{
							list.Add(item);
						}
					}
					SouShenCardDetailUITask.StartUITask(null, _1, list, list2);
					return;
				}
			}
		}
		SouShenCardDetailUITask.StartUITask(null, 0, _1, _1: false);
	}

	public static List<XiyouRelicInfo> GetVisibleRelicList(this XiyouGameInfo _1)
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		if (_1 != null)
		{
			foreach (XiyouRelicInfo relicInfo in _1.RelicInfos)
			{
				if (relicInfo._0024onb().RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
				{
					list.Add(relicInfo);
				}
			}
		}
		return list;
	}

	public static List<XiyouRelicInfo> GetVisibleRelicList(this XiyouGameRecordInfo _1)
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		if (_1 != null)
		{
			foreach (XiyouRelicInfo relicInfo in _1.RelicInfos)
			{
				if (relicInfo._0024onb().RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
				{
					list.Add(relicInfo);
				}
			}
		}
		return list;
	}

	public static void SetRelicRarityImage(Rarity _1, Image _1, Image _1)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		switch (_1)
		{
		case Rarity.Rarity_SR:
			empty = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";
			empty2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/XiYouJiImage_ABS/NoTag/Rouge_SR_60.png@Rouge_SR_60";
			break;
		case Rarity.Rarity_SSR:
			empty = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR";
			empty2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/XiYouJiImage_ABS/NoTag/Rouge_SSR_58.png@Rouge_SSR_58";
			break;
		default:
			empty = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R";
			empty2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/XiYouJiImage_ABS/NoTag/Rouge_R_59.png@Rouge_R_59";
			break;
		}
		if (_1 != null)
		{
			_1.sprite = AssetUtility.GetSprite(empty);
		}
		if (_1 != null)
		{
			_1.sprite = AssetUtility.GetSprite(empty2);
		}
	}
}
