using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestCoopTeamData : IClass
{
	public ulong PlayerId;

	public bool IsMvp;

	public List<ulong> LikeList = new List<ulong>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		PlayerId = 0uL;
		LikeList.Clear();
	}
}
