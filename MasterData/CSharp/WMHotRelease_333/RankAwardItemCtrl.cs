using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankAwardItemCtrl : HotBehaviour
{
	public Text RankText;

	public GameObject ResGroup;

	public GameObject Tip;

	private RankData _playerRankData;

	public static RankAwardItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/RankAwardItem", -1, string.Empty).GetHotComponent<RankAwardItemCtrl>();
	}

	public void Init(int index, RankData playerRankData)
	{
		_playerRankData = playerRankData;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicRankAwardConfig.get_Item(index);
		RankText.text = readOnlyDictionary.get_Item("rankDesc");
		string[] array = readOnlyDictionary.get_Item("awards").Split(';');
		foreach (string resStr in array)
		{
			CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(ResGroup);
			itemParent.ShowRes(resStr);
		}
		int num = int.Parse(readOnlyDictionary.get_Item("min_rank"));
		int num2 = int.Parse(readOnlyDictionary.get_Item("max_rank"));
		if (_playerRankData.RankNumber < num)
		{
			Tip.SetActive(value: false);
		}
		else if (num2 != 0 && _playerRankData.RankNumber > num2)
		{
			Tip.SetActive(value: false);
		}
		else
		{
			Tip.SetActive(value: true);
		}
	}
}
