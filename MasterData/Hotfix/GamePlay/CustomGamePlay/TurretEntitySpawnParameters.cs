using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class TurretEntitySpawnParameters : BaseSceneEntitySpawnParameters
{
	public uint GroupId;

	public int UniqueID;

	public int Index;

	public bool IsMainBase;

	public List<int> LinkIndexLst;

	protected override void OnReset()
	{
		base.OnReset();
		GroupId = 0u;
		UniqueID = 0;
		Index = 0;
		IsMainBase = false;
		LinkIndexLst = null;
	}
}
