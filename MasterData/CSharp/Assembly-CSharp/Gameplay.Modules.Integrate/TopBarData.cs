using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Gameplay.Modules.Integrate;

public class TopBarData
{
	public LangString BackName;

	public string NameEn;

	public bool CloseBtnShow;

	public bool HelpBtnShow;

	public bool returnBtn;

	public string PageName;

	public int IntroId;

	public List<int> Resource;

	public Action CloseFunc;

	public Action HelpBtnFunc;

	public Action MainBtnFunc;

	public string Icon;

	public void Init(TDUiTopBar data, int index = 0)
	{
		BackName = data.backTxt.get_Item(index);
		CloseBtnShow = !data.navigationButton && data.backButton;
		HelpBtnShow = data.helpButton;
		returnBtn = data.navigationButton;
		PageName = data.viewName;
		IntroId = data.introductionGroupId;
		Icon = data.icon;
		if (data.resourceBar != null && data.resourceBar.Count > 0)
		{
			Resource = data.resourceBar.get_Item(index);
		}
	}

	public void PupData(TopBarData data)
	{
		BackName = data.BackName;
		NameEn = data.NameEn;
		CloseBtnShow = data.CloseBtnShow;
		HelpBtnShow = data.HelpBtnShow;
		returnBtn = data.returnBtn;
		PageName = data.PageName;
		IntroId = data.IntroId;
		Resource = data.Resource;
		CloseFunc = data.CloseFunc;
		HelpBtnFunc = data.HelpBtnFunc;
		MainBtnFunc = data.MainBtnFunc;
		Icon = data.Icon;
	}

	public void OnReset()
	{
		BackName = null;
		NameEn = null;
		CloseBtnShow = false;
		HelpBtnShow = false;
		returnBtn = false;
		PageName = null;
		IntroId = 0;
		Resource = null;
		CloseFunc = null;
		HelpBtnFunc = null;
		MainBtnFunc = null;
		Icon = null;
	}
}
