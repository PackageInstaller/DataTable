using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.UI;

public class WaitNetShowMgr : MonoBehaviour
{
	public static readonly int NUMBER_DOT_ICON = 8;

	public static readonly float TIME_ICON_SWITCH_INTERVAL = 0.1f;

	private static readonly float _TIME_WAIT_MESSAGE_TIME_OUT = float.MaxValue;

	private static readonly float _TIME_SHOW_DELAY = 1.5f;

	private static readonly float _TIME_HIDE_DELAY = 0f;

	public GameObject uiObj_allContent;

	public GameObject uiObj_showContent;

	public UI2DSprite[] uiArrSprite_dot = new UI2DSprite[NUMBER_DOT_ICON];

	private int _msgCounter;

	private float _lastMsgSendTime;

	private float _prepareHideTime;

	private int _nowHighlightIconIdx;

	private float _lastHighlightIconSwitchTime;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__HttpRequest>(callBack_Net_Http_request);
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__HttpResponse>(callBack_Net_Http_response);
		disableAll();
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__HttpRequest>(callBack_Net_Http_request);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__HttpResponse>(callBack_Net_Http_response);
	}

	private void Update()
	{
		if (_prepareHideTime != 0f && Time.realtimeSinceStartup - _prepareHideTime > _TIME_HIDE_DELAY)
		{
			disableAll();
		}
		else if (IsEnable())
		{
			if (_lastMsgSendTime != 0f && Time.realtimeSinceStartup - _lastMsgSendTime > _TIME_SHOW_DELAY)
			{
				enableShow();
			}
			if (_lastMsgSendTime != 0f && Time.realtimeSinceStartup - _lastMsgSendTime > _TIME_WAIT_MESSAGE_TIME_OUT)
			{
				_lastMsgSendTime = 0f;
				_msgCounter = 0;
				disableAll();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.NetTimeout,
					string.Empty
				});
			}
			else
			{
				updateUIEffect();
			}
		}
		else if (_msgCounter > 0)
		{
			enableAll();
		}
	}

	public bool IsEnable()
	{
		return NGUITools.GetActive(uiObj_allContent);
	}

	public void SetActive(bool in_show)
	{
		if (in_show)
		{
			if (!NGUITools.GetActive(uiObj_allContent))
			{
				NGUITools.SetActive(uiObj_allContent, state: true);
			}
		}
		else if (NGUITools.GetActive(uiObj_allContent))
		{
			NGUITools.SetActive(uiObj_allContent, state: false);
		}
	}

	private void netResponse_wait()
	{
		_msgCounter++;
		_lastMsgSendTime = Time.realtimeSinceStartup;
		_prepareHideTime = 0f;
	}

	private void netResponse_get()
	{
		_msgCounter = Mathf.Max(0, _msgCounter - 1);
		if (_msgCounter == 0)
		{
			_prepareHideTime = Time.realtimeSinceStartup;
		}
	}

	private void enableAll()
	{
		if (!NGUITools.GetActive(uiObj_allContent))
		{
			NGUITools.SetActive(uiObj_allContent, state: true);
		}
		disableShow();
	}

	private void disableAll()
	{
		_prepareHideTime = 0f;
		_msgCounter = 0;
		if (NGUITools.GetActive(uiObj_allContent))
		{
			NGUITools.SetActive(uiObj_allContent, state: false);
		}
	}

	private void enableShow()
	{
		if (!NGUITools.GetActive(uiObj_showContent))
		{
			NGUITools.SetActive(uiObj_showContent, state: true);
		}
	}

	private void disableShow()
	{
		if (NGUITools.GetActive(uiObj_showContent))
		{
			NGUITools.SetActive(uiObj_showContent, state: false);
		}
	}

	private void updateUIEffect()
	{
		if (Time.realtimeSinceStartup - _lastHighlightIconSwitchTime > TIME_ICON_SWITCH_INTERVAL)
		{
			_lastHighlightIconSwitchTime = Time.realtimeSinceStartup;
			_nowHighlightIconIdx = (_nowHighlightIconIdx + 1) % NUMBER_DOT_ICON;
		}
		for (int i = 0; i < NUMBER_DOT_ICON; i++)
		{
			int num = (_nowHighlightIconIdx - i + NUMBER_DOT_ICON) % NUMBER_DOT_ICON;
			float alpha = (float)(NUMBER_DOT_ICON - i - 1) / (float)(NUMBER_DOT_ICON - 1);
			uiArrSprite_dot[num].alpha = alpha;
		}
	}

	private void callBack_Net_Http_request(string in_httpUrl, bool in_needWaitNet)
	{
		if (!isNeedWaitNetProcess())
		{
			disableAll();
		}
		else if (in_needWaitNet)
		{
			netResponse_wait();
		}
	}

	private void callBack_Net_Http_response(bool in_success, string in_httpUrl, bool in_needWaitNet)
	{
		if (!isNeedWaitNetProcess())
		{
			disableAll();
		}
		else if (in_needWaitNet)
		{
			netResponse_get();
		}
	}

	private bool isNeedWaitNetProcess()
	{
		if (!GLMisc.InCity() && MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DCombatFramePlayer>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && !dungeonContext.IsRecordStopped && !MonoSingleton<DCombatFramePlayer>.Get().Paused)
			{
				return false;
			}
		}
		return true;
	}
}
