using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgHomeContentUnlock : FlymsgModule
{
	private const string img_icon = "img_icon";

	private const string txt_name = "txt_name";

	private const string txt_name_white = "txt_name_white";

	private RectTransform rectTrans;

	private Animation anim;

	private uint type;

	private int timerNext;

	private int timerHide;

	public override void Created()
	{
		base.Created();
		rectTrans = gameObject.GetComponent<RectTransform>();
		anim = gameObject.GetComponent<Animation>();
	}

	protected override void SetData(object data)
	{
		if (data is SCHomeUnlockInfo sCHomeUnlockInfo)
		{
			type = sCHomeUnlockInfo.type;
		}
		else if (data is uint num)
		{
			type = num;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		rectTrans.localScale = Vector3.one;
		rectTrans.anchoredPosition = new Vector2(0f, -67f);
		InitAsyncImageLoad();
		LuaTable luaTable = LuaShitManager.L_HomeConst.SafeGet<string, LuaTable>("HomeLevelUnlockModuleRes");
		if (luaTable != null && luaTable.ContainsKey(type))
		{
			LuaTable luaTable2 = luaTable.Get<uint, LuaTable>(type);
			string val = TDWordsTable.Get(luaTable2.SafeGet<string, string>("unlockTip"));
			bind.SetString("txt_name", val);
			bind.SetString("txt_name_white", val);
			LoadImageAsync(bind.Get<LImage>("img_icon"), luaTable2.SafeGet<string, string>("icon"));
		}
		FinishImageLoadSetup(OnAsyncLoadComplete, "homeContentUnlockImageLoad");
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(timerNext);
		TimerMgr.instance.Stop(timerHide);
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		anim.Play("anim_home_tips_show");
		timerNext = TimerMgr.instance.Once(OnTimerNext, 2f, "doNext");
	}

	private void OnTimerNext(float t)
	{
		anim.Stop();
		anim.Play("anim_home_tips_hide");
		timerHide = TimerMgr.instance.Once(OnTimerHide, 0.167f, "doHide");
	}

	private void OnTimerHide(float t)
	{
		CloseFlymsg();
	}
}
