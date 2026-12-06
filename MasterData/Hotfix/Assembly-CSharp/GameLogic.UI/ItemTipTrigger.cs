using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class ItemTipTrigger : MonoBehaviour
{
	public int ItemCsvId = -1;

	private float _pressTime;

	private float _tooltipDelayTime;

	public void Reset()
	{
		ItemCsvId = -1;
	}

	public void Init(int in_itemCsvId, float in_tooltipDelayTime = 0f)
	{
		ItemCsvId = in_itemCsvId;
		_tooltipDelayTime = in_tooltipDelayTime;
	}

	private void Update()
	{
		if (_tooltipDelayTime > 0f && _pressTime != 0f && Time.realtimeSinceStartup - _pressTime >= _tooltipDelayTime)
		{
			showTip();
			_pressTime = 0f;
		}
	}

	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			_pressTime = Time.realtimeSinceStartup;
			return;
		}
		if (_tooltipDelayTime == 0f && _pressTime != 0f && Time.realtimeSinceStartup - _pressTime >= _tooltipDelayTime)
		{
			showTip();
		}
		_pressTime = 0f;
	}

	private void OnDrag(Vector2 delta)
	{
		if (Mathf.Abs(delta.x) > 5f || Mathf.Abs(delta.y) > 5f)
		{
			_pressTime = 0f;
		}
	}

	private void showTip()
	{
		if (ItemCsvId > 0)
		{
			new ProtoData_Item(ItemCsvId, 1);
		}
	}
}
