using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HomeShowPetEntity : WorldEntity
{
	public override string className => "HomeShowPetEntity";

	public HomeShowPetData HomeShowPetData { get; private set; }

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		HomeShowPetData = data as HomeShowPetData;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
		if (HomeShowPetData.createHomePetData.flashParam)
		{
			MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(HomeShowPetData.GetModelPath().GetHashCode(), null, new Vector3(100f, 100f, 100f), Quaternion.Euler(Vector3.zero), autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		await base.InitCom(_token);
		CapsuleCollider capsuleCollider = model.Get<CapsuleCollider>();
		if (capsuleCollider != null)
		{
			capsuleCollider.radius = Mathf.Min(capsuleCollider.radius, 0.8f);
		}
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		OnSetStarColor(HomeShowPetData.StarColorId);
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.useLod = true;
		data.animator.SetOverrideTypeId(101);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void InitMoveType()
	{
		data.animator.SetInteger(AnimParamHash.CurrentMoveType, (int)data.controlProperty.currentMoveType);
		data.animator.SetBool(AnimParamHash.CanWaterSurface, data.controlProperty.CanWaterSurface);
		data.animator.SetBool(AnimParamHash.CanGround, data.controlProperty.CanGround);
		data.animator.SetBool(AnimParamHash.CanAir, data.controlProperty.CanAir);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		await base.InitSystem(_token);
		LoadAiTree(601001);
		await AddSystem(ClassManager.Get<HomeShowPetControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
	}

	public override void OnBorn()
	{
		base.OnBorn();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public void LoadAiTree(int aiId)
	{
		string treePath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(aiId).behaviorTree[0];
		GraphManager.StoreOne(BindHandle, treePath.GetHashCode(), treePath, () =>
		{
			data.SetBehaviorTreeID(aiId);
			data.SetAiPath(treePath);
		}, ExternalManager.ELoadMode.Sync);
	}

	public void SetUpdatePriority(bool isEnable)
	{
		if (isEnable)
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
			forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
			FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			forceFrameUpdatePriority = EFrameUpdatePriority.None;
			FrameUpdatePriority = EFrameUpdatePriority.None;
		}
	}
}
