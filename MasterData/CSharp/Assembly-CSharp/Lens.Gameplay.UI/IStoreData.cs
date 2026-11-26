using ProtoBuf;

namespace Lens.Gameplay.UI;

public interface IStoreData<T> where T : IExtensible
{
	void Populate(T data);
}
