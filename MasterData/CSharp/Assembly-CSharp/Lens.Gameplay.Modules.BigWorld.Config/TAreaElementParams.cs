using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("区域检测元素")]
public class TAreaElementParams : TElementParams
{
	public enum EShapeType
	{
		Cylinder,
		Box
	}

	[Serializable]
	public class ElementAddStruct
	{
		public TElementParams ElementParams;

		public ETargetType CampType;
	}

	public int Duration;

	public int CheckInterval;

	public EShapeType ShapeType;

	public Vector3 Offset;

	public float Radius;

	public float Height;

	public Vector3 HalfSize;

	public bool FollowWithXZ;

	public bool FollowWithY;

	public bool OnGround;

	public bool InjectOnEnter;

	public bool OnlyAffectTargetsInBattle;

	public long TargetType = 16795650L;

	public List<ElementAddStruct> ElementAddListWithDelete = new List<ElementAddStruct>();

	public List<ElementAddStruct> ElementAddListWithoutDelete = new List<ElementAddStruct>();

	public override EElementType EElementType => EElementType.Area;

	public override Type RuntimeType => typeof(AreaElement);
}
