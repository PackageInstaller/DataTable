using Framework.Helper;
using Framework.Signal;
using UnityEngine;

public class UISoundEffect : MonoBehaviour
{
	public EnumUiseType Type;

	public int OffSetPerPlay = 50;

	private float _awakeTime;

	private UILabel _label;

	private string _lastLabelString = string.Empty;

	private UIPanel _panel;

	private Vector2 _panelLastOffsetXY = Vector2.zero;

	private void Awake()
	{
		_awakeTime = Time.realtimeSinceStartup;
		if (Type == EnumUiseType.TextChange)
		{
			_label = GetComponent<UILabel>();
			if (_label != null)
			{
				_lastLabelString = _label.text;
			}
		}
		else if (Type == EnumUiseType.Scroll)
		{
			_panel = GetComponent<UIPanel>();
			if (_panel != null)
			{
				_panelLastOffsetXY = _panel.clipOffset;
			}
		}
	}

	private void Update()
	{
		if (Type == EnumUiseType.TextChange)
		{
			if (_label != null && _lastLabelString != _label.text)
			{
				_lastLabelString = _label.text;
				playSE();
			}
		}
		else
		{
			if (Type != EnumUiseType.Scroll)
			{
				return;
			}
			if (_panel != null)
			{
				if (Mathf.Max(Mathf.Abs(_panel.clipOffset.x - _panelLastOffsetXY.x), Mathf.Abs(_panel.clipOffset.y - _panelLastOffsetXY.y)) > (float)OffSetPerPlay)
				{
					_panelLastOffsetXY = _panel.clipOffset;
					playSE();
				}
			}
			else
			{
				_panel = GetComponent<UIPanel>();
				if (_panel != null)
				{
					_panelLastOffsetXY = _panel.clipOffset;
				}
			}
		}
	}

	private void OnClick()
	{
		if (Type == EnumUiseType.Button)
		{
			playSE();
		}
	}

	private void OnEnable()
	{
		if (Type == EnumUiseType.Enable)
		{
			playSE();
		}
	}

	private void OnDisable()
	{
		if (!(Time.realtimeSinceStartup - _awakeTime < 0.5f) && Type == EnumUiseType.Disable)
		{
			playSE();
		}
	}

	public void PlaySE()
	{
		playSE();
	}

	private void playSE()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			Singleton<SignalManager>.Get().Find<Signal_EffectAudioPlay>()?.Invoke(gameObject);
		}
	}
}
