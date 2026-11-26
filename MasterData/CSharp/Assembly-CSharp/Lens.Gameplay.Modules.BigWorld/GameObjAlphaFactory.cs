using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class GameObjAlphaFactory : IModelEffectFactory
{
	public ModelEffectItem Create()
	{
		return ClassManager.Get<GameObjAlphaEffect>();
	}
}
