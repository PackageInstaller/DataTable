using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FXRandomArgs : BaseTransmitArgs
{
	public int id;

	public Vector3 offset;

	public Vector3 euler;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		offset = Vector3.zero;
		euler = Vector3.zero;
	}

	public static FXRandomArgs Get(int id, Vector3 offset, Vector3 euler)
	{
		FXRandomArgs fXRandomArgs = ClassManager.Get<FXRandomArgs>();
		fXRandomArgs.id = id;
		fXRandomArgs.offset = offset;
		fXRandomArgs.euler = euler;
		return fXRandomArgs;
	}
}
