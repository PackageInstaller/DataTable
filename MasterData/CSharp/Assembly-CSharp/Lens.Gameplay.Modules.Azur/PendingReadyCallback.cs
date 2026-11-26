using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PendingReadyCallback : IClass
{
	public int playableId;

	public EPlayableUIModule flag;

	public Action callback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		playableId = 0;
		flag = EPlayableUIModule.None;
		callback = null;
	}
}
