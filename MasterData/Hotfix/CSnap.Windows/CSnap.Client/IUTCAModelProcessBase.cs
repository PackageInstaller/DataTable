using System;
using Entitas;

namespace CSnap.Client;

public interface IUTCAModelProcessBase : IResetable
{
	UTCAController controller { get; set; }

	Action DisposeAction { get; set; }

	void RequestProgressDataCollection(UTCAController controller);

	void InitProgress();

	void OnUTCAStart();

	void OnUTCAPause();

	void DisposeProgress();
}
