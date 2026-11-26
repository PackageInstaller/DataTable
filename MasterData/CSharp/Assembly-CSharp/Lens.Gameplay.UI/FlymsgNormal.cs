using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgNormal : FlymsgModule
{
	private const string txtMsg = "txtMsg";

	private int m_strLength;

	private float m_lowTime;

	private float m_highTime;

	private string msgStr;

	private FormatLangString langString;

	private float duration;

	private string curMsg;

	private Animation curAnimation;

	private int curTimer_anim;

	private int curTimer_close;

	public override void Created()
	{
		base.Created();
		m_strLength = TDGameTable.QueryInt(ConstType.TIPS_NUM);
		IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.TIPS_TIME);
		if (readOnlyList != null && readOnlyList.Count >= 2)
		{
			m_lowTime = (float)readOnlyList.get_Item(0) * 0.001f;
			m_highTime = (float)readOnlyList.get_Item(1) * 0.001f;
		}
		else
		{
			m_lowTime = 1f;
			m_highTime = 1f;
		}
	}

	protected override void SetData(object data)
	{
		if (data is string text)
		{
			msgStr = text;
		}
		else if (data is FormatLangString formatLangString)
		{
			langString = formatLangString;
		}
		else if (data is LuaTable luaTable)
		{
			langString = luaTable.Cast<FormatLangString>();
		}
		else if (data is FlymsgNormalParam flymsgNormalParam)
		{
			msgStr = flymsgNormalParam.str;
			duration = flymsgNormalParam.duration;
			ClassManager.Free(flymsgNormalParam);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (string.IsNullOrEmpty(msgStr) && langString == null)
		{
			CloseFlymsg();
			return;
		}
		curAnimation = gameObject.GetComponent<Animation>();
		Transform component = gameObject.GetComponent<Transform>();
		if (!string.IsNullOrEmpty(msgStr))
		{
			bind.Get<LRichText>("txtMsg").richText = msgStr;
		}
		else
		{
			bind.Get<LRichText>("txtMsg").SetLangString(langString);
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			component.localPosition = new Vector3(0f, 500f, 0f);
		}
		else
		{
			component.localPosition = new Vector3(0f, 350f, 0f);
		}
		component.localScale = Vector3.one;
		curAnimation.Play("anim_msg_show");
		AudioManager.Play("notification");
		if (duration <= 0f)
		{
			if (m_strLength > 0 && curMsg != null)
			{
				duration = ((curMsg.Length >= m_strLength) ? m_highTime : m_lowTime);
			}
			else
			{
				duration = 1f;
			}
		}
		_StopAllTimer();
		curTimer_anim = TimerMgr.instance.Once(OnTimerAnim, duration);
		curTimer_close = TimerMgr.instance.Once(OnTimerClose, duration + 0.5f);
	}

	public override void OnHide()
	{
		base.OnHide();
		curMsg = null;
		_StopAllTimer();
	}

	private void OnTimerAnim(float t)
	{
		curAnimation.Play("anim_msg_hide");
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private void _StopAllTimer()
	{
		TimerMgr.instance.Stop(curTimer_anim);
		TimerMgr.instance.Stop(curTimer_close);
	}
}
