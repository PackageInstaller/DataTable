using System;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PendingDataAction : IClass
{
	public int playableId;

	public EPlayableUIModule flag;

	public UIModuleOptions data;

	public Action onApplied;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		playableId = 0;
		flag = EPlayableUIModule.None;
		data = null;
		onApplied = null;
	}
}
