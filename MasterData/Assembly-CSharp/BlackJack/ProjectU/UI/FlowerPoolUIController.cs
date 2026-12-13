using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolUIController : UIControllerBase
{
	private List<Image> m_bgImages;

	private FlowerPoolHomeBuilding m_homeBuilding;

	private FlowerPoolGroupItemController m_curGroupItem;

	private List<FlowerPoolGroupItemController> m_itemPool = new List<FlowerPoolGroupItemController>();

	public List<GameObject> m_flowerDummyList;

	public List<GameObject> m_lineDummyList;

	private List<FlowerPoolUItemIController> m_curItemList = new List<FlowerPoolUItemIController>();

	private FlowerPoolUItemIController m_curItemCtrl;

	private List<CommonUIStateController> m_lineStateCtrls = new List<CommonUIStateController>();

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Detail/DummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummyGroup;

	[AutoBind("./Detail/ButtonDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonDummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/LeftGroup/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggeleGroup;

	[AutoBind("./Detail/DummyGroup/FlowerItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_flowerItem;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup1;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup2;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup3;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup4;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup5;

	[AutoBind("./Detail/DummyGroup/FowerDummyGroup6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fowerDummyGroup6;

	[AutoBind("./Detail/DummyGroup/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup1;

	[AutoBind("./Detail/DummyGroup/LineGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup2;

	[AutoBind("./Detail/DummyGroup/LineGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup3;

	[AutoBind("./Detail/DummyGroup/LineGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup4;

	[AutoBind("./Detail/DummyGroup/LineGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup5;

	[AutoBind("./Detail/DummyGroup/LineGroup6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup6;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem6;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem5;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem4;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem3;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem2;

	[AutoBind("./Detail/LeftGroup/ToggeleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupiItem1;

	[AutoBind("./BG/ImageLeaf", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imageLeaf;

	[AutoBind("./BG/ImageLeaf/Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage1;

	[AutoBind("./BG/ImageLeaf/Image2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage2;

	[AutoBind("./BG/ImageLeaf/Image3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage3;

	[AutoBind("./BG/ImageLeaf/Image4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage4;

	[AutoBind("./BG/ImageLeaf/Image5", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage5;

	[AutoBind("./BG/ImageLeaf/Image6", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupImage6;

	[AutoBind("./Detail/LeftGroup/LineGroup/Item5", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupLine5;

	[AutoBind("./Detail/LeftGroup/LineGroup/Item4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupLine4;

	[AutoBind("./Detail/LeftGroup/LineGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupLine3;

	[AutoBind("./Detail/LeftGroup/LineGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupLine2;

	[AutoBind("./Detail/LeftGroup/LineGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupLine1;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_homeBuilding = GameStaticVar.gamePlayer._0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		UpdateLeftGroup();
		UpdateCurNodes();
	}

	public void CleanCache()
	{
		m_curGroupItem = null;
		m_curItemCtrl = null;
	}

	public void Tick()
	{
		foreach (FlowerPoolUItemIController curItem in m_curItemList)
		{
			curItem.ShowTick();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[6] { m_groupiItem1, m_groupiItem2, m_groupiItem3, m_groupiItem4, m_groupiItem5, m_groupiItem6 };
		for (int i = 0; i < array.Length; i++)
		{
			FlowerPoolGroupItemController flowerPoolGroupItemController = GameObjectUtility.AddControllerToGameObject<FlowerPoolGroupItemController>(array[i]);
			flowerPoolGroupItemController.EventOnClick += OnLeftGroupItemClick;
			m_itemPool.Add(flowerPoolGroupItemController);
		}
		m_bgImages = new List<Image> { m_groupImage1, m_groupImage2, m_groupImage3, m_groupImage4, m_groupImage5, m_groupImage6 };
		m_lineStateCtrls = new List<CommonUIStateController> { m_groupLine1, m_groupLine2, m_groupLine3, m_groupLine4, m_groupLine5 };
		m_flowerDummyList = new List<GameObject> { m_fowerDummyGroup1, m_fowerDummyGroup2, m_fowerDummyGroup3, m_fowerDummyGroup4, m_fowerDummyGroup5, m_fowerDummyGroup6 };
		m_lineDummyList = new List<GameObject> { m_lineGroup1, m_lineGroup2, m_lineGroup3, m_lineGroup4, m_lineGroup5, m_lineGroup6 };
		m_flowerItem.SetActiveSafely(_1: false);
		m_explainButton.onClick.AddListener(OnExplainCb);
	}

	private void OnLeftGroupItemClick(FlowerPoolGroupItemController _1)
	{
		if (!(_1 == m_curGroupItem))
		{
			m_curGroupItem.SetSelect(_1: false);
			m_curGroupItem = _1;
			_1.SetSelect(_1: true);
			UpdateCurNodes();
			UpdateBg(m_curGroupItem.GroupConf.ID);
		}
	}

	private void UpdateLeftGroup()
	{
		Dictionary<int, ConfigDataFlowerPooGroupInfo> allConfigDataFlowerPooGroupInfo = ConfigDataLoader.Instance.GetAllConfigDataFlowerPooGroupInfo();
		int num = 0;
		if (m_curGroupItem == null)
		{
			foreach (KeyValuePair<int, ConfigDataFlowerPooGroupInfo> item in allConfigDataFlowerPooGroupInfo)
			{
				if (IsGroupUnLock(item.Value))
				{
					num = item.Key;
				}
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataFlowerPooGroupInfo> item2 in allConfigDataFlowerPooGroupInfo)
		{
			if (num2 < m_itemPool.Count)
			{
				FlowerPoolGroupItemController flowerPoolGroupItemController = m_itemPool.get_Item(num2);
				flowerPoolGroupItemController.SetActiveSafely(_1: true);
				if (num == item2.Key)
				{
					m_curGroupItem = flowerPoolGroupItemController;
				}
				flowerPoolGroupItemController.ShowView(item2.Value, m_curGroupItem == flowerPoolGroupItemController);
			}
			num2++;
		}
		UpdateBg(m_curGroupItem.GroupConf.ID);
		for (int i = 0; i < m_lineStateCtrls.Count; i++)
		{
			m_lineStateCtrls.get_Item(i).SetToUIStateExtra(m_itemPool.get_Item(i + 1).m_isUnLock ? "Light" : "Normal");
		}
	}

	private bool IsGroupUnLock(ConfigDataFlowerPooGroupInfo _1)
	{
		foreach (ConfigDataFlowerPoolNodeInfo item in _1.NodesConf)
		{
			if (GameStaticVar.gamePlayer._0024kkD(item.ConditionInfos, out var _))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateBg(int _1)
	{
		for (int i = 0; i < m_bgImages.Count; i++)
		{
			m_bgImages.get_Item(i).SetActiveSafely(_1 - 1 == i);
		}
	}

	public void UpdateCurNodes()
	{
		if (m_curGroupItem == null || m_curGroupItem.GroupConf == null)
		{
			Debug.LogError("in UpdateCurNodes, curNode is null ~~~~");
			return;
		}
		ConfigDataFlowerPooGroupInfo groupConf = m_curGroupItem.GroupConf;
		string nodeGroupName = groupConf.NodeGroupName;
		GameObject gameObject = UIUtility.FindChildGameObject(m_dummyGroup, nodeGroupName);
		GameObject gameObject2 = UIUtility.FindChildGameObject(m_dummyGroup, groupConf.LineGroupName);
		if (gameObject == null || gameObject2 == null)
		{
			return;
		}
		SetFlowerDummyVis(-1);
		gameObject.SetActiveSafely(_1: true);
		gameObject2.SetActiveSafely(_1: true);
		List<ConfigDataFlowerPoolNodeInfo> nodesConf = groupConf.NodesConf;
		m_curItemList.Clear();
		foreach (ConfigDataFlowerPoolNodeInfo item in nodesConf)
		{
			GameObject gameObject3 = UIUtility.FindChildGameObject(gameObject, item.NodeName);
			if (gameObject3 == null)
			{
				continue;
			}
			bool  = false;
			FlowerPoolUItemIController flowerPoolUItemIController = CreateOrGetItemCtrlByUnitId(item, gameObject3, ref );
			if ()
			{
				flowerPoolUItemIController.EventOnClick += OnItemOnClick;
			}
			flowerPoolUItemIController.ShowItem(item);
			flowerPoolUItemIController.SetSelect(flowerPoolUItemIController == m_curItemCtrl);
			m_curItemList.Add(flowerPoolUItemIController);
			string lineNames = item.LineNames;
			if (string.IsNullOrEmpty(lineNames))
			{
				continue;
			}
			string[] array = lineNames.Split('|');
			foreach (string text in array)
			{
				GameObject gameObject4 = UIUtility.FindChildGameObject(gameObject2, text);
				if (!(gameObject4 == null) || gameObject4.transform.childCount != 0)
				{
					GameObjectUtility.AddControllerToGameObject<FlowerPoolItemLineUIController>(gameObject4.transform.GetChild(0).gameObject).ShowView(item);
				}
			}
		}
	}

	private void OnItemOnClick(FlowerPoolUItemIController _1)
	{
		if (m_curItemCtrl != null)
		{
			m_curItemCtrl.SetSelect(_1: false);
		}
		m_curItemCtrl = _1;
		m_curItemCtrl.SetSelectIng();
		FlowerPoolTipUITask.StartUITask(_1.NodeInfoConf.ID, null);
	}

	private FlowerPoolUItemIController CreateOrGetItemCtrlByUnitId(ConfigDataFlowerPoolNodeInfo _1, GameObject _1, ref bool _1)
	{
		_1 = false;
		FlowerPoolUItemIController flowerPoolUItemIController = null;
		flowerPoolUItemIController = _1.GetComponentInChildren<FlowerPoolUItemIController>(includeInactive: true);
		if (flowerPoolUItemIController != null)
		{
			return flowerPoolUItemIController;
		}
		_1 = true;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_flowerItem.gameObject);
		flowerPoolUItemIController = GameObjectUtility.AddControllerToGameObject<FlowerPoolUItemIController>(gameObject);
		gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return flowerPoolUItemIController;
	}

	private void SetFlowerDummyVis(int _1)
	{
		for (int i = 0; i < m_flowerDummyList.Count; i++)
		{
			GameObject gameObject = m_flowerDummyList.get_Item(i);
			GameObject gameObject2 = m_lineDummyList.get_Item(i);
			gameObject.SetActiveSafely(i == _1);
			gameObject2.SetActiveSafely(i == _1);
		}
	}

	private void OnExplainCb()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeFlowerPool);
	}
}
