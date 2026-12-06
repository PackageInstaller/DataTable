using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;
using Naninovel;
using UnityEngine;

namespace GameLogic.Helper;

public static class DataMisc
{
	private static Dictionary<long, int> _dictItem64Id32 = new Dictionary<long, int>();

	private static Dictionary<int, long> _dictItem32Id64 = new Dictionary<int, long>();

	private static Dictionary<int, string> _dictBuffDataAlias = new Dictionary<int, string>();

	private static Dictionary<int, Dictionary<int, int>> _dictCharLvExp = new Dictionary<int, Dictionary<int, int>>();

	private static Dictionary<int, List<GameData_CharacterAwaken>> _dictCharacterAwaken = new Dictionary<int, List<GameData_CharacterAwaken>>();

	private static Dictionary<int, List<GameData_CharacterLevelBreak>> _dictCharacterLevelBreak = new Dictionary<int, List<GameData_CharacterLevelBreak>>();

	private static Dictionary<int, List<GameData_ModelAvatar>> _dictAvatars = new Dictionary<int, List<GameData_ModelAvatar>>();

	private static Dictionary<string, List<TaskData>> _dictBusinessTask = new Dictionary<string, List<TaskData>>();

	private static Dictionary<int, TaskData> _dictAllTask = new Dictionary<int, TaskData>();

	private static Dictionary<int, Dictionary<string, string>> _dictTaskUniID = new Dictionary<int, Dictionary<string, string>>();

	private static Dictionary<int, GameData_Equip> _dictEquip = new Dictionary<int, GameData_Equip>();

	private static Dictionary<int, Dictionary<int, GameData_EquipLevel>> _dictEquipLevel = new Dictionary<int, Dictionary<int, GameData_EquipLevel>>();

	private static Dictionary<int, Dictionary<int, GameData_EquipLevelBreak>> _dictEquipLevelBreak = new Dictionary<int, Dictionary<int, GameData_EquipLevelBreak>>();

	private static Dictionary<int, Dictionary<int, GameData_EquipAwake>> _dictEquipAwake = new Dictionary<int, Dictionary<int, GameData_EquipAwake>>();

	private static Dictionary<int, Dictionary<int, GameData_EquipSuit>> _dictSuit = new Dictionary<int, Dictionary<int, GameData_EquipSuit>>();

	private static Dictionary<int, List<GameData_EquipSuitMain>> _dictSuitMain = new Dictionary<int, List<GameData_EquipSuitMain>>();

	private static Dictionary<int, List<GameData_EquipSuitLevel>> _dictSuitLevel = new Dictionary<int, List<GameData_EquipSuitLevel>>();

	private static List<GameData_Item> _listExpItem = new List<GameData_Item>();

	private static Dictionary<int, List<Vector2>> _dictSuitStarDecomposition = new Dictionary<int, List<Vector2>>();

	private static Dictionary<int, List<GameData_SkillLevel>> _dictSkillLevel = new Dictionary<int, List<GameData_SkillLevel>>();

	private static Dictionary<int, List<GameData_Item>> _dictItemTypeList = new Dictionary<int, List<GameData_Item>>();

	private static Dictionary<int, List<GameData_TutorialStep>> _dictTutorialStep1 = new Dictionary<int, List<GameData_TutorialStep>>();

	private static Dictionary<int, List<GameData_TutorialStep>> _dictTutorialStep2 = new Dictionary<int, List<GameData_TutorialStep>>();

	private static Dictionary<int, List<GameData_CharacterVoice>> _dictCharacterVoice = new Dictionary<int, List<GameData_CharacterVoice>>();

	private static Dictionary<int, List<GameData_TowerFloor>> _dictTowerFloor = new Dictionary<int, List<GameData_TowerFloor>>();

	private static Dictionary<string, int> _dictBtParam = new Dictionary<string, int>();

	private static Dictionary<string, string> _dictBtParamStr = new Dictionary<string, string>();

	private static Dictionary<int, List<GameData_AttributeDetails>> _dictAttributeDetail = new Dictionary<int, List<GameData_AttributeDetails>>();

	private static Dictionary<int, List<GameData_AttributeDescription>> _dictAttributeDescription = new Dictionary<int, List<GameData_AttributeDescription>>();

	private static Dictionary<int, List<GameData_GuideBook>> _dictGuideBook = new Dictionary<int, List<GameData_GuideBook>>();

	private static Dictionary<int, List<GameData_Guide>> _dictGuide = new Dictionary<int, List<GameData_Guide>>();

	private static Dictionary<int, List<GameData_RogueTemplate>> _dictRogueTemplate = new Dictionary<int, List<GameData_RogueTemplate>>();

	private static Dictionary<int, List<GameData_DungeonDrama>> _dictDrama = new Dictionary<int, List<GameData_DungeonDrama>>();

	private static Dictionary<int, List<GameData_RogueBonus>> _dictRogueBonus = new Dictionary<int, List<GameData_RogueBonus>>();

	private static Dictionary<int, List<GameData_DungeonGeneral>> _dictDungeonDaily = new Dictionary<int, List<GameData_DungeonGeneral>>();

	private static Dictionary<string, List<GameData_AbyssStage>> _dictAbyssStage = new Dictionary<string, List<GameData_AbyssStage>>();

	private static Dictionary<int, GameData_Item> _dictCharacterItemShard = new Dictionary<int, GameData_Item>();

	private static Dictionary<int, GameData_PassportLevel> _dictPassportExp = new Dictionary<int, GameData_PassportLevel>();

	private static int _vectorRotateCacheStep = 30;

	private static List<Vector3> _listVectorRotateYCache = new List<Vector3>();

	private static Dictionary<int, Dictionary<int, GameData_HoldUpReplaceAttribute>> _dictHoldUpReplaceAttribute = new Dictionary<int, Dictionary<int, GameData_HoldUpReplaceAttribute>>();

	private static Dictionary<int, List<GameData_HoldUpDialog>> _dictHoldUpDialog = new Dictionary<int, List<GameData_HoldUpDialog>>();

	private static Dictionary<int, List<GameData_HoldUpTalk>> _dictHoldUpTalk = new Dictionary<int, List<GameData_HoldUpTalk>>();

	private static Dictionary<string, List<GameData_Help>> _dictHelp = new Dictionary<string, List<GameData_Help>>();

	private static Dictionary<int, List<GameData_DungeonChapterActivity>> _dictActivityDungeonChapter = new Dictionary<int, List<GameData_DungeonChapterActivity>>();

	private static Dictionary<int, List<GameData_DungeonDramaActivity>> _dictActivityDungeonDrama = new Dictionary<int, List<GameData_DungeonDramaActivity>>();

	private static Dictionary<string, GameData_WantedDifficultyReward> _dictWantedDifficultyReward = new Dictionary<string, GameData_WantedDifficultyReward>();

	private static Dictionary<int, List<GameData_RotationDungeon>> _dictRotateDungeons = new Dictionary<int, List<GameData_RotationDungeon>>();

	private static Dictionary<int, List<GameData_RotationReward>> _dictRotateRewards = new Dictionary<int, List<GameData_RotationReward>>();

	private static Dictionary<int, List<GameData_Rotation>> _dictRotate = new Dictionary<int, List<GameData_Rotation>>();

	private static Dictionary<int, List<GameData_CircuitDungeon>> _dictCircuitDungeon = new Dictionary<int, List<GameData_CircuitDungeon>>();

	private static Dictionary<int, GameData_AbyssStamp> _dictAbyssStamp = new Dictionary<int, GameData_AbyssStamp>();

	public const int MAX_MAIN_CHAPTER_ID = 6;

	public static List<GameData_Item> ListExpItem => _listExpItem;

	public static List<Vector3> ListVectorRotateYCache => _listVectorRotateYCache;

