using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CliqueRewardCtrl : UIControllerBase
{
	private Transform[] itemDummys;

	private ConfigDataCliqueMission Cfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Detail/LiftDescPanel/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/LiftDescPanel/ListScrollViewPanel/Viewport/Content/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipTxt;

	[AutoBind("./Detail/LiftDescPanel/ListScrollViewPanel/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desTxt;

	[AutoBind("./Detail/LiftDescPanel/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemlListRoot;

	[AutoBind("./Detail/LiftDescPanel/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup/Slot1/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./Detail/LiftDescPanel/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup/Slot2/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./Detail/LiftDescPanel/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup/Slot3/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./Detail/LiftDescPanel/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup/Slot4/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

	[AutoBind("./Detail/ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uibtnState;

	[AutoBind("./Detail/ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uifinishBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uiCloseBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_uiCloseBtn.onClick.AddListener(OnClose);
		m_uifinishBtn.onClick.AddListener(OnFinish);
		itemDummys = new Transform[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
	}

	public void ShowMission(ConfigDataCliqueMission _1, bool _1)
	{
		m_uiState.SetToUIStateExtra("Show");
		Cfg = _1;
		if (_1)
		{
			m_uibtnState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_uibtnState.SetToUIStateExtra("Gray");
		}
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.SetBottomCtrlActive(_1: false);
		}
		m_titleTxt.text = ConfigDataUtils._0024MGb(Cfg.NameStrKey);
		m_tipTxt.text = ConfigDataUtils._0024MGb(Cfg.TipsStrKey);
		m_desTxt.text = ConfigDataUtils._0024MGb(Cfg.DesStrKey);
		for (int i = 0; i < itemDummys.Length; i++)
		{
			if (itemDummys[i] != null)
			{
				CommonItemIconUIController commonItemIconUIController = null;
				if (itemDummys[i].transform.childCount > 0)
				{
					commonItemIconUIController = itemDummys[i].transform.GetChild(0).GetComponent<CommonItemIconUIController>();
				}
				if (commonItemIconUIController != null)
				{
					commonItemIconUIController.SetNoItemInfo();
				}
			}
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(Cfg.Reward, out var _2);
		for (int j = 0; j < _2.Count && j < itemDummys.Length; j++)
		{
			if (itemDummys[j] != null)
			{
				CommonItemIconUIController commonItemIconUIController2 = null;
				if (itemDummys[j].transform.childCount > 0)
				{
					commonItemIconUIController2 = itemDummys[j].transform.GetChild(0).GetComponent<CommonItemIconUIController>();
				}
				if (commonItemIconUIController2 == null)
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
					PrefabControllerCreater.CreateAllControllers(gameObject);
					gameObject.transform.SetParent(itemDummys[j].transform, worldPositionStays: false);
					commonItemIconUIController2 = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
				}
				commonItemIconUIController2.SetItemInfo(_2.get_Item(j));
				commonItemIconUIController2.RegisterDefaultItemClick();
			}
		}
	}

	private void OnFinish()
	{
		new GetCliqueMissionRewardReqNetTask(Cfg.ID).Start();
		OnClose();
	}

	private void OnClose()
	{
		m_uiState.SetToUIStateExtra("Close");
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.SetBottomCtrlActive(_1: true);
		}
	}
}
