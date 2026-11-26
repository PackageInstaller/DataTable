using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class FadeInSystem : ISystem, IClass
{
	public string className { get; set; } = "FadeInSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public async UniTask Initialize(EntityHandle entity)
	{
	}
}
