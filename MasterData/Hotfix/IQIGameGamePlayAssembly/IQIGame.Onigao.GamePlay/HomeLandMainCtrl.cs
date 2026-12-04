using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandMainCtrl : TModuleController
{
	private bool _entityUIVisible;

	private bool _isLeaving;

	private FakerPlayerEntity _fakerPlayerEntity;

	public WallShowMode wallShowMode = WallShowMode.AlwaysShow;

	private int _currentFloor = 1;

	private float lastWallUpdateTime;

	private const float WallUpdateInterval = 0.1f;

	private bool _isSwitchingFloor;

	public HomeLandSceneController sceneController { get; private set; }

	public HomeLandCameraCtrl cameraCtrl { get; private set; }

	public HomeLandGamepadCtrl gamepadCtrl { get; private set; }

	public HomeLandMapCtrl mapCtrl { get; private set; }

	public HomeLandEntityCtrl entityCtrl { get; private set; }

	public HomeLandEditCtrl editCtrl { get; private set; }

	public HomeLandNpcCtrl npcCtrl { get; private set; }

	public UIHomeLandInput uiInput { get; private set; }

	public CfgScene cfgScene { get; private set; }

	public FakerPlayerEntity FakerPlayer => _fakerPlayerEntity;

	public bool isSceneReady { get; private set; }

	public int currentFloor => _currentFloor;

	public HomeLandMainCtrl()
	{
		ManagerCenter.MonoDriver.updateEvent += Update;
		mapCtrl = AddSubController<HomeLandMapCtrl>();
		entityCtrl = AddSubController<HomeLandEntityCtrl>();
		npcCtrl = AddSubController<HomeLandNpcCtrl>();
	}

	protected override void OnDispose()
	{
		_isLeaving = true;
		HideDefaultUI();
		RemoveListeners();
		ManagerCenter.MonoDriver.updateEvent -= Update;
		ManagerCenter.MonoDriver.lateUpdateEvent -= LateUpdate;
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public async UniTask EnterHomeLand()
	{
		_isLeaving = false;
		sceneController = AddSubController<HomeLandSceneController>();
		cameraCtrl = AddSubController<HomeLandCameraCtrl>();
		gamepadCtrl = AddSubController<HomeLandGamepadCtrl>();
		editCtrl = AddSubController<HomeLandEditCtrl>();
		ManagerCenter.MonoDriver.lateUpdateEvent += LateUpdate;
		DispatchInnerEvent(TControllerEvent.OnModuleGameplayInit);
		await Enter(1, 1);
	}

	public void ExitHomeLand()
	{
		_isLeaving = true;
		HideDefaultUI();
		RemoveSubController(sceneController);
		RemoveSubController(cameraCtrl);
		RemoveSubController(gamepadCtrl);
		RemoveSubController(editCtrl);
		sceneController = null;
		cameraCtrl = null;
		gamepadCtrl = null;
		editCtrl = null;
		ManagerCenter.MonoDriver.lateUpdateEvent -= LateUpdate;
		entityCtrl.ExitHomeLand();
		npcCtrl.ExitHomeLand();
		mapCtrl.ExitHomeLand();
	}

	private async UniTask Enter(int homelandCid, int floor)
	{
		AddListeners();
		cfgScene = TableCenter.scene.Get(homelandCid);
		sceneController.AddFirstPreloadAfterScene(PreLoad);
		await sceneController.EnterScene(homelandCid, Vector3.zero);
		DispatchInnerEvent(TControllerEvent.OnSceneLoaded);
		await editCtrl.Init();
		if (isSceneReady)
		{
			await npcCtrl.EnterHomeLand();
			await entityCtrl.EnterHomeLand();
		}
		else
		{
			await InitLogicCtrls();
		}
		await ShowDefaultUI();
		gamepadCtrl.Active();
		isSceneReady = true;
	}

	private async UniTask InitLogicCtrls()
	{
		mapCtrl.InitAll();
		await npcCtrl.Init();
		await entityCtrl.Init();
		mapCtrl.RefreshJPSMap();
		await npcCtrl.StartAI();
	}

	public async UniTask ReloadFromHomeData()
	{
		await entityCtrl.ReloadFromHomeData();
		await npcCtrl.ReloadFromHomeData();
		mapCtrl.RefreshJPSMap();
	}

	private void AddListeners()
	{
	}

	private void RemoveListeners()
	{
	}

	private async UniTask PreLoad()
	{
		GameObject gameObject = new GameObject("FakerPlayer");
		_fakerPlayerEntity = new FakerPlayerEntity(gameObject);
		Singleton<HomeLandModule>.Instance.fakerPlayerEntity.SetTransPosCloseToGround(HomeLandUtils.GridToWorld(HomelandConstant.MapCenterPos));
	}

	private async UniTask ShowDefaultUI()
	{
		await SetEntityUIVisible(isVisible: true);
	}

	private void HideDefaultUI()
	{
		SetEntityUIVisible(isVisible: false).Forget();
	}

	public async UniTask SetEntityUIVisible(bool isVisible)
	{
		if (_entityUIVisible == isVisible)
		{
			return;
		}
		_entityUIVisible = isVisible;
		if (isVisible)
		{
			await ManagerCenter.UI.ShowWindowAsync<UIHomeLandInput>();
			if (_isLeaving || gamepadCtrl == null)
			{
				ManagerCenter.UI.CloseWindow<UIHomeLandInput>();
				return;
			}
			uiInput = ManagerCenter.UI.GetEntityUI<UIHomeLandInput>();
			await ManagerCenter.UI.ShowWindowAsync<UILightDialog>();
			if (_isLeaving || gamepadCtrl == null)
			{
				ManagerCenter.UI.CloseWindow<UIHomeLandInput>();
				ManagerCenter.UI.CloseWindow<UILightDialog>();
				uiInput = null;
			}
			else
			{
				gamepadCtrl.AddJoystickListener();
			}
		}
		else
		{
			ManagerCenter.UI.CloseWindow<UIHomeLandInput>();
			ManagerCenter.UI.CloseWindow<UILightDialog>();
			uiInput = null;
		}
	}

	public void SetWallShowMode(WallShowMode mode)
	{
		wallShowMode = mode;
		HomeLandEditCtrl homeLandEditCtrl = editCtrl;
		if (homeLandEditCtrl == null || !homeLandEditCtrl.IsFloorTileModeActive)
		{
			HomeLandEditCtrl homeLandEditCtrl2 = editCtrl;
			if (homeLandEditCtrl2 == null || !homeLandEditCtrl2.IsWallFurnitureModeActive)
			{
				RestoreWallVisibilityForCurrentMode();
				return;
			}
		}
		cameraCtrl.isDirty = false;
		entityCtrl.ShowVirtualWalls(show: true);
	}

	internal void RestoreWallVisibilityForCurrentMode()
	{
		if (cameraCtrl == null || entityCtrl == null)
		{
			return;
		}
		HomeLandEditCtrl homeLandEditCtrl = editCtrl;
		if (homeLandEditCtrl == null || !homeLandEditCtrl.IsFloorTileModeActive)
		{
			HomeLandEditCtrl homeLandEditCtrl2 = editCtrl;
			if (homeLandEditCtrl2 == null || !homeLandEditCtrl2.IsWallFurnitureModeActive)
			{
				if (wallShowMode == WallShowMode.Auto)
				{
					cameraCtrl.isDirty = true;
					return;
				}
				cameraCtrl.isDirty = false;
				entityCtrl.ShowVirtualWalls(wallShowMode == WallShowMode.AlwaysShow);
				return;
			}
		}
		cameraCtrl.isDirty = false;
		entityCtrl.ShowVirtualWalls(show: true);
	}

	public void AddEntity(HomeLandEntityType entityType, Vector3 targetPos)
	{
		entityCtrl.AddNewEntity(1, targetPos, entityType, _currentFloor).Forget();
	}

	public void AddPillar(HomeLandWallShape wallShape, Vector3 targetPos)
	{
		entityCtrl.AddNewPillar(wallShape, targetPos, _currentFloor).Forget();
	}

	public void AddWallFurniture(HomeLandVirtualWallHit hit)
	{
		entityCtrl.AddNewWallFurniture(1, hit, _currentFloor).Forget();
	}

	public void AddDoor(HomeLandVirtualWallHit hit)
	{
		entityCtrl.AddNewDoor(3, hit, _currentFloor).Forget();
	}

	public int GetCurrentFloor()
	{
		return _currentFloor;
	}

	private async UniTask SetCurrentFloor(int floor)
	{
		if (floor > 3 || floor <= 0 || floor == _currentFloor || _isSwitchingFloor)
		{
			return;
		}
		_isSwitchingFloor = true;
		try
		{
			_currentFloor = floor;
			editCtrl?.OnFloorChanged();
			await entityCtrl.UpdateEntityVisibilityByFloor(floor);
			await npcCtrl.UpdateNpcVisibilityByFloor(floor);
		}
		finally
		{
			_isSwitchingFloor = false;
		}
	}

	public async UniTask SwitchToUpperFloor()
	{
		await SetCurrentFloor(_currentFloor + 1);
	}

	public async UniTask SwitchToLowerFloor()
	{
		if (_currentFloor > 1)
		{
			await SetCurrentFloor(_currentFloor - 1);
		}
	}

	private void Update(float deltaTime, float unscaledDeltaTime)
	{
		Update(deltaTime);
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (!cameraCtrl.isDirty || wallShowMode != WallShowMode.Auto)
		{
			return;
		}
		HomeLandEditCtrl homeLandEditCtrl = editCtrl;
		if (homeLandEditCtrl != null && homeLandEditCtrl.IsFloorTileModeActive)
		{
			return;
		}
		HomeLandEditCtrl homeLandEditCtrl2 = editCtrl;
		if (homeLandEditCtrl2 == null || !homeLandEditCtrl2.IsWallFurnitureModeActive)
		{
			float time = Time.time;
			if (time - lastWallUpdateTime >= 0.1f)
			{
				entityCtrl.RefreshVirtualWallVisibility();
				cameraCtrl.isDirty = false;
				lastWallUpdateTime = time;
			}
		}
	}
}
