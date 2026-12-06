using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChapterResItemCtrl : HotBehaviour
{
	public RawImage ResIcon;

	public Image BgImage;

	private int _resId;

	private CallBackInt _onClick;

	private bool _isJump = true;

	public static ChapterResItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/ChapterResItem.prefab", -1, string.Empty).GetHotComponent<ChapterResItemCtrl>();
	}

	public void ShowResUIWithoutCount(string resId, bool isJump = true, ChapterResItemBg Bg = ChapterResItemBg.BlackBg)
	{
		_resId = int.Parse(resId);
		_isJump = isJump;
		switch (Bg)
		{
		case ChapterResItemBg.BlackBg:
			WMResourcesHelper.LoadSpriteToImage(BgImage, "ActivityScene", "ui-lhtj-tb-dt");
			break;
		case ChapterResItemBg.GoldenBg:
			WMResourcesHelper.LoadSpriteToImage(BgImage, "ActivityScene", "ui-sltz-tb-dt");
			break;
		}
		ShowResIcon();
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
	}
}
