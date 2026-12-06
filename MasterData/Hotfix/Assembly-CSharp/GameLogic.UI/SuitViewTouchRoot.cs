using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SuitViewTouchRoot : UserTouchSensor
{
	public UITexture uiTexture_suit;

	[Header("拖动时按钮状态切换")]
	public GameObject[] arrObj_btnStage = new GameObject[2];

	public float minScale = 1f;

	public float maxScale = 1.5f;

	public float upOffsetMax;

	public float downOffsetMax;

	public float leftOffsetMax = 500f;

	public float rightOffsetMax = 500f;

	public EventDelegate dragAction;

	private int _baseWidth;

	private Vector3 _basePos = Vector3.zero;

	private void Start()
	{
		_baseWidth = uiTexture_suit.width;
		uiTexture_suit.gameObject.transform.localPosition = _basePos;
		RegisterDragAction((Vector2 delta) =>
		{
			Vector3 localPosition = uiTexture_suit.gameObject.transform.localPosition;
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
			uiTexture_suit.gameObject.transform.localPosition = localPosition;
			dragAction?.Execute();
		});
		RegisterScaleAction((float scale) =>
		{
			int num = (int)((float)uiTexture_suit.width * scale);
			if ((float)num <= (float)_baseWidth * maxScale && (float)num >= (float)_baseWidth * minScale)
			{
				uiTexture_suit.width = num;
			}
		});
		RegisterPressSwitch((bool pressDown) =>
		{
			GLMisc.SetActive(arrObj_btnStage[0], pressDown);
			GLMisc.SetActive(arrObj_btnStage[1], !pressDown);
		});
	}
}
