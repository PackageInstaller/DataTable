using System.Collections.Generic;

public class RankData
{
	public string Uid { get; private set; }

	public string AreaId { get; private set; }

	public string NickName { get; private set; }

	public int PlayerHeadId { get; private set; }

	public int Sex { get; private set; }

	public int PlayerHeadSkinId { get; private set; }

	public int RankNumber { get; private set; }

	public int BossScore { get; private set; }

	public List<CardBaseModel> CardList { get; private set; }

	public RankData(object netRst, int rankNumber = 0)
	{
		Dictionary<string, object> dictionary = netRst as Dictionary<string, object>;
		Uid = dictionary.get_Item("uid").ToString();
		AreaId = dictionary.get_Item("areaId").ToString();
		NickName = dictionary.get_Item("nickname").ToString();
		BossScore = int.Parse(dictionary.get_Item("score").ToString());
		Sex = int.Parse(dictionary.get_Item("sex").ToString());
		PlayerHeadSkinId = int.Parse(dictionary.get_Item("headSkinId").ToString());
		PlayerHeadId = int.Parse(dictionary.get_Item("headId").ToString());
		Dictionary<string, object> dictionary2 = dictionary.get_Item("cardList") as Dictionary<string, object>;
		CardList = new List<CardBaseModel>();
		foreach (KeyValuePair<string, object> item in dictionary2)
		{
			CardBaseModel cardBaseModel = new CardBaseModel();
			cardBaseModel.InitRoleModel(item.Value as Dictionary<string, object>);
			CardList.Add(cardBaseModel);
		}
		if (dictionary.ContainsKey("rank"))
		{
			RankNumber = int.Parse(dictionary.get_Item("rank").ToString());
		}
		else
		{
			RankNumber = rankNumber;
		}
	}

	public RankData()
	{
		Uid = LoginBase.inst.lastLoginRst.uid;
		AreaId = LoginBase.inst.lastLoginRst.areaId.ToString();
		NickName = LocalPlayer.inst.model.nickname;
		BossScore = 0;
		Sex = LocalPlayer.inst.model.sex;
		RankNumber = -1;
		CardList = new List<CardBaseModel>();
	}
}
