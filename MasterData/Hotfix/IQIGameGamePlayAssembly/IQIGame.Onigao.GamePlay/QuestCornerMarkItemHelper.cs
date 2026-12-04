using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class QuestCornerMarkItemHelper : IReusableClass
{
	private static Dictionary<QuestType, int> TypePriority;

	public Dictionary<int, QuestType> itemQuestTypeMap = new Dictionary<int, QuestType>();

	public uint MaxStore => 2u;

	public void Init()
	{
		TrySetTypePriority();
		RefreshMap();
		AddListeners();
	}

	private void TrySetTypePriority()
	{
		if (TypePriority == null)
		{
			QuestType[] array = (QuestType[])Enum.GetValues(typeof(QuestType));
			TypePriority = new Dictionary<QuestType, int>(array.Length);
			QuestType[] array2 = array;
			foreach (QuestType questType in array2)
			{
				TypePriority.set_Item(questType, Type2Priority(questType));
			}
		}
	}

	public static int Type2Priority(QuestType type)
	{
		return type switch
		{
			QuestType.Main => 0, 
			QuestType.Side => 1, 
			_ => int.MaxValue, 
		};
	}

	public void OnReset()
	{
		RemoveListeners();
		itemQuestTypeMap.Clear();
	}

	public static QuestCornerMarkItemHelper Create()
	{
		QuestCornerMarkItemHelper questCornerMarkItemHelper = ClassPool<QuestCornerMarkItemHelper>.Get();
		questCornerMarkItemHelper.Init();
		return questCornerMarkItemHelper;
	}

	public void Put2Pool()
	{
		ClassPool<QuestCornerMarkItemHelper>.Put(this);
	}

	private void AddListeners()
	{
		MsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, OnQuestTrackUpdate);
	}

	private void RemoveListeners()
	{
		MsgDispatcher.RemoveListener(MsgEventType.QuestTrackUpdate, OnQuestTrackUpdate);
	}

	private void OnQuestTrackUpdate()
	{
		RefreshMap();
	}

	private void RefreshMap()
	{
		itemQuestTypeMap.Clear();
		foreach (int trackQuestCid in GameDataCenter.PlayerData.quest.trackQuestCids)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(trackQuestCid);
			foreach (int item in cfgQuest.CornerMarkItem)
			{
				if (itemQuestTypeMap.TryGetValue(item, out var value))
				{
					int num = TypePriority.get_Item(cfgQuest.Type);
					int num2 = TypePriority.get_Item(value);
					if (num < num2)
					{
						itemQuestTypeMap.set_Item(item, cfgQuest.Type);
					}
				}
				else
				{
					itemQuestTypeMap.Add(item, cfgQuest.Type);
				}
			}
		}
	}

	public QuestType GetItemQuestType(int itemCid)
	{
		if (itemQuestTypeMap.TryGetValue(itemCid, out var value))
		{
			return value;
		}
		return QuestType.None;
	}
}
