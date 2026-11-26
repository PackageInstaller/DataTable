using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEvtEntity : AliveEntity
{
	public int evtId;

	public override string className => "RandomEvtEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		await base.InitCom(_token);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
