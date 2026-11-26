using UnityEngine;

namespace Lens.Framework.UI;

public interface IBinder<T>
{
	void SetValue(Object mono, int linkerType, T value);
}
