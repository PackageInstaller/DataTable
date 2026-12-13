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

	public void Init(GameObject _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1, int _1 = 6, int _1 = 5)
	{
		m_gridObj = _1;
		m_actObj = _1;
		m_doorObj = _1;
		m_doorRedObj = _1;
		m_doorPurpleObj = _1;
		m_ItemDummyObj = _1;
		m_width = _1;
		m_height = _1;
		m_poolItem.Setup(m_gridObj, m_itemGroup.gameObject);
		m_actorPool.Setup(m_actObj, m_itemGroup2);
		m_dummyPool.Setup(m_ItemDummyObj, m_itemGroup2);
		m_buttonMain.SetActiveSafely(_1: false);
	}

	public int GetSize()
	{
		return m_width * m_height;
	}

	public void SetContext(FlopGameContext _1)
	{
		m_context = _1;
	}

	public void Show()
	{
		gameObject.SetActiveSafely(_1: true);
		IsShow = true;
		ShowDummy();
		ShowGrid();
		ShowActors();
		ShowBg();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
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

	public void GetGridByGridInfo(Grid2D _1, out FlopGameGridItemUIBaseController _1, out FlopGameActorController _1)
	{
		_1 = GetItemCtrlByGrid(_1);
		List<FlopGameActorController> list = m_actorPool.GetList();
		_1 = null;
		foreach (FlopGameActorController item in list)
		{
			if (item.gameObject.activeSelf && item.m_gridInfo != null && item.m_gridInfo.Pos.Equals(_1))
			{
				_1 = item;
				break;
			}
		}
	}

	public void SetAllMonsterActorSelect(bool _1, ConfigDataTearlessGateItemInfo _1)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			if (item.m_gridInfo.GridType == TearlessGateGridType.Battle)
			{
				ActorSign signRestraint = ActorSign.ActorSign_None;
				if (_1 != null)
				{
					signRestraint = _1.Sign;
				}
				item.SetSignRestraint(signRestraint);
				if (!_1 || _1 == null || GameStaticVar.gamePlayer._0024vCD(_1.ID, item.m_gridInfo.Pos, out var _))
				{
					item.SetSelect(_1);
				}
			}
		}
	}

	public void SetGridChoose(bool _1, Grid2D _1, ConfigDataTearlessGateItemInfo _1)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			item.ShowGridChooseSel(false, false);
		}
		foreach (FlopGameGridItemUIController item2 in m_poolItem.GetList())
		{
			item2.ShowGridChooseSel(false, false);
		}
		if (!_1)
		{
			return;
		}
		ConfigDataTearlessGateDamageInfo gateDamageInfo = FlopGameUtils.GetGateDamageInfo(_1.ID);
		foreach (Grid2D item3 in GameStaticVar.gamePlayer._0024FdD(gateDamageInfo.DamageFormType, _1))
		{
			Grid2D grid2D = item3;
			Debug.Log("grid is " + grid2D.ToString());
			GetGridByGridInfo(item3, out var _2, out var _3);
			if (_2.m_gateState != TearlessGateGridState.Init)
			{
				_2.ShowGridChooseSel(_1: true, item3.Equals(_1));
				if (_3 != null)
				{
					_3.ShowGridChooseSel(_1: true, item3.Equals(_1));
				}
			}
		}
	}

	public void SetAllMonsterSignRestraint(ActorSign _1)
	{
		foreach (FlopGameActorController item in m_actorPool.GetList())
		{
			if (item.m_gridInfo.GridType == TearlessGateGridType.Battle)
			{
				item.SetSignRestraint(_1);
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
		m_maskImage.SetActiveSafely(_1: false);
	}

	private void ShowGrid()
	{
		m_doorCtrl.SetActiveSafely(_1: false);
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
				m_doorCtrl.SetActiveSafely(_1: true);
				m_doorCtrl.ShowView(tearlessGateGridInfo);
				siblingIndex = num;
			}
			else
			{
				bool  = false;
				FlopGameGridItemUIController flopGameGridItemUIController = m_poolItem.Allocate(out );
				flopGameGridItemUIController.SetActiveSafely(_1: true);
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

	private FlopGameGridDoorItemUIController CreateDoorCtrl(TearlessGateGridInfo _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
		GameObject gameObject = m_doorObj;
		if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.Param2 != 0)
		{
			gameObject = ((configDataTearlessGateEventInfo.Param2 == 1) ? m_doorRedObj : m_doorPurpleObj);
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject);
		gameObject2.SetActiveSafely(_1: true);
		gameObject2.transform.SetParent(m_itemGroup.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = Vector3.zero;
		FlopGameGridDoorItemUIController flopGameGridDoorItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameGridDoorItemUIController>(gameObject2);
		flopGameGridDoorItemUIController.EventOnClick = CtrlOnEventOnClick;
		flopGameGridDoorItemUIController.m_resName = gameObject.name;
		return flopGameGridDoorItemUIController;
	}

	private GameObject GetDoorAssetObj(TearlessGateGridInfo _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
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
				bool  = false;
				m_dummyPool.Allocate(out );
			}
		}
	}

	public GameObject GetDummyObj(Grid2D _1)
	{
		int num = _1.m_x * m_width + _1.m_y;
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
			bool  = false;
			GameObject dummyObj = GetDummyObj(tearlessGateGridInfo.Pos);
			if (!(dummyObj == null))
			{
				FlopGameActorController flopGameActorController = m_actorPool.Allocate(out , dummyObj);
				if ()
				{
					flopGameActorController.EventOnClick += CtrlOnEventActorOnClick;
				}
				flopGameActorController.ShowView(tearlessGateGridInfo);
				flopGameActorController.transform.localPosition = Vector3.zero;
			}
		}
	}

	public FlopGameGridItemUIBaseController GetItemCtrlByGrid(Grid2D _1)
	{
		if (m_doorCtrl != null && Grid2D._0024bfb(_1, m_doorCtrl.m_gridInfo.Pos))
		{
			return m_doorCtrl;
		}
		return m_poolItem.GetList().Find((FlopGameGridItemUIController flopGameGridItemUIController) => flopGameGridItemUIController.m_gridInfo != null && flopGameGridItemUIController.m_gridInfo.Pos.Equals(_1));
	}

	private void CtrlOnEventOnClick(TearlessGateGridInfo _1)
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.FlopGame_ClickGrid, _1);
	}

	private void CtrlOnEventActorOnClick(TearlessGateGridInfo _1)
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.FlopGame_CharClick, _1);
	}

	public void SetGridMaskActive(bool _1)
	{
		m_maskImage1.SetActiveSafely(_1);
	}

	public void SetButtonMain(bool _1)
	{
		m_buttonMain.SetActiveSafely(_1);
	}

	public void SetBottomMask(bool _1)
	{
		m_maskImage.SetActiveSafely(_1);
	}

	private void OnCharMaskCb()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.FlopGame_CharMaskClick);
	}

	private void OnMask1Cb()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.FlopGame_Mask1Click);
	}

	private void OnMainCb()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.FlopGame_GridBgMainClick);
	}
}
