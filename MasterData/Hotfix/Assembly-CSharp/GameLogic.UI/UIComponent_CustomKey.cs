using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public abstract class UIComponent_CustomKey : UIComponentBase
{
	protected static readonly int CHECK_POINT_RECT_NUMBER = 5;

	public KeyPosType key;

	public UITexture uiTexture_box;

	public UI2DSprite[] arrSprite_mask;

	private int _index;

	private KeyState _state;

	private List<int> _overlapKeys = new List<int>(8);

	public abstract Vector2[] CheckPoint { get; }

	public override void Reset()
	{
		_index = -1;
		_state = KeyState.Normal;
		_overlapKeys.Clear();
	}

	public override void DoPress()
	{
		base.DoPress();
		Singleton<SignalManager>.Get().Find<Signal_CustomKey_SelectKey>()?.Invoke(_index);
		Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_ShowOption>()?.Invoke(enabled: false);
	}

	public override void DoRelease()
	{
		base.DoRelease();
		Singleton<SignalManager>.Get().Find<Signal_CustomKey_SelectKey>()?.Invoke(-1);
		Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_ShowOption>()?.Invoke(enabled: true);
	}

	public abstract bool InArea(in Vector2[] point);

	public virtual void Init(int index, KeyState state)
	{
		_index = index;
		_state = state;
	}

	public virtual void SetHandMode(int hand)
	{
	}

	public void SetMove(in Vector2 delta, in Rect border)
	{
		Vector3 localPosition = transform.localPosition;
		localPosition.x += delta.x;
		localPosition.y += delta.y;
		bool flag = false;
		Vector2 zero = Vector2.zero;
		Vector2[] array = new Vector2[arrSprite_mask.Length * 4];
		for (int i = 0; i < arrSprite_mask.Length; i++)
		{
			Vector2 vector = arrSprite_mask[i].gameObject.transform.localPosition + localPosition;
			zero.x = vector.x - (float)(arrSprite_mask[i].width / 2);
			zero.y = vector.y + (float)(arrSprite_mask[i].height / 2);
			array[i * 4] = zero;
			zero.x = vector.x + (float)(arrSprite_mask[i].width / 2);
			zero.y = vector.y + (float)(arrSprite_mask[i].height / 2);
			array[i * 4 + 1] = zero;
			zero.x = vector.x + (float)(arrSprite_mask[i].width / 2);
			zero.y = vector.y - (float)(arrSprite_mask[i].height / 2);
			array[i * 4 + 2] = zero;
			zero.x = vector.x - (float)(arrSprite_mask[i].width / 2);
			zero.y = vector.y - (float)(arrSprite_mask[i].height / 2);
			array[i * 4 + 3] = zero;
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].x <= border.x - border.width / 2f || array[j].x >= border.x + border.width / 2f || array[j].y <= border.y - border.height / 2f || array[j].y >= border.y + border.height / 2f)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			transform.localPosition = localPosition;
		}
	}

	public void SetState(int key, KeyState state)
	{
		int num = _overlapKeys.IndexOf(key);
		switch (state)
		{
		case KeyState.Normal:
			if (num > -1)
			{
				_overlapKeys.RemoveAt(num);
			}
			if (_state == state || _overlapKeys.Count != 0)
			{
				break;
			}
			_state = state;
			if (uiTexture_box != null)
			{
				uiTexture_box.color = CommonColor.C_FFFFFF;
			}
			if (arrSprite_mask != null)
			{
				for (int k = 0; k < arrSprite_mask.Length; k++)
				{
					float a3 = arrSprite_mask[k].color.a;
					arrSprite_mask[k].color = CommonColor.C_FFFFFF;
					arrSprite_mask[k].alpha = a3;
				}
			}
			break;
		case KeyState.Select:
			if (num > -1)
			{
				_overlapKeys.RemoveAt(num);
			}
			if (_state == state || _overlapKeys.Count != 0)
			{
				break;
			}
			_state = state;
			if (uiTexture_box != null)
			{
				uiTexture_box.color = CommonColor.C_76C477;
			}
			if (arrSprite_mask != null)
			{
				for (int j = 0; j < arrSprite_mask.Length; j++)
				{
					float a2 = arrSprite_mask[j].color.a;
					arrSprite_mask[j].color = CommonColor.C_76C477;
					arrSprite_mask[j].alpha = a2;
				}
			}
			break;
		case KeyState.Overlap:
			if (num < 0)
			{
				_overlapKeys.Add(key);
			}
			if (_state == state || _overlapKeys.Count <= 0)
			{
				break;
			}
			_state = state;
			if (uiTexture_box != null)
			{
				uiTexture_box.color = CommonColor.C_FF5863;
			}
			if (arrSprite_mask != null)
			{
				for (int i = 0; i < arrSprite_mask.Length; i++)
				{
					float a = arrSprite_mask[i].color.a;
					arrSprite_mask[i].color = CommonColor.C_FF5863;
					arrSprite_mask[i].alpha = a;
				}
			}
			break;
		}
	}

	public void SaveCoor()
	{
		Singleton<SignalManager>.Get().Find<Signal_CustomKey_SaveKey>()?.Invoke(key, transform.localPosition);
	}
}
