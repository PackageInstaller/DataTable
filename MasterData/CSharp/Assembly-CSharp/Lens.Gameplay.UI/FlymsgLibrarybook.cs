using System.Globalization;
using System.Text;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgLibrarybook : FlymsgModule
{
	private const string imgBook = "imgBook";

	private const string txtBookDesc = "txtBookDesc";

	private const string txtHint = "txtHint";

	private const string imgFillAmount = "imgFillAmount";

	private const string anim_playAnimation = "anim_playAnimation";

	private const string onClick = "onClick";

	private const string onBgClick = "onBgClick";

	private const string onAnimEnd = "onAnimEnd";

	private const string obj_bgKey = "bgKey";

	private int bookID;

	private bool isKey;

	private int timerID;

	private Tweener tweener;

	public override void Created()
	{
		base.Created();
		bind.SetAction("onClick", Jump);
		bind.SetAction("onBgClick", Jump);
		bind.SetActionString("onAnimEnd", OnAnimEnd);
		if (GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.ELeftMsgKeyI, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 5, bind.GetComponent<RectTransform>("bgKey"), new Vector2(0f, 0f), LuaCallMode.Self);
		}
	}

	public override void OnClose()
	{
		tweener?.Kill();
		tweener = null;
		base.OnClose();
	}

	protected override void SetData(object data)
	{
		if (data is long num)
		{
			bookID = (int)num;
		}
		else if (data is int num2)
		{
			bookID = num2;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		AudioManager.Play("Play_SFX_System_UI_Gallery_Book_Gain");
		isKey = true;
		InitAsyncImageLoad();
		bind.SetString("txtHint", TDWordsTable.GetValue("notice_readings_toread"));
		if (TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(bookID) == null)
		{
			CloseFlymsg();
			return;
		}
		TDLibrarySeries? tplBySubId = TDLibrarySeriesTable.GetTplBySubId(bookID);
		if (tplBySubId != null)
		{
			TDLibrarySeries value = tplBySubId.Value;
			bind.SetString("txtBookDesc", string.Empty);
			if (value == null)
			{
				OnFinishImageLoad();
				return;
			}
			int num = 0;
			int num2 = 10;
			string value2 = value.name.value;
			TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(value2);
			StringBuilder stringBuilder = new StringBuilder();
			while (textElementEnumerator.MoveNext() && num++ < num2)
			{
				stringBuilder.Append(textElementEnumerator.GetTextElement());
			}
			string text = stringBuilder.ToString();
			if (num >= num2 || value2.Length > text.Length)
			{
				bind.SetString("txtBookDesc", text + "...");
			}
			else
			{
				bind.SetString("txtBookDesc", text);
			}
			if (value.icon.Length != 0)
			{
				string text2 = value.icon[0];
				if (!string.IsNullOrEmpty(text2))
				{
					bind.GetComponent<LImage>("imgBook").LoadSprite(text2, isAtlas: true, ELImageLoadType.ForceSync);
				}
			}
		}
		FinishImageLoadSetup(OnFinishImageLoad, "moduleLibrarybook");
	}

	public override void OnHide()
	{
		base.OnHide();
		tweener?.Kill();
		tweener = null;
		TimerMgr.instance.Stop(timerID);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
	}

	public override bool OnPause()
	{
		if (!isKey)
		{
			return false;
		}
		return base.OnPause();
	}

	private void OnFinishImageLoad()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		bind.SetFloat("imgFillAmount", 1f);
		_RemoveTimer();
		timerID = TimerMgr.instance.Once(OpenTickTimer, 1f);
	}

	private void OpenTickTimer(float t)
	{
		float duration = TDGameTable.QueryFloat(ConstType.UI_BOOK_GET_PLAYTIME);
		tweener = DOTween.To(ImgFillGetter, ImgFillSetter, 0f, duration).SetEase(Ease.Linear).OnComplete(OnTweenComplete);
	}

	private float ImgFillGetter()
	{
		return bind.Get<LImage>("imgFillAmount")?.fillAmount ?? 0f;
	}

	private void ImgFillSetter(float val)
	{
		bind.SetFloat("imgFillAmount", val);
	}

	private void OnTweenComplete()
	{
		bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_hide");
	}

	private void OnAnimEnd(string animName)
	{
		CloseFlymsg();
	}

	private void OnLeftMsgKeyI(bool isPress)
	{
		Jump();
	}

	private void Jump()
	{
		if (status != EUIStatus.Closed && isKey && AzurWorld.PriorityQueueManager.JumpEnabled())
		{
			isKey = false;
			tweener?.Kill();
			tweener = null;
			if (bookID == 20015)
			{
				UIManager.Open("pageLibraryBookNews");
			}
			else
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("bookBrowseId", bookID);
				UIManager.Open("pageLibraryBookBrowse", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			}
			bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_hide");
		}
	}

	private void _RemoveTimer()
	{
		if (timerID >= 0)
		{
			TimerMgr.instance.Stop(timerID);
		}
	}
}
