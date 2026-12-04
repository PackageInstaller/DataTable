using System;
using CSnap.Core;

namespace CSnap.Client;

public class CommonTabData : IRecycle
{
	public int index;

	public ulong titleTxt;

	public int iconId;

	public int cfgId;

	public string iconPath = string.Empty;

	public Action<int, bool> clickCbFunc;

	public Func<bool> checkClickFunc;

	public Func<bool> refreshRedDotFunc;

	public Action RefreshCustomRedDotFunc;

	public string redDot;

	public int redParam;

	public Func<int, int> redCustomRefreshFunc;

	public CommonTabData SetRedDotFunc(Func<bool> redDotFunc)
	{
		refreshRedDotFunc = redDotFunc;
		return this;
	}

	public void RefreshCustomRedDot()
	{
		RefreshCustomRedDotFunc?.Invoke();
	}

	public CommonTabData SetTabRedDot(string key, int param = 0)
	{
		redDot = key;
		redParam = param;
		return this;
	}

	public CommonTabData SetTabRedDot(string key, Func<int, int> customFunc, int param = 0)
	{
		redDot = key;
		redParam = param;
		redCustomRefreshFunc = customFunc;
		return this;
	}

	public CommonTabData()
	{
	}

	public CommonTabData(int index, ulong titleId, int iconId = -1, int cfgid = 0)
	{
		this.index = index;
		titleTxt = titleId;
		this.iconId = iconId;
		cfgId = cfgid;
	}

	public CommonTabData SetBaseInfo(int index, ulong titleTxt, int iconId = -1)
	{
		this.index = index;
		this.titleTxt = titleTxt;
		this.iconId = iconId;
		return this;
	}

	public CommonTabData SetClickFunc(Action<int, bool> clickCbFunc)
	{
		this.clickCbFunc = clickCbFunc;
		return this;
	}

	public CommonTabData SetCheckClickFunc(Func<bool> checkClickFunc)
	{
		this.checkClickFunc = checkClickFunc;
		return this;
	}

	public CommonTabData SetIcon(int iconId)
	{
		this.iconId = iconId;
		return this;
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		clickCbFunc = null;
		checkClickFunc = null;
		refreshRedDotFunc = null;
		redCustomRefreshFunc = null;
		RefreshCustomRedDotFunc = null;
		index = 0;
		titleTxt = 0uL;
		iconId = 0;
		iconPath = string.Empty;
		redDot = string.Empty;
		redParam = 0;
	}

	public void OnDestroy()
	{
	}
}
