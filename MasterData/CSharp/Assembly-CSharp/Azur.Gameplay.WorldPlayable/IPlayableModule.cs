using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableModule : IClass
{
	PlayableUnit playableUnit { get; internal set; }

	bool isUnique { get; }

	void OnCreate();

	void OnPlayableStart();

	void OnPlayableStop();

	void RegisterOnStartEvent(Action<IPlayableModule> cb);

	void UnregisterOnStartEvent(Action<IPlayableModule> cb);

	void RegisterOnStopEvent(Action<IPlayableModule, bool> cb);

	void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb);
}
