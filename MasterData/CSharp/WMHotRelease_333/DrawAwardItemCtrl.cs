using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DrawAwardItemCtrl : HotBehaviour
{
	public Text AwardName;

	public Text LastNum;

	public Transform ResItemLoadPos;

	public GameObject Mask;

	private CommonResItemCtrl _resItem;

	private static Dictionary<int, string> _itemPath = new Dictionary<int, string>
	{
		{ 19, "ScenePrefabs/DrawReward/DrawAwardItem" },
		{ 31, "ScenePrefabs/DrawReward/ChunjieDrawAwardItem" }
	};

	public static DrawAwardItemCtrl GetItem(GameObject parent, int activityId)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, _itemPath.get_Item(activityId), -1, string.Empty).GetHotComponent<DrawAwardItemCtrl>();
	}

	public void Init(int awardId, int lastNum, bool havaUnlock)
	{
		string[] array = LogicCache.DicRewardConfig.get_Item(awardId).get_Item("award_id").Split('-');
		string text = array[1];
		string num = LogicCache.DicRewardConfig.get_Item(awardId).get_Item("award_num");
		AwardName.text = LogicCache.DicResInfo.get_Item(int.Parse(text)).get_Item("name");
		AwardName.rectTransform.sizeDelta = new Vector2(AwardName.preferredWidth, AwardName.rectTransform.sizeDelta.y);
		if (_resItem == null)
		{
			_resItem = CommonResItemCtrl.GetItemParent(ResItemLoadPos.gameObject);
		}
		_resItem.ShowResUINoName(text, num, isJump: false);
		LastNum.text = string.Format(HotBehaviour.LANG("828"), lastNum);
		Mask.SetActive(lastNum <= 0 || !havaUnlock);
	}
}
