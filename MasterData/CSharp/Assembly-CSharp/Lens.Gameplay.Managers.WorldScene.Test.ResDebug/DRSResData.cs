using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSResData : DRSRes, IEquatable<DRSResData>
{
	public UnityEngine.Object Obj;

	public Type ObjType;

	public bool Equals(DRSResData other)
	{
		return Obj == other.Obj;
	}
}
