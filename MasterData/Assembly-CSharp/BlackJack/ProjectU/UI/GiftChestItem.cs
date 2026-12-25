using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GiftChestItem : UIControllerBase
{
	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemPivot;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	public void Show(ItemInfo p1)
	{
		CommonItemIconUIController commonItemIconUIController = m_goItemPivot.GetComponentInChildren<CommonItemIconUIController>();
		if (commonItemIconUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_goItemPivot.transform, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		commonItemIconUIController.SetItemInfo(p1);
		commonItemIconUIController.RegisterDefaultItemClick();
		m_txtName.text = UIUtility.GetItemName(p1.ItemId, p1.ItemType);
	}
}
