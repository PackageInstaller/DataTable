using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class TowerSearchSystem : ISystem, IClass, IUpdate, ITransmit
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "TowerSearchSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
	}

	public async UniTask Initialize(EntityHandle entity)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}
}
