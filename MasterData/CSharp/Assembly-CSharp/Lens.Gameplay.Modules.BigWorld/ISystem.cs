using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ISystem : IClass
{
	string className { get; set; }

	bool isUpdateFrameAble { get; }

	UniTask Initialize(EntityHandle entity);
}
