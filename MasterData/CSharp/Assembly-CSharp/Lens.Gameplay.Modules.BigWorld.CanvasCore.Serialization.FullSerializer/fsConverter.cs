using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

public abstract class fsConverter : fsBaseConverter
{
	public abstract bool CanProcess(Type type);
}
