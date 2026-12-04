using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleHaloItem : IReusableClass
{
	public int guid;

	public int sourceBuffGuid;

	public ETargetRelation targetRelation;

	public int targetBuffId;

	public ECollisionType shapeType;

	public LFloat rotationAngle;

	public int collisionId;

	public int holderGuid;

	public readonly List<BattleHaloItem> children = new List<BattleHaloItem>();

	public uint MaxStore => 15u;

	public void OnReset()
	{
		while (children.Count > 0)
		{
			int index = children.Count - 1;
			BattleHaloItem data = children.get_Item(index);
			children.RemoveAt(index);
			ClassPool<BattleHaloItem>.Put(data);
		}
		guid = 0;
		sourceBuffGuid = 0;
		targetRelation = ETargetRelation.None;
		targetBuffId = 0;
		shapeType = ECollisionType.None;
		rotationAngle = LFloat.zero;
		collisionId = 0;
		holderGuid = 0;
	}
}
