using System;
using System.Threading;
using UnityEngine;

public static class BakeAbort
{
	private static int _requested;

	private static Exception _reason;

	public static bool IsRequested => _requested == 1;

	public static void FailFast(Exception ex, string extra = null)
	{
		if (Interlocked.Exchange(ref _requested, 1) == 1)
		{
			return;
		}
		_reason = ex;
		Debug.LogError($"[Bake] Aborting (player). Reason: {ex}");
		_requested = 0;
		_reason = null;
		throw new RenderBakeAbortedException("Bake aborted by render-pipeline exception", ex);
	}

	public static void ThrowIfRequested()
	{
		if (IsRequested)
		{
			throw new RenderBakeAbortedException("Bake aborted (requested).", _reason);
		}
	}
}
