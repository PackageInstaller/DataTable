using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.ErrorCode;

public static class ClientErrorCodeManager
{
	private static int m_ErrorCodeHandle;

	private static Queue<ErrorCodeMessage> m_ErrorCodes;

	private static float m_MessageInterval;

	static ClientErrorCodeManager()
	{
		m_ErrorCodeHandle = -1;
		m_ErrorCodes = new Queue<ErrorCodeMessage>();
		m_MessageInterval = 2f;
	}

	public static void Throw(ErrorCodeMessage message)
	{
		MJLog.LogError("[ClientErrorCode] {0}", message.content);
	}

	public static void Throw(EClientErrorCode _errorCode, string _message = "", bool _pasue = false)
	{
		Throw(new ErrorCodeMessage(_errorCode, _message, _pasue));
	}

	private static void ValidateErrorCodeMessages(float _deltaTIme)
	{
		m_MessageInterval -= _deltaTIme;
		if (m_MessageInterval > 0f)
		{
			return;
		}
		m_MessageInterval = 0.5f;
		if (m_ErrorCodes.Count == 0)
		{
			TimerMgr.instance.Stop(m_ErrorCodeHandle);
			m_ErrorCodeHandle = -1;
			return;
		}
		ErrorCodeMessage errorCodeMessage = m_ErrorCodes.Peek();
		if (!UIManager.IsPageShowed(UIPageName.pageCommonTip))
		{
			errorCodeMessage = m_ErrorCodes.Dequeue();
			if (errorCodeMessage.pause)
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtContent = errorCodeMessage.FormatContent();
				pageCommonTipParams.hideConfirm = true;
				pageCommonTipParams.hideCancel = true;
				pageCommonTipParams.overrideSortingOrder = 22001;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				WorldAdapter.ShowFlyMsg(errorCodeMessage.FormatContent(), isWordsKey: false, null, 2f);
				m_MessageInterval = 3f;
			}
		}
	}
}
