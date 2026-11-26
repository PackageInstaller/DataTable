using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GenericEntity : AliveEntity
{
	public override string className => "GenericEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.data = (GenericData)data;
		base.handler = (AliveHandler)handler;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity);
		_token?.ThrowIfCancellationRequested();
		data.SetTransform(ClassManager.Get<RelativeTransform>());
		data.transform.Initialize(model.gameObject);
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<EntitySoundSystem>(), _token);
	}
}
