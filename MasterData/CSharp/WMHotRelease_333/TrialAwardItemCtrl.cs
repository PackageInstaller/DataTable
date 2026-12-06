using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrialAwardItemCtrl : HotBehaviour
{
	public RawImage ResIcon;

	public RawImage ResRarity;

	public Text ResCount;

	public GameObject GetMask;

	public Image RarityLine;

	private int _resId;

	public static TrialAwardItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ActivityScene/TrialAwardItem", -1, string.Empty).GetHotComponent<TrialAwardItemCtrl>();
	}

	public void Init(int resId, int resNum, bool haveGet = false)
	{
		ResCount.text = resNum.ToString();
		_resId = resId;
		GetMask.SetActive(haveGet);
		ShowResIcon();
		transform.GetComponent<Button>().onClick.RemoveAllListeners();
		transform.GetComponent<Button>().onClick.AddListener(OnClick);
	}

	private void ShowResIcon(string size = "96", bool useNew = false)
	{
		int backgroudSize = int.Parse(size);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string text = readOnlyDictionary.get_Item("img");
		if (readOnlyDictionary.get_Item("r_type") == "6" && LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(_resId.ToString()).get_Item("cardId"))) && LocalPlayer.inst.model.sex == 1)
		{
			text += "_f";
		}
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res" + size + "/" + text + ".png", (Texture tex) =>
		{
			if (useNew)
			{
				ResIcon.rectTransform.sizeDelta = new Vector2(backgroudSize, backgroudSize);
			}
			else
			{
				ResIcon.SetNativeSize();
			}
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
	}

	private void OnClick()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: false);
	}
}
