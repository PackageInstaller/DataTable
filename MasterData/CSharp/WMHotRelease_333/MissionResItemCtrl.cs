using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionResItemCtrl : HotBehaviour
{
	public RawImage ResBg;

	public RawImage Res;

	public Text NumType1;

	public Text NumType2;

	public GameObject HasReceivedHook;

	public GameObject HasReceivedWord;

	public Toggle ResToggle;

	public Image RarityLine;

	private int _resId;

	private CallBackInt _onUseResFinish;

	private bool _needJump = true;

	public static MissionResItemCtrl GetItem(GameObject parent, CallBackInt onUseResFinish)
	{
		MissionResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Mission/MissionResItem", -1, string.Empty).GetHotComponent<MissionResItemCtrl>();
		hotComponent.SetUseResFinishCallBack(onUseResFinish);
		return hotComponent;
	}

	private void SetUseResFinishCallBack(CallBackInt onUseResFinish)
	{
		_onUseResFinish = onUseResFinish;
	}

	public void ShowResUIInMission(int resId, string resCount, ScrollRect scroll = null, bool showNum = true, bool needJump = true)
	{
		_needJump = needJump;
		ResToggle.onValueChanged.RemoveAllListeners();
		ResToggle.onValueChanged.AddListener(ToggleChange);
		_resId = resId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string rarity = LogicCache.DicResInfo.get_Item(resId).get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
		RarityLine.gameObject.SetActive(value: true);
		ResBg.enabled = true;
		LogicUtils.LoadTextureToRawImageSync(Res, "Textures/ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		Res.SetNativeSize();
		ResetReceivedStatus();
		if (showNum)
		{
			NumType1.text = resCount;
		}
		NumType1.gameObject.SetActive(showNum);
	}

	public void ShowResUIInSevenSign(int resId, string resCount, Vector3 scale, bool showNum = true)
	{
		transform.localScale = scale;
		ResToggle.onValueChanged.RemoveAllListeners();
		ResToggle.onValueChanged.AddListener(ToggleChange);
		_resId = resId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		ResBg.enabled = false;
		RarityLine.gameObject.SetActive(value: false);
		if (_resId > 1000 && _resId < 2000)
		{
			LogicUtils.LoadTextureToRawImageSync(Res, "Textures/ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + "_2.png");
		}
		else
		{
			LogicUtils.LoadTextureToRawImageSync(Res, "Textures/ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png");
		}
		Res.SetNativeSize();
		ResetReceivedStatus();
		if (showNum)
		{
			NumType2.text = resCount;
		}
		NumType2.gameObject.SetActive(showNum);
	}

	public void ShowHasReceived(HasReceivedShowType type = HasReceivedShowType.Hook)
	{
		if (type == HasReceivedShowType.Word)
		{
			HasReceivedWord.SetActive(value: true);
		}
		else
		{
			HasReceivedHook.SetActive(value: true);
		}
	}

	public void ResetReceivedStatus()
	{
		HasReceivedHook.SetActive(value: false);
		HasReceivedWord.SetActive(value: false);
	}

	public void ToggleChange(bool isChange)
	{
		if (_onUseResFinish == null)
		{
			StorageResInfoDialogCtrl.GetDialog().Show(_resId, _needJump);
		}
		else if (_onUseResFinish != null)
		{
			_onUseResFinish(_resId);
		}
	}

	public void ShowResUIOnlyIcon(int resId, string resCount, ScrollRect scroll)
	{
		ResToggle.onValueChanged.RemoveAllListeners();
		ResToggle.onValueChanged.AddListener(ToggleChange);
		_resId = resId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string rarity = LogicCache.DicResInfo.get_Item(resId).get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
		RarityLine.gameObject.SetActive(value: true);
		ResBg.enabled = true;
		LogicUtils.LoadTextureToRawImageSync(Res, "Textures/ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		Res.SetNativeSize();
		NumType1.text = resCount;
		NumType1.gameObject.SetActive(value: true);
	}
}
