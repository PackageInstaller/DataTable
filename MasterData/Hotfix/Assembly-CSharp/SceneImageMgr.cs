using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class SceneImageMgr : MonoBehaviour
{
	private static readonly string _TOUCH_MARK = "TouchMarker";

	private static readonly int SHOWGIRL_TOUCH_WIDTH = 660;

	private static readonly int SHOWGIRL_TOUCH_HEIGHT = 1400;

	[SerializeField]
	[Header("点击交互区域")]
	private Transform[] arrTrans_touch;

	[SerializeField]
	[Header("切屏旋转速率")]
	private float ratio = 0.1f;

	[SerializeField]
	[Header("切屏旋转角度")]
	private float angle = 20f;

	[SerializeField]
	[Header("schema列表")]
	private List<EasyCameraSchema> listSchema = new List<EasyCameraSchema>();

	private int _current = 2;

	private Vector3 _oriPos = Vector3.zero;

	private Quaternion _oriRotation = Quaternion.identity;

	private Camera _main;

	private VecInt2 _screenSize;

	private float _dirX;

	private bool _mediate;

	private bool _switch;

	private float _rot;

	private Action _switchEvent;

	public EasyCameraSchema CurrentSchema
	{
		get
		{
			if (_current < 0 || _current >= listSchema.Count)
			{
				return null;
			}
			return listSchema.get_Item(_current);
		}
	}

	public int Current => _current;

	private void Awake()
	{
		_main = MonoSingleton<VGMain>.Get().MainCamera;
		if (_main != null)
		{
			_oriPos = _main.transform.position;
			_oriRotation = _main.transform.rotation;
		}
		for (int i = 0; i < listSchema.Count; i++)
		{
			listSchema.get_Item(i).Init(i);
		}
		_dirX = 0f;
		if (MonoSingleton<UIMgr>.Valid())
		{
			_screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		}
	}

	private void Update()
	{
		SetCurrentSwipeRotation();
		AutoMediate();
		UpdateSwitch();
		UpdateCurrent();
	}

	private void OnDestroy()
	{
		if (_main != null)
		{
			_main.transform.position = _oriPos;
			_main.transform.rotation = _oriRotation;
		}
		_main = null;
	}

	public void FocusOnSchema(Action action = null)
	{
		if (_main == null || arrTrans_touch == null || arrTrans_touch.Length == 0)
		{
			return;
		}
		Vector2 touchPositionInGUI = GLMisc.GetTouchPositionInGUI(_main);
		Transform[] array = arrTrans_touch;
		foreach (Transform transform in array)
		{
			if (transform == null)
			{
				continue;
			}
			Vector3 vector = _main.WorldToViewportPoint(transform.position);
			Vector3 zero = Vector3.zero;
			zero.x = vector.x * (float)_screenSize.x;
			zero.y = vector.y * (float)_screenSize.y;
			zero.x -= _screenSize.x / 2;
			zero.y -= _screenSize.y / 2;
			if (new Rect(zero.x - (float)SHOWGIRL_TOUCH_WIDTH * 0.5f, zero.y - (float)SHOWGIRL_TOUCH_HEIGHT * 0.5f, SHOWGIRL_TOUCH_WIDTH, SHOWGIRL_TOUCH_HEIGHT).Contains(touchPositionInGUI))
			{
				string text = transform.gameObject.name;
				int num = text.IndexOf(_TOUCH_MARK);
				if (num >= 0)
				{
					int seat = Convert.ToInt32(text.Substring(num + _TOUCH_MARK.Length));
					Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirl(seat)?.PlayTouchShow();
					action?.Invoke();
					break;
				}
			}
		}
	}

	public void SwitchSchema(int id, bool init = false)
	{
		if (id < 0 || id >= listSchema.Count)
		{
			return;
		}
		EasyCameraSchema easyCameraSchema = listSchema.get_Item(id);
		Singleton<SignalManager>.Get().Find<Signal_UI_PlayShowGirl>()?.Invoke(string.Empty, null, string.Empty, ShowScene.None);
		Singleton<SignalManager>.Get().Find<Signal_World__FocusOnSchema>()?.Invoke(easyCameraSchema);
		if (easyCameraSchema.stat)
		{
			return;
		}
		_main = MonoSingleton<VGMain>.Get().MainCamera;
		if (_main == null)
		{
			return;
		}
		_dirX = 0f;
		_mediate = false;
		Singleton<SignalManager>.Get()?.Find<Signal_Touch_SwipeEnd>()?.Invoke();
		if (!init)
		{
			int switchDir = GetSwitchDir(_current, id);
			_switch = true;
			_rot = (float)switchDir * angle;
			_switchEvent = () =>
			{
				GLMisc.StopSfxVoice();
				_current = id;
				EasyCameraSchema easyCameraSchema3 = listSchema.get_Item(_current);
				easyCameraSchema3.Reset();
				easyCameraSchema3.transform.Rotate(Vector3.up, 0f - _rot);
				easyCameraSchema3.AssignCameraSetting(_main);
				easyCameraSchema3.AssignLightSetting();
				easyCameraSchema3.AssignPostProfile();
				List<ShowGirl> allShowGirlActive2 = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetAllShowGirlActive();
				if (allShowGirlActive2 != null)
				{
					for (int i = 0; i < allShowGirlActive2.Count; i++)
					{
						ShowGirl showGirl2 = allShowGirlActive2.get_Item(i);
						if (showGirl2 != null)
						{
							ShowScene scene2 = showGirl2.Scene;
							if (easyCameraSchema3.IsContains(scene2))
							{
								if (showGirl2.ActiveModelData == null)
								{
									showGirl2.Activate(needCreateAvatarModels: true, ModelType.Show);
									showGirl2.AdjustPositionInScene();
								}
								if (showGirl2.Core != null)
								{
									GLMisc.SetActive(showGirl2.Core.gameObject, in_enable: true);
									showGirl2.PlayCutShow(reset: true);
								}
							}
							else if (showGirl2.Core != null)
							{
								if (MonoSingleton<VGMain>.Get().MemoryLess4G)
								{
									showGirl2.Deactivate();
								}
								else
								{
									GLMisc.SetActive(showGirl2.Core.gameObject, in_enable: false);
								}
							}
						}
					}
				}
			};
			return;
		}
		_current = id;
		EasyCameraSchema easyCameraSchema2 = listSchema.get_Item(_current);
		easyCameraSchema2.Reset();
		easyCameraSchema2.AssignCameraSetting(_main);
		easyCameraSchema2.AssignLightSetting();
		easyCameraSchema2.AssignPostProfile();
		GLMisc.StopSfxVoice();
		List<ShowGirl> allShowGirlActive = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetAllShowGirlActive();
		if (allShowGirlActive == null)
		{
			return;
		}
		for (int num = 0; num < allShowGirlActive.Count; num++)
		{
			ShowGirl showGirl = allShowGirlActive.get_Item(num);
			if (showGirl == null)
			{
				continue;
			}
			ShowScene scene = showGirl.Scene;
			if (easyCameraSchema2.IsContains(scene))
			{
				if (showGirl.ActiveModelData == null)
				{
					showGirl.Activate(needCreateAvatarModels: true, ModelType.Show);
					showGirl.AdjustPositionInScene();
				}
				if (showGirl.Core != null)
				{
					GLMisc.SetActive(showGirl.Core.gameObject, in_enable: true);
					showGirl.PlayCutShow();
				}
			}
			else if (showGirl.Core != null)
			{
				if (MonoSingleton<VGMain>.Get().MemoryLess4G)
				{
					showGirl.Deactivate();
				}
				else
				{
					GLMisc.SetActive(showGirl.Core.gameObject, in_enable: false);
				}
			}
		}
	}

	public bool IsInSchemaSwitch()
	{
		if (_dirX == 0f)
		{
			return _mediate;
		}
		return true;
	}

	public void SetCurrent(Vector3 pos, Quaternion rot)
	{
		if (_current >= 0 && _current < listSchema.Count)
		{
			listSchema.get_Item(_current).Set(pos, rot);
		}
	}

	public void SetCurrentPostion(Vector3 pos)
	{
		if (_current >= 0 && _current < listSchema.Count)
		{
			listSchema.get_Item(_current).SetPosition(pos);
		}
	}

	public void SetCurrentRotation(Vector3 axis, float angle)
	{
		if (_current >= 0 && _current < listSchema.Count && !_switch)
		{
			listSchema.get_Item(_current).SetRotation(axis, angle);
		}
	}

	public void SwipeCameraSchema(float swipeX)
	{
		_dirX = 0f - swipeX;
		_mediate = false;
		listSchema.get_Item(_current).SetFollowAnchor((int)_dirX);
	}

	public void StartAutoMediate()
	{
		if (_dirX == 0f)
		{
			_mediate = true;
		}
	}

	public void StopAutoMediate()
	{
		_mediate = false;
	}

	private void UpdateCurrent()
	{
		if (_current < 0 || _current >= listSchema.Count)
		{
			return;
		}
		if (_main == null)
		{
			_main = MonoSingleton<VGMain>.Get().MainCamera;
			if (_main == null)
			{
				return;
			}
		}
		EasyCameraSchema easyCameraSchema = listSchema.get_Item(_current);
		_main.transform.position = easyCameraSchema.Position;
		_main.transform.rotation = easyCameraSchema.Rotation;
	}

	private void UpdateSwitch()
	{
		if (_switch && !(_dirX > 0f))
		{
			if (Mathf.Abs(_rot) < 0.001f)
			{
				listSchema.get_Item(_current).transform.Rotate(Vector3.up, _rot);
				_switch = false;
			}
			else
			{
				float num = Mathf.Lerp(0f, _rot, ratio);
				listSchema.get_Item(_current).transform.Rotate(Vector3.up, num);
				_rot -= num;
			}
			if (_switchEvent != null && Mathf.Abs(_rot) < angle / 2f)
			{
				_switchEvent?.Invoke();
				_switchEvent = null;
			}
		}
	}

	private void SetCurrentSwipeRotation()
	{
		if (_current >= 0 && _current < listSchema.Count && _dirX != 0f && !_switch)
		{
			listSchema.get_Item(_current).SetSwipeRotation(Vector3.up, _dirX);
		}
	}

	private void AutoMediate()
	{
		if (_dirX == 0f && _mediate && !_switch)
		{
			EasyCameraSchema easyCameraSchema = listSchema.get_Item(_current);
			_mediate = easyCameraSchema.Lerp();
		}
	}

	private EasyCameraSchema GetSchema(int index)
	{
		EasyCameraSchema result = null;
		if (listSchema != null && index < listSchema.Count)
		{
			result = listSchema.get_Item(index);
		}
		return result;
	}

	private int GetSwitchDir(int ori, int aft)
	{
		return aft - ori;
	}
}
