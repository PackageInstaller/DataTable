using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanRewardPreviewItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIconRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		PrefabControllerCreater.CreateAllControllers(asset);
		GameObjectInstanteUtil.Instantiate(asset, m_itemIconRoot.transform);
	}

	public void Init()
	{
		m_itemCtrl = m_itemIconRoot.GetComponentInChildren<CommonItemIconUIController>();
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateItem(ItemInfo _1)
	{
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetItemInfo(_1);
		}
		m_name.SetActiveSafely(_1: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_name.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
	}
}
