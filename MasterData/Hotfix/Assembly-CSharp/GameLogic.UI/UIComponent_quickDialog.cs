using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_quickDialog : UIComponentBase
{
	private static readonly Vector3 CONTENT_ORI_POS = new Vector3(-600f, 0f, 0f);

	private static readonly Vector3 TOP_AFT_POS = new Vector3(0f, -44f, 0f);

	private static readonly Vector3 BOT_AFT_POS = new Vector3(0f, 40f, 0f);

	private static readonly Vector3 OFFSET_NANIUI = new Vector3(-4200f, 8700f, 0f);

	private static readonly int SCALE_NANIUI = 13;

	public UI2DSprite uiSprite_portrait;

	public UILabel uiLabel_name;

	public UILabel uiLabel_context;

	public Transform uiTrans_typeObj;

	public GameObject uiObj_content;

	public GameObject uiObj_top;

	public GameObject uiObj_bot;

	public GameObject uiObj_sound;

	private char[] _context;

	private int _index;

	private bool _speak;

	private float _interval = 0.03f;

	private float _startTime;

	private float _pass;

	private bool _paused;

	private bool _inFight;

	private TweenPosition _tween1;

	private TweenPosition _tween2;

	private TweenPosition _tween3;

	private TweenPosition _tween4;

	public new void Update()
	{
		if (!_speak)
		{
			return;
		}
		if (!_inFight)
		{
			if (!_paused)
			{
				_pass = Time.realtimeSinceStartup - _startTime;
				_paused = true;
			}
			_startTime = Time.realtimeSinceStartup;
		}
		else
		{
			if (_paused)
			{
				_paused = false;
			}
			Speak();
		}
	}

	public override void Reset()
	{
		uiLabel_context.text = string.Empty;
		_context = null;
		_index = 0;
		_startTime = 0f;
		_speak = false;
		_inFight = false;
		GLMisc.SetActive(uiObj_sound, in_enable: false);
		EventDelegate.Callback onFinished = null;
		if (_tween1 != null)
		{
			_tween1.SetOnFinished(onFinished);
			_tween1.ResetToBeginning();
			_tween1 = null;
		}
		if (_tween2 != null)
		{
			_tween2.SetOnFinished(onFinished);
			_tween2.ResetToBeginning();
			_tween2 = null;
		}
		if (_tween3 != null)
		{
			_tween3.SetOnFinished(onFinished);
			_tween3.Finish();
			_tween3 = null;
		}
		if (_tween4 != null)
		{
			_tween4.SetOnFinished(onFinished);
			_tween4.Finish();
			_tween4 = null;
		}
	}

	public void SetType(DialogType type)
	{
		switch (type)
		{
		case DialogType.UI:
			uiTrans_typeObj.localPosition = Vector3.zero;
			uiTrans_typeObj.localScale = Vector3.one;
			break;
		case DialogType.NaniUI:
			uiTrans_typeObj.localPosition = OFFSET_NANIUI;
			uiTrans_typeObj.localScale = Vector3.one * SCALE_NANIUI;
			break;
		}
	}

	public void BeginSpeak(GameData_QuickDialog dialogData)
	{
		if (dialogData == null)
		{
			return;
		}
		if (MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			_inFight = false;
			return;
		}
		_inFight = true;
		uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(dialogData.icon);
		uiLabel_name.text = dialogData.name;
		uiLabel_context.text = string.Empty;
		_context = dialogData.context.ToCharArray();
		_speak = false;
		_tween1 = TweenPosition.Begin(uiObj_content, 0.2f, Vector3.zero);
		_tween1.ignoreTimeScale = false;
		_tween1.SetOnFinished(() =>
		{
			_tween1 = null;
			TweenAlpha.Begin(uiObj_top, 0.1f, 0.91f);
			TweenPosition.Begin(uiObj_top, 0.1f, Vector3.zero);
			TweenAlpha.Begin(uiObj_bot, 0.1f, 0.91f);
			_tween2 = TweenPosition.Begin(uiObj_bot, 0.1f, Vector3.zero);
			_tween2.ignoreTimeScale = false;
			_tween2.SetOnFinished(() =>
			{
				_tween2 = null;
				_speak = true;
				_index = 0;
				_startTime = 0f;
				_pass = 0f;
				GLMisc.SetActive(uiObj_sound, in_enable: true);
			});
		});
	}

	public void CompleteSpeak()
	{
		GLMisc.SetActive(uiObj_sound, in_enable: false);
		TweenAlpha.Begin(uiObj_top, 0.1f, 0f);
		TweenPosition.Begin(uiObj_top, 0.1f, TOP_AFT_POS);
		TweenAlpha.Begin(uiObj_bot, 0.1f, 0f);
		_tween3 = TweenPosition.Begin(uiObj_bot, 0.1f, BOT_AFT_POS);
		_tween3.ignoreTimeScale = false;
		_tween3.SetOnFinished(() =>
		{
			_tween3 = null;
			_tween4 = TweenPosition.Begin(uiObj_content, 0.2f, CONTENT_ORI_POS);
			_tween4.ignoreTimeScale = false;
			_tween4.SetOnFinished(() =>
			{
				_tween4 = null;
				Singleton<SignalManager>.Get().Find<Signal_Play__CompleteQuickDialog>()?.Invoke();
			});
		});
	}

	private void Speak()
	{
		if (_context != null && _index < _context.Length)
		{
			_pass += Time.realtimeSinceStartup - _startTime;
			if (_startTime == 0f || _pass >= _interval)
			{
				uiLabel_context.text += _context[_index];
				_pass -= _interval;
				_index++;
			}
			_startTime = Time.realtimeSinceStartup;
		}
		else
		{
			_speak = false;
			_startTime = 0f;
			_pass = 0f;
			GameTimer.CreateOnce(Name_UIComponent.UIComponent_quickDialog, 2f, null, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Play__EndQuickDialog>()?.Invoke();
			});
		}
	}
}
