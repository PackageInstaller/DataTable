using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class TeamRefreshDriveArgs : BaseDriveArgs, IClass
{
	public int EntityId;

	public List<ulong> heroIds = new List<ulong>();

	public List<ulong> petIds = new List<ulong>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void OnReset()
	{
		EntityId = 0;
		heroIds.Clear();
		petIds.Clear();
	}
}
