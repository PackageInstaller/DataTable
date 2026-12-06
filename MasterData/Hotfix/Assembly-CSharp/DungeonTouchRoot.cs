using System;
using GameLogic.UI;
using UnityEngine;

public class DungeonTouchRoot : UserTouchSensor
{
	public GameObject uiObj_moveThing;

	private float upOffsetMax;

	private float downOffsetMax;

	private float leftOffsetMax;

	private float rightOffsetMax;

	private Vector3 _basePos = Vector3.zero;

	private void Start()
	{
		RegisterDragAction((Vector2 delta) =>
		{
			Vector3 localPosition = uiObj_moveThing.transform.localPosition;
			float num = localPosition.x + delta.x;
			float num2 = localPosition.y + delta.y;
			if (num >= _basePos.x - leftOffsetMax && num <= _basePos.x + rightOffsetMax)
			{
				localPosition.x = num;
			}
			if (num2 >= _basePos.y - downOffsetMax && num2 <= _basePos.y + upOffsetMax)
			{
				localPosition.y = num2;
			}
			uiObj_moveThing.transform.localPosition = localPosition;
		});
	}

	public void SetEdge(float inUpMax, float inDownMax, float inLeftMax, float inRightMax)
	{
		upOffsetMax = MathF.Max(0f, inUpMax);
		downOffsetMax = MathF.Max(0f, inDownMax);
		leftOffsetMax = MathF.Max(0f, inLeftMax);
		rightOffsetMax = MathF.Max(0f, inRightMax);
	}
}
