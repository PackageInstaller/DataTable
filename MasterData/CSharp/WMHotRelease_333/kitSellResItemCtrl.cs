using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class kitSellResItemCtrl : HotBehaviour
{
	public Image ResRarity;

	public RawImage ResIcon;

	public Text ResCount;

	public GameObject SelectLight;

	public WmCommonButton Button;

	private int _kitId;

	private CallBackStringInt _onSelect;

	private bool _isSelect;

	public static kitSellResItemCtrl GetItemParent(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardKit/kitSellResItem", -1, string.Empty).GetHotComponent<kitSellResItemCtrl>();
	}

	private void Start()
	{
		Button.onClick.AddListener(OnPointerUp);
	}

	private void Destory()
	{
		Button.onClick.RemoveAllListeners();
	}

	public void Init(int kitId, int count, CallBackStringInt onSelect)
	{
		_kitId = kitId;
		_onSelect = onSelect;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_kitId);
		LogicUtils.LoadTextureToRawImageSync(ResIcon, "Textures/ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		ResIcon.SetNativeSize();
		ResCount.text = count.ToString();
		LogicUtils.RefreshRarityLineColor(ResRarity, readOnlyDictionary.get_Item("rarity"));
		_isSelect = false;
		SelectLight.SetActive(value: false);
	}

	private void OnPointerUp()
	{
		_isSelect = !_isSelect;
		SelectLight.SetActive(_isSelect);
		if (_onSelect != null)
		{
			_onSelect(_isSelect.ToString(), _kitId);
		}
	}

	public void ChangeLight(bool isSelect)
	{
		_isSelect = isSelect;
		SelectLight.SetActive(_isSelect);
	}
}
