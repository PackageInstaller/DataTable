using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ExpInstanceUIController : UnchartedDailyUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Char/Image", AutoBindAttribute.InitState.NotInit, false)]
	private ImageActor m_imageActor;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_resourceGroupCtrl;

	[AutoBind("./StageListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./StageListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scroll;

	[AutoBind("./CreateTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_teamBtn;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	protected override GameObjectPool itemPool => m_itemPool;

	protected override ScrollRect scroll => m_scroll;

	protected override Button returnBtn => m_returnBtn;

	protected override Button explainBtn => m_explainBtn;

	protected override Button teamBtn => m_teamBtn;

	protected override Button quickBtn => m_mainButton;

	protected override CommonResourceGroupUIController resourceGroupCtrl => m_resourceGroupCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorWrap.Init(m_imageActor);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_explainBtn.onClick.AddListener(OnExplainBtnClicked);
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView()
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_ExpInstance);
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		ExpInstanceGroupInfo expInstanceGroupInfo = Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_ExpInstance) as ExpInstanceGroupInfo;
		m_actorWrap.SetActor(100100000, EFlatActorRootType.ExpInstance);
		RefreshItemList(expInstanceGroupInfo, _1: true);
		RefreshResourceGroup();
	}

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<ExpInstanceTrainItemUIController>(_1);
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}
}
