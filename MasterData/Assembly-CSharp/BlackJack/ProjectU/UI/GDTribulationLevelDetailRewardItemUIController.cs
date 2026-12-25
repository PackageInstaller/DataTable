using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLevelDetailRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	public void UpdateItem(ItemInfo p1, bool p2)
	{
		if (p1 == null || m_itemCtrl == null)
		{
			m_stateCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_itemCtrl.SetActiveSafely(p2: true);
		m_itemCtrl.SetItemInfo(p1, p1.Count > 0);
		if (p2)
		{
			m_itemCtrl.ShowGreyState();
			m_stateCtrl.SetToUIStateExtra("Got");
		}
		else
		{
			m_itemCtrl.ShowNorState();
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateCtrl.SetToUIStateExtra("Empty");
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		if (asset == null || m_itemDummy == null)
		{
			return;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummy);
		if (!(gameObject == null))
		{
			PrefabControllerCreater.CreateAllControllers(gameObject);
			m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
			if (m_itemCtrl != null)
			{
				m_itemCtrl.RegisterDefaultItemClick();
				m_itemCtrl.SetActiveSafely(p2: false);
			}
		}
	}
}
