using System.Collections;

namespace CustomGamePlay;

public interface IListPool
{
	IList Pop();

	void Push(IList item);

	void Clear();
}
