namespace Lens.Framework.UI;

public interface IListCell<T>
{
	T data { get; }

	void Refresh(T data);

	void Clear();
}
