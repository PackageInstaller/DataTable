using Entitas;

namespace CSnap.Client;

public interface IUTCADependDataCollection : IUTCADataCollection, IResetable
{
	void RegisterDependencyData(UTCAController controller);
}
