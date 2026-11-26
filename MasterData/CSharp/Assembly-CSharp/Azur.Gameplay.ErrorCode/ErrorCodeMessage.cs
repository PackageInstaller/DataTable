using System;

namespace Azur.Gameplay.ErrorCode;

public struct ErrorCodeMessage(EClientErrorCode _code, string _content = "", bool _pause = false)
{
	public EClientErrorCode code = _code;

	public string content = _content;

	public string stackTrace = null;

	public bool pause = _pause;

	public static readonly ErrorCodeMessage kDefault = new ErrorCodeMessage
	{
		code = EClientErrorCode.Unknown,
		content = "",
		pause = false
	};

	public string FormatContent()
	{
		string text = $"加载出错:【{(int)code}】 \n 错误信息:";
		if (pause)
		{
			if (!string.IsNullOrEmpty(content))
			{
				text = text + " " + content;
			}
		}
		else if (!string.IsNullOrEmpty(content))
		{
			text = text + "|" + content;
		}
		return text;
	}

	public static ErrorCodeMessage UnhandledException(Exception _e)
	{
		return new ErrorCodeMessage
		{
			code = EClientErrorCode.Unknown,
			content = _e.Message,
			pause = true
		};
	}
}
