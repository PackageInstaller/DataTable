using System;

namespace CustomGamePlay;

[Serializable]
public class SceneSplineDataConfig
{
	public SplineType _Type;

	public int _PatrolLineID;

	public int _minRoleNum;

	public int _maxRoleNum;

	public bool isClosed;

	public int _IntParam;

	public bool _BoolParam;

	public bool _BoolParam2;

	public SplineLineExport[] _SplineComputer;
}
