using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnLockItemCtrl : HotBehaviour
{
	public CanvasGroup Bg;

	public RawImage Icon;

	public Text UnLockName;

	private GameObject _light;

	public static UnLockItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/UnLockItem.prefab", -1, string.Empty).GetHotComponent<UnLockItemCtrl>();
	}

	public void Show(FeatureType featureType)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFeatureUnlockConfig.get_Item((int)featureType);
		WMResourcesHelper.LoadTextureToRawImage(Icon, "Textures/UnLockFunctionLogo/" + readOnlyDictionary.get_Item("unlock_icon") + ".png", (Texture tex) =>
		{
			Icon.SetNativeSize();
		});
		UnLockName.text = readOnlyDictionary.get_Item("name");
		if (_light == null)
		{
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ShowLight()
	{
		_light.SetActive(value: true);
	}
}
