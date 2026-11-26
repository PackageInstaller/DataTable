using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoRingNpcEntity : AliveEntity
{
	public new NpcData data;

	public new AliveHandler handler;

	public override string className => "KiBoRingNpcEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as NpcData;
		this.handler = (AliveHandler)handler;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.model[0].GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		model.transform.SetParent(transform.GetRawTransform());
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		await base.InitCom(_token);
		data.SetCollisionType(1024);
		data.controlProperty.SetAllowMoveType(ControlProperty.EMoveType.Ground);
		data.controlProperty.SetDefaultMoveType(ControlProperty.EMoveType.Ground);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoRingNpcControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token);
		await AddSystem(ClassManager.Get<DoMoveSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
