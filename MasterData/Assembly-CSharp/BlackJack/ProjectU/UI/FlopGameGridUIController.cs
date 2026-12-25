using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameGridUIController : UIControllerBase
{
	private int m_width;

	private int m_height;

	private FlopGameContext m_context;

	private GameObject m_gridObj;

	private GameObject m_actObj;

	private GameObject m_doorObj;

	private GameObject m_doorRedObj;

	private GameObject m_doorPurpleObj;

	private GameObject m_ItemDummyObj;

	public FlopGameGridDoorItemUIController m_doorCtrl;

	public GameObjectPool<FlopGameGridItemUIController> m_poolItem = new GameObjectPool<FlopGameGridItemUIController>();

	public GameObjectPool<FlopGameActorController> m_actorPool = new GameObjectPool<FlopGameActorController>();

	public GameObjectPool<FlopGameGridDummyItemUIController> m_dummyPool = new GameObjectPool<FlopGameGridDummyItemUIController>();

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./MaskImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maskImage1;

	[AutoBind("./ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup2;

	[AutoBind("./ButtonMain", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonMain;

	[AutoBind("./MaskImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maskImage;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./BGImage2.0", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage2;

	public FlopGameContext GameContext => m_context;

	public bool IsShow { get; private set; }

	public void Init(GameObject p1, GameObject p2, GameObject p3, GameObject p4, GameObject p5, GameObject p6, int p7 = 6, int p8 = 5)
	{
		m_gridObj = p1;
		m_actObj = p2;
		m_doorObj = p3;
		m_doorRedObj = p4;
		m_doorPurpleObj = p5;
		m_ItemDummyObj = p6;
		m_width = p7;
		m_height = p8;
		m_poolItem.Setup(m_gridObj, m_itemGroup.gameObject);
		m_actorPool.Setup(m_actObj, m_itemGroup2);
		m_dummyPool.Setup(m_ItemDummyObj, m_itemGroup2);
		m_buttonMain.SetActiveSafely(p2: false);
	}

	public int GetSize()
	{
		return m_width * m_height;
	}

	public void SetContext(FlopGameContext p1)
	{
		m_context = p1;
	}

	public void Show()
	{
		gameObject.SetActiveSafely(p2: true);
		IsShow = true;
		ShowDummy();
		ShowGrid();
		ShowActors();
		ShowBg();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
		IsShow = false;
	}

	public void ClearItem()
	{
		m_poolItem.Destroy();
		ClearDoorItem();
		m_actorPool.Destroy();
	}

	public void ClearDoorItem()
	{
		if (m_doorCtrl != null)
		{
			Object.DestroyImmediate(m_doorCtrl.gameObject);
		}
		m_doorCtrl = null;
	}

	public void GetGridByGridInfo(Grid2D p1, out FlopGameGridItemUIBaseController p2, out FlopGameActorController p3)
	{
		p2 = GetItemCtrlByGrid(p1);
		List<FlopGameActorController> list = m_actorPool.GetList();
		p3 = null;
		foreach (FlopGameActorController item in list)
		{
			if (item.gameObject.activeSelf && item.m_gridInfo != null && item.m_gridInfo.Pos.Equals(p1))
			{
				p3 = item;
				break;
			}
		}
	}

	public void SetAllMonsterActorSelect(bool p1, ConfigDataTearlessGateItemInfo p2)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			if (item.m_gridInfo.GridType == TearlessGateGridType.Battle)
			{
				ActorSign signRestraint = ActorSign.ActorSign_None;
				if (p2 != null)
				{
					signRestraint = p2.Sign;
				}
				item.SetSignRestraint(signRestraint);
				if (!p1 || p2 == null || GameStaticVar.gamePlayer._0024xDD(p2.ID, item.m_gridInfo.Pos, out var _))
				{
					item.SetSelect(p1);
				}
			}
		}
	}

	public void SetGridChoose(bool p1, Grid2D p2, ConfigDataTearlessGateItemInfo p3)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			item.ShowGridChooseSel(p1: false, p2: false);
		}
		foreach (FlopGameGridItemUIController item2 in m_poolItem.GetList())
		{
			item2.ShowGridChooseSel(p1: false, p2: false);
		}
		if (!p1)
		{
			return;
		}
		ConfigDataTearlessGateDamageInfo gateDamageInfo = FlopGameUtils.GetGateDamageInfo(p3.ID);
		foreach (Grid2D item3 in GameStaticVar.gamePlayer._0024HeD(gateDamageInfo.DamageFormType, p2))
		{
			Grid2D grid2D = item3;
			Debug.Log("grid is " + grid2D.ToString());
			GetGridByGridInfo(item3, out var p4, out var p5);
			if (p4.m_gateState != TearlessGateGridState.Init)
			{
				p4.ShowGridChooseSel(p1: true, item3.Equals(p2));
				if (p5 != null)
				{
					p5.ShowGridChooseSel(p1: true, item3.Equals(p2));
				}
			}
		}
	}

	public void SetAllMonsterSignRestraint(ActorSign p1)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			if (item.m_gridInfo.GridType == TearlessGateGridType.Battle)
			{
				item.SetSignRestraint(p1);
			}
		}
	}

	private void ShowBg()
	{
		bool flag = m_context.IsNor();
		m_bGImage.SetActiveSafely(flag);
		m_bGImage2.SetActiveSafely(!flag);
	}

	public List<FlopGameGridItemUIController> GetGridLst()
	{
		return m_poolItem.GetList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_maskImage1.onClick.AddListener(OnCharMaskCb);
		m_buttonMain.onClick.AddListener(OnMainCb);
		m_maskImage.onClick.AddListener(OnMask1Cb);
		m_maskImage.SetActiveSafely(p2: false);
	}

	private void ShowGrid()
	{
		m_doorCtrl.SetActiveSafely(p2: false);
		m_poolItem.Deactive();
		int num = 0;
		int siblingIndex = 0;
		TearlessGateGridInfo[,] gridInfo = GameContext.m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (tearlessGateGridInfo.GridType == TearlessGateGridType.Destination)
			{
				if (m_doorCtrl != null && GetDoorAssetObj(tearlessGateGridInfo).name != m_doorCtrl.m_resName)
				{
					ClearDoorItem();
				}
				if (m_doorCtrl == null)
				{
					m_doorCtrl = CreateDoorCtrl(tearlessGateGridInfo);
				}
				m_doorCtrl.SetActiveSafely(p2: true);
				m_doorCtrl.ShowView(tearlessGateGridInfo);
				siblingIndex = num;
			}
			else
			{
				bool p = false;
				FlopGameGridItemUIController flopGameGridItemUIController = m_poolItem.Allocate(out p);
				flopGameGridItemUIController.SetActiveSafely(p2: true);
				flopGameGridItemUIController.EventOnClick = CtrlOnEventOnClick;
				flopGameGridItemUIController.ShowView(tearlessGateGridInfo);
			}
			num++;
		}
		if (m_doorCtrl != null && m_doorCtrl.gameObject.activeSelf)
		{
			Singleton<TimerManager>.Instance.Start(0f, () =>
			{
			});
			m_doorCtrl.transform.SetSiblingIndex(siblingIndex);
		}
	}

	private FlopGameGridDoorItemUIController CreateDoorCtrl(TearlessGateGridInfo p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		GameObject gameObject = m_doorObj;
		if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.Param2 != 0)
		{
			gameObject = ((configDataTearlessGateEventInfo.Param2 == 1) ? m_doorRedObj : m_doorPurpleObj);
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject);
		gameObject2.SetActiveSafely(p2: true);
		gameObject2.transform.SetParent(m_itemGroup.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = Vector3.zero;
		FlopGameGridDoorItemUIController flopGameGridDoorItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameGridDoorItemUIController>(gameObject2);
		flopGameGridDoorItemUIController.EventOnClick = CtrlOnEventOnClick;
		flopGameGridDoorItemUIController.m_resName = gameObject.name;
		return flopGameGridDoorItemUIController;
	}

	private GameObject GetDoorAssetObj(TearlessGateGridInfo p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		GameObject result = m_doorObj;
		if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.Param2 != 0)
		{
			result = ((configDataTearlessGateEventInfo.Param2 == 1) ? m_doorRedObj : m_doorPurpleObj);
		}
		return result;
	}

	private void ShowDummy()
	{
		m_dummyPool.Deactive();
		TearlessGateGridInfo[,] gridInfo = GameContext.m_gridInfo;
		int upperBound = gridInfo.GetUpperBound(0);
		int upperBound2 = gridInfo.GetUpperBound(1);
		for (int i = gridInfo.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = gridInfo.GetLowerBound(1); j <= upperBound2; j++)
			{
				_ = gridInfo[i, j];
				bool p = false;
				m_dummyPool.Allocate(out p);
			}
		}
	}

	public GameObject GetDummyObj(Grid2D p1)
	{
		int num = p1.m_x * m_width + p1.m_y;
		if (num >= m_dummyPool.GetList().Count)
		{
			Debug.LogError(" in GetDummyObj ,conf error !!!" + num);
			return null;
		}
		return m_dummyPool.GetList().get_Item(num).gameObject;
	}

	private void ShowActors()
	{
		m_actorPool.Deactive();
		TearlessGateGridInfo[,] gridInfo = GameContext.m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (!FlopGameUtils.CanCreateActor(tearlessGateGridInfo))
			{
				continue;
			}
			bool p = false;
			GameObject dummyObj = GetDummyObj(tearlessGateGridInfo.Pos);
			if (!(dummyObj == null))
			{
				FlopGameActorController flopGameActorController = m_actorPool.Allocate(out p, dummyObj);
				if (p)
				{
					flopGameActorController.EventOnClick += CtrlOnEventActorOnClick;
				}
				flopGameActorController.ShowView(tearlessGateGridInfo);
				flopGameActorController.transform.localPosition = Vector3.zero;
			}
		}
	}

	public FlopGameGridItemUIBaseController GetItemCtrlByGrid(Grid2D p1)
	{
		if (m_doorCtrl != null && Grid2D._0024hFb(p1, m_doorCtrl.m_gridInfo.Pos))
		{
			return m_doorCtrl;
		}
		return m_poolItem.GetList().Find((FlopGameGridItemUIController flopGameGridItemUIController) => flopGameGridItemUIController.m_gridInfo != null && flopGameGridItemUIController.m_gridInfo.Pos.Equals(p1));
	}

	private void CtrlOnEventOnClick(TearlessGateGridInfo p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.FlopGame_ClickGrid, p1);
	}

	private void CtrlOnEventActorOnClick(TearlessGateGridInfo p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.FlopGame_CharClick, p1);
	}

	public void SetGridMaskActive(bool p1)
	{
		m_maskImage1.SetActiveSafely(p1);
	}

	public void SetButtonMain(bool p1)
	{
		m_buttonMain.SetActiveSafely(p1);
	}

	public void SetBottomMask(bool p1)
	{
		m_maskImage.SetActiveSafely(p1);
	}

	private void OnCharMaskCb()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.FlopGame_CharMaskClick);
	}

	private void OnMask1Cb()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.FlopGame_Mask1Click);
	}

	private void OnMainCb()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.FlopGame_GridBgMainClick);
	}
}
