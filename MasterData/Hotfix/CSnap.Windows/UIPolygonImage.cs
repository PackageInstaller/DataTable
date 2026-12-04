using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PolygonCollider2D))]
public class UIPolygonImage : Image
{
	public PolygonCollider2D _polygon;

	public bool spritePhysics;

	public float physicsFactorY = 0.8f;

	public float physicsFactorX = 1f;

	public bool physicsFactorOnly;

	private PolygonCollider2D polygon
	{
		get
		{
			if (_polygon == null)
			{
				_polygon = GetComponent<PolygonCollider2D>();
			}
			return _polygon;
		}
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		return polygon.OverlapPoint(eventCamera.ScreenToWorldPoint(screenPoint));
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (spritePhysics)
		{
			GeneratePolygonFromSprite();
			SetNativeSize();
		}
	}

	public void GeneratePolygonFromSprite()
	{
		int physicsShapeCount = sprite.GetPhysicsShapeCount();
		polygon.pathCount = physicsShapeCount;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < physicsShapeCount; i++)
		{
			list.Clear();
			sprite.GetPhysicsShape(i, list);
			for (int j = 0; j < list.Count; j++)
			{
				if (physicsFactorOnly)
				{
					list.get_Item(j) *= new Vector2(physicsFactorX, physicsFactorY);
				}
				else
				{
					list.get_Item(j) *= new Vector2(rectTransform.sizeDelta.x * physicsFactorX, rectTransform.sizeDelta.y * physicsFactorY);
				}
			}
			polygon.SetPath(i, list.ToArray());
		}
	}
}
