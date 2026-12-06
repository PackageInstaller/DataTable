using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyFileItemCtrl : HotBehaviour
{
	public RawImage CardFace;

	public Text Name;

	public Image PostTypeIcon;

	public Text PostName;

	public Image ArmySoldierIcon;

	public Text SoldierName;

	public WmCommonButton WmBtn;

	public GameObject Lock;

	private int _monsterId;

	private CallBackInt _onClick;

	private bool _isLock;

	private void Start()
	{
		WmBtn.onClick.AddListener(OnPointerUp);
	}

	private void Destory()
	{
		WmBtn.onClick.RemoveAllListeners();
	}

	public static EnemyFileItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/EnemyFileItem.prefab", -1, string.Empty).GetHotComponent<EnemyFileItemCtrl>();
	}

	public void ShowCard(int monsterId, CallBackInt onClick, bool isLock)
	{
		_onClick = onClick;
		_monsterId = monsterId;
		_isLock = isLock;
		Lock.SetActive(_isLock);
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Name.resizeTextForBestFit = true;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_monsterId, LogicCache.DicMonsterConfig);
		Name.text = dicByKey.get_Item("number_normal");
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_" + dicByKey.get_Item("army_soldier"));
		ArmySoldierIcon.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(PostTypeIcon, "SoldierType", "enemy_type_" + dicByKey.get_Item("post_type"));
		PostTypeIcon.SetNativeSize();
		WMResourcesHelper.LoadTextureToRawImage(CardFace, "Textures/MonsterFace/" + dicByKey.get_Item("head1") + ".png", (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
		IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(dicByKey.get_Item("army_soldier") + "_" + dicByKey.get_Item("army_specify"), LogicCache.DicArmyTypeConfig);
		SoldierName.text = dicByKey2.get_Item("name");
		PostName.text = LogicCache.DicMonsterPostTypeConfig.get_Item(int.Parse(dicByKey.get_Item("post_type"))).get_Item("name");
	}

	public void OnPointerUp()
	{
		if (_isLock)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1913"));
		}
		else if (_onClick != null)
		{
			_onClick(_monsterId);
		}
	}
}
