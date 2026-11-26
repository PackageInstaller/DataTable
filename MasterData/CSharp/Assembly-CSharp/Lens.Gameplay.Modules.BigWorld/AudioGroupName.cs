using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AudioGroupName : IClass
{
	public string groupName;

	public string thirdGroupName;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
