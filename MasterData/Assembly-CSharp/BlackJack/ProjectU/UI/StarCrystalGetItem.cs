using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalGetItem : UIControllerBase
{
	private ConfigDataItemInfo m_itemCfg;

	private CommonItemIconUIController mMatItemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	[AutoBind("./ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGet;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemName;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnGet.AddClickListener(OnGet);
	}

	public void OnGet()
	{
		ItemGetApproachUITask.StartUITask(m_itemCfg.ItemType, m_itemCfg.ID, null);
	}

	public void ShowItem(ConfigDataItemInfo p1)
	{
		m_itemCfg = p1;
		m_txtItemName.text = ConfigDataUtils._0024Shb(m_itemCfg.ItemNameStrKey);
		m_txtItemDesc.text = ConfigDataUtils._0024Shb(m_itemCfg.ItemDescStrKey);
		Transform transform = ((m_goItemRoot.transform.childCount > 0) ? m_goItemRoot.transform.GetChild(0) : null);
		CommonItemIconUIController commonItemIconUIController = null;
		if (transform != null)
		{
			commonItemIconUIController = transform.GetComponent<CommonItemIconUIController>();
		}
		else
		{
			GameObject gameObject = Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_goItemRoot.transform, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		if (commonItemIconUIController != null)
		{
			commonItemIconUIController.SetItemInfo(p1);
		}
	}
}
