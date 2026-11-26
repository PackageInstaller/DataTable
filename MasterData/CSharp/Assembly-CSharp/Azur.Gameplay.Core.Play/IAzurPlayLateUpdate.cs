using System;

namespace Azur.Gameplay.Core.Play;

public interface IAzurPlayLateUpdate
{
	void LateUpdate();

	Action GetLateUpdateAction();
}
