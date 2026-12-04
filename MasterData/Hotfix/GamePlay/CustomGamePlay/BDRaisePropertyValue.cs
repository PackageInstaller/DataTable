using System;
using Entitas;

namespace CustomGamePlay;

public class BDRaisePropertyValue : IResetable, IDisposable
{
	public BDSource BDSource;

	public float Value;

	public void Reset()
	{
		BDSource = default;
		Value = 0f;
	}

	public void Dispose()
	{
		Reset();
	}
}
