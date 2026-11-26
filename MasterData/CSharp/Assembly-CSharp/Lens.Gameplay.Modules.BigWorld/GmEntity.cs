using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GmEntity : AliveEntity
{
	public new AliveData data;

	public new AliveHandler handler;

	private EntityHandle m_entityHandle;

	public override string className => "GmEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as AliveData;
		this.handler = (AliveHandler)handler;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		m_entityHandle = bindHandle;
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.model[0].GetHashCode(), null, Vector3.zero, Quaternion.identity);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		data.controllerHash = data.unitConfig.animatorConfig[1].GetHashCode();
		model.transform.SetParent(transform.GetRawTransform());
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		base.InitCom(_token);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>());
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<HeroFluentBehaviorSystem>());
		await AddSystem(ClassManager.Get<CharacterControlSystem>());
		await AddSystemInit(fsmSystem);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		GetPlayer()?.GetEntity<PlayerEntity>().RemoveChild(m_entityHandle);
		base.OnReset();
	}
}
