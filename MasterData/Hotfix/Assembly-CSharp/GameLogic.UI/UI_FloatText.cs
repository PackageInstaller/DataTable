using Framework.Helper;

namespace GameLogic.UI;

public class UI_FloatText : UIBase
{
	private static readonly int _BG_START_HEIGHT = 62;

	private static readonly int _BG_START_HEIGHT_STEP = 50;

	public UIWidget uiWidget_content;

	public UILabel uiLabel_text;

	private TweenAlpha _tween;

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_FloatText__SetContent(cmd_SetContent));
		registerDelegateFunc(new UICmd_UI_FloatText__SetContentDelay(cmd_SetContentDelay));
		registerDelegateFunc(new UICmd_UI_FloatText__SetContentText(cmd_SetContentText));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		uiLabel_text.text = string.Empty;
	}

	public void AnimCompleted()
	{
		_tween = null;
		closeMe();
	}

	public void cmd_SetContent(string in_text, string in_info)
	{
		if (!in_text.IsNullOrEmpty())
		{
			uiLabel_text.text = string.Format(Localization.Exists(in_text) ? Localization.Get(in_text) : in_text, in_info).Replace("^", "\r\n");
			_ = uiLabel_text.height / 53;
			if (_tween != null)
			{
				_tween.Finish();
			}
			uiWidget_content.alpha = 1f;
			_tween = TweenAlpha.Begin(uiWidget_content.gameObject, 1f, 0f, 1f);
			_tween.SetOnFinished(() =>
			{
				AnimCompleted();
			});
		}
	}

	public void cmd_SetContentDelay(string in_text, string in_info, float in_delay)
	{
		if (!in_text.IsNullOrEmpty())
		{
			uiLabel_text.text = string.Format(Localization.Exists(in_text) ? Localization.Get(in_text) : in_text, in_info).Replace("^", "\r\n");
			_ = uiLabel_text.height / 53;
			if (_tween != null)
			{
				_tween.Finish();
			}
			uiWidget_content.alpha = 1f;
			_tween = TweenAlpha.Begin(uiWidget_content.gameObject, 1f, 0f, in_delay);
			_tween.SetOnFinished(() =>
			{
				AnimCompleted();
			});
		}
	}

	public void cmd_SetContentText(string in_text)
	{
		uiLabel_text.text = in_text;
		if (_tween != null)
		{
			_tween.Finish();
		}
		uiWidget_content.alpha = 1f;
		_tween = TweenAlpha.Begin(uiWidget_content.gameObject, 1f, 0f, 1f);
		_tween.SetOnFinished(() =>
		{
			AnimCompleted();
		});
	}
}
