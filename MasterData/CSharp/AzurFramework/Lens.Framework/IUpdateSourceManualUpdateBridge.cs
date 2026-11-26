using System;

namespace Lens.Framework;

public interface IUpdateSourceManualUpdateBridge
{
	bool IsEnabled { get; }

	bool IsUpdateDelegatesRedirected { get; }

	void Initialize(UpdateSource owner);

	void Update();

	void Dispose();

	void RegisterIndependentPreUpdate(Action action, string remark);

	void UnregisterIndependentPreUpdate(Action action);

	void RegisterIndependentUpdate(Action action, string remark);

	void UnregisterIndependentUpdate(Action action);

	void RegisterUpdate(Action action, string remark);

	void UnregisterUpdate(Action action);

	void RegisterAfterLastUpdate(Action action, string remark);

	void UnregisterAfterLastUpdate(Action action);
}
