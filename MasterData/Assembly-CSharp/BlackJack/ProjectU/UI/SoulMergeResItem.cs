using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulMergeResItem : UIControllerBase
{
	public long soulInstanceID;

	public UIItemList<PropertyItemMergeCtrl> m_propItems = new UIItemList<PropertyItemMergeCtrl>();

	public Action<SoulMergeResItem> OnSel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateItemCtrl;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./Item/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Item/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goSoulIconRoot;

	[AutoBind("./Item/Selected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSel;

	[AutoBind("./Item/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Item/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	public void SetSelect(bool p1)
	{
		m_goSel.SetActiveSafely(p1);
	}

	public void ShowSoul(SoulItemInfo p1, SoulItemInfo p2)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		bool flag = p1 == p2;
		m_stateItemCtrl.SetToUIStateExtra(flag ? "New" : "Old");
		soulInstanceID = p1.InstanceId;
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_goSoulIconRoot.transform.childCount == 0)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_goSoulIconRoot.transform);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			commonItemIconUIController = gameObject.GetComponent<CommonItemIconUIController>();
		}
		else
		{
			commonItemIconUIController = m_goSoulIconRoot.transform.GetChild(0).GetComponent<CommonItemIconUIController>();
		}
		if (commonItemIconUIController != null)
		{
			commonItemIconUIController.SetItemInfo(p1, p2: false);
		}
		m_propItems.ClearItem();
		if (p1.AdvanceProperties != null)
		{
			int i;
			for (i = 0; i < p1.AdvanceProperties.Count; i++)
			{
				PropertyItemMergeCtrl propertyItemMergeCtrl = m_propItems.CreateItem();
				propertyItemMergeCtrl.ShowProp(p1.AdvanceProperties.get_Item(i).Id, 0);
				if (!flag && p2.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == p1.AdvanceProperties.get_Item(i).Id) == null)
				{
					propertyItemMergeCtrl.SetGreyState();
				}
			}
		}
		m_txtName.SetTextSafely(ConfigDataUtils._0024Shb(p1.ItemConfig.ItemNameStrKey));
	}

	protected override void OnBindFiledsCompleted()
	{
		m_propItems.Create(m_itemRoot, m_itemRoot.transform, m_itemProtype, 4);
		m_btn.AddClickListener(OnSelect);
		base.OnBindFiledsCompleted();
	}

	public void OnSelect()
	{
		if (OnSel != null)
		{
			OnSel(this);
		}
	}
}
