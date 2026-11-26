using System;

namespace Lens.Gameplay.Modules.Azur;

public interface IDataView
{
	void Create();

	void Adopt(Action<DataView> onDirty);

	void Abandon(Action<DataView> onDirty);

	void Dispose();

	void Dirty();
}
