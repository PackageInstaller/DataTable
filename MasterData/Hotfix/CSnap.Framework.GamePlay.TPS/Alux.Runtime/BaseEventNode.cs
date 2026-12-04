using CSnap.Core;

namespace Alux.Runtime;

public class BaseEventNode
{
	public World AttachedWorld { get; set; }

	public virtual void CopyDeep(BaseEventNode src)
	{
	}
}
