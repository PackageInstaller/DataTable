using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseMiniGameController : TModuleController
{
	public virtual UniTask Enter(int cid)
	{
		return UniTask.CompletedTask;
	}

	public virtual UniTask Exit(Vector3 teleportPos = default(Vector3), float playerRotationY = 0f)
	{
		return UniTask.CompletedTask;
	}
}
