using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantUIController : UnchartedDailyUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectInventory m_itemInventory;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scroll;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_resourceGroupCtrl;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	protected override GameObjectPool itemPool => null;

	protected override ScrollRect scroll => m_scroll;

	protected override Button returnBtn => m_returnBtn;

	protected override Button explainBtn => m_explainBtn;

	protected override Button teamBtn => null;

	protected override Button quickBtn => m_mainButton;

	protected override CommonResourceGroupUIController resourceGroupCtrl => m_resourceGroupCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_itemInventory.Count; i++)
		{
			GameObject gameObject = m_itemInventory.Get(i);
			if (!(gameObject == null))
			{
				UnchartedDailyTrainItemUIController item = InitItem(gameObject);
				m_itemCtrlList.Add(item);
			}
		}
	}

	public void UpdateView(UnchartedGroupInfo _1)
	{
		RefreshItemList(_1, _1: false);
		RefreshResourceGroup();
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<ArrestWarrantTrainItemUIController>(_1);
	}
}
