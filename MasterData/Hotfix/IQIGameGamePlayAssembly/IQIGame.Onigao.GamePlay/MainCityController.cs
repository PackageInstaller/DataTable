using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class MainCityController : TController
{
	public MainCityRegionCtrl regionCtrl;

	private bool _isMarkingEntity;

	private Queue<int> _waitingMarkingEntity = new Queue<int>();

	public DynMainCityPlayer playerData { get; private set; } = new DynMainCityPlayer();

	public MainCityPermanentResource permanentResource { get; private set; }

	public bool isSceneReady
	{
		get
		{
			if (regionCtrl != null)
			{
				return regionCtrl.isSceneReady;
			}
			return false;
		}
	}

	public MainCityController()
	{
		ManagerCenter.MonoDriver.updateEvent += Update;
	}

	public async UniTask Enter(int regionCid, int portalMcid)
	{
		permanentResource = new MainCityPermanentResource();
		await permanentResource.LoadResource();
		await EnterRegion(regionCid, portalMcid);
	}

	public async UniTask SwitchRegion(int regionCid, int portalMcid)
	{
		LeaveRegion();
		await EnterRegion(regionCid, portalMcid);
	}

	private async UniTask EnterRegion(int regionCid, int portalMcid)
	{
		regionCtrl = AddSubController<MainCityRegionCtrl>();
		DispatchInnerEvent(TControllerEvent.OnModuleGameplayInit);
		await regionCtrl.Enter(regionCid, portalMcid);
		regionCtrl.SyncPlayerPosToServer();
		await GameScenePlayUtil.RefreshEntityTrack();
	}

	private void LeaveRegion()
	{
		if (regionCtrl != null)
		{
			RemoveSubController(regionCtrl);
			regionCtrl = null;
		}
	}

	private void Update(float deltaTime, float unscaledDeltaTime)
	{
		Update(deltaTime);
		if (!_isMarkingEntity && _waitingMarkingEntity.Count > 0)
		{
			int entityId = _waitingMarkingEntity.Dequeue();
			MarkTrackingEntity(entityId).Forget();
		}
	}

	protected override void OnDispose()
	{
		ManagerCenter.MonoDriver.updateEvent -= Update;
		permanentResource?.Dispose();
		permanentResource = null;
		_waitingMarkingEntity.Clear();
		_isMarkingEntity = false;
	}

	public async UniTask MarkTrackingEntity(int entityId)
	{
		if (isSceneReady)
		{
			MainCityEntityCtrl entityCtrl = regionCtrl.entityCtrl;
			if (entityCtrl == null)
			{
				LogGame.LogError("找不到实体控制器");
				return;
			}
			if (_isMarkingEntity)
			{
				_waitingMarkingEntity.Enqueue(entityId);
				return;
			}
			_isMarkingEntity = true;
			entityCtrl.manualTrackingEntity = entityId;
			MsgDispatcher.Broadcast(MsgEventType.TrackEntityChanged, regionCtrl.cfgRegion.Id, entityId);
			await GameScenePlayUtil.RefreshEntityTrack();
			_isMarkingEntity = false;
		}
	}
}
