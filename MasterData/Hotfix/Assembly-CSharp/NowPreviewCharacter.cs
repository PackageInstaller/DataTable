using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Timeline;

public class NowPreviewCharacter
{
	public CommonModel Model;

	public string ModelName = string.Empty;

	public DCombater Combater;

	private List<string> _listAnimationNameAction = new List<string>();

	private List<string> _listAnimationNameEmotion = new List<string>();

	private List<GameData_Skill> _listSkill = new List<GameData_Skill>();

	public static Dictionary<string, string> DictNickName = new Dictionary<string, string>();

	private static Dictionary<string, bool> _dictIsBlendShape = new Dictionary<string, bool>();

	public void Refresh(string in_modelName, Transform in_parent)
	{
		_listAnimationNameAction.Clear();
		_listAnimationNameEmotion.Clear();
		_listSkill.Clear();
		Model = null;
		Combater = null;
		ModelName = in_modelName;
		GameData_Character gameData_Character = null;
		GameData_Model gameData_Model = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Model> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).resPath == dev_characterPreview.PATH_CHARACTER_FOLDER_RESOURCE + ModelName)
			{
				gameData_Model = dataList.get_Item(i);
				break;
			}
		}
		if (gameData_Model != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_Character> dataList2);
			for (int j = 0; j < dataList2.Count; j++)
			{
				if (dataList2.get_Item(j).model == gameData_Model.ID)
				{
					gameData_Character = dataList2.get_Item(j);
					break;
				}
			}
			if (gameData_Character == null)
			{
				Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList3);
				for (int k = 0; k < dataList3.Count; k++)
				{
					if (dataList3.get_Item(k).modelId == gameData_Model.ID)
					{
						gameData_Character = Singleton<DataHub>.Get().GetData<GameData_Character>(dataList3.get_Item(k).charId);
						break;
					}
				}
			}
		}
		if (gameData_Character != null)
		{
			Character character = Singleton<CharacterManager>.Get().CreateCharacter(gameData_Character.ID);
			if (character != null)
			{
				character.SetActiveModel(1);
				Combater = Singleton<DCombatManager>.Get().CreateCombater(character, Camp.Red, 0u);
				if (Combater != null && character.ActiveModel != null)
				{
					Model = character.ActiveModel;
					List<int> characterSkills = DataMisc.GetCharacterSkills(gameData_Character.ID);
					for (int l = 0; l < characterSkills.Count; l++)
					{
						GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterSkills.get_Item(l));
						if (data != null && (data.type == 0 || data.type == 1 || data.type == 2 || data.type == 3 || data.type == 4 || data.type == 5 || data.type == 10))
						{
							_listSkill.Add(data);
						}
					}
				}
			}
		}
		else
		{
			CommonModel commonModel = Singleton<AssetsManager>.Get().Load<CommonModel>(dev_characterPreview.PATH_CHARACTER_FOLDER_RESOURCE + ModelName);
			if (commonModel != null)
			{
				Model = Object.Instantiate(commonModel);
			}
		}
		if (Model != null)
		{
			AnimationComponent componentInChildren = Model.GetComponentInChildren<AnimationComponent>();
			if (componentInChildren != null)
			{
				if (!Model.animUnloadable)
				{
					AnimationClip[] animationClips = componentInChildren.AnimationClips;
					foreach (AnimationClip animationClip in animationClips)
					{
						if (!(animationClip == null))
						{
							if (IsBlendShape(animationClip))
							{
								_listAnimationNameEmotion.Add(animationClip.name);
							}
							else
							{
								_listAnimationNameAction.Add(animationClip.name);
							}
						}
					}
				}
				else if (Model.arrUnloadableAnimPath != null)
				{
					string[] arrUnloadableAnimPath = Model.arrUnloadableAnimPath;
					foreach (string text in arrUnloadableAnimPath)
					{
						if (text == null || text.IsNullOrEmpty())
						{
							continue;
						}
						string[] array = text.Split('|');
						if (array.Length != 2 || array[0].IsNullOrEmpty() || array[1].IsNullOrEmpty())
						{
							continue;
						}
						AnimationClip animationClip2 = Model.AnimationComponent.GetAnimationClip(array[0]);
						if (animationClip2 != null)
						{
							if (IsBlendShape(animationClip2))
							{
								_listAnimationNameEmotion.Add(animationClip2.name);
							}
							else
							{
								_listAnimationNameAction.Add(animationClip2.name);
							}
						}
					}
				}
			}
			if (Model.timeLineData != null)
			{
				if (!Model.animUnloadable)
				{
					TimelineAsset[] timeLineData = Model.timeLineData;
					foreach (TimelineAsset timelineAsset in timeLineData)
					{
						if (timelineAsset != null)
						{
							_listAnimationNameAction.Add(timelineAsset.name);
						}
					}
				}
				else if (Model.arrUnloadableTimelinePath != null)
				{
					string[] arrUnloadableAnimPath = Model.arrUnloadableTimelinePath;
					foreach (string text2 in arrUnloadableAnimPath)
					{
						if (text2 != null && !text2.IsNullOrEmpty())
						{
							string[] array2 = text2.Split('|');
							if (array2.Length == 2 && !array2[0].IsNullOrEmpty() && !array2[1].IsNullOrEmpty())
							{
								_listAnimationNameAction.Add(array2[0]);
							}
						}
					}
				}
			}
			Model.transform.parent = in_parent;
		}
		ResetModelPosition();
	}

	public List<string> GetSkillNameList()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < _listSkill.Count; i++)
		{
			list.Add(_listSkill.get_Item(i).name);
		}
		return list;
	}

	public List<string> GetAnimationNameList_action()
	{
		return _listAnimationNameAction;
	}

	public List<string> GetAnimationNameList_emotion()
	{
		return _listAnimationNameEmotion;
	}

	public void PlayAnimation(int in_index, bool in_emotion, bool in_loop)
	{
		if (!(Model == null))
		{
			if (!in_emotion)
			{
				ResetModelPosition();
			}
			List<string> list = _listAnimationNameAction;
			if (in_emotion)
			{
				list = _listAnimationNameEmotion;
			}
			if (0 <= in_index && in_index < list.Count)
			{
				string animationName = list.get_Item(in_index);
				Model.PlayAnimation(animationName, in_loop, 0f, 0f, in_emotion ? AnimationLayer.Emotion : AnimationLayer.BaseLayer);
			}
		}
	}

	public void PlaySkill(int in_index)
	{
		if (Combater != null)
		{
			ResetModelPosition();
			if (0 <= in_index && in_index < _listSkill.Count)
			{
				Skill skill = new Skill(_listSkill.get_Item(in_index));
				Combater.RequestAttack(skill.EntryAction, DCombatDefine.SkillInvoke.AIPress);
			}
		}
	}

	public string GetModelNickName(string in_modelName)
	{
		return in_modelName;
	}

	public string GetModelName(string in_nickName)
	{
		string result = in_nickName;
		if (DictNickName.ContainsKey(in_nickName))
		{
			result = DictNickName.get_Item(in_nickName);
		}
		return result;
	}

	public void ResetModelPosition()
	{
	}

	public static bool IsBlendShape(AnimationClip in_clip)
	{
		return false;
	}
}
