using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossChallengeResItemCtrl : HotBehaviour
{
	public RawImage ResBg;

	public RawImage Res;

	public Text NumType1;

	public Toggle ResToggle;

	public Image RarityLine;

	private int _resId;

	public static BossChallengeResItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/BossChallenge/BossChallengeResItem", -1, string.Empty).GetHotComponent<BossChallengeResItemCtrl>();
	}

	public void Init(int resId, string resCount)
	{
		_resId = resId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(resId);
		string rarity = LogicCache.DicResInfo.get_Item(resId).get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
		LogicUtils.LoadTextureToRawImageSync(Res, "Textures/ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		Res.SetNativeSize();
		NumType1.text = resCount;
		ResToggle.onValueChanged.AddListener(OnClickRes);
	}

	public void OnClickRes(bool isChange)
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: false);
	}
}
