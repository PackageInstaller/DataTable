using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class Archive
{
	private List<GameData_CharacterArchiveLevel> _listArchiveLevelData = new List<GameData_CharacterArchiveLevel>();

	private List<GameData_CharacterEvaluate> _listEvaluation = new List<GameData_CharacterEvaluate>();

	private List<GameData_CharacterLike> _listLike = new List<GameData_CharacterLike>();

	public Buddy OwnerBuddy { get; }

	public int Like { get; private set; }

	public int LikeExp { get; private set; }

	public int DailyLikeExp { get; private set; }

	public string Name { get; private set; }

	public string NameEn { get; private set; }

	public string NameSub { get; private set; }

	public string Sign { get; private set; }

	public string Pic { get; private set; }

	public int Gender { get; private set; }

	public string BirthDay { get; private set; }

	public int Height { get; private set; }

	public int Weight { get; private set; }

	public string Subjection { get; private set; }

	public string Interests { get; private set; }

	public string Special { get; private set; }

	public string Story { get; private set; }

	public long First { get; private set; }

	public List<int> GotRewards { get; private set; } = new List<int>();

	public List<int> LoveGifts { get; private set; } = new List<int>();

	public bool CanGetReward
	{
		get
		{
			for (int num = Like; num >= 0; num--)
			{
				if (_listLike.Count > num && !string.IsNullOrEmpty(_listLike.get_Item(num).item) && !GotRewards.Contains(_listLike.get_Item(num).level))
				{
					return true;
				}
			}
			return false;
		}
	}

	public Archive(Buddy buddy)
	{
		_listArchiveLevelData.Clear();
		OwnerBuddy = buddy;
		GameData_CharacterArchive data = Singleton<DataHub>.Get().GetData<GameData_CharacterArchive>(buddy.ID, checkLegal: false);
		if (data != null)
		{
			Name = data.name;
			NameEn = data.nameEn;
			Gender = data.gender;
			BirthDay = data.birthday;
			Height = data.height;
			Weight = data.weight;
			Subjection = data.subjection;
			Interests = data.like;
			Special = data.special;
			Story = data.anecdote;
			NameSub = buddy.BindChar.Data.nameSub;
			Sign = data.sign;
			Pic = data.pic;
			LoveGifts.Clear();
			string[] array = data.gift.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					LoveGifts.Add(Convert.ToInt32(array[i]));
				}
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterArchiveLevel> dataList);
		for (int j = 0; j < dataList.Count; j++)
		{
			if (dataList.get_Item(j).charaId == buddy.ID)
			{
				_listArchiveLevelData.Add(dataList.get_Item(j));
			}
		}
		_listArchiveLevelData.Sort((GameData_CharacterArchiveLevel x, GameData_CharacterArchiveLevel y) => x.breakLevel - y.breakLevel);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterEvaluate> dataList2);
		for (int num = 0; num < dataList2.Count; num++)
		{
			if (dataList2.get_Item(num).charaId == buddy.ID)
			{
				_listEvaluation.Add(dataList2.get_Item(num));
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLike> dataList3);
		for (int num2 = 0; num2 < dataList3.Count; num2++)
		{
			if (dataList3.get_Item(num2).charaId == buddy.ID)
			{
				_listLike.Add(dataList3.get_Item(num2));
			}
		}
		_listLike.Sort((GameData_CharacterLike x, GameData_CharacterLike y) => x.level - y.level);
	}

	public void Dispose()
	{
		LoveGifts.Clear();
		LoveGifts = null;
		GotRewards.Clear();
		GotRewards = null;
		_listArchiveLevelData.Clear();
		_listArchiveLevelData = null;
		_listEvaluation.Clear();
		_listEvaluation = null;
		_listLike.Clear();
		_listLike = null;
	}

	public void Refresh(int like, int exp, int add)
	{
		int like2 = Like;
		Like = like;
		LikeExp = exp;
		DailyLikeExp += add;
		DailyLikeExp = Mathf.Min(DailyLikeExp, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LIKE_EXP_DAILY_MAX));
		if (Like > like2)
		{
			for (int i = like2 + 1; i <= Like; i++)
			{
				GameData_CharacterLike likeData = GetLikeData(i);
				if (likeData != null && likeData.sms != 0 && Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(likeData.sms) != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Message_LikeUpgrade>()?.Invoke(OwnerBuddy.ID);
					break;
				}
			}
		}
		Singleton<RedManager>.Get().UpdateCharacterLikeRed(OwnerBuddy);
	}

	public void Refresh(ProtoData_characterInfo data)
	{
		if (data == null)
		{
			return;
		}
		Like = data.like_lvl;
		LikeExp = data.like_exp;
		First = data.created_at;
		OwnerBuddy.Talent.UpdateTalentPoint();
		GotRewards.Clear();
		if (data.like_gifts != null)
		{
			for (int i = 0; i < data.like_gifts.Length; i++)
			{
				GotRewards.Add(data.like_gifts[i]);
			}
		}
		DailyLikeExp = data.like_daily_exp;
		Singleton<RedManager>.Get().UpdateCharacterLikeRed(OwnerBuddy);
	}

	public void Refresh(ProtoData_characterLikeData data)
	{
		if (data != null)
		{
			Like = data.level;
			LikeExp = data.exp;
			OwnerBuddy.Talent.UpdateTalentPoint();
		}
	}

	public void UpdateLikeRewardList(int[] likeList)
	{
		if (GotRewards == null || likeList == null)
		{
			return;
		}
		for (int i = 0; i < likeList.Length; i++)
		{
			if (!GotRewards.Contains(likeList[i]))
			{
				GotRewards.Add(likeList[i]);
			}
		}
		Singleton<RedManager>.Get().UpdateCharacterLikeRed(OwnerBuddy);
	}

	public CharacterAttribute GetAttributes()
	{
		return GetAttributes(Like);
	}

	public CharacterAttribute GetAttributes(int like)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		for (int i = 0; i <= like; i++)
		{
			CharacterAttribute characterAttribute2 = new CharacterAttribute();
			GameData_CharacterLike likeData = GetLikeData(i);
			if (likeData != null && !likeData.attr.IsNullOrEmpty())
			{
				string[] array = likeData.attr.Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					if (!string.IsNullOrEmpty(array[j]))
					{
						string[] array2 = array[j].Split(';');
						if (array2.Length >= 2)
						{
							characterAttribute2.Set((CharacterAttribKey)Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]));
						}
					}
				}
			}
			characterAttribute.Sum(characterAttribute2);
		}
		return characterAttribute;
	}

	public (List<VecInt2> attrs, bool full) GetLikeAttribute(int like)
	{
		List<VecInt2> list = new List<VecInt2>();
		bool item = false;
		GameData_CharacterLike likeData = GetLikeData(like);
		if (likeData != null)
		{
			string[] array = likeData.attr.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string[] array2 = array[i].Split(';');
					if (array2.Length >= 2)
					{
						list.Add(new VecInt2(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1])));
					}
				}
			}
		}
		else
		{
			item = true;
		}
		return (attrs: list, full: item);
	}

	public GameData_CharacterArchiveLevel GetCurrentArchiveLevelData()
	{
		GameData_CharacterArchiveLevel result = null;
		if (OwnerBuddy != null && OwnerBuddy.LevelBreak >= 0 && OwnerBuddy.LevelBreak < _listArchiveLevelData.Count)
		{
			result = _listArchiveLevelData.get_Item(Like);
		}
		return result;
	}

	public GameData_CharacterArchiveLevel GetMaxArchiveLevelData()
	{
		if (_listArchiveLevelData.Count > 0)
		{
			return _listArchiveLevelData.get_Item(_listArchiveLevelData.Count - 1);
		}
		return null;
	}

	public GameData_CharacterArchiveLevel GetArchiveLevelData(int breakLevel)
	{
		GameData_CharacterArchiveLevel result = null;
		for (int i = 0; i < _listArchiveLevelData.Count; i++)
		{
			if (_listArchiveLevelData.get_Item(i).breakLevel == breakLevel)
			{
				result = _listArchiveLevelData.get_Item(i);
				break;
			}
		}
		return result;
	}

	public List<GameData_CharacterArchiveLevel> GetFiles()
	{
		List<GameData_CharacterArchiveLevel> list = new List<GameData_CharacterArchiveLevel>();
		for (int i = 0; i < _listArchiveLevelData.Count; i++)
		{
			list.Add(_listArchiveLevelData.get_Item(i));
		}
		return list;
	}

	public List<GameData_CharacterEvaluate> GetEvaluations()
	{
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		List<GameData_CharacterEvaluate> list = new List<GameData_CharacterEvaluate>();
		for (int i = 0; i < _listEvaluation.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < collection.Length; j++)
			{
				if (collection[j].ID == _listEvaluation.get_Item(i).evaluator)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(_listEvaluation.get_Item(i));
			}
		}
		string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_COMMON_EVALUATE);
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split('|');
			for (int k = 0; k < array.Length; k++)
			{
				int.TryParse(array[k], out var result);
				for (int l = 0; l < _listEvaluation.Count; l++)
				{
					if (result == _listEvaluation.get_Item(l).evaluator)
					{
						list.Add(_listEvaluation.get_Item(l));
						break;
					}
				}
			}
		}
		return list;
	}

	public GameData_CharacterLike GetCurrentLikeData()
	{
		GameData_CharacterLike result = null;
		if (Like >= 0 && Like < _listLike.Count)
		{
			result = _listLike.get_Item(Like);
		}
		return result;
	}

	public GameData_CharacterLike GetNextRewardLikeData()
	{
		GameData_CharacterLike result = null;
		for (int i = Like + 1; i < _listLike.Count; i++)
		{
			if (!string.IsNullOrEmpty(_listLike.get_Item(i).desc))
			{
				result = _listLike.get_Item(i);
				break;
			}
		}
		return result;
	}

	public GameData_CharacterLike GetLikeData(int like)
	{
		GameData_CharacterLike result = null;
		if (like >= 0 && like < _listLike.Count)
		{
			result = _listLike.get_Item(like);
		}
		return result;
	}

	public List<GameData_CharacterLike> GetAllLikeData()
	{
		List<GameData_CharacterLike> list = new List<GameData_CharacterLike>();
		if (_listLike != null)
		{
			for (int i = 0; i < _listLike.Count; i++)
			{
				list.Add(_listLike.get_Item(i));
			}
		}
		return list;
	}
}
