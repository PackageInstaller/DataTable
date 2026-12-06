using UnityEngine;
using UnityEngine.UI;

public class CardSubResItemCtrl : HotBehaviour
{
	public RawImage ResIcon;

	public Text CountTxt;

	public Image RarityLine;

	public Image BgImg;

	private int _id;

	private long _needCount;

	private int _lackCount;

	public static CardSubResItemCtrl Show(GameObject parent, string resStr = "", bool useNormalBg = true)
	{
		CardSubResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardElite/CardSubResItem", -1, string.Empty).GetHotComponent<CardSubResItemCtrl>();
		hotComponent.Init(resStr, useNormalBg);
		return hotComponent;
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
	}

	public void Init(string resStr, bool useNormalBg = true)
	{
		if (!useNormalBg)
		{
			WMResourcesHelper.LoadSpriteToImage(BgImg, "Storage", "ym-ck-ckk");
			BgImg.color = new Color(1f, 1f, 1f, 1f);
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(BgImg, "SoldierType", "white");
			BgImg.color = new Color(1f, 1f, 1f, 26f / 255f);
		}
		if (!string.IsNullOrEmpty(resStr))
		{
			string[] array = resStr.Split('-');
			int num = int.Parse(array[1]);
			string text = LogicCache.DicResInfo.get_Item(num).get_Item("img");
			WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + text + ".png", (Texture tex) =>
			{
				ResIcon.rectTransform.sizeDelta = new Vector2(96f, 96f);
			});
			string rarity = LogicCache.DicResInfo.get_Item(num).get_Item("rarity");
			LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
			ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
			ResourceModel resById = resourceContainer.GetResById(num);
			long r_num = resById.r_num;
			_needCount = long.Parse(array[2]);
			_id = num;
			RefreshResCount(r_num);
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == _id)
		{
			RefreshResCount(resModel.r_num);
		}
	}

	private void RefreshResCount(long selfCount)
	{
		if (_needCount > selfCount)
		{
			if (_id == 4001)
			{
				CountTxt.text = "<color=#dc4e07>" + _needCount + "</color>";
			}
			else
			{
				CountTxt.text = "<color=#dc4e07>" + selfCount + "</color>/" + _needCount;
			}
		}
		else if (_id == 4001)
		{
			CountTxt.text = "<color=#a9dc21>" + _needCount + "</color>";
		}
		else
		{
			CountTxt.text = "<color=#a9dc21>" + selfCount + "</color>/" + _needCount;
		}
	}

	public void OnShowResInfo()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_id, isJump: true, (int)_needCount);
	}
}
