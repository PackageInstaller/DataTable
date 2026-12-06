using System;
using System.Collections.Generic;

public class MapRecord
{
	public bool IsFromMapEditor;

	public string MapId;

	public int Stars;

	public bool FinishStar1State;

	public bool FinishStar2State;

	public bool FinishStar3State;

	public bool HaveWin;

	public int TeamId;

	public string CardPosInBattle;

	public string LastTime;

	public int MopUpTimes;

	public bool IsElite;

	public int AliveCount;

	public int BattleRound;

	public List<int> AliveCardList;

	public Dictionary<int, CardGroupModel> DicNormalGroups = new Dictionary<int, CardGroupModel>();

	public List<int> LastTryCards = new List<int>();

	public bool Star1State;

	public bool Star2State;

	public bool Star3State;

	public bool haveGuide;

	public int bossId = -1;

	public int bossShowCount = -1;

	public int bossHighestScore;

	public List<DayOfWeek> openDays = new List<DayOfWeek>
	{
		DayOfWeek.Sunday,
		DayOfWeek.Monday,
		DayOfWeek.Tuesday,
		DayOfWeek.Wednesday,
		DayOfWeek.Thursday,
		DayOfWeek.Friday,
		DayOfWeek.Saturday
	};

	public List<int> wzdGetRecord = new List<int>();

	public MapRecord()
	{
	}

	public MapRecord(string mapId, Dictionary<string, object> dataDic)
	{
		MapId = mapId;
		Stars = int.Parse(dataDic.get_Item("stars").ToString());
		FinishStar1State = bool.Parse(dataDic.get_Item("star1").ToString());
		FinishStar2State = bool.Parse(dataDic.get_Item("star2").ToString());
		FinishStar3State = bool.Parse(dataDic.get_Item("star3").ToString());
		haveGuide = bool.Parse(dataDic.get_Item("guid").ToString());
		HaveWin = bool.Parse(dataDic.get_Item("hasWin").ToString());
		TeamId = int.Parse(dataDic.get_Item("teamId").ToString());
		if (dataDic.ContainsKey("pos") && dataDic.get_Item("pos") != null)
		{
			CardPosInBattle = dataDic.get_Item("pos").ToString();
		}
		else
		{
			CardPosInBattle = string.Empty;
		}
		if (dataDic.ContainsKey("teamCard") && dataDic.get_Item("teamCard") != null)
		{
			DicNormalGroups.Clear();
			foreach (KeyValuePair<string, object> item in dataDic.get_Item("teamCard") as Dictionary<string, object>)
			{
				CardGroupModel value = CardGroupModel.InitCardGroup(int.Parse(item.Key), item.Value as Dictionary<string, object>);
				DicNormalGroups.set_Item(int.Parse(item.Key), value);
			}
		}
		if (dataDic.ContainsKey("tryCard") && dataDic.get_Item("tryCard") != null)
		{
			List<object> list = dataDic.get_Item("tryCard") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				LastTryCards.Add(int.Parse(list.get_Item(i).ToString()));
			}
		}
		LastTime = dataDic.get_Item("lastTime").ToString();
		MopUpTimes = int.Parse(dataDic.get_Item("mops").ToString());
		IsElite = bool.Parse(dataDic.get_Item("elite").ToString());
		List<object> list2 = dataDic.get_Item("wzd") as List<object>;
		for (int j = 0; j < list2.Count; j++)
		{
			wzdGetRecord.Add(int.Parse(list2.get_Item(j).ToString()));
		}
		IReadOnlyDictionary<string, string> value2 = null;
		if (!LogicCache.DicCollectMapsInfos.TryGetValue(mapId, out value2))
		{
			return;
		}
		string text = value2.get_Item("openDay");
		if (!string.IsNullOrEmpty(text))
		{
			openDays.Clear();
			string[] array = text.Split(';');
			for (int k = 0; k < array.Length; k++)
			{
				openDays.Add((DayOfWeek)int.Parse(array[k]));
			}
		}
	}
}
