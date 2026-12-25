using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattlePassRewardPreviewItemUIController : UIControllerBase
{
	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_iconRoot);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
	}

	public void Init()
	{
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateItem(ItemInfo p1)
	{
		m_itemCtrl.SetItemInfo(p1);
	}
}
