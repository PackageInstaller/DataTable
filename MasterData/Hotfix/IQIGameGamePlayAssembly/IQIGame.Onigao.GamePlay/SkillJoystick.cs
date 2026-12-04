using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class SkillJoystick : Joystick
{
	public const int InvalidFingerId = int.MinValue;

	private UIBattleInput _belongInput;

	private Action<bool, SkillJoystick> _onLongPress;

	[SerializeField]
	[Tooltip("独立拖拽中心；Control和Indicator应放在其下并居中。未配置时保留原按钮摇杆行为。")]
	private RectTransform dragCenter;

	[SerializeField]
	private GameObject mDragBg;

	[SerializeField]
	private Text mSkillID;

	[SerializeField]
	private ExImage mIcon;

	[SerializeField]
	private GameObject mIconMask;

	[SerializeField]
	private ExText mCd;

	[SerializeField]
	private ExImage mSpSlider;

	[SerializeField]
	private ExText mCurSpNum;

	[SerializeField]
	private List<GameObject> shieldPoint = new List<GameObject>();

	[SerializeField]
	private ExImage elementIcon;

	public bool enable = true;

	private float _longPressTime;

	private bool _longPressForDesc;

	private Vector3 _startLongPressPos = Vector3.zero;

	private bool _longPressComplete;

	public int fingerId { get; private set; } = int.MinValue;

	protected override bool isFreeJoystick => false;

	protected override float MinMoveThreshold => 0f;

	protected override RectTransform JoyStickTransform
	{
		get
		{
			if (!(dragCenter != null))
			{
				return base.JoyStickTransform;
			}
			return dragCenter;
		}
	}

	public void Initialize(UIBattleInput input)
	{
		_belongInput = input;
	}

	public void RegisterLongTouch(Action<bool, SkillJoystick> onLongPress)
	{
		_onLongPress = onLongPress;
	}

	public bool TryGetPointerPosition(out Vector2 position)
	{
		if (fingerId == int.MinValue)
		{
			position = Vector2.zero;
			return false;
		}
		if (fingerId < 0)
		{
			position = Input.mousePosition;
			return true;
		}
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.fingerId == fingerId)
			{
				position = touch.position;
				return true;
			}
		}
		position = Vector2.zero;
		return false;
	}

	protected override void OnUpdate()
	{
		if (_longPressForDesc && !_longPressComplete)
		{
			_longPressTime += Time.deltaTime;
			if (_longPressTime > 1f)
			{
				_longPressComplete = true;
				_onLongPress?.Invoke(arg1: true, this);
			}
		}
	}

	protected override void OnJoystickUpAction(GameObject go, PointerEventData eventData)
	{
		if (eventData.pointerId == fingerId)
		{
			if (_longPressComplete)
			{
				EndLongPress();
			}
			base.OnJoystickUpAction(go, eventData);
		}
	}

	protected override void TouchMove(Vector3 inputPosition)
	{
		if (_longPressForDesc)
		{
			if (_startLongPressPos == Vector3.zero)
			{
				_startLongPressPos = inputPosition;
			}
			if ((_startLongPressPos - inputPosition).sqrMagnitude > 400f)
			{
				EndLongPress();
			}
		}
		if (enable)
		{
			base.TouchMove(inputPosition);
		}
	}

	protected override void TouchUp()
	{
		EndLongPress();
		base.TouchUp();
		fingerId = int.MinValue;
		if ((bool)mDragBg)
		{
			mDragBg.SetActive(value: false);
		}
		if ((bool)Stick)
		{
			Stick.gameObject.SetActive(value: false);
		}
	}

	protected override void TouchDown(PointerEventData eventData)
	{
		if (IsStarted)
		{
			return;
		}
		fingerId = eventData.pointerId;
		StartLongPress();
		base.TouchDown(eventData);
		if (enable)
		{
			if ((bool)mDragBg)
			{
				mDragBg.SetActive(value: true);
			}
			if ((bool)Stick)
			{
				Stick.gameObject.SetActive(value: true);
			}
		}
	}

	public bool SetSkillIcon(string icon, bool canUse, int cd, int shieldBreak, string elementIcon)
	{
		if (string.IsNullOrEmpty(icon))
		{
			return false;
		}
		if (mIcon != null)
		{
			SetSkillIconAsync(icon).Forget();
		}
		enable = canUse;
		if (mIconMask != null)
		{
			mIconMask.SetActive(!canUse);
		}
		if (mCd != null)
		{
			mCd.transform.parent.gameObject.SetActive(cd > 0);
			if (cd > 0)
			{
				mCd.text = cd.ToString();
			}
		}
		for (int i = 0; i < shieldPoint.Count; i++)
		{
			if (shieldPoint.get_Item(i) != null)
			{
				shieldPoint.get_Item(i).SetActive(i < shieldBreak);
			}
		}
		if (this.elementIcon != null)
		{
			SetElementIconAsync(elementIcon).Forget();
		}
		return true;
	}

	private async UniTaskVoid SetSkillIconAsync(string icon)
	{
		if (mIcon.sprite == null)
		{
			mIcon.enabled = false;
		}
		await _belongInput.SetSkillIconSpriteAsync(icon, mIcon);
		if (!(mIcon == null))
		{
			mIcon.enabled = mIcon.sprite != null;
		}
	}

	private async UniTaskVoid SetElementIconAsync(string icon)
	{
		if (elementIcon.sprite == null)
		{
			elementIcon.enabled = false;
		}
		await _belongInput.SetSkillIconSpriteAsync(icon, elementIcon);
		if (!(elementIcon == null))
		{
			elementIcon.enabled = elementIcon.sprite != null;
		}
	}

	public void SetSkillCost(int cost)
	{
		if ((bool)mCurSpNum)
		{
			mCurSpNum.text = ((cost > 0) ? cost.ToString() : string.Empty);
		}
	}

	public void SetSetSkillIconWithSp(string icon, bool canUse, int cd, float spRate, int cost, int shieldBreak, string elementIcon)
	{
		if (SetSkillIcon(icon, canUse, cd, shieldBreak, elementIcon))
		{
			if ((bool)mSpSlider)
			{
				mSpSlider.fillAmount = spRate;
			}
			SetSkillCost(cost);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		ResetInputState();
	}

	private void ResetInputState()
	{
		EndLongPress();
		_longPressTime = 0f;
		fingerId = int.MinValue;
		if ((bool)mDragBg)
		{
			mDragBg.SetActive(value: false);
		}
		if ((bool)Stick)
		{
			Stick.gameObject.SetActive(value: false);
		}
	}

	private void StartLongPress()
	{
		_longPressComplete = false;
		EndLongPress();
		_longPressForDesc = true;
		_longPressTime = 0f;
	}

	private void EndLongPress()
	{
		_longPressForDesc = false;
		_startLongPressPos = Vector3.zero;
		if (_longPressComplete)
		{
			_longPressComplete = false;
			_onLongPress?.Invoke(arg1: false, this);
		}
	}
}
