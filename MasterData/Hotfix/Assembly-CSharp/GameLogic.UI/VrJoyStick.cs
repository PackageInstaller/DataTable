using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class VrJoyStick : MonoBehaviour
{
	public static readonly float THRESHOLD = 60f;

	public static readonly float ORIGINAL_OFFSET = 1.2f;

	private static readonly string JOYSTICK_ATTACK_ANIM = "UI_JoyStick_ContinuousClick";

	private static readonly string JOYSTICK_SLIDE_ANIM = "UI_JoyStick_DodgeResidue";

	private static readonly string JOYSTICK_CHARGE_ANIM = "UI_JoyStick_Accumulator";

	public Transform uiTrans_add;

	[Header("通用点击")]
	public GameObject uiObj_click;

	[Header("摇杆动画")]
	public Animation anim_joyStick;

	public GameObject uiObj_joyStick;

	[Header("触屏提示")]
	public GameObject uiObj_press;

	[Header("移动箭头")]
	public UITexture uiTexture_arrow;

	public UITexture uiTexture_bar;

	private bool _enabled = true;

	private bool _charging;

	private Vector2 _startPos = Vector2.zero;

	private Vector2 _currentPos = Vector2.zero;

	private DCombater _enemy;

	private Transform _target;

	private Camera _uiCamera;

	private JoyStickMode _mode;

	public int DirRatio { get; set; } = 1;

	public Vector2 LatestDir => _currentPos - _startPos;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatClick>(Callback_CombatClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickMove>(Callback_CombatMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickSlide>(Callback_CombatSlide);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackBegin>(Callback_AttackBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackEnd>(Callback_AttackEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__ChangeJoyStickMode>(Callback_ChangeMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyRelease>(Callback_CombatKeyClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FindTarget>(CallBack_MarkTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongPress>(Callback_LongPressPrepare);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongKeep>(Callback_LongPressKeep);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongRelease>(Callback_LongPressRelease);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(Callback_UpdateTouch);
		if (MonoSingleton<GUIRoot>.Valid())
		{
			_uiCamera = MonoSingleton<GUIRoot>.Get().UICamera;
		}
		GLMisc.SetActive(uiObj_joyStick, in_enable: false);
		GLMisc.SetActive(uiObj_press, in_enable: false);
		GLMisc.SetActive(uiObj_click, in_enable: false);
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatClick>(Callback_CombatClick);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(Callback_CombatMove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickSlide>(Callback_CombatSlide);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackBegin>(Callback_AttackBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackEnd>(Callback_AttackEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__ChangeJoyStickMode>(Callback_ChangeMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(Callback_CombatKeyClick);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FindTarget>(CallBack_MarkTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongPress>(Callback_LongPressPrepare);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongKeep>(Callback_LongPressKeep);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongRelease>(Callback_LongPressRelease);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(Callback_UpdateTouch);
		_uiCamera = null;
	}

	public void EnableJoystick(bool enabled)
	{
		_enabled = enabled;
	}

	private void Callback_CombatClick(int index, Vector2 startPos, Vector2 nowPos)
	{
		if (!_enabled)
		{
			return;
		}
		_startPos = startPos;
		_currentPos = nowPos;
		if (_mode == JoyStickMode.Dungeon)
		{
			GLMisc.SetActive(uiObj_joyStick.gameObject, in_enable: true);
			GLMisc.SetActive(uiTexture_arrow, in_enable: false);
			GLMisc.SetActive(uiTexture_bar, in_enable: false);
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_currentPos.x, _currentPos.y, 0f));
			AnimationState animationState = anim_joyStick.get_Item(JOYSTICK_ATTACK_ANIM);
			if (animationState != null)
			{
				animationState.time = 0f;
				anim_joyStick.Play(JOYSTICK_ATTACK_ANIM);
				uiObj_joyStick.transform.localEulerAngles = Vector3.zero;
				uiObj_joyStick.transform.position = position;
			}
		}
	}

	private void Callback_CombatMove(int index, ControlAxisDegree circle, Vector2 dir, Vector2 startPos, Vector2 nowPos)
	{
		if (!_enabled || _charging)
		{
			GLMisc.SetActive(uiTexture_arrow.gameObject, in_enable: false);
			GLMisc.SetActive(uiTexture_bar, in_enable: false);
			return;
		}
		_startPos = startPos;
		_currentPos = nowPos;
		if (_mode == JoyStickMode.Dungeon)
		{
			if (circle == ControlAxisDegree.Circle1)
			{
				GLMisc.SetActive(uiTexture_arrow.gameObject, in_enable: false);
				GLMisc.SetActive(uiTexture_bar, in_enable: false);
				return;
			}
			GLMisc.SetActive(uiTexture_arrow.gameObject, in_enable: true);
			GLMisc.SetActive(uiTexture_bar, in_enable: true);
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_startPos.x, _startPos.y, 0f));
			uiTexture_arrow.transform.position = position;
			uiTexture_bar.transform.position = position;
			Vector2 to = _currentPos - _startPos;
			float z = Vector2.SignedAngle(Vector2.up, to);
			Vector3 localEulerAngles = new Vector3(0f, 0f, z);
			uiTexture_arrow.transform.localEulerAngles = localEulerAngles;
			uiTexture_bar.transform.localEulerAngles = localEulerAngles;
			float magnitude = to.magnitude;
			magnitude = Mathf.Min(uiTexture_bar.height + uiTexture_arrow.height, magnitude);
			uiTexture_bar.fillAmount = magnitude / (float)uiTexture_bar.height;
			Vector3 position2 = _startPos + to.normalized * magnitude;
			uiTexture_arrow.transform.position = _uiCamera.ScreenToWorldPoint(position2);
		}
	}

	private void Callback_CombatSlide(int index, Vector2 dir, Vector2 startPos, Vector2 nowPos)
	{
		if (!_enabled)
		{
			return;
		}
		_startPos = startPos;
		_currentPos = nowPos;
		if (_mode == JoyStickMode.Dungeon)
		{
			GLMisc.SetActive(uiObj_joyStick.gameObject, in_enable: true);
			GLMisc.SetActive(uiTexture_arrow, in_enable: false);
			GLMisc.SetActive(uiTexture_bar, in_enable: false);
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_startPos.x, _startPos.y, 0f));
			AnimationState animationState = anim_joyStick.get_Item(JOYSTICK_SLIDE_ANIM);
			if (animationState != null)
			{
				float z = Vector2.SignedAngle(Vector2.up, dir);
				Vector3 localEulerAngles = new Vector3(0f, 0f, z);
				animationState.time = 0f;
				uiObj_joyStick.transform.localEulerAngles = localEulerAngles;
				uiObj_joyStick.transform.position = position;
				anim_joyStick.Play(JOYSTICK_SLIDE_ANIM);
			}
		}
	}

	private void Callback_LongPressPrepare(int index, Vector2 startPos, Vector2 nowPos)
	{
		_startPos = startPos;
		_currentPos = nowPos;
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (manualCombater != null)
		{
			Vector3 position;
			Vector3 position2;
			if (_enemy == null || !_enemy.Alive || _target == null)
			{
				position = manualCombater.BindChar.ActiveModel.transform.position;
				position2 = manualCombater.BindChar.ActiveModel.transform.position + manualCombater.BindChar.ActiveModel.transform.forward;
			}
			else
			{
				position = manualCombater.BindChar.ActiveModel.transform.position;
				position2 = _target.position;
			}
			Camera mainCamera = MonoSingleton<VGMain>.Get().MainCamera;
			if (mainCamera != null)
			{
				Vector2 vector = (mainCamera.WorldToScreenPoint(position) - mainCamera.WorldToScreenPoint(position2)).normalized;
				_startPos = _currentPos + vector * THRESHOLD * ORIGINAL_OFFSET * DirRatio;
			}
		}
		if (_mode == JoyStickMode.Dungeon)
		{
			GLMisc.SetActive(uiTexture_arrow, in_enable: false);
			GLMisc.SetActive(uiTexture_bar, in_enable: false);
			GLMisc.SetActive(uiObj_press, in_enable: true);
		}
	}

	private void Callback_LongPressKeep(int index, Vector2 startPos, Vector2 nowPos)
	{
		_startPos = startPos;
		_currentPos = nowPos;
		Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_currentPos.x, _currentPos.y, 0f));
		uiObj_press.transform.position = position;
	}

	private void Callback_LongPressRelease(int index)
	{
		GLMisc.SetActive(uiObj_press, in_enable: false);
	}

	private void Callback_UpdateTouch(Touch touch)
	{
		_currentPos = touch.position;
		Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_currentPos.x, _currentPos.y, 0f));
		if (_mode != JoyStickMode.Dungeon)
		{
			GLMisc.SetActive(uiObj_click, in_enable: false);
			GLMisc.SetActive(uiObj_click, in_enable: true);
			uiObj_click.transform.position = position;
		}
	}

	private void Callback_AttackBegin(DCombater combater, SkillAction action, bool withTarget, ActionData ad)
	{
		if (_enabled && action != null && action.Data != null && action.Data.opHint != null && action.Owner.Data.type == 10 && !action.Data.opHint[0].IsNullOrEmpty() && combater != null && combater.Alive && combater.InManual)
		{
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_startPos.x, _startPos.y, 0f));
			if (_mode == JoyStickMode.Dungeon)
			{
				GLMisc.SetActive(uiObj_joyStick.gameObject, in_enable: true);
				GLMisc.SetActive(uiTexture_arrow, in_enable: false);
				GLMisc.SetActive(uiTexture_bar, in_enable: false);
				uiObj_joyStick.transform.localEulerAngles = Vector3.zero;
				uiObj_joyStick.transform.position = position;
				PlayChargeEffect(enabled: true);
			}
		}
	}

	private void Callback_AttackEnd(DCombater combater, SkillAction action)
	{
		if (_enabled && action != null && action.Data != null && action.Data.opHint != null && action.Owner.Data.type == 10 && !action.Data.opHint[0].IsNullOrEmpty() && combater != null && combater.Alive && combater.InManual && _mode == JoyStickMode.Dungeon)
		{
			if (_charging)
			{
				GLMisc.SetActive(uiObj_joyStick.gameObject, in_enable: false);
				PlayChargeEffect(enabled: false);
			}
			GLMisc.SetActive(uiObj_press, in_enable: false);
		}
	}

	private void Callback_CombatKeyClick(int index, int key)
	{
		if (_enabled)
		{
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(_currentPos.x, _currentPos.y, 0f));
			if (_mode == JoyStickMode.Dungeon && (key == 2 || key == 7 || key == 8 || key == 10 || key == 11 || key == 7 || key == 14 || key == 15 || key == 210))
			{
				GLMisc.SetActive(uiObj_click, in_enable: false);
				GLMisc.SetActive(uiObj_click, in_enable: true);
				uiObj_click.transform.position = position;
			}
		}
	}

	private void Callback_ChangeMode(JoyStickMode mode)
	{
		_mode = mode;
	}

	private void CallBack_MarkTarget(DCombater from, DCombater target, Collider hitBody)
	{
		if (from == null || !from.InManual)
		{
			return;
		}
		if (target == null || !target.Alive)
		{
			_enemy = null;
			_target = null;
			return;
		}
		_enemy = target;
		if (hitBody != null)
		{
			_target = hitBody.transform;
		}
		else if (target != null && target.Alive)
		{
			_target = target.BindChar.ActiveModel.transform;
		}
	}

	private void PlayChargeEffect(bool enabled)
	{
		if (!(anim_joyStick == null) && _charging != enabled)
		{
			_charging = enabled;
			if (enabled)
			{
				anim_joyStick.Play(JOYSTICK_CHARGE_ANIM);
			}
			else
			{
				anim_joyStick.Stop();
			}
		}
	}
}
