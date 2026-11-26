using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

public interface IActionBinder : IClearAction
{
	void AddAction(Object mono, int linkerType, UnityAction action);

	void RemoveAction(Object mono, int linkerType, UnityAction action);
}
public interface IActionBinder<T> : IClearAction
{
	void AddAction(Object mono, int linkerType, UnityAction<T> action);

	void RemoveAction(Object mono, int linkerType, UnityAction<T> action);
}
