using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlatformEntity : Entity
{
	public GameObject model;

	public KinematicBase[] kinematicBases;

	public override string className => "PlatformEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		await base.InitCom(_token);
		kinematicBases = model.GetComponentsInChildren<KinematicBase>();
	}

	public override void BeforeUpdate()
	{
		for (int num = kinematicBases.Length - 1; num >= 0; num--)
		{
			kinematicBases[num].BeforeUpdate();
		}
	}
}
