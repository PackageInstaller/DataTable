using System;

namespace Azur.Gameplay.Core.Play;

public interface IAzurPlayPreUpdate
{
	void PreUpdate();

	Action GetPreUpdateAction();
}
