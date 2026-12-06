using System.Collections.Generic;

public class SupportCardData
{
	public string Uid { get; private set; }

	public string AreaId { get; private set; }

	public string NickName { get; private set; }

	public int Sex { get; private set; }

	public int PlayerLevel { get; private set; }

	public int PlayerHeadId { get; private set; }

	public int PlayerHeadSkinId { get; private set; }

	public int PlayerOfflineTime { get; private set; }

	public bool IsFriend { get; private set; }

	public CardBaseModel CardModel { get; private set; }

	public SupportCardData(object netRst, IReadOnlyDictionary<string, string> mapConfig)
	{
		Dictionary<string, object> dictionary = netRst as Dictionary<string, object>;
		Uid = dictionary.get_Item("uid").ToString();
		AreaId = dictionary.get_Item("areaId").ToString();
		NickName = dictionary.get_Item("nickname").ToString();
		Sex = int.Parse(dictionary.get_Item("sex").ToString());
		PlayerLevel = int.Parse(dictionary.get_Item("level").ToString());
		PlayerHeadId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
		PlayerHeadSkinId = ((!dictionary.ContainsKey("selectHeadSkinId")) ? (-1) : int.Parse(dictionary.get_Item("selectHeadSkinId").ToString()));
		PlayerOfflineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
		IsFriend = bool.Parse(dictionary.get_Item("isFriend").ToString());
		CardModel = new CardBaseModel();
		CardModel.InitRoleModel(dictionary.get_Item("cardData") as Dictionary<string, object>, isSupportCard: true, int.Parse(mapConfig.get_Item("elite_level")), int.Parse(mapConfig.get_Item("level")));
	}

	public SupportCardData()
	{
	}

	public void InitShowData(object dataObj, bool isFriend, int elite, int level)
	{
		Dictionary<string, object> dictionary = dataObj as Dictionary<string, object>;
		Uid = dictionary.get_Item("uid").ToString();
		AreaId = dictionary.get_Item("areaId").ToString();
		IsFriend = isFriend;
		CardModel = new CardBaseModel();
		Dictionary<string, object> cardDataDic = dictionary.get_Item("cardData") as Dictionary<string, object>;
		CardModel.InitSupportData(cardDataDic, elite, level);
	}
}
