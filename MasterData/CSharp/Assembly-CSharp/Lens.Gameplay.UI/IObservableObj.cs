using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public interface IObservableObj<T>
{
	T Value { get; set; }

	void Bind(Action<T, T> callback, UIEntity owner = null, int priority = 0);

	void Unbind(Action<T, T> callback, UIEntity owner = null);
}
