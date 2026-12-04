using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleHaloViewItem : IReusableClass
{
	public int guid;

	public int sourceBuffGuid;

	public ETargetRelation targetRelation;

	public int targetBuffId;

	public ECollisionType shapeType;

	public int collisionId;

	public int holderGuid;

	public readonly List<BattleHaloViewItem> children = new List<BattleHaloViewItem>();

	private LFloat _rotationAngle;

	public bool rotateDirty;

	public LFloat rotationAngle
	{
		get
		{
			return _rotationAngle;
		}
		set
		{
			if (_rotationAngle != value)
			{
				_rotationAngle = value;
				rotateDirty = true;
				rotation = Quaternion.Euler(0f, 0f - _rotationAngle.ToFloat(), 0f);
			}
		}
	}

	public Quaternion rotation { get; private set; } = Quaternion.identity;

	public uint MaxStore => 15u;

	public void OnReset()
	{
		while (children.Count > 0)
		{
			int index = children.Count - 1;
			BattleHaloViewItem data = children.get_Item(index);
			children.RemoveAt(index);
			ClassPool<BattleHaloViewItem>.Put(data);
		}
		guid = 0;
		sourceBuffGuid = 0;
		targetRelation = ETargetRelation.None;
		targetBuffId = 0;
		shapeType = ECollisionType.None;
		_rotationAngle = LFloat.zero;
		collisionId = 0;
		holderGuid = 0;
		rotation = Quaternion.identity;
		rotateDirty = false;
	}
}
