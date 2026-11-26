using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AudioGroupData : IClass
{
	[Obsolete]
	public List<string> GroupData;

	public List<AudioGroupName> groupDatas = new List<AudioGroupName>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
