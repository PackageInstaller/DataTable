using System;
using Entitas;

namespace CSnap.Client;

public interface IUTCADataCollection : IResetable
{
	UTCAController Controller { get; set; }

	Action OnValueUpdated { get; set; }

	void Init();

	void Dispose();

	void OnUTCAStart();

	void OnUTCAPause();

	void TickValue();
}
