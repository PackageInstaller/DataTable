using System;
using Lens.Framework.Managers;

namespace Lens.Gameplay.QTE;

public interface IQTEInputService
{
	string GetDisplayName();

	void Start(Action onPressed);

	void Stop();

	EInputKeyType GetKeyType();
}
