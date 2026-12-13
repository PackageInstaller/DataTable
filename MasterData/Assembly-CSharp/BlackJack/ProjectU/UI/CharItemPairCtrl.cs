using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharItemPairCtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_itemIconCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_itemIconCtrl.Init();
		m_itemIconCtrl.RegisterDefaultItemClick();
	}

	public void UpdateView(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_itemIconCtrl.SetItemInfo(configDataItemInfo);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		m_charImage.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024Old().GetCharacterHeadIconPath(staticActor._0024NIC()));
	}
}
