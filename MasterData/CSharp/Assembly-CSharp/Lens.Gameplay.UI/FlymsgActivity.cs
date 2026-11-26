using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgActivity : FlymsgModule
{
	private const string txt_name = "txt_name";

	private const string txt_condition = "txt_condition";

	private const string txt_reward = "txt_reward";

	private const string starActivePath = "Page/BSActivityTask/tex_activity_icon_hy_1";

	private const string starInactivePath = "Page/BSActivityTask/tex_activity_icon_hy_2";

	private string describe;

	private string reward;

	private int maxStage;

	private int curStage;

	private int targetCount;

	private int count;

	private LCustomTween customTween;

	private CanvasGroup canvasGroup;

	private int timer;

	public override void Created()
	{
		base.Created();
		customTween = gameObject.GetComponent<LCustomTween>();
		canvasGroup = gameObject.GetComponent<CanvasGroup>();
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable luaTable)
		{
			try
			{
				describe = luaTable.Get<string>("describe");
				reward = luaTable.Get<string>("reward");
				maxStage = luaTable.Get<int>("maxStage");
				curStage = luaTable.Get<int>("curStage");
				targetCount = luaTable.Get<int>("targetCount");
				count = luaTable.Get<int>("count");
			}
			catch
			{
				describe = string.Empty;
				reward = string.Empty;
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		(gameObject.transform as RectTransform).anchoredPosition = new Vector2(0f, -161f);
		bind.SetString("txt_name", describe);
		bind.SetString("txt_reward", reward);
		string text = $"<size=45><color=#111A22>{count}/</color></size>";
		string text2 = string.Empty;
		for (int i = 0; i < maxStage; i++)
		{
			if (i >= curStage)
			{
				text2 = ((i < maxStage) ? (targetCount + "-") : targetCount.ToString());
			}
			else
			{
				text2 = ((i < maxStage) ? $"<color=#1ab7fc>{targetCount}-</color>" : $"<color=#1ab7fc>{targetCount}</color>");
			}
		}
		bind.SetString("txt_condition", text + text2);
		AudioManager.Play("Play_SFX_System_HUD_Daily_Active");
		timer = TimerMgr.instance.Once(OnTimer, 2.5f);
		if (maxStage > 1)
		{
			for (int j = 0; j < 5; j++)
			{
				LImage component = bind.GetComponent<LImage>("star_" + j);
				if (component != null)
				{
					if (j > maxStage)
					{
						component.gameObject.ActiveTrans(isActive: false);
						continue;
					}
					component.gameObject.SetActive(value: true);
					component.spriteName = ((curStage > j) ? "Page/BSActivityTask/tex_activity_icon_hy_1" : "Page/BSActivityTask/tex_activity_icon_hy_2");
				}
			}
		}
		else
		{
			for (int k = 0; k < 5; k++)
			{
				bind.GetComponent<LImage>("star_" + k).gameObject.ActiveTrans(isActive: false);
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(timer);
		customTween?.DoKill_NoGCAlloc();
	}

	private void OnTimer(float t)
	{
		customTween.DOFade_NoGCAlloc(canvasGroup, 0f, 0.5f, CloseFlymsg);
	}
}