	public static void Init()
	{
		_dictItem64Id32.Clear();
		_dictItem32Id64.Clear();
		_dictBuffDataAlias.Clear();
		_dictCharLvExp.Clear();
		_dictCharacterAwaken.Clear();
		_dictCharacterLevelBreak.Clear();
		_dictAvatars.Clear();
		_dictBusinessTask.Clear();
		_dictAllTask.Clear();
		_dictTaskUniID.Clear();
		_dictEquip.Clear();
		_dictEquipLevel.Clear();
		_dictEquipLevelBreak.Clear();
		_dictEquipAwake.Clear();
		_dictSuit.Clear();
		_dictSuitLevel.Clear();
		_listExpItem.Clear();
		_dictSuitStarDecomposition.Clear();
		_dictSuitMain.Clear();
		_dictSkillLevel.Clear();
		_dictItemTypeList.Clear();
		_dictTutorialStep1.Clear();
		_dictTutorialStep2.Clear();
		_dictCharacterVoice.Clear();
		_dictTowerFloor.Clear();
		_dictAttributeDetail.Clear();
		_dictAttributeDescription.Clear();
		_dictGuideBook.Clear();
		_dictGuide.Clear();
		_dictRogueTemplate.Clear();
		_dictDrama.Clear();
		_dictRogueBonus.Clear();
		_dictDungeonDaily.Clear();
		_dictAbyssStage.Clear();
		_dictCharacterItemShard.Clear();
		_dictPassportExp.Clear();
		_listVectorRotateYCache.Clear();
		_dictHoldUpReplaceAttribute.Clear();
		_dictHoldUpDialog.Clear();
		_dictHoldUpTalk.Clear();
		_dictHelp.Clear();
		_dictActivityDungeonChapter.Clear();
		_dictActivityDungeonDrama.Clear();
		_dictWantedDifficultyReward.Clear();
		_dictRotateDungeons.Clear();
		_dictRotateRewards.Clear();
		_dictRotate.Clear();
		_dictCircuitDungeon.Clear();
		_dictAbyssStamp.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Buff> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null)
			{
				_dictBuffDataAlias.Add(dataList.get_Item(i).ID, dataList.get_Item(i).buffAlias);
			}
		}
		TaskModel model = Singleton<DataModelManager>.Get().GetModel<TaskModel>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Task> dataList2);
		for (int j = 0; j < dataList2.Count; j++)
		{
			if (dataList2.get_Item(j) != null)
			{
				TaskData taskData = model.ConstructTaskData<TaskData>(dataList2.get_Item(j));
				_dictAllTask.Add(taskData.TaskId, taskData);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLevel> dataList3);
		for (int k = 0; k < dataList3.Count; k++)
		{
			GameData_CharacterLevel gameData_CharacterLevel = dataList3.get_Item(k);
			if (!_dictCharLvExp.ContainsKey(gameData_CharacterLevel.characterID))
			{
				_dictCharLvExp.Add(gameData_CharacterLevel.characterID, new Dictionary<int, int>());
			}
			if (!_dictCharLvExp.get_Item(gameData_CharacterLevel.characterID).ContainsKey(gameData_CharacterLevel.level))
			{
				_dictCharLvExp.get_Item(gameData_CharacterLevel.characterID).Add(gameData_CharacterLevel.level, gameData_CharacterLevel.needExp);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterAwaken> dataList4);
		for (int l = 0; l < dataList4.Count; l++)
		{
			GameData_CharacterAwaken gameData_CharacterAwaken = dataList4.get_Item(l);
			if (gameData_CharacterAwaken.level == 0)
			{
				continue;
			}
			if (_dictCharacterAwaken.ContainsKey(gameData_CharacterAwaken.characterID))
			{
				List<GameData_CharacterAwaken> list = _dictCharacterAwaken.get_Item(gameData_CharacterAwaken.characterID);
				int num = 0;
				for (int m = 0; m < list.Count && gameData_CharacterAwaken.level >= list.get_Item(m).level; m++)
				{
					num++;
				}
				list.Insert(num, gameData_CharacterAwaken);
			}
			else
			{
				List<GameData_CharacterAwaken> list2 = new List<GameData_CharacterAwaken>();
				list2.Add(gameData_CharacterAwaken);
				_dictCharacterAwaken.Add(gameData_CharacterAwaken.characterID, list2);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList5);
		for (int n = 0; n < dataList5.Count; n++)
		{
			if (dataList5.get_Item(n) != null && dataList5.get_Item(n).type == 0)
			{
				if (_dictAvatars.ContainsKey(dataList5.get_Item(n).charId))
				{
					_dictAvatars.get_Item(dataList5.get_Item(n).charId).Add(dataList5.get_Item(n));
					continue;
				}
				List<GameData_ModelAvatar> value = new List<GameData_ModelAvatar> { dataList5.get_Item(n) };
				_dictAvatars.Add(dataList5.get_Item(n).charId, value);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLevelBreak> dataList6);
		for (int num2 = 0; num2 < dataList6.Count; num2++)
		{
			GameData_CharacterLevelBreak gameData_CharacterLevelBreak = dataList6.get_Item(num2);
			if (_dictCharacterLevelBreak.ContainsKey(gameData_CharacterLevelBreak.characterId))
			{
				List<GameData_CharacterLevelBreak> list3 = _dictCharacterLevelBreak.get_Item(gameData_CharacterLevelBreak.characterId);
				int num3 = 0;
				for (int num4 = 0; num4 < list3.Count && gameData_CharacterLevelBreak.rank >= list3.get_Item(num4).rank; num4++)
				{
					num3++;
				}
				list3.Insert(num3, gameData_CharacterLevelBreak);
			}
			else
			{
				List<GameData_CharacterLevelBreak> list4 = new List<GameData_CharacterLevelBreak>();
				list4.Add(gameData_CharacterLevelBreak);
				_dictCharacterLevelBreak.Add(gameData_CharacterLevelBreak.characterId, list4);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Equip> dataList7);
		for (int num5 = 0; num5 < dataList7.Count; num5++)
		{
			GameData_Equip gameData_Equip = dataList7.get_Item(num5);
			if (_dictEquip.ContainsKey(gameData_Equip.ID))
			{
				_dictEquip.set_Item(gameData_Equip.ID, gameData_Equip);
			}
			else
			{
				_dictEquip.Add(gameData_Equip.ID, gameData_Equip);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipLevel> dataList8);
		for (int num6 = 0; num6 < dataList8.Count; num6++)
		{
			if (!_dictEquipLevel.ContainsKey(dataList8.get_Item(num6).itemId))
			{
				Dictionary<int, GameData_EquipLevel> value2 = new Dictionary<int, GameData_EquipLevel>();
				_dictEquipLevel.Add(dataList8.get_Item(num6).itemId, value2);
			}
			if (_dictEquipLevel.get_Item(dataList8.get_Item(num6).itemId).ContainsKey(dataList8.get_Item(num6).level))
			{
				_dictEquipLevel.get_Item(dataList8.get_Item(num6).itemId).set_Item(dataList8.get_Item(num6).level, dataList8.get_Item(num6));
			}
			else
			{
				_dictEquipLevel.get_Item(dataList8.get_Item(num6).itemId).Add(dataList8.get_Item(num6).level, dataList8.get_Item(num6));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipLevelBreak> dataList9);
		for (int num7 = 0; num7 < dataList9.Count; num7++)
		{
			if (!_dictEquipLevelBreak.ContainsKey(dataList9.get_Item(num7).itemId))
			{
				Dictionary<int, GameData_EquipLevelBreak> value3 = new Dictionary<int, GameData_EquipLevelBreak>();
				_dictEquipLevelBreak.Add(dataList9.get_Item(num7).itemId, value3);
			}
			if (_dictEquipLevelBreak.get_Item(dataList9.get_Item(num7).itemId).ContainsKey(dataList9.get_Item(num7).levelBreak))
			{
				_dictEquipLevelBreak.get_Item(dataList9.get_Item(num7).itemId).set_Item(dataList9.get_Item(num7).levelBreak, dataList9.get_Item(num7));
			}
			else
			{
				_dictEquipLevelBreak.get_Item(dataList9.get_Item(num7).itemId).Add(dataList9.get_Item(num7).levelBreak, dataList9.get_Item(num7));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipAwake> dataList10);
		for (int num8 = 0; num8 < dataList10.Count; num8++)
		{
			if (!_dictEquipAwake.ContainsKey(dataList10.get_Item(num8).itemId))
			{
				Dictionary<int, GameData_EquipAwake> value4 = new Dictionary<int, GameData_EquipAwake>();
				_dictEquipAwake.Add(dataList10.get_Item(num8).itemId, value4);
			}
			if (_dictEquipAwake.get_Item(dataList10.get_Item(num8).itemId).ContainsKey(dataList10.get_Item(num8).level))
			{
				_dictEquipAwake.get_Item(dataList10.get_Item(num8).itemId).set_Item(dataList10.get_Item(num8).level, dataList10.get_Item(num8));
			}
			else
			{
				_dictEquipAwake.get_Item(dataList10.get_Item(num8).itemId).Add(dataList10.get_Item(num8).level, dataList10.get_Item(num8));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuit> dataList11);
		for (int num9 = 0; num9 < dataList11.Count; num9++)
		{
			if (!_dictSuit.ContainsKey(dataList11.get_Item(num9).groupId))
			{
				Dictionary<int, GameData_EquipSuit> value5 = new Dictionary<int, GameData_EquipSuit>();
				_dictSuit.Add(dataList11.get_Item(num9).groupId, value5);
			}
			if (_dictSuit.get_Item(dataList11.get_Item(num9).groupId).ContainsKey(dataList11.get_Item(num9).ID))
			{
				_dictSuit.get_Item(dataList11.get_Item(num9).groupId).set_Item(dataList11.get_Item(num9).ID, dataList11.get_Item(num9));
			}
			else
			{
				_dictSuit.get_Item(dataList11.get_Item(num9).groupId).Add(dataList11.get_Item(num9).ID, dataList11.get_Item(num9));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitMain> dataList12);
		for (int num10 = 0; num10 < dataList12.Count; num10++)
		{
			if (!_dictSuitMain.ContainsKey(dataList12.get_Item(num10).entryId))
			{
				_dictSuitMain.Add(dataList12.get_Item(num10).entryId, new List<GameData_EquipSuitMain>());
			}
			List<GameData_EquipSuitMain> list5 = _dictSuitMain.get_Item(dataList12.get_Item(num10).entryId);
			bool flag = false;
			for (int num11 = 0; num11 < list5.Count; num11++)
			{
				if (list5.get_Item(num11).level == dataList12.get_Item(num10).level)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list5.Add(dataList12.get_Item(num10));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitLevel> dataList13);
		for (int num12 = 0; num12 < dataList13.Count; num12++)
		{
			if (!_dictSuitLevel.ContainsKey(dataList13.get_Item(num12).rare))
			{
				_dictSuitLevel.Add(dataList13.get_Item(num12).rare, new List<GameData_EquipSuitLevel>());
			}
			_dictSuitLevel.get_Item(dataList13.get_Item(num12).rare).Add(dataList13.get_Item(num12));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Item> dataList14);
		for (int num13 = 0; num13 < dataList14.Count; num13++)
		{
			if (dataList14.get_Item(num13) != null && dataList14.get_Item(num13).itemType == 5)
			{
				_listExpItem.Add(dataList14.get_Item(num13));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_SkillLevel> dataList15);
		for (int num14 = 0; num14 < dataList15.Count; num14++)
		{
			int skillId = dataList15.get_Item(num14).skillId;
			if (!_dictSkillLevel.ContainsKey(skillId))
			{
				_dictSkillLevel.Add(skillId, new List<GameData_SkillLevel>());
			}
			_dictSkillLevel.get_Item(skillId).Add(dataList15.get_Item(num14));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterVoice> dataList16);
		for (int num15 = 0; num15 < dataList16.Count; num15++)
		{
			GameData_CharacterVoice gameData_CharacterVoice = dataList16.get_Item(num15);
			if (_dictCharacterVoice.ContainsKey(gameData_CharacterVoice.charaId))
			{
				if (_dictCharacterVoice.get_Item(gameData_CharacterVoice.charaId) == null)
				{
					_dictCharacterVoice.set_Item(gameData_CharacterVoice.charaId, new List<GameData_CharacterVoice>());
				}
			}
			else
			{
				_dictCharacterVoice.Add(gameData_CharacterVoice.charaId, new List<GameData_CharacterVoice>());
			}
			_dictCharacterVoice.get_Item(gameData_CharacterVoice.charaId).Add(gameData_CharacterVoice);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TowerFloor> dataList17);
		for (int num16 = 0; num16 < dataList17.Count; num16++)
		{
			GameData_TowerFloor gameData_TowerFloor = dataList17.get_Item(num16);
			int tower = gameData_TowerFloor.Tower;
			if (!_dictTowerFloor.ContainsKey(tower))
			{
				_dictTowerFloor.Add(tower, new List<GameData_TowerFloor>());
			}
			_dictTowerFloor.get_Item(tower).Add(gameData_TowerFloor);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AttributeDetails> dataList18);
		for (int num17 = 0; num17 < dataList18.Count; num17++)
		{
			GameData_AttributeDetails gameData_AttributeDetails = dataList18.get_Item(num17);
			int showType = gameData_AttributeDetails.ShowType;
			if (!_dictAttributeDetail.ContainsKey(showType))
			{
				_dictAttributeDetail.Add(showType, new List<GameData_AttributeDetails>());
			}
			_dictAttributeDetail.get_Item(showType).Add(gameData_AttributeDetails);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AttributeDescription> dataList19);
		for (int num18 = 0; num18 < dataList19.Count; num18++)
		{
			GameData_AttributeDescription gameData_AttributeDescription = dataList19.get_Item(num18);
			int attributeId = gameData_AttributeDescription.AttributeId;
			if (!_dictAttributeDescription.ContainsKey(attributeId))
			{
				_dictAttributeDescription.Add(attributeId, new List<GameData_AttributeDescription>());
			}
			_dictAttributeDescription.get_Item(attributeId).Add(gameData_AttributeDescription);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GuideBook> dataList20);
		for (int num19 = 0; num19 < dataList20.Count; num19++)
		{
			GameData_GuideBook gameData_GuideBook = dataList20.get_Item(num19);
			int type = gameData_GuideBook.Type;
			if (!_dictGuideBook.ContainsKey(type))
			{
				_dictGuideBook.Add(type, new List<GameData_GuideBook>());
			}
			_dictGuideBook.get_Item(type).Add(gameData_GuideBook);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Guide> dataList21);
		for (int num20 = 0; num20 < dataList21.Count; num20++)
		{
			int key = dataList21.get_Item(num20).group;
			if (_dictGuide.ContainsKey(key))
			{
				if (_dictGuide.get_Item(key) == null)
				{
					_dictGuide.set_Item(key, new List<GameData_Guide>());
				}
			}
			else
			{
				_dictGuide.Add(key, new List<GameData_Guide>());
			}
			_dictGuide.get_Item(key).Add(dataList21.get_Item(num20));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueTemplate> dataList22);
		for (int num21 = 0; num21 < dataList22.Count; num21++)
		{
			int type2 = dataList22.get_Item(num21).Type;
			if (_dictRogueTemplate.ContainsKey(type2))
			{
				if (_dictRogueTemplate.get_Item(type2) == null)
				{
					_dictRogueTemplate.set_Item(type2, new List<GameData_RogueTemplate>());
				}
			}
			else
			{
				_dictRogueTemplate.Add(type2, new List<GameData_RogueTemplate>());
			}
			_dictRogueTemplate.get_Item(type2).Add(dataList22.get_Item(num21));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDrama> dataList23);
		for (int num22 = 0; num22 < dataList23.Count; num22++)
		{
			int chapterId = dataList23.get_Item(num22).chapterId;
			if (_dictDrama.ContainsKey(chapterId))
			{
				if (_dictDrama.get_Item(chapterId) == null)
				{
					_dictDrama.set_Item(chapterId, new List<GameData_DungeonDrama>());
				}
			}
			else
			{
				_dictDrama.Add(chapterId, new List<GameData_DungeonDrama>());
			}
			_dictDrama.get_Item(chapterId).Add(dataList23.get_Item(num22));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueBonus> dataList24);
		for (int num23 = 0; num23 < dataList24.Count; num23++)
		{
			int level = dataList24.get_Item(num23).Level;
			if (_dictRogueBonus.ContainsKey(level))
			{
				if (_dictRogueBonus.get_Item(level) == null)
				{
					_dictRogueBonus.set_Item(level, new List<GameData_RogueBonus>());
				}
			}
			else
			{
				_dictRogueBonus.Add(level, new List<GameData_RogueBonus>());
			}
			_dictRogueBonus.get_Item(level).Add(dataList24.get_Item(num23));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonGeneral> dataList25);
		for (int num24 = 0; num24 < dataList25.Count; num24++)
		{
			int type3 = dataList25.get_Item(num24).type;
			if (_dictDungeonDaily.ContainsKey(type3))
			{
				if (_dictDungeonDaily.get_Item(type3) == null)
				{
					_dictDungeonDaily.set_Item(type3, new List<GameData_DungeonGeneral>());
				}
			}
			else
			{
				_dictDungeonDaily.Add(type3, new List<GameData_DungeonGeneral>());
			}
			_dictDungeonDaily.get_Item(type3).Add(dataList25.get_Item(num24));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssStage> dataList26);
		for (int num25 = 0; num25 < dataList26.Count; num25++)
		{
			GameData_AbyssStage gameData_AbyssStage = dataList26.get_Item(num25);
			string key2 = $"{gameData_AbyssStage.SeasonId}_{gameData_AbyssStage.Rank}";
			if (_dictAbyssStage.ContainsKey(key2))
			{
				if (_dictAbyssStage.get_Item(key2) == null)
				{
					_dictAbyssStage.set_Item(key2, new List<GameData_AbyssStage>());
				}
			}
			else
			{
				_dictAbyssStage.Add(key2, new List<GameData_AbyssStage>());
			}
			_dictAbyssStage.get_Item(key2).Add(gameData_AbyssStage);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ItemEffect> dataList27);
		for (int num26 = 0; num26 < dataList27.Count; num26++)
		{
			if (dataList27.get_Item(num26).type == 2)
			{
				GameData_Item value6 = null;
				string[] array = dataList27.get_Item(num26).ext1.Split(';');
				if (array.Length >= 2)
				{
					int.TryParse(array[0], out var result);
					value6 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				}
				if (_dictCharacterItemShard.ContainsKey(dataList27.get_Item(num26).value))
				{
					_dictCharacterItemShard.set_Item(dataList27.get_Item(num26).value, value6);
				}
				else
				{
					_dictCharacterItemShard.Add(dataList27.get_Item(num26).value, value6);
				}
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportLevel> dataList28);
		for (int num27 = 0; num27 < dataList28.Count; num27++)
		{
			if (_dictPassportExp.ContainsKey(dataList28.get_Item(num27).Level))
			{
				_dictPassportExp.set_Item(dataList28.get_Item(num27).Level, dataList28.get_Item(num27));
			}
			else
			{
				_dictPassportExp.Add(dataList28.get_Item(num27).Level, dataList28.get_Item(num27));
			}
		}
		for (int num28 = 0; num28 < 360; num28 += _vectorRotateCacheStep)
		{
			Quaternion quaternion = Quaternion.Euler(0f, num28, 0f);
			Vector3 forward = Vector3.forward;
			Vector3 item = quaternion * forward;
			_listVectorRotateYCache.Add(item);
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_HoldUpReplaceAttribute> dataList29);
		for (int num29 = 0; num29 < dataList29.Count; num29++)
		{
			if (!_dictHoldUpReplaceAttribute.ContainsKey(dataList29.get_Item(num29).replaceAttributeId))
			{
				_dictHoldUpReplaceAttribute.Add(dataList29.get_Item(num29).replaceAttributeId, new Dictionary<int, GameData_HoldUpReplaceAttribute>());
			}
			Dictionary<int, GameData_HoldUpReplaceAttribute> dictionary = _dictHoldUpReplaceAttribute.get_Item(dataList29.get_Item(num29).replaceAttributeId);
			if (!dictionary.ContainsKey(dataList29.get_Item(num29).level))
			{
				dictionary.Add(dataList29.get_Item(num29).level, dataList29.get_Item(num29));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_HoldUpDialog> dataList30);
		for (int num30 = 0; num30 < dataList30.Count; num30++)
		{
			if (!_dictHoldUpDialog.ContainsKey(dataList30.get_Item(num30).DialogId))
			{
				_dictHoldUpDialog.Add(dataList30.get_Item(num30).DialogId, new List<GameData_HoldUpDialog>());
			}
			List<GameData_HoldUpDialog> list6 = _dictHoldUpDialog.get_Item(dataList30.get_Item(num30).DialogId);
			if (!list6.Contains(dataList30.get_Item(num30)))
			{
				list6.Add(dataList30.get_Item(num30));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_HoldUpTalk> dataList31);
		for (int num31 = 0; num31 < dataList31.Count; num31++)
		{
			if (!_dictHoldUpTalk.ContainsKey(dataList31.get_Item(num31).TalkGroupId))
			{
				_dictHoldUpTalk.Add(dataList31.get_Item(num31).TalkGroupId, new List<GameData_HoldUpTalk> { dataList31.get_Item(num31) });
				continue;
			}
			if (_dictHoldUpTalk.get_Item(dataList31.get_Item(num31).TalkGroupId) == null)
			{
				_dictHoldUpTalk.set_Item(dataList31.get_Item(num31).TalkGroupId, new List<GameData_HoldUpTalk>());
			}
			_dictHoldUpTalk.get_Item(dataList31.get_Item(num31).TalkGroupId).Add(dataList31.get_Item(num31));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Help> dataList32);
		for (int num32 = 0; num32 < dataList32.Count; num32++)
		{
			if (!_dictHelp.ContainsKey(dataList32.get_Item(num32).page))
			{
				_dictHelp.Add(dataList32.get_Item(num32).page, new List<GameData_Help> { dataList32.get_Item(num32) });
				continue;
			}
			if (_dictHelp.get_Item(dataList32.get_Item(num32).page) == null)
			{
				_dictHelp.set_Item(dataList32.get_Item(num32).page, new List<GameData_Help>());
			}
			_dictHelp.get_Item(dataList32.get_Item(num32).page).Add(dataList32.get_Item(num32));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonChapterActivity> dataList33);
		for (int num33 = 0; num33 < dataList33.Count; num33++)
		{
			if (!_dictActivityDungeonChapter.ContainsKey(dataList33.get_Item(num33).activityId))
			{
				_dictActivityDungeonChapter.Add(dataList33.get_Item(num33).activityId, new List<GameData_DungeonChapterActivity> { dataList33.get_Item(num33) });
				continue;
			}
			if (_dictActivityDungeonChapter.get_Item(dataList33.get_Item(num33).activityId) == null)
			{
				_dictActivityDungeonChapter.set_Item(dataList33.get_Item(num33).activityId, new List<GameData_DungeonChapterActivity>());
			}
			_dictActivityDungeonChapter.get_Item(dataList33.get_Item(num33).activityId).Add(dataList33.get_Item(num33));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDramaActivity> dataList34);
		for (int num34 = 0; num34 < dataList34.Count; num34++)
		{
			if (!_dictActivityDungeonDrama.ContainsKey(dataList34.get_Item(num34).chapterId))
			{
				_dictActivityDungeonDrama.Add(dataList34.get_Item(num34).chapterId, new List<GameData_DungeonDramaActivity> { dataList34.get_Item(num34) });
				continue;
			}
			if (_dictActivityDungeonDrama.get_Item(dataList34.get_Item(num34).chapterId) == null)
			{
				_dictActivityDungeonDrama.set_Item(dataList34.get_Item(num34).chapterId, new List<GameData_DungeonDramaActivity>());
			}
			_dictActivityDungeonDrama.get_Item(dataList34.get_Item(num34).chapterId).Add(dataList34.get_Item(num34));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_WantedDifficultyReward> dataList35);
		for (int num35 = 0; num35 < dataList35.Count; num35++)
		{
			string key3 = $"{dataList35.get_Item(num35).OutputType}_{dataList35.get_Item(num35).Level}";
			if (!_dictWantedDifficultyReward.ContainsKey(key3))
			{
				_dictWantedDifficultyReward.Add(key3, dataList35.get_Item(num35));
			}
			else
			{
				_dictWantedDifficultyReward.set_Item(key3, dataList35.get_Item(num35));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RotationDungeon> dataList36);
		for (int num36 = 0; num36 < dataList36.Count; num36++)
		{
			int rotationId = dataList36.get_Item(num36).RotationId;
			if (!_dictRotateDungeons.ContainsKey(rotationId))
			{
				_dictRotateDungeons.Add(rotationId, new List<GameData_RotationDungeon> { dataList36.get_Item(num36) });
				continue;
			}
			if (_dictRotateDungeons.get_Item(rotationId) == null)
			{
				_dictRotateDungeons.set_Item(rotationId, new List<GameData_RotationDungeon>());
			}
			_dictRotateDungeons.get_Item(rotationId).Add(dataList36.get_Item(num36));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RotationReward> dataList37);
		for (int num37 = 0; num37 < dataList37.Count; num37++)
		{
			int rotationDungeonId = dataList37.get_Item(num37).RotationDungeonId;
			if (!_dictRotateRewards.ContainsKey(rotationDungeonId))
			{
				_dictRotateRewards.Add(rotationDungeonId, new List<GameData_RotationReward> { dataList37.get_Item(num37) });
				continue;
			}
			if (_dictRotateRewards.get_Item(rotationDungeonId) == null)
			{
				_dictRotateRewards.set_Item(rotationDungeonId, new List<GameData_RotationReward>());
			}
			_dictRotateRewards.get_Item(rotationDungeonId).Add(dataList37.get_Item(num37));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Rotation> dataList38);
		for (int num38 = 0; num38 < dataList38.Count; num38++)
		{
			int activityId = dataList38.get_Item(num38).ActivityId;
			if (!_dictRotate.ContainsKey(activityId))
			{
				_dictRotate.Add(activityId, new List<GameData_Rotation> { dataList38.get_Item(num38) });
				continue;
			}
			if (_dictRotate.get_Item(activityId) == null)
			{
				_dictRotate.set_Item(activityId, new List<GameData_Rotation>());
			}
			_dictRotate.get_Item(activityId).Add(dataList38.get_Item(num38));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CircuitDungeon> dataList39);
		for (int num39 = 0; num39 < dataList39.Count; num39++)
		{
			int chapterId2 = dataList39.get_Item(num39).ChapterId;
			if (!_dictCircuitDungeon.ContainsKey(chapterId2))
			{
				_dictCircuitDungeon.Add(chapterId2, new List<GameData_CircuitDungeon> { dataList39.get_Item(num39) });
				continue;
			}
			if (_dictCircuitDungeon.get_Item(chapterId2) == null)
			{
				_dictCircuitDungeon.set_Item(chapterId2, new List<GameData_CircuitDungeon>());
			}
			_dictCircuitDungeon.get_Item(chapterId2).Add(dataList39.get_Item(num39));
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssStamp> dataList40);
		for (int num40 = 0; num40 < dataList40.Count; num40++)
		{
			int itemId = dataList40.get_Item(num40).itemId;
			if (!_dictAbyssStamp.ContainsKey(itemId))
			{
				_dictAbyssStamp.Add(itemId, dataList40.get_Item(num40));
			}
			else
			{
				_dictAbyssStamp.set_Item(itemId, dataList40.get_Item(num40));
			}
		}
	}

	public static GameData_AbyssStamp GetAbyssStampByCItemId(int cItemId)
	{
		if (_dictAbyssStamp.ContainsKey(cItemId))
		{
			return _dictAbyssStamp.get_Item(cItemId);
		}
		return null;
	}

	public static List<GameData_AbyssStamp> GetAbyssStampByTag(int tag)
	{
		List<GameData_AbyssStamp> list = new List<GameData_AbyssStamp>();
		foreach (KeyValuePair<int, GameData_AbyssStamp> item in _dictAbyssStamp)
		{
			if (item.Value.tag == tag)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public static List<Vector2> TryParseCommonItemString(string itemString)
	{
		List<Vector2> list = new List<Vector2>();
		if (!string.IsNullOrEmpty(itemString))
		{
			string[] array = itemString.Split('|');
			if (array != null && array.Length != 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						string[] array2 = array[i].Split(';');
						if (array2.Length >= 2)
						{
							list.Add(new Vector2(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1])));
						}
					}
				}
			}
		}
		return list;
	}

	public static List<GameData_DungeonChapterActivity> GetAcitvityChapter(int actId)
	{
		if (_dictActivityDungeonChapter.ContainsKey(actId))
		{
			return _dictActivityDungeonChapter.get_Item(actId);
		}
		return null;
	}

	public static List<int> GetAllAcitvityChapterActId()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<GameData_DungeonChapterActivity>> item in _dictActivityDungeonChapter)
		{
			if (!list.Contains(item.Key))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static List<GameData_DungeonDramaActivity> GetAcitvityDungeonByChapter(int chapterId)
	{
		if (_dictActivityDungeonDrama.ContainsKey(chapterId))
		{
			return _dictActivityDungeonDrama.get_Item(chapterId);
		}
		return null;
	}

	public static List<GameData_Help> GetPageHelp(string page)
	{
		if (_dictHelp.ContainsKey(page))
		{
			return _dictHelp.get_Item(page);
		}
		return null;
	}

	public static List<Vector2> GetSuitStarDecomposition(int star)
	{
		List<Vector2> result = null;
		if (_dictSuitStarDecomposition.ContainsKey(star))
		{
			result = new List<Vector2>(_dictSuitStarDecomposition.get_Item(star));
		}
		return result;
	}

	public static List<Vector2> GetSuitDecomposition(int level, int star, int count)
	{
		List<Vector2> list = new List<Vector2>();
		if (_dictSuitLevel.ContainsKey(star))
		{
			List<GameData_EquipSuitLevel> list2 = _dictSuitLevel.get_Item(star);
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i).level != level)
				{
					continue;
				}
				string[] array = list2.get_Item(i).decompose.Split('|');
				if (array.Length == 0 || string.IsNullOrEmpty(array[0]))
				{
					break;
				}
				for (int j = 0; j < array.Length; j++)
				{
					string[] array2 = array[j].Split(';');
					if (array2.Length >= 2)
					{
						list.Add(new Vector2(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]) * count));
					}
				}
				break;
			}
		}
		return list;
	}

	public static List<VecInt2> GetAttrValueList(CharacterAttribute ca)
	{
		List<VecInt2> list = new List<VecInt2>();
		if (ca != null)
		{
			List<VecInt2> list2 = ca.ToValue();
			for (int i = 0; i < list2.Count; i++)
			{
				VecInt2 item = list2.get_Item(i);
				if (item.y > 0)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static GameData_EquipLevel GetEquipLevelData(int citemId, int level)
	{
		GameData_EquipLevel result = null;
		if (_dictEquipLevel.ContainsKey(citemId) && _dictEquipLevel.get_Item(citemId).ContainsKey(level))
		{
			result = _dictEquipLevel.get_Item(citemId).get_Item(level);
		}
		return result;
	}

	public static GameData_EquipLevelBreak GetEquipLevelLimit(int citemId, int levelBreak)
	{
		GameData_EquipLevelBreak result = null;
		if (_dictEquipLevelBreak.ContainsKey(citemId) && _dictEquipLevelBreak.get_Item(citemId).ContainsKey(levelBreak))
		{
			result = _dictEquipLevelBreak.get_Item(citemId).get_Item(levelBreak);
		}
		return result;
	}

	public static int GetEquipLvEdge(int citemId, int levelBreak)
	{
		if (_dictEquipLevelBreak.ContainsKey(citemId) && _dictEquipLevelBreak.get_Item(citemId).ContainsKey(levelBreak))
		{
			return _dictEquipLevelBreak.get_Item(citemId).get_Item(levelBreak).levelLimit;
		}
		return 1;
	}

	public static int GetEquipMaxBreakLv(int citemId)
	{
		int num = 1;
		if (_dictEquipLevelBreak.ContainsKey(citemId))
		{
			foreach (int key in _dictEquipLevelBreak.get_Item(citemId).Keys)
			{
				if (key > num)
				{
					num = key;
				}
			}
		}
		return num;
	}

	public static int GetBetweenEquipLevelExp(int citemId, int startLevel, int endLevel)
	{
		int num = 0;
		for (int i = startLevel; i < endLevel; i++)
		{
			num += GetEquipLvExpNeed(citemId, i);
		}
		return num;
	}

	public static int GetEquipLvExpNeed(int citemId, int in_lv)
	{
		if (_dictEquipLevel.ContainsKey(citemId))
		{
			Dictionary<int, GameData_EquipLevel> dictionary = _dictEquipLevel.get_Item(citemId);
			if (dictionary.ContainsKey(in_lv))
			{
				return dictionary.get_Item(in_lv).needExp;
			}
		}
		return 1;
	}

	public static int GetEquipMaxLevel(int citemId)
	{
		int num = 0;
		if (_dictEquipLevel.ContainsKey(citemId))
		{
			foreach (GameData_EquipLevel value in _dictEquipLevel.get_Item(citemId).Values)
			{
				if (num < value.level)
				{
					num = value.level;
				}
			}
		}
		return num;
	}

	public static int GetEquipSupplyExp(CompWeaponData compData)
	{
		int num = 0;
		if (compData.Valid() && compData.WeaponLevel != null)
		{
			num += compData.Proto.curexp;
			num += compData.WeaponLevel.offerExp;
		}
		return num;
	}

	public static int GetEquipLv(int citemId, int in_nowLv, int in_exp)
	{
		if (_dictEquipLevel.ContainsKey(citemId))
		{
			int i = in_nowLv;
			int num = in_exp;
			for (Dictionary<int, GameData_EquipLevel> dictionary = _dictEquipLevel.get_Item(citemId); dictionary.ContainsKey(i) && dictionary.get_Item(i).needExp != 0; i++)
			{
				num -= dictionary.get_Item(i).needExp;
				if (num < 0)
				{
					break;
				}
			}
			return i;
		}
		return 1;
	}

	public static List<GameData_Item> GetItemsByType(int type)
	{
		if (!_dictItemTypeList.ContainsKey(type))
		{
			List<GameData_Item> list = new List<GameData_Item>();
			Singleton<DataHub>.Get().GetDataList(out List<GameData_Item> dataList);
			for (int i = 0; i < dataList.Count; i++)
			{
				GameData_Item gameData_Item = dataList.get_Item(i);
				if (gameData_Item.itemType == type)
				{
					list.Add(gameData_Item);
				}
			}
			_dictItemTypeList.Add(type, list);
		}
		return _dictItemTypeList.get_Item(type);
	}

	public static List<GameData_TutorialStep> GetStepOfTutorial(int in_tutorialId, int in_conditionId)
	{
		Dictionary<int, List<GameData_TutorialStep>> dictionary = ((in_conditionId == 1) ? _dictTutorialStep1 : _dictTutorialStep2);
		if (dictionary.ContainsKey(in_tutorialId))
		{
			return dictionary.get_Item(in_tutorialId);
		}
		List<GameData_TutorialStep> list = new List<GameData_TutorialStep>();
		List<GameData_TutorialStep> dataList = new List<GameData_TutorialStep>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).tutorialId != in_tutorialId || dataList.get_Item(i).conditionId != in_conditionId)
			{
				continue;
			}
			int num = 0;
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j).ID < dataList.get_Item(i).ID)
				{
					num++;
				}
			}
			list.Insert(num, dataList.get_Item(i));
		}
		dictionary.Add(in_tutorialId, list);
		return list;
	}

	public static GameData_HoldUpReplaceAttribute GetHoldUpReplaceAttribute(int in_replaceAttributeId)
	{
		if (_dictHoldUpReplaceAttribute.ContainsKey(in_replaceAttributeId) && Singleton<PlayerManager>.Get().Master != null)
		{
			int level = Singleton<PlayerManager>.Get().Master.Level;
			if (_dictHoldUpReplaceAttribute.get_Item(in_replaceAttributeId).ContainsKey(level))
			{
				return _dictHoldUpReplaceAttribute.get_Item(in_replaceAttributeId).get_Item(level);
			}
		}
		return null;
	}

	public static GameData_EquipSuitMain GetSuitMainEntry(int entryId, int level)
	{
		GameData_EquipSuitMain result = null;
		if (_dictSuitMain.ContainsKey(entryId))
		{
			List<GameData_EquipSuitMain> list = _dictSuitMain.get_Item(entryId);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).level == level)
				{
					result = list.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public static int GetSuitMaxLevel(int rare)
	{
		int num = 0;
		if (_dictSuitLevel.ContainsKey(rare))
		{
			List<GameData_EquipSuitLevel> list = _dictSuitLevel.get_Item(rare);
			for (int i = 0; i < list.Count; i++)
			{
				if (num < list.get_Item(i).level)
				{
					num = list.get_Item(i).level;
				}
			}
		}
		return num;
	}

	public static int GetSuitNeedExp(int rare, int from, int to)
	{
		int num = 0;
		if (_dictSuitLevel.ContainsKey(rare))
		{
			List<GameData_EquipSuitLevel> list = _dictSuitLevel.get_Item(rare);
			for (int i = 0; i < list.Count; i++)
			{
				if (from <= list.get_Item(i).level && list.get_Item(i).level < to)
				{
					num += list.get_Item(i).needExp;
				}
			}
		}
		return num;
	}

	public static GameData_EquipAwake GetEquipAwakeData(int citemId, int awake)
	{
		GameData_EquipAwake result = null;
		if (_dictEquipAwake.ContainsKey(citemId) && _dictEquipAwake.get_Item(citemId).ContainsKey(awake))
		{
			result = _dictEquipAwake.get_Item(citemId).get_Item(awake);
		}
		return result;
	}

	public static List<VecStrInt> GetEquipAwakeAttrMainList(GameData_EquipAwake equipAwakeData)
	{
		List<VecStrInt> list = new List<VecStrInt>();
		if (equipAwakeData != null)
		{
			list.Add(new VecStrInt(Localization.Get("CS_AutoExportText2"), equipAwakeData.equipAttackBonus));
			list.Add(new VecStrInt(Localization.Get("CS_AutoExportText3"), equipAwakeData.equipHpBonus));
		}
		return list;
	}

	public static List<VecInt2> GetEquipAwakeAttrDevilList(GameData_EquipAwake equipAwakeData)
	{
		List<VecInt2> list = new List<VecInt2>();
		CharacterAttribute characterAttribute = new CharacterAttribute();
		if (equipAwakeData != null)
		{
			characterAttribute.Refresh(equipAwakeData);
			List<VecInt2> list2 = characterAttribute.ToValue();
			for (int i = 0; i < list2.Count; i++)
			{
				VecInt2 item = list2.get_Item(i);
				if (item.y > 0)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static int GetEquipMaxAwake(int citemId)
	{
		int num = 0;
		if (_dictEquipAwake.ContainsKey(citemId))
		{
			foreach (GameData_EquipAwake value in _dictEquipAwake.get_Item(citemId).Values)
			{
				if (num < value.level)
				{
					num = value.level;
				}
			}
		}
		return num;
	}

	public static GameData_EquipSuit GetEquipSuit(int citemId)
	{
		GameData_EquipSuit result = null;
		foreach (Dictionary<int, GameData_EquipSuit> value in _dictSuit.Values)
		{
			if (value.ContainsKey(citemId))
			{
				result = value.get_Item(citemId);
				break;
			}
		}
		return result;
	}

	public static GameData_EquipSuitLevel GetEquipSuitLevelData(int rare, int level)
	{
		GameData_EquipSuitLevel result = null;
		if (_dictSuitLevel.ContainsKey(rare))
		{
			List<GameData_EquipSuitLevel> list = _dictSuitLevel.get_Item(rare);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).level == level)
				{
					result = list.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public static GameData_EquipEntry GetEquipSuitEntryData(int entryId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_EquipEntry>(entryId);
	}

	public static GameData_EquipSuitGroup GetEquipSuitGroupData(int groupId)
	{
		GameData_EquipSuitGroup result = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitGroup> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ID == groupId)
			{
				result = dataList.get_Item(i);
			}
		}
		return result;
	}

	public static bool IsBuffDataHasAlias(int in_buffId, string in_alias)
	{
		if (!string.IsNullOrEmpty(in_alias) && _dictBuffDataAlias.ContainsKey(in_buffId))
		{
			return _dictBuffDataAlias.get_Item(in_buffId).LineSpliteContain_and(in_alias);
		}
		return false;
	}

	public static GameData_Equip GetEquipDataOfItemCsvId(int csvId)
	{
		GameData_Equip value = null;
		_dictEquip.TryGetValue(csvId, out value);
		return value;
	}

	public static TaskData GetTaskData(int in_taskId)
	{
		TaskData result = null;
		if (_dictAllTask.ContainsKey(in_taskId))
		{
			result = _dictAllTask.get_Item(in_taskId);
		}
		return result;
	}

	public static Dictionary<int, TaskData> GetAllTaskData()
	{
		return _dictAllTask;
	}

	public static int GetItemEffectValue(int itemId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(itemId)?.value ?? 0;
	}

	public static List<ItemData> GetItemUseCostItems(int itemId)
	{
		List<ItemData> result = new List<ItemData>();
		GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(itemId);
		if (data != null)
		{
			result = GLMisc.ParseItemListFromStr_noCache(data.costItem);
		}
		return result;
	}

	public static List<ItemData> GetItemUseRewardShow(int itemId)
	{
		List<ItemData> result = new List<ItemData>();
		GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(itemId);
		if (data != null)
		{
			result = GLMisc.ParseItemListFromStr_noCache(data.rewardShow);
		}
		return result;
	}

	public static int GetItemUseCostGold(int itemId)
	{
		GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(itemId);
		if (data != null)
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(data.costItem);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == 2)
				{
					return list.get_Item(i).y;
				}
			}
		}
		return 0;
	}

	public static int GetItemStaminaValue(int itemId)
	{
		int result = 0;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
		if (data != null)
		{
			List<Vector4> showItemsByString = GetShowItemsByString(data.extraTip);
			if (showItemsByString.Count > 0)
			{
				return (int)showItemsByString.get_Item(0).get_Item(1);
			}
		}
		return result;
	}

	public static GameData_ItemEffect GetItemEffectDataCanComposeBuddy(int in_buddyId)
	{
		List<GameData_ItemEffect> dataList = new List<GameData_ItemEffect>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_ItemEffect gameData_ItemEffect = dataList.get_Item(i);
			if (gameData_ItemEffect.type == 4)
			{
				int result = 0;
				int.TryParse(gameData_ItemEffect.ext1, out result);
				if (result == in_buddyId)
				{
					return gameData_ItemEffect;
				}
			}
		}
		return null;
	}

	public static GameData_Item GetCharacterItemShard(int buddyId)
	{
		_dictCharacterItemShard.TryGetValue(buddyId, out var value);
		return value;
	}

	public static int GetCharacterIdByShard(int shardId)
	{
		foreach (KeyValuePair<int, GameData_Item> item in _dictCharacterItemShard)
		{
			if (item.Value.ID == shardId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static VecInt2 GetBuddyIdCanBeComposedByItemEffect(GameData_Item in_itemDara)
	{
		if (in_itemDara != null && in_itemDara.itemType == 33)
		{
			GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(in_itemDara.ID);
			if (data != null && data.type == 4)
			{
				int result = 0;
				int.TryParse(data.ext1, out result);
				return new VecInt2(result, data.value);
			}
		}
		return VecInt2.minusOne;
	}

	public static List<Skill> GetSkillList(Buddy buddy)
	{
		List<Skill> list = new List<Skill>();
		if (buddy != null)
		{
			Character bindChar = buddy.BindChar;
			Dictionary<int, Skill> skillDict = bindChar.SkillSystem.SkillDict;
			List<GameData_Skill> buddySkillIDs = bindChar.SkillSystem.GetBuddySkillIDs();
			for (int i = 0; i < buddySkillIDs.Count; i++)
			{
				Skill value = null;
				skillDict.TryGetValue(buddySkillIDs.get_Item(i).ID, out value);
				list.Add(value);
			}
		}
		return list;
	}

	public static List<GameData_SkillLevel> GetSkillLevels(int in_skillId, bool in_onlyCountCanUpgrade = false)
	{
		List<GameData_SkillLevel> list = new List<GameData_SkillLevel>();
		List<GameData_SkillLevel> dataList = new List<GameData_SkillLevel>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_SkillLevel gameData_SkillLevel = dataList.get_Item(i);
			if (gameData_SkillLevel != null && gameData_SkillLevel.skillId == in_skillId && (!in_onlyCountCanUpgrade || gameData_SkillLevel.awakenLevel > 0))
			{
				list.Add(gameData_SkillLevel);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			GameData_SkillLevel gameData_SkillLevel2 = list.get_Item(j);
			for (int k = j + 1; k < list.Count; k++)
			{
				if (list.get_Item(k).skillLevel < gameData_SkillLevel2.skillLevel)
				{
					gameData_SkillLevel2 = list.get_Item(k);
				}
			}
			list.Remove(gameData_SkillLevel2);
			list.Insert(j, gameData_SkillLevel2);
		}
		return list;
	}

	public static GameData_SkillLevel GetSkillLevelData(int in_skillId, int level)
	{
		if (_dictSkillLevel.ContainsKey(in_skillId))
		{
			List<GameData_SkillLevel> list = _dictSkillLevel.get_Item(in_skillId);
			for (int i = 0; i < list.Count; i++)
			{
				GameData_SkillLevel gameData_SkillLevel = list.get_Item(i);
				if (gameData_SkillLevel.skillLevel == level)
				{
					return gameData_SkillLevel;
				}
			}
		}
		return null;
	}

	public static void ClearDictItemId()
	{
		_dictItem64Id32.Clear();
		_dictItem32Id64.Clear();
	}

	public static bool IsItemUidAdded(long in_itemId)
	{
		return _dictItem64Id32.ContainsKey(in_itemId);
	}

	public static void AddDictItemId(long in_uid, int in_csvId)
	{
		if (!_dictItem64Id32.ContainsKey(in_uid))
		{
			_dictItem64Id32.Add(in_uid, in_csvId);
		}
		else if (_dictItem64Id32.get_Item(in_uid) != in_csvId)
		{
			Debug.LogError("same uid item:" + in_uid + ":" + _dictItem64Id32.get_Item(in_uid) + in_csvId);
		}
		if (!_dictItem32Id64.ContainsKey(in_csvId))
		{
			_dictItem32Id64.Add(in_csvId, in_uid);
		}
	}

	public static long GetItemUid(int in_csvId)
	{
		return GetMyItem(in_csvId)?.itemId ?? 0;
	}

	public static int GetItemCsvId(long in_id)
	{
		if (_dictItem64Id32.ContainsKey(in_id))
		{
			return _dictItem64Id32.get_Item(in_id);
		}
		if (in_id > 0)
		{
			Debug.LogError("error uid:" + in_id);
		}
		return (int)in_id;
	}

	public static int CsvId(this ProtoData_Item in_item)
	{
		return in_item.cItemId;
	}

	public static GameData_Item CsvData(this ProtoData_Item in_item)
	{
		return in_item?.Csv;
	}

	public static ProtoData_Item GetItem(Player in_player, long in_itemId)
	{
		return in_player?.PackageSubSystem.GetItem(in_itemId);
	}

	public static bool IsEquipWeared(Player in_player, long in_equipId)
	{
		if (in_player == null)
		{
			return false;
		}
		if (in_player.BuddySubSystem != null && in_player.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < in_player.BuddySubSystem.Collection.Length; i++)
			{
				Buddy buddy = in_player.BuddySubSystem.Collection[i];
				if (buddy != null && buddy.EquipWear.IsEquiped(in_equipId) && in_equipId > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static Buddy GetEquipWearer(Player in_player, long in_equipId)
	{
		Buddy result = null;
		if (in_player == null)
		{
			return result;
		}
		if (in_player.BuddySubSystem != null && in_player.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < in_player.BuddySubSystem.Collection.Length; i++)
			{
				Buddy buddy = in_player.BuddySubSystem.Collection[i];
				if (buddy != null && buddy.EquipWear.IsEquiped(in_equipId) && in_equipId > 0)
				{
					result = buddy;
					break;
				}
			}
		}
		return result;
	}

	public static void SavePlayerCityPosition()
	{
		if (MonoSingleton<WorldSceneMgr>.Valid())
		{
			int currentWorldID = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldID;
			GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(currentWorldID);
			if (data != null && data.type == 1)
			{
				PLCP pLCP = new PLCP();
				pLCP.world_id = currentWorldID;
				Singleton<PlayerDataCacheManager>.Get().Save(pLCP);
			}
		}
	}

	public static bool LoadPlayerCity(out int ot_worldId)
	{
		ot_worldId = 1;
		List<PLCP> list = Singleton<PlayerDataCacheManager>.Get().Load<PLCP>();
		if (list != null && list.Count > 0)
		{
			PLCP pLCP = list.get_Item(0);
			if (pLCP != null)
			{
				ot_worldId = pLCP.world_id;
				return true;
			}
		}
		return false;
	}

	public static Skill GetMasterSkill(int in_skillId)
	{
		if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length; i++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i];
				if (buddy == null || buddy.Characters == null)
				{
					continue;
				}
				for (int j = 0; j < buddy.Characters.Length; j++)
				{
					Character character = buddy.Characters[j];
					if (!(character != null))
					{
						continue;
					}
					List<Skill> list = new List<Skill>();
					GLMisc.GetSkillOfCharacter(character, list);
					for (int k = 0; k < list.Count; k++)
					{
						Skill skill = list.get_Item(k);
						if (skill != null && skill.Data != null && skill.Data.ID == in_skillId)
						{
							return skill;
						}
					}
				}
			}
		}
		return null;
	}

	public static GameData_Skill GetOugiSkillOfCharacter(Character in_buddyChar)
	{
		List<Skill> list = new List<Skill>();
		GLMisc.GetSkillOfCharacter(in_buddyChar, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && list.get_Item(i).Data != null && list.get_Item(i).Data.type == 5)
			{
				return list.get_Item(i).Data;
			}
		}
		return null;
	}

	public static string GetAttributeDesc(int in_attrKey, Buddy in_buddy, int in_value)
	{
		string result = string.Empty;
		if (in_attrKey == -2)
		{
			if (in_buddy == null)
			{
				result = string.Empty;
			}
			int buddyMaxLevel = GetBuddyMaxLevel(in_buddy, in_value);
			result = string.Format(Localization.Get("Code_GLMisc__attriDesc24"), buddyMaxLevel);
		}
		return result;
	}

	public static string GetSkillAttributeDesc(int in_skillId, SkillAttribute in_sa)
	{
		string text = string.Empty;
		if (in_sa != null)
		{
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(in_skillId);
			if (data != null)
			{
				text = text + data.name + " ";
			}
			for (SkillAttribKey skillAttribKey = SkillAttribKey.LevelAdd; skillAttribKey < SkillAttribKey.Max; skillAttribKey++)
			{
				int num = in_sa.Get(skillAttribKey);
				if (num != 0)
				{
					text = text + " " + GLMisc.GetSkillAttributeKeyDesc(skillAttribKey, num);
				}
			}
		}
		return text;
	}

	public static int GetMyItemNumber(int in_csvId)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.PackageSubSystem != null)
		{
			return Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId);
		}
		return 0;
	}

	public static ProtoData_Item GetMyItem(int in_csvId)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.PackageSubSystem != null)
		{
			return Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(in_csvId);
		}
		return null;
	}

	public static int GetNowDungeonTimeLimit(GameData_Dungeon in_DungeonData)
	{
		int result = 0;
		if (in_DungeonData == null)
		{
			return result;
		}
		if (!string.IsNullOrEmpty(in_DungeonData.loseCondition))
		{
			string[] array = in_DungeonData.loseCondition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				VecIntIntStr vecIntIntStr = GLMisc.ParseVecIISFromStr_cache(array[i]);
				if (vecIntIntStr.x == 16)
				{
					int.TryParse(vecIntIntStr.z, out var result2);
					result = result2;
				}
			}
		}
		if (!string.IsNullOrEmpty(in_DungeonData.endCondition))
		{
			string[] array2 = in_DungeonData.endCondition.Split('|');
			for (int j = 0; j < array2.Length; j++)
			{
				VecIntIntStr vecIntIntStr2 = GLMisc.ParseVecIISFromStr_cache(array2[j]);
				if (vecIntIntStr2.x == 23)
				{
					int.TryParse(vecIntIntStr2.z, out var result3);
					result = result3;
				}
			}
		}
		return result;
	}

	public static int GetNowDungeonAutoPassTime(GameData_Dungeon in_DungeonData)
	{
		int result = 0;
		if (in_DungeonData == null)
		{
			return result;
		}
		if (!string.IsNullOrEmpty(in_DungeonData.endCondition))
		{
			string[] array = in_DungeonData.endCondition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				VecIntIntStr vecIntIntStr = GLMisc.ParseVecIISFromStr_cache(array[i]);
				if (vecIntIntStr.x == 23)
				{
					int.TryParse(vecIntIntStr.z, out var result2);
					result = result2;
					break;
				}
			}
		}
		return result;
	}

	public static Dictionary<long, long> SortItemOrder(List<ProtoData_Item> mo_itemList, EnumItemSort in_sortType, bool in_asce)
	{
		Dictionary<long, long> dictionary = new Dictionary<long, long>();
		if (mo_itemList == null)
		{
			return dictionary;
		}
		bool in_desc = !in_asce;
		List<EnumItemSort> list = new List<EnumItemSort>
		{
			EnumItemSort.Type,
			EnumItemSort.Rare,
			EnumItemSort.Star,
			EnumItemSort.Level
		};
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == in_sortType)
			{
				list.RemoveAt(i);
				list.Add(in_sortType);
				break;
			}
		}
		sortItemOrder_csv(mo_itemList, in_desc, dictionary);
		long num = 1L;
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j) == EnumItemSort.Level)
			{
				addItemWeight_level(mo_itemList, in_desc, dictionary, num);
			}
			else if (list.get_Item(j) == EnumItemSort.Rare)
			{
				addItemWeight_rare(mo_itemList, in_desc, dictionary, num);
			}
			else if (list.get_Item(j) == EnumItemSort.Star)
			{
				addItemWeight_star(mo_itemList, in_desc, dictionary, num);
			}
			else if (list.get_Item(j) == EnumItemSort.Type)
			{
				addItemWeight_type(mo_itemList, in_desc, dictionary, num);
			}
			num *= 1000;
		}
		sortItemOrder_weight(mo_itemList, in_desc, dictionary);
		return dictionary;
	}

	private static void sortItemOrder_csv(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> out_dictWeight)
	{
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) == null)
			{
				continue;
			}
			int num = mo_itemList.get_Item(i).CsvId();
			int num2 = i;
			for (int j = num2; j < mo_itemList.Count; j++)
			{
				ProtoData_Item protoData_Item = mo_itemList.get_Item(j);
				if (protoData_Item.itemId > 0 && ((in_desc && protoData_Item.CsvId() > num) || (!in_desc && protoData_Item.CsvId() < num)))
				{
					num = protoData_Item.CsvId();
					num2 = j;
				}
			}
			if (!out_dictWeight.ContainsKey(mo_itemList.get_Item(num2).itemId))
			{
				out_dictWeight.Add(mo_itemList.get_Item(num2).itemId, 0L);
			}
			if (num2 != i)
			{
				ProtoData_Item value = mo_itemList.get_Item(i);
				mo_itemList.set_Item(i, mo_itemList.get_Item(num2));
				mo_itemList.set_Item(num2, value);
			}
		}
	}

	private static void sortItemOrder_weight(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> in_dictWeight)
	{
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) == null || !in_dictWeight.ContainsKey(mo_itemList.get_Item(i).itemId))
			{
				continue;
			}
			long num = in_dictWeight.get_Item(mo_itemList.get_Item(i).itemId);
			int num2 = i;
			for (int j = num2; j < mo_itemList.Count; j++)
			{
				ProtoData_Item protoData_Item = mo_itemList.get_Item(j);
				if (protoData_Item.itemId > 0 && in_dictWeight.ContainsKey(protoData_Item.itemId))
				{
					long num3 = in_dictWeight.get_Item(protoData_Item.itemId);
					if ((in_desc && num3 > num) || (!in_desc && num3 < num))
					{
						num = num3;
						num2 = j;
					}
				}
			}
			if (num2 != i)
			{
				ProtoData_Item item = mo_itemList.get_Item(num2);
				mo_itemList.RemoveAt(num2);
				mo_itemList.Insert(i, item);
			}
		}
	}

	private static void addItemWeight_star(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> mo_dictWeight, long in_weight)
	{
		List<long> list = new List<long>();
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) != null && mo_itemList.get_Item(i).itemId > 0 && mo_dictWeight.ContainsKey(mo_itemList.get_Item(i).itemId) && !list.Contains(mo_itemList.get_Item(i).itemId))
			{
				list.Add(mo_itemList.get_Item(i).itemId);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(mo_itemList.get_Item(i).cItemId);
				if (data != null)
				{
					mo_dictWeight.get_Item(mo_itemList.get_Item(i).itemId) += data.rare * in_weight;
				}
			}
		}
	}

	private static void addItemWeight_level(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> mo_dictWeight, long in_weight)
	{
		List<long> list = new List<long>();
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) != null && mo_itemList.get_Item(i).itemId > 0 && mo_dictWeight.ContainsKey(mo_itemList.get_Item(i).itemId) && !list.Contains(mo_itemList.get_Item(i).itemId))
			{
				list.Add(mo_itemList.get_Item(i).itemId);
				mo_dictWeight.get_Item(mo_itemList.get_Item(i).itemId) += mo_itemList.get_Item(i).level * in_weight;
			}
		}
	}

	private static void addItemWeight_rare(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> mo_dictWeight, long in_weight)
	{
		List<long> list = new List<long>();
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) != null && mo_itemList.get_Item(i).itemId > 0)
			{
				GameData_Item csv = mo_itemList.get_Item(i).Csv;
				if (csv != null && mo_dictWeight.ContainsKey(mo_itemList.get_Item(i).itemId) && !list.Contains(mo_itemList.get_Item(i).itemId))
				{
					list.Add(mo_itemList.get_Item(i).itemId);
					mo_dictWeight.get_Item(mo_itemList.get_Item(i).itemId) += csv.rare * in_weight;
				}
			}
		}
	}

	private static void addItemWeight_type(List<ProtoData_Item> mo_itemList, bool in_desc, Dictionary<long, long> mo_dictWeight, long in_weight)
	{
		List<long> list = new List<long>();
		for (int i = 0; i < mo_itemList.Count; i++)
		{
			if (mo_itemList.get_Item(i) != null && mo_itemList.get_Item(i).itemId > 0)
			{
				GameData_Item csv = mo_itemList.get_Item(i).Csv;
				if (csv != null && mo_dictWeight.ContainsKey(mo_itemList.get_Item(i).itemId) && !list.Contains(mo_itemList.get_Item(i).itemId))
				{
					list.Add(mo_itemList.get_Item(i).itemId);
					mo_dictWeight.get_Item(mo_itemList.get_Item(i).itemId) += csv.itemSortType * in_weight;
				}
			}
		}
	}

	public static int GetBuddyMaxLevel(Buddy in_buddy, int in_levelBreak)
	{
		int result = 1;
		if (in_buddy != null && _dictCharacterLevelBreak.ContainsKey(in_buddy.ID))
		{
			List<GameData_CharacterLevelBreak> list = _dictCharacterLevelBreak.get_Item(in_buddy.ID);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).rank <= in_levelBreak)
				{
					result = list.get_Item(i).levelLimit;
				}
				else if (list.get_Item(i).rank > in_levelBreak)
				{
					break;
				}
			}
		}
		return result;
	}

	public static int GetCharacterAwakenStage(int in_buddyId, int _level)
	{
		if (_dictCharacterAwaken.ContainsKey(in_buddyId))
		{
			List<GameData_CharacterAwaken> list = _dictCharacterAwaken.get_Item(in_buddyId);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).level == _level)
				{
					return list.get_Item(i).childlevel;
				}
			}
		}
		return 0;
	}

	public static List<GameData_CharacterAwaken> GetCharacterAwakenDataList(int in_buddyId)
	{
		if (_dictCharacterAwaken.ContainsKey(in_buddyId))
		{
			return _dictCharacterAwaken.get_Item(in_buddyId);
		}
		return new List<GameData_CharacterAwaken>();
	}

	public static List<GameData_CharacterAwaken> GetCharacterAwakenStageDataList(int in_buddyId, int _level)
	{
		List<GameData_CharacterAwaken> list = new List<GameData_CharacterAwaken>();
		if (_dictCharacterAwaken.ContainsKey(in_buddyId))
		{
			List<GameData_CharacterAwaken> list2 = _dictCharacterAwaken.get_Item(in_buddyId);
			int characterAwakenStage = GetCharacterAwakenStage(in_buddyId, _level);
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i).childlevel == characterAwakenStage)
				{
					list.Add(list2.get_Item(i));
				}
			}
		}
		return list;
	}

	public static List<GameData_CharacterAwaken> GetCharacterAwakenStageDataListByStageLv(int in_buddyId, int _stageLv)
	{
		List<GameData_CharacterAwaken> list = new List<GameData_CharacterAwaken>();
		if (_dictCharacterAwaken.ContainsKey(in_buddyId))
		{
			List<GameData_CharacterAwaken> list2 = _dictCharacterAwaken.get_Item(in_buddyId);
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i).showlevel == _stageLv)
				{
					list.Add(list2.get_Item(i));
				}
			}
		}
		return list;
	}

	public static GameData_CharacterAwaken GetAwakenData(int in_buddyId, int in_awake)
	{
		if (_dictCharacterAwaken.ContainsKey(in_buddyId) && in_awake - 1 >= 0 && in_awake - 1 < _dictCharacterAwaken.get_Item(in_buddyId).Count)
		{
			return _dictCharacterAwaken.get_Item(in_buddyId).get_Item(in_awake - 1);
		}
		return null;
	}

	public static int GetCharacterAwakenMaxLevel(int in_buddyId)
	{
		int num = 1;
		if (_dictCharacterAwaken.ContainsKey(in_buddyId))
		{
			List<GameData_CharacterAwaken> list = _dictCharacterAwaken.get_Item(in_buddyId);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).level > num)
				{
					num = list.get_Item(i).level;
				}
			}
		}
		return num;
	}

	public static GameData_CharacterAwaken GetAwakenData(this Buddy buddy)
	{
		return GetAwakenData(buddy.ID, buddy.Awaken);
	}

	public static GameData_CharacterAwaken GetLastAwakenDataByStageLv(int in_buddyId, int _stageLv)
	{
		List<GameData_CharacterAwaken> characterAwakenStageDataListByStageLv = GetCharacterAwakenStageDataListByStageLv(in_buddyId, _stageLv);
		if (characterAwakenStageDataListByStageLv.Count > 0)
		{
			return characterAwakenStageDataListByStageLv.get_Item(characterAwakenStageDataListByStageLv.Count - 1);
		}
		return null;
	}

	public static List<VecStrInt> GetAwakenDataAttrList(GameData_CharacterAwaken awakenData)
	{
		List<VecStrInt> list = new List<VecStrInt>();
		if (awakenData != null)
		{
			list.Add(new VecStrInt(Localization.Get("CS_AutoExportText4"), awakenData.GetAttribute(0)));
			list.Add(new VecStrInt(Localization.Get("CS_AutoExportText5"), awakenData.GetAttribute(1)));
			list.Add(new VecStrInt(Localization.Get("CS_AutoExportText6"), awakenData.GetAttribute(2)));
			list.Add(new VecStrInt(GLMisc.GetAttributeTitle(4), awakenData.GetAttribute(4)));
		}
		return list;
	}

	public static int GetCharacterAwakenMaxNeedShard(int shardId)
	{
		int characterIdByShard = GetCharacterIdByShard(shardId);
		Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(characterIdByShard);
		if (buddy != null && _dictCharacterAwaken.ContainsKey(characterIdByShard))
		{
			int awaken = buddy.Awaken;
			int num = 0;
			List<GameData_CharacterAwaken> list = _dictCharacterAwaken.get_Item(characterIdByShard);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).level <= awaken)
				{
					continue;
				}
				List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(list.get_Item(i).costItems);
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j).x == shardId)
					{
						num += list2.get_Item(j).y;
					}
				}
			}
			return num;
		}
		return 99999999;
	}

	public static int GetOpenSkillMaxLevel(int in_buddyId, int in_awake)
	{
		if (_dictCharacterAwaken.ContainsKey(in_buddyId) && in_awake - 1 < _dictCharacterAwaken.get_Item(in_buddyId).Count)
		{
			_ = 0;
		}
		return 0;
	}

	public static Dictionary<int, int> GetSkillIncrement(int in_buddyId, int in_awake)
	{
		Dictionary<int, int> result = new Dictionary<int, int>();
		if (_dictCharacterAwaken.ContainsKey(in_buddyId) && in_awake - 1 < _dictCharacterAwaken.get_Item(in_buddyId).Count)
		{
			_ = 1;
		}
		return result;
	}

	public static List<int> GetStaminiaItems()
	{
		return new List<int>
		{
			GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA1),
			GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA2),
			GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA3)
		};
	}

	public static int GetPackageHaveStaminiaItem()
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA1);
		int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA2);
		int num3 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ITEM_STAMINIA3);
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.PackageSubSystem != null)
		{
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num) > 0)
			{
				return num;
			}
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num2) > 0)
			{
				return num2;
			}
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num3) > 0)
			{
				return num3;
			}
		}
		return -1;
	}

	public static GameData_Model GetDefaultModelOfBuddy(int in_buddyId)
	{
		GameData_Model gameData_Model = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_ModelAvatar gameData_ModelAvatar = dataList.get_Item(i);
			if (gameData_ModelAvatar.defaultModel != 0 && gameData_ModelAvatar.charId == in_buddyId)
			{
				gameData_Model = Singleton<DataHub>.Get().GetData<GameData_Model>(gameData_ModelAvatar.modelId);
				break;
			}
		}
		if (gameData_Model == null)
		{
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(in_buddyId);
			if (data != null)
			{
				gameData_Model = Singleton<DataHub>.Get().GetData<GameData_Model>(data.model);
			}
		}
		return gameData_Model;
	}

	public static Buddy GetBuddyData(ProtoData_characterInfo characterInfo, Player player)
	{
		Buddy result = null;
		if (characterInfo == null || characterInfo._skills == null || characterInfo._skills.Length == 0)
		{
			return result;
		}
		GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(characterInfo.id);
		if (data == null)
		{
			return result;
		}
		if (player == null || player.BuddySubSystem == null)
		{
			result = new Buddy(data, player);
			result.Refresh(characterInfo);
		}
		else
		{
			result = player.BuddySubSystem.GetBuddy(characterInfo.id);
		}
		return result;
	}

	public static string GetLiPortraitBySkin(Character character)
	{
		string result = string.Empty;
		if (character == null)
		{
			return result;
		}
		GameData_ModelAvatar gameData_ModelAvatar = character.Avatar?.Data;
		if (gameData_ModelAvatar != null)
		{
			result = gameData_ModelAvatar.icon;
		}
		else if (character.Data != null)
		{
			if (_dictAvatars.ContainsKey(character.Data.ID))
			{
				List<GameData_ModelAvatar> list = _dictAvatars.get_Item(character.Data.ID);
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i) != null && list.get_Item(i).defaultModel == 1)
					{
						result = list.get_Item(i).icon;
					}
				}
			}
			else
			{
				result = character.Data.icon;
			}
		}
		return result;
	}

	public static string GetDefaultLiPortrait(int charId)
	{
		string result = string.Empty;
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(charId);
		if (data != null)
		{
			result = data.icon;
		}
		return result;
	}

	public static GameData_ModelAvatar GetModelAvatarData(int charId)
	{
		if (_dictAvatars.ContainsKey(charId))
		{
			List<GameData_ModelAvatar> list = _dictAvatars.get_Item(charId);
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return null;
	}

	public static string GetClearanceLvName(int in_lv)
	{
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(in_lv);
		if (data != null)
		{
			return data.name;
		}
		return in_lv.ToString();
	}

	public static Buddy GetBuddyOfMine(int in_buddyId)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length; i++)
			{
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i] != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i].ID == in_buddyId)
				{
					return Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i];
				}
			}
		}
		return null;
	}

	public static int GetBuddyLv(int in_characterId, int in_nowLv, int in_exp)
	{
		if (_dictCharLvExp.ContainsKey(in_characterId))
		{
			int i = in_nowLv;
			int num = in_exp;
			for (Dictionary<int, int> dictionary = _dictCharLvExp.get_Item(in_characterId); dictionary.ContainsKey(i) && dictionary.get_Item(i) != 0; i++)
			{
				num -= dictionary.get_Item(i);
				if (num < 0)
				{
					break;
				}
			}
			return i;
		}
		return 1;
	}

	public static int GetBuddyLvExpNeed(int in_characterId, int in_lv)
	{
		if (_dictCharLvExp.ContainsKey(in_characterId))
		{
			Dictionary<int, int> dictionary = _dictCharLvExp.get_Item(in_characterId);
			if (dictionary.ContainsKey(in_lv))
			{
				return dictionary.get_Item(in_lv);
			}
		}
		return 1;
	}

	public static int GetBetweenLevelExp(int buddyId, int startLevel, int endLevel)
	{
		int num = 0;
		for (int i = startLevel; i < endLevel; i++)
		{
			num += GetBuddyLvExpNeed(buddyId, i);
		}
		return num;
	}

	public static int GetBuddyLvEdge(int in_buddyId, int in_lvBreak)
	{
		if (_dictCharacterLevelBreak.ContainsKey(in_buddyId))
		{
			if (0 <= in_lvBreak && in_lvBreak < _dictCharacterLevelBreak.get_Item(in_buddyId).Count)
			{
				return _dictCharacterLevelBreak.get_Item(in_buddyId).get_Item(in_lvBreak).levelLimit;
			}
		}
		return 1;
	}

	public static GameData_CharacterLevelBreak GetCharacterLvBreak(int in_buddyId, int in_lvBreak)
	{
		if (_dictCharacterLevelBreak.ContainsKey(in_buddyId))
		{
			if (0 <= in_lvBreak && in_lvBreak < _dictCharacterLevelBreak.get_Item(in_buddyId).Count)
			{
				return _dictCharacterLevelBreak.get_Item(in_buddyId).get_Item(in_lvBreak);
			}
		}
		return null;
	}

	public static int GetBuddyLvMax(int in_buddyId)
	{
		if (_dictCharacterLevelBreak.ContainsKey(in_buddyId) && _dictCharacterLevelBreak.get_Item(in_buddyId).Count > 0)
		{
			return _dictCharacterLevelBreak.get_Item(in_buddyId).get_Item(_dictCharacterLevelBreak.get_Item(in_buddyId).Count - 1).levelLimit;
		}
		return 1;
	}

	public static int GetBuddyLevelBreakMax(int in_buddyId)
	{
		if (_dictCharacterLevelBreak.ContainsKey(in_buddyId) && _dictCharacterLevelBreak.get_Item(in_buddyId).Count > 0)
		{
			return _dictCharacterLevelBreak.get_Item(in_buddyId).get_Item(_dictCharacterLevelBreak.get_Item(in_buddyId).Count - 1).rank;
		}
		return 1;
	}

	public static List<GameData_CharacterInput> GetAllCharacterInputsByID(int in_skillGroupId)
	{
		List<GameData_CharacterInput> list = new List<GameData_CharacterInput>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterInput> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				GameData_CharacterInput gameData_CharacterInput = dataList.get_Item(i);
				if (gameData_CharacterInput.skillGroupId == in_skillGroupId)
				{
					list.Add(gameData_CharacterInput);
				}
			}
		}
		return list;
	}

	public static List<int> GetCharacterSkills(int charId)
	{
		List<int> list = new List<int>();
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(charId);
		if (data == null)
		{
			return list;
		}
		List<GameData_CharacterInput> allCharacterInputsByID = GetAllCharacterInputsByID(data.skillGroupId);
		for (int i = 0; i < allCharacterInputsByID.Count; i++)
		{
			list.Add(allCharacterInputsByID.get_Item(i).skillId);
		}
		return list;
	}

	public static Dictionary<int, int> GetDevCharacterSkillMap(int charId)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(charId);
		if (data == null)
		{
			return dictionary;
		}
		List<GameData_CharacterInput> allCharacterInputsByID = GetAllCharacterInputsByID(data.skillGroupId);
		int num = 0;
		for (int i = 0; i < allCharacterInputsByID.Count; i++)
		{
			if (dictionary.ContainsKey(allCharacterInputsByID.get_Item(i).key))
			{
				if (allCharacterInputsByID.get_Item(i).key == 100)
				{
					num++;
					dictionary.set_Item(allCharacterInputsByID.get_Item(i).key + num, allCharacterInputsByID.get_Item(i).skillId);
				}
			}
			else
			{
				dictionary.Add(allCharacterInputsByID.get_Item(i).key, allCharacterInputsByID.get_Item(i).skillId);
			}
		}
		return dictionary;
	}

	public static List<GameData_Dungeon> GetMainDungeonDatas()
	{
		List<GameData_Dungeon> list = new List<GameData_Dungeon>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDrama> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dataList.get_Item(i).ID);
			if (data != null)
			{
				list.Add(data);
			}
		}
		return list;
	}

	public static List<int> GetTutorialDungeonId()
	{
		List<int> list = new List<int>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Dungeon> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).subType == 10)
			{
				list.Add(dataList.get_Item(i).ID);
			}
		}
		return list;
	}

	public static bool IsDramaShow(int dramaId)
	{
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dramaId);
		if (data == null || data.preLevel == "")
		{
			return false;
		}
		string[] array = data.preLevel.Split('|');
		bool flag = true;
		for (int i = 0; i < array.Length; i++)
		{
			flag &= Singleton<DungeonDataManager>.Get().IsDungeonPassed(Convert.ToInt32(array[i]));
		}
		return flag;
	}

	public static bool IsDungeonUnlock(GameData_Dungeon in_dungeonData, bool isDrama = true)
	{
		if (in_dungeonData == null)
		{
			return false;
		}
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(in_dungeonData.ID);
		GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(in_dungeonData.ID);
		if (isDrama)
		{
			if (data == null)
			{
				return false;
			}
			bool flag = false;
			if (Singleton<PlayerManager>.Get().Master.Level >= data.playerLevel)
			{
				string[] array = data.completeCond.Split(';');
				if (array.Length >= 3 && Param_get(array[1]) != array[2].ToInt())
				{
					return false;
				}
				if (data.preLevel == "")
				{
					flag = true;
				}
				else
				{
					flag = true;
					string[] array2 = data.preLevel.Split('|');
					for (int i = 0; i < array2.Length; i++)
					{
						flag &= Singleton<DungeonDataManager>.Get().IsDungeonPassed(Convert.ToInt32(array2[i]));
					}
				}
			}
			return flag;
		}
		if (data2 == null)
		{
			return false;
		}
		bool result = false;
		if (Singleton<PlayerManager>.Get().Master.Level >= data2.playerLevel)
		{
			if (data2.preDungeon == "")
			{
				result = true;
			}
			else if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(data2.preDungeon))
			{
				result = true;
			}
		}
		return result;
	}

	public static bool IsDungeonUnlock(GameData_DungeonGeneral mainLineData2)
	{
		if (mainLineData2 == null)
		{
			return false;
		}
		bool result = false;
		if (Singleton<PlayerManager>.Get().Master.Level >= mainLineData2.playerLevel)
		{
			if (mainLineData2.preDungeon == "")
			{
				result = true;
			}
			else if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(mainLineData2.preDungeon))
			{
				result = true;
			}
		}
		return result;
	}

	public static string GetDungeonLockStr(GameData_DungeonGeneral generalDungeon, bool checkChapter = false)
	{
		if (generalDungeon == null)
		{
			return string.Empty;
		}
		if (Singleton<DataHub>.Get().GetData<GameData_Dungeon>(generalDungeon.ID) == null)
		{
			return string.Empty;
		}
		List<int> list = new List<int>();
		string[] array = generalDungeon.preDungeon.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			if (result > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(generalDungeon.preDungeon))
			{
				list.Add(result);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (checkChapter)
		{
			List<int> list2 = new List<int>();
			for (int j = 0; j < list.Count; j++)
			{
				GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(list.get_Item(j));
				if (data != null && !list2.Contains(data.chapterId))
				{
					list2.Add(data.chapterId);
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(list2.get_Item(k));
				if (data2 != null)
				{
					stringBuilder.Append(string.Format(Localization.Get("UI_Dungeon_ChapterName"), data2.num, data2.name));
					if (k != list.Count - 1)
					{
						stringBuilder.Append("、");
					}
				}
			}
		}
		else
		{
			for (int l = 0; l < list.Count; l++)
			{
				GameData_Dungeon data3 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(list.get_Item(l));
				if (data3 != null)
				{
					stringBuilder.Append(data3.name);
					if (l != list.Count - 1)
					{
						stringBuilder.Append("、");
					}
				}
			}
		}
		string result2 = string.Empty;
		bool flag = Singleton<PlayerManager>.Get().Master.Level < generalDungeon.playerLevel;
		bool flag2 = list.Count > 0;
		if (flag & flag2)
		{
			result2 = GLMisc.StringText("Common_DungeonLock_Tip1", stringBuilder.ToString(), generalDungeon.playerLevel.ToString());
		}
		else if (flag && !flag2)
		{
			result2 = GLMisc.StringText("Common_DungeonLock_Tip2", generalDungeon.playerLevel.ToString());
		}
		else if (!flag & flag2)
		{
			result2 = GLMisc.StringText("Common_DungeonLock_Tip3", stringBuilder.ToString());
		}
		return result2;
	}

	public static int GetCareerDungeonType(int dungeonId)
	{
		for (int i = 1; i <= 6; i++)
		{
			if (GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_CAREER_DUNGEON_ID_LIST + i).Contains(dungeonId))
			{
				return i;
			}
		}
		return 0;
	}

	public static bool GetDramaCompleteCond(this GameData_DungeonDrama dungeonDrama)
	{
		if (dungeonDrama == null)
		{
			return false;
		}
		string[] array = dungeonDrama.completeCond.Split(';');
		if (array.Length >= 3 && Param_get(array[1]) != array[2].ToInt())
		{
			return false;
		}
		return true;
	}

	public static List<int> GetLevelIdByChapterId(int in_chapterId, bool isHard)
	{
		List<int> list = new List<int>();
		List<GameData_DungeonDrama> dataList = new List<GameData_DungeonDrama>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dataList.get_Item(i).ID);
			if (data != null && dataList.get_Item(i).chapterId == in_chapterId)
			{
				list.Add(data.ID);
			}
		}
		list.Sort();
		return list;
	}

	public static int GetItemRare(int cItemId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId)?.rare ?? 0;
	}

	public static CardRarity GetRarity(int cItemId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data == null)
		{
			return CardRarity.R;
		}
		if (data.itemType == 14)
		{
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(cItemId);
			if (data2 != null)
			{
				int value = data2.value;
				GameData_CharacterPlayer data3 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(value);
				if (data3 != null)
				{
					return (CardRarity)data3.buddyStar;
				}
			}
		}
		return (CardRarity)data.rare;
	}

	public static string GetItemName(int cItemId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId)?.name ?? string.Empty;
	}

	public static List<Vector4> GetShowItemsByString(string inStr)
	{
		List<Vector4> list = new List<Vector4>();
		string[] array = inStr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length == 4)
			{
				list.Add(new Vector4(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]), GetItemRare(Convert.ToInt32(array2[0])), Convert.ToInt32(array2[3])));
			}
		}
		return list;
	}

	public static string GetTaskShowItems(int taskValue, int taskType)
	{
		int level = Singleton<PlayerManager>.Get().Master.Level;
		GameData_TaskType gameData_TaskType = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskType> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).value == taskValue && dataList.get_Item(i).taskType == taskType && level >= dataList.get_Item(i).player_level && (gameData_TaskType == null || gameData_TaskType.player_level < dataList.get_Item(i).player_level))
			{
				gameData_TaskType = dataList.get_Item(i);
			}
		}
		string text = "";
		if (gameData_TaskType != null)
		{
			text = gameData_TaskType.reward_items;
			if (gameData_TaskType.player_exp > 0)
			{
				text = $"{text}|{GlobalConfig.ITEM_CSV_ID_EXP};{gameData_TaskType.player_exp};0;0";
			}
		}
		return text;
	}

	public static List<GameData_TaskType> GetAllTaskTypeData(int type)
	{
		List<GameData_TaskType> list = new List<GameData_TaskType>();
		List<GameData_TaskType> dataList = new List<GameData_TaskType>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).taskType == type)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}

	public static List<GameData_ScenarioGame> GetScenarioGamesByGameIndex(int gameIndex)
	{
		List<GameData_ScenarioGame> dataList = new List<GameData_ScenarioGame>();
		List<GameData_ScenarioGame> list = new List<GameData_ScenarioGame>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).gameId == gameIndex)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}

	public static void GetPhoneContent(int phoneIndex, out GameData_PhoneMode gameDataPhoneMode, out List<GameData_PhoneModeContent> gameDataPhoneModeContents)
	{
		List<GameData_PhoneMode> dataList = new List<GameData_PhoneMode>();
		List<GameData_PhoneModeContent> dataList2 = new List<GameData_PhoneModeContent>();
		gameDataPhoneMode = null;
		gameDataPhoneModeContents = new List<GameData_PhoneModeContent>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		Singleton<DataHub>.Get().GetDataList(out dataList2);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).chatId == phoneIndex)
			{
				gameDataPhoneMode = dataList.get_Item(i);
				break;
			}
		}
		for (int j = 0; j < dataList2.Count; j++)
		{
			if (dataList2.get_Item(j).chatId == phoneIndex)
			{
				gameDataPhoneModeContents.Add(dataList2.get_Item(j));
			}
		}
	}

	public static GameData_Book GetBookById(int bookId)
	{
		List<GameData_Book> dataList = new List<GameData_Book>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ID == bookId)
			{
				return dataList.get_Item(i);
			}
		}
		return null;
	}

	public static List<GameData_Book> GetBooksByDungeonId(int dungeonId)
	{
		List<GameData_Book> list = new List<GameData_Book>();
		List<GameData_Book> dataList = new List<GameData_Book>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).DungeonId == dungeonId)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}

	public static List<GameData_Book> GetBooksUntilNow(int dungeonId, List<int> nowGot = null)
	{
		List<GameData_Book> list = new List<GameData_Book>();
		List<GameData_Book> dataList = new List<GameData_Book>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonId, checkLegal: false);
		if (data == null)
		{
			return list;
		}
		List<int> levelIdByChapterId = GetLevelIdByChapterId(data.chapterId, isHard: false);
		if (levelIdByChapterId.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < levelIdByChapterId.Count && levelIdByChapterId.get_Item(i) != dungeonId; i++)
		{
			List<GameData_Book> booksByDungeonId = GetBooksByDungeonId(levelIdByChapterId.get_Item(i));
			if (booksByDungeonId.Count == 0)
			{
				continue;
			}
			foreach (GameData_Book item in booksByDungeonId)
			{
				list.Add(item);
			}
		}
		if (nowGot == null || nowGot.Count == 0)
		{
			return list;
		}
		for (int j = 0; j < dataList.Count; j++)
		{
			if (nowGot.IndexOf(dataList.get_Item(j).ID) > -1)
			{
				list.Add(dataList.get_Item(j));
			}
		}
		return list;
	}

	public static GameData_LeisureGameKlotski GetLeisureGameKlotski(int gameIndex)
	{
		GameData_LeisureGameKlotski result = null;
		List<GameData_LeisureGameKlotski> dataList = new List<GameData_LeisureGameKlotski>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (gameIndex == dataList.get_Item(i).ID)
			{
				result = dataList.get_Item(i);
			}
		}
		return result;
	}

	public static List<int> GetAchieveUnreachedTasks()
	{
		List<int> list = new List<int>();
		List<GameData_Task> dataList = new List<GameData_Task>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).taskType == 25)
			{
				if (dataList.get_Item(i).showCondition == 0)
				{
					list.Add(dataList.get_Item(i).ID);
				}
				else if (IsAchieveShow(dataList.get_Item(i).showCondition))
				{
					list.Add(dataList.get_Item(i).ID);
				}
			}
		}
		return list;
	}

	public static bool IsAchieveShow(int taskId)
	{
		TaskData taskData = GetTaskData(taskId);
		if (taskData == null)
		{
			return false;
		}
		if (taskData.Status == 30 || taskData.Status == 10)
		{
			return true;
		}
		return false;
	}

	public static bool CheckShopItemBeingDiscount(CSV_shop csvShop)
	{
		if (csvShop == null)
		{
			return false;
		}
		long serverTime_tsMs = Misc.GetServerTime_tsMs();
		if ((csvShop.sale_start_at == 0L || serverTime_tsMs >= csvShop.sale_start_at) && (csvShop.sale_end_at == 0L || serverTime_tsMs <= csvShop.sale_end_at))
		{
			return true;
		}
		return false;
	}

	public static bool CheckShopItemBeingDiscount(CSV_shopMall csvShopMall)
	{
		if (csvShopMall == null)
		{
			return false;
		}
		long serverTime_tsMs = Misc.GetServerTime_tsMs();
		if ((csvShopMall.sale_start_at == 0L || serverTime_tsMs >= csvShopMall.sale_start_at) && (csvShopMall.sale_end_at == 0L || serverTime_tsMs <= csvShopMall.sale_end_at))
		{
			return true;
		}
		return false;
	}

	public static List<GameData_GachaItem> GetDataGachaItems(int packetId, int star, int itemType)
	{
		List<GameData_GachaItem> list = new List<GameData_GachaItem>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaItem> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).packetId == packetId && dataList.get_Item(i).star == star && dataList.get_Item(i).type == itemType)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}

	public static List<GameData_CharacterVoice> GetCharacterVoiceList(int charaId)
	{
		List<GameData_CharacterVoice> list = new List<GameData_CharacterVoice>();
		if (!_dictCharacterVoice.ContainsKey(charaId))
		{
			return list;
		}
		for (int i = 0; i < _dictCharacterVoice.get_Item(charaId).Count; i++)
		{
			list.Add(_dictCharacterVoice.get_Item(charaId).get_Item(i));
		}
		return list;
	}

	public static string GetCharacterVoicePath(int charaId, CharacterVoiceType voiceType)
	{
		string result = string.Empty;
		if (!_dictCharacterVoice.ContainsKey(charaId))
		{
			return result;
		}
		List<GameData_CharacterVoice> list = _dictCharacterVoice.get_Item(charaId);
		if (list == null || list.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).scene == (int)voiceType)
			{
				result = list.get_Item(i).voice;
				break;
			}
		}
		return result;
	}

	public static List<GameData_TowerFloor> GetTowerFloorDataList(TowerTrainType type)
	{
		List<GameData_TowerFloor> result = new List<GameData_TowerFloor>();
		if (_dictTowerFloor.ContainsKey((int)type))
		{
			result = _dictTowerFloor.get_Item((int)type);
		}
		return result;
	}

	public static GameData_TowerFloor GetTowerFloorData(TowerTrainType type, int floor)
	{
		if (_dictTowerFloor.ContainsKey((int)type))
		{
			List<GameData_TowerFloor> list = _dictTowerFloor.get_Item((int)type);
			if (list.Count > floor)
			{
				return list.get_Item(floor);
			}
		}
		return null;
	}

	public static int GetTowerProgress(TowerTrainType type)
	{
		int result = 0;
		List<GameData_TowerFloor> towerFloorDataList = GetTowerFloorDataList(type);
		if (towerFloorDataList != null)
		{
			for (int i = 0; i < towerFloorDataList.Count; i++)
			{
				GameData_TowerFloor gameData_TowerFloor = towerFloorDataList.get_Item(i);
				if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(gameData_TowerFloor.ID))
				{
					break;
				}
				result = i + 1;
			}
		}
		return result;
	}

	public static VecInt2 GetTowerInfoOfDungeon(int in_dungeonId)
	{
		foreach (KeyValuePair<int, List<GameData_TowerFloor>> item in _dictTowerFloor)
		{
			List<GameData_TowerFloor> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).ID == in_dungeonId)
				{
					return new VecInt2(i + 1, item.Key);
				}
			}
		}
		return VecInt2.zero;
	}

	public static List<GameData_AttributeDetails> GetAttributeDetails(AttributeRuleType attributeRuleType)
	{
		if (_dictAttributeDetail.ContainsKey((int)attributeRuleType))
		{
			List<GameData_AttributeDetails> list = _dictAttributeDetail.get_Item((int)attributeRuleType);
			list.Sort((GameData_AttributeDetails a, GameData_AttributeDetails b) => a.Sort - b.Sort);
			return list;
		}
		return new List<GameData_AttributeDetails>();
	}

	public static List<GameData_AttributeDescription> GetAttributeDescriptions(int attrId)
	{
		if (_dictAttributeDescription.ContainsKey(attrId))
		{
			List<GameData_AttributeDescription> list = _dictAttributeDescription.get_Item(attrId);
			list.Sort((GameData_AttributeDescription a, GameData_AttributeDescription b) => a.Sort - b.Sort);
			return list;
		}
		return new List<GameData_AttributeDescription>();
	}

	public static List<GameData_GuideBook> GetGuideBooks(int type)
	{
		if (_dictGuideBook.ContainsKey(type))
		{
			List<GameData_GuideBook> list = _dictGuideBook.get_Item(type);
			list.Sort((GameData_GuideBook a, GameData_GuideBook b) => a.Sort - b.Sort);
			return list;
		}
		return new List<GameData_GuideBook>();
	}

	public static void PreDealData(TaskData taskData)
	{
		if (taskData == null)
		{
			return;
		}
		if (taskData.Status == -1)
		{
			taskData.ShowStatus = 0;
			return;
		}
		int taskId = taskData.TaskId;
		List<TaskProgress> progresses_careNull = Singleton<TaskProgressManager>.Get().GetProgresses_careNull(taskId);
		if (progresses_careNull != null && progresses_careNull.Count > 0)
		{
			taskData.Prog = progresses_careNull.get_Item(0).GetProgress(taskId);
		}
		if (taskData.Status == 0)
		{
			taskData.ShowStatus = 2;
		}
		else if (taskData.Status == 10)
		{
			taskData.ShowStatus = 1;
			taskData.Prog = 1f;
		}
		else if (taskData.Status == 30)
		{
			taskData.ShowStatus = 3;
			taskData.Prog = 1f;
		}
	}

	public static string GetWeekCh(string weekData)
	{
		if (string.IsNullOrEmpty(weekData))
		{
			return string.Empty;
		}
		string[] array = weekData.Split('|');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = Convert.ToInt32(array[i]);
		}
		StringBuilder stringBuilder = new StringBuilder(20);
		stringBuilder.Append(Localization.Get("CS_AutoExportText77"));
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j] != 0)
			{
				string value = "";
				if (j >= 0 && j <= 6)
				{
					value = j + 1 + "/";
				}
				stringBuilder.Append(value);
			}
		}
		StringBuilder stringBuilder2 = stringBuilder;
		int index = stringBuilder2.Length - 1;
		if (stringBuilder2.get_Chars(index) == '/')
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		if (LinqUtils.IndexOf(array2, 0) == -1)
		{
			stringBuilder = new StringBuilder(Localization.Get("CS_AutoExportText78"));
		}
		else
		{
			stringBuilder.Append(Localization.Get("CS_AutoExportText79"));
		}
		return stringBuilder.ToString();
	}

	public static void ProtoPhrase_ParamStr(ProtoData_Param_all in_param)
	{
		_dictBtParam.Clear();
		_dictBtParamStr.Clear();
		_dictBtParam.Add("SKIP_SIMPLE_TUTORIAL", in_param.SKIP_SIMPLE_TUTORIAL);
		_dictBtParam.Add("COMBAT_AUX_INVOKE_COUNT", in_param.COMBAT_AUX_INVOKE_COUNT);
		_dictBtParam.Add("COMBAT_BUFF_COUNT", in_param.COMBAT_BUFF_COUNT);
		_dictBtParam.Add("COMBAT_BULLET_COUNT", in_param.COMBAT_BULLET_COUNT);
		_dictBtParamStr.Add("EQUIP_DISCARD_FLAG", in_param.EQUIP_DISCARD_FLAG);
	}

	public static int Param_get(string in_name)
	{
		if (!_dictBtParam.ContainsKey(in_name))
		{
			return 0;
		}
		return _dictBtParam.get_Item(in_name);
	}

	public static string Param_getStr(string in_name)
	{
		if (!_dictBtParamStr.ContainsKey(in_name))
		{
			return string.Empty;
		}
		return _dictBtParamStr.get_Item(in_name);
	}

	public static void Param_set(string in_name, int in_value)
	{
		string url = Proto_Param_set.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Param_set proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (_dictBtParam.ContainsKey(in_name))
				{
					_dictBtParam.set_Item(in_name, in_value);
				}
				else
				{
					_dictBtParam.Add(in_name, in_value);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_name, in_value);
	}

	public static List<GameData_Guide> GetGuideGroup(int groupId)
	{
		List<GameData_Guide> result = null;
		if (_dictGuide.ContainsKey(groupId))
		{
			result = _dictGuide.get_Item(groupId);
		}
		return result;
	}

	public static List<GameData_RogueTemplate> GetRogueTemplates(int type)
	{
		if (_dictRogueTemplate.ContainsKey(type))
		{
			return _dictRogueTemplate.get_Item(type);
		}
		return new List<GameData_RogueTemplate>();
	}

	public static GameData_RogueTemplate GetRogueTemplateData(int type, int floor)
	{
		if (_dictRogueTemplate.ContainsKey(type))
		{
			List<GameData_RogueTemplate> list = _dictRogueTemplate.get_Item(type);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).Floor == floor)
				{
					return list.get_Item(i);
				}
			}
		}
		return null;
	}

	public static List<GameData_DungeonDrama> GetDramaByChapter(int chapterId)
	{
		List<GameData_DungeonDrama> result = new List<GameData_DungeonDrama>();
		if (_dictDrama.ContainsKey(chapterId))
		{
			result = _dictDrama.get_Item(chapterId);
		}
		return result;
	}

	public static List<GameData_DungeonChapter> GetMainChapterList()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonChapter> dataList);
		List<GameData_DungeonChapter> list = new List<GameData_DungeonChapter>();
		if (dataList == null)
		{
			return list;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).chapterId <= 6)
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}

	public static List<GameData_RogueBonus> GetRogueBonusList(int playerLevel)
	{
		List<GameData_RogueBonus> result = new List<GameData_RogueBonus>();
		int num = 1;
		foreach (KeyValuePair<int, List<GameData_RogueBonus>> dictRogueBonu in _dictRogueBonus)
		{
			if (dictRogueBonu.Key <= playerLevel && dictRogueBonu.Key > num)
			{
				num = dictRogueBonu.Key;
			}
		}
		if (_dictRogueBonus.ContainsKey(num))
		{
			result = _dictRogueBonus.get_Item(num);
		}
		return result;
	}

	public static GameData_Rogue GetRogueData(int area, int difficult)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Rogue> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Area == area && dataList.get_Item(i).Difficulty == difficult)
			{
				return dataList.get_Item(i);
			}
		}
		return null;
	}

	public static GameData_Rogue GetAreaFirstRogueData(int area)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Rogue> dataList);
		GameData_Rogue gameData_Rogue = null;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Area == area && (gameData_Rogue == null || dataList.get_Item(i).Difficulty < gameData_Rogue.Difficulty))
			{
				gameData_Rogue = dataList.get_Item(i);
			}
		}
		return gameData_Rogue;
	}

	public static List<GameData_DungeonGeneral> GetDungeonGenerals(int type)
	{
		if (_dictDungeonDaily.ContainsKey(type))
		{
			return _dictDungeonDaily.get_Item(type);
		}
		return new List<GameData_DungeonGeneral>();
	}

	public static GameData_AbyssStage GetAbyssStage(int dungeonId)
	{
		GameData_AbyssStage gameData_AbyssStage = null;
		foreach (KeyValuePair<string, List<GameData_AbyssStage>> item in _dictAbyssStage)
		{
			if (item.Value != null)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					if (item.Value.get_Item(i).DungeonId == dungeonId)
					{
						gameData_AbyssStage = item.Value.get_Item(i);
						break;
					}
				}
			}
			if (gameData_AbyssStage != null)
			{
				break;
			}
		}
		return gameData_AbyssStage;
	}

	public static List<GameData_AbyssStage> GetAbyssStages(int seasonId, int rank)
	{
		string key = $"{seasonId}_{rank}";
		if (_dictAbyssStage.ContainsKey(key))
		{
			return _dictAbyssStage.get_Item(key);
		}
		return new List<GameData_AbyssStage>();
	}

	public static int GetAbyssLevelStage(int level)
	{
		List<int> intList = GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_ABYSS_LEVEL_RANGE);
		int result = 1;
		for (int i = 0; i < intList.Count && level >= intList.get_Item(i); i++)
		{
			result = i + 1;
		}
		return result;
	}

	public static List<int> GetRogueTutorialLevelId()
	{
		List<int> list = new List<int>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Rogue> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).Special == 1)
			{
				list.Add(dataList.get_Item(i).ID);
			}
		}
		return list;
	}

	public static List<int> GetRogueTutorialLevelCharacter(GameData_Rogue in_data)
	{
		List<int> result = new List<int>();
		if (in_data != null)
		{
			if (GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_TUTORIAL_CHARACTER_1) == in_data.ID)
			{
				return GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_TUTORIAL_CHARACTER_1);
			}
			if (GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_TUTORIAL_CHARACTER_2) == in_data.ID)
			{
				return GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_TUTORIAL_CHARACTER_2);
			}
		}
		return result;
	}

	public static int GetRogueTemplate(int area, int difficult, int floor)
	{
		int result = -1;
		GameData_Rogue rogueData = GetRogueData(area, difficult);
		if (rogueData != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueTemplate> dataList);
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i) != null && dataList.get_Item(i).Type == rogueData.Template && dataList.get_Item(i).Floor == floor)
				{
					result = dataList.get_Item(i).ID;
					break;
				}
			}
		}
		return result;
	}

	public static GameData_PassportLevel GetPassportExpData(int level)
	{
		if (_dictPassportExp.ContainsKey(level))
		{
			return _dictPassportExp.get_Item(level);
		}
		return null;
	}

	public static GameData_PassportAdvance GetPassportAdvance(int season, int advance)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportAdvance> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).Season == season && dataList.get_Item(i).Advance == advance && dataList.get_Item(i).Diff != 1)
			{
				return dataList.get_Item(i);
			}
		}
		return null;
	}

	public static GameData_PassportAdvance GetPassportDiffAdvance(int season, int advance)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportAdvance> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).Season == season && dataList.get_Item(i).Advance == advance && dataList.get_Item(i).Diff == 1)
			{
				return dataList.get_Item(i);
			}
		}
		return null;
	}

	public static List<GameData_HoldUpDialog> GetHoldUpDialogs(int dialogId)
	{
		if (_dictHoldUpDialog.ContainsKey(dialogId))
		{
			return _dictHoldUpDialog.get_Item(dialogId);
		}
		return new List<GameData_HoldUpDialog>();
	}

	public static GameData_HoldUpTalk GetHoldUpTalk(int talkGroupId, int talkId)
	{
		if (_dictHoldUpTalk.ContainsKey(talkGroupId))
		{
			for (int i = 0; i < _dictHoldUpTalk.get_Item(talkGroupId).Count; i++)
			{
				if (_dictHoldUpTalk.get_Item(talkGroupId).get_Item(i).ID == talkId)
				{
					return _dictHoldUpTalk.get_Item(talkGroupId).get_Item(i);
				}
			}
		}
		return null;
	}

	public static GameData_HoldUpTalk GetHoldUpTalkByTalkId(int talkGroupId, int talkId)
	{
		if (_dictHoldUpTalk.ContainsKey(talkGroupId))
		{
			for (int i = 0; i < _dictHoldUpTalk.get_Item(talkGroupId).Count; i++)
			{
				if (_dictHoldUpTalk.get_Item(talkGroupId).get_Item(i).TalkId == talkId)
				{
					return _dictHoldUpTalk.get_Item(talkGroupId).get_Item(i);
				}
			}
		}
		return null;
	}

	public static GameData_CatalogInfluence GetCatalogInfluenceByCharacterId(int characterId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogInfluence> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).relation_character.ParseIntFromStr_noCache().Contains(characterId))
			{
				return dataList.get_Item(i);
			}
		}
		return null;
	}

	public static GameData_WantedDifficultyReward GetWantedDifficultyReward(int outputType, int level)
	{
		string key = $"{outputType}_{level}";
		if (_dictWantedDifficultyReward.ContainsKey(key))
		{
			return _dictWantedDifficultyReward.get_Item(key);
		}
		return null;
	}

	public static string GetWantedDifficultyGradeReward(GameData_WantedDifficultyReward data, int grade)
	{
		if (data != null)
		{
			switch (grade)
			{
			case 0:
				return data.SRewardItems;
			case 1:
				return data.NRewardItems;
			case 2:
				return data.HRewardItems;
			}
		}
		return string.Empty;
	}

	public static string GetWantedDifficultyStarReward(GameData_WantedDifficultyReward data, int star)
	{
		if (data != null)
		{
			switch (star)
			{
			case 0:
				return data.SStarRewards;
			case 1:
				return data.NStarRewards;
			case 2:
				return data.HStarRewards;
			}
		}
		return string.Empty;
	}

	public static int GetWantedDifficultyGradeLevel(GameData_WantedDifficultyReward data, int grade)
	{
		if (data != null)
		{
			List<int> list = data.Difficult.ParseIntFromStr_noCache(';');
			if (grade >= 0 && grade < list.Count)
			{
				return list.get_Item(grade);
			}
		}
		return data.Level;
	}

	public static GameData_Dungeon GetNextDungeon(GameData_Dungeon current)
	{
		if (current == null || (current.canNext == 0 && current.autoNext == 0))
		{
			return null;
		}
		GameData_Dungeon result = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Dungeon> dataList);
		dataList.Sort((GameData_Dungeon x, GameData_Dungeon y) => x.ID - y.ID);
		for (int num = 0; num < dataList.Count; num++)
		{
			if (dataList.get_Item(num).group == current.group && dataList.get_Item(num).ID > current.ID)
			{
				result = dataList.get_Item(num);
				break;
			}
		}
		return result;
	}

	public static List<GameData_RotationDungeon> GetRotationDungeons(int id)
	{
		if (_dictRotateDungeons.ContainsKey(id))
		{
			return _dictRotateDungeons.get_Item(id);
		}
		return new List<GameData_RotationDungeon>();
	}

	public static List<GameData_RotationReward> GetRotationRewards(int id)
	{
		if (_dictRotateRewards.ContainsKey(id))
		{
			return _dictRotateRewards.get_Item(id);
		}
		return new List<GameData_RotationReward>();
	}

	public static List<GameData_Rotation> GetRotations(int activity_id)
	{
		if (_dictRotate.ContainsKey(activity_id))
		{
			return _dictRotate.get_Item(activity_id);
		}
		return new List<GameData_Rotation>();
	}

	public static bool CheckPlayerExpIsFull(Player player)
	{
		if (player == null)
		{
			return true;
		}
		bool flag = true;
		bool flag2 = true;
		int num = player.Level + 1;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GamePlayer> dataList);
		if (dataList != null)
		{
			bool flag3 = false;
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).level == num)
				{
					flag3 = true;
					break;
				}
			}
			flag = !flag3;
			GameData_GamePlayer gameData_GamePlayer = null;
			for (int j = 0; j < dataList.Count; j++)
			{
				if (dataList.get_Item(j).level == player.Level)
				{
					gameData_GamePlayer = dataList.get_Item(j);
					break;
				}
			}
			if (gameData_GamePlayer != null)
			{
				flag2 = gameData_GamePlayer.needExp <= player.Exp;
			}
		}
		return flag & flag2;
	}

	public static List<GameData_CircuitDungeon> GetCircuitDungeons(int chapterId)
	{
		if (_dictCircuitDungeon.ContainsKey(chapterId))
		{
			return _dictCircuitDungeon.get_Item(chapterId);
		}
		return new List<GameData_CircuitDungeon>();
	}
}
