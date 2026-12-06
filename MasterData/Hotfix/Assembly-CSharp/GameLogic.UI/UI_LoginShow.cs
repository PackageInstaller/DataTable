using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_LoginShow : UIBase
{
	public UI2DSprite[] uiArrSprite_dot = new UI2DSprite[WaitNetShowMgr.NUMBER_DOT_ICON];

	public UILabel uiLabel_Title;

	private int _nowHighlightIconIdx;

	private float _lastHighlightIconSwitchTime;

	private int _counter;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (Time.realtimeSinceStartup - _lastHighlightIconSwitchTime > WaitNetShowMgr.TIME_ICON_SWITCH_INTERVAL)
		{
			_lastHighlightIconSwitchTime = Time.realtimeSinceStartup;
			_nowHighlightIconIdx = (_nowHighlightIconIdx + 1) % WaitNetShowMgr.NUMBER_DOT_ICON;
		}
		for (int i = 0; i < WaitNetShowMgr.NUMBER_DOT_ICON; i++)
		{
			int num = (_nowHighlightIconIdx - i + WaitNetShowMgr.NUMBER_DOT_ICON) % WaitNetShowMgr.NUMBER_DOT_ICON;
			float alpha = (float)(WaitNetShowMgr.NUMBER_DOT_ICON - i - 1) / (float)(WaitNetShowMgr.NUMBER_DOT_ICON - 1);
			uiArrSprite_dot[num].alpha = alpha;
		}
		if (GLMisc.IsTimeIntervalOk_careAboutKey("UI_LoginShow", 0.5f))
		{
			if (_counter++ % 3 == 0)
			{
				uiLabel_Title.text = Localization.Get("UI__NowLoading") + ".";
			}
			else if (_counter++ % 3 == 1)
			{
				uiLabel_Title.text = Localization.Get("UI__NowLoading") + "..";
			}
			else
			{
				uiLabel_Title.text = Localization.Get("UI__NowLoading") + "...";
			}
		}
	}
}
