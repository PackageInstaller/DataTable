using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class TurretPointInfo
{
	public Seliz_float3 Center;

	public Seliz_float3 Rotation;

	public ETeam Team;

	public int UniqueID;

	public int Index;

	public bool IsMainBase;

	public List<int> LinkIndexLst;
}
